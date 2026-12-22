using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Panoptic.Organization;
using Panoptic.SharedKernel;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Panoptic.ArchitectureTests;

public sealed class ModuleEncapsulationTests
{
    // Add each module's assembly here with its project: one line per module.
    private static readonly System.Reflection.Assembly[] ModuleAssemblies =
    [
        typeof(OrganizationModule).Assembly,
    ];

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies([.. ModuleAssemblies, typeof(TenantId).Assembly])
        .Build();

    [Fact]
    public void Module_types_should_be_internal_except_the_entry_point() =>
        Types().That().ResideInAssembly(ModuleAssemblies[0], ModuleAssemblies[1..])
            .And().DoNotHaveNameEndingWith("Module")
            .And().DoNotResideInNamespaceMatching(@"\.Migrations$")
            .Should().NotBePublic()
            .Because("a module exposes its registration only (EF Core generates its migrations public); " +
                "what other modules may use lives in its Contracts project")
            .WithoutRequiringPositiveResults()
            .Check(Architecture);

    [Fact]
    public void Shared_kernel_should_not_depend_on_a_module_or_on_the_web_stack() =>
        Types().That().ResideInAssembly(typeof(TenantId).Assembly)
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^(Microsoft\.AspNetCore|Microsoft\.EntityFrameworkCore|Panoptic\.(?!SharedKernel))")
            .Because("the shared kernel holds domain primitives every module and the scanner can use")
            .Check(Architecture);
}
