namespace Panoptic.ArchitectureTests;

public sealed class ModuleBoundariesTests
{
    private static readonly ProjectNode Kernel = new("Panoptic.SharedKernel", ProjectKind.Shared, null, []);

    [Fact]
    public void FindViolations_should_find_none_in_the_solution() =>
        ModuleBoundaries.FindViolations(SolutionProjects.Load()).Should().BeEmpty(
            "a module reaches another module through its Contracts project only (docs/adr/0011-solution-structure.md)");

    [Fact]
    public void Load_should_find_the_server_and_its_modules() =>
        SolutionProjects.Load().Select(project => (project.Name, project.Kind, project.Module)).Should().Contain(
        [
            ("Panoptic.Server", ProjectKind.Host, null),
            ("Panoptic.SharedKernel", ProjectKind.Shared, null),
            ("Panoptic.Organization", ProjectKind.Implementation, "Organization"),
        ]);

    [Fact]
    public void FindViolations_should_report_a_module_that_references_another_modules_internals()
    {
        ProjectNode[] projects =
        [
            Kernel,
            new("Panoptic.Organization", ProjectKind.Implementation, "Organization", ["Panoptic.SharedKernel"]),
            new("Panoptic.Inventory", ProjectKind.Implementation, "Inventory", ["Panoptic.Organization"]),
        ];

        ModuleBoundaries.FindViolations(projects).Should().ContainSingle()
            .Which.Should().StartWith("Panoptic.Inventory references Panoptic.Organization:");
    }

    [Fact]
    public void FindViolations_should_allow_a_module_to_reference_another_modules_contracts()
    {
        ProjectNode[] projects =
        [
            Kernel,
            new("Panoptic.Organization.Contracts", ProjectKind.Contracts, "Organization", ["Panoptic.SharedKernel"]),
            new("Panoptic.Organization", ProjectKind.Implementation, "Organization", ["Panoptic.Organization.Contracts"]),
            new("Panoptic.Inventory", ProjectKind.Implementation, "Inventory", ["Panoptic.Organization.Contracts"]),
            new("Panoptic.Server", ProjectKind.Host, null, ["Panoptic.Organization", "Panoptic.Inventory"]),
        ];

        ModuleBoundaries.FindViolations(projects).Should().BeEmpty();
    }

    [Fact]
    public void FindViolations_should_report_a_contract_that_references_internals()
    {
        ProjectNode[] projects =
        [
            new("Panoptic.Organization", ProjectKind.Implementation, "Organization", []),
            new("Panoptic.Organization.Contracts", ProjectKind.Contracts, "Organization", ["Panoptic.Organization"]),
        ];

        ModuleBoundaries.FindViolations(projects).Should().ContainSingle();
    }

    [Fact]
    public void FindViolations_should_report_shared_code_that_references_a_module()
    {
        ProjectNode[] projects =
        [
            new("Panoptic.Organization.Contracts", ProjectKind.Contracts, "Organization", []),
            new("Panoptic.SharedKernel", ProjectKind.Shared, null, ["Panoptic.Organization.Contracts"]),
        ];

        ModuleBoundaries.FindViolations(projects).Should().ContainSingle();
    }

    [Fact]
    public void FindViolations_should_report_a_module_that_references_a_host()
    {
        ProjectNode[] projects =
        [
            new("Panoptic.Server", ProjectKind.Host, null, []),
            new("Panoptic.Organization", ProjectKind.Implementation, "Organization", ["Panoptic.Server"]),
        ];

        ModuleBoundaries.FindViolations(projects).Should().ContainSingle();
    }

    [Theory]
    [InlineData("Panoptic.Server/Panoptic.Server.csproj", ProjectKind.Host, null)]
    [InlineData("Shared/Panoptic.SharedKernel/Panoptic.SharedKernel.csproj", ProjectKind.Shared, null)]
    [InlineData("Modules/Inventory/Panoptic.Inventory/Panoptic.Inventory.csproj", ProjectKind.Implementation, "Inventory")]
    [InlineData("Modules/Inventory/Panoptic.Inventory.Contracts/Panoptic.Inventory.Contracts.csproj", ProjectKind.Contracts, "Inventory")]
    public void Classify_should_read_the_role_from_the_path(string path, ProjectKind kind, string? module) =>
        SolutionProjects.Classify(path).Should().Be((kind, module));
}
