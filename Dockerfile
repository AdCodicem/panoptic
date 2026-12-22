# The Panoptic image: the server with the built web interface, and nothing
# else (docs/security-assessment.md, threat 3). Base images are pinned by
# digest; Renovate updates tags and digests together.
#
#   docker build -t panoptic .
#   docker run --read-only --tmpfs /tmp -p 8080:8080 \
#     -e ConnectionStrings__panoptic="Host=...;Database=panoptic;Username=...;Password=..." panoptic
#
# `migrate` as the command applies the database migrations and exits
# (docs/adr/0013-database-migrations.md).

# The web interface: a static build.
FROM node:26.15.1-trixie-slim@sha256:a74d637856659a6f5bb7e8e815a0c9c0be1901711ae0d0279c1e8a53e8d0c27e AS web
WORKDIR /src/web
COPY src/web/package.json src/web/pnpm-lock.yaml src/web/pnpm-workspace.yaml ./
# pnpm at the version package.json pins; the lock file is installed frozen,
# and no install script runs (pnpm-workspace.yaml).
RUN npm install --global "pnpm@$(node -p "require('./package.json').packageManager.split('@')[1]")" \
    && pnpm install --frozen-lockfile
COPY src/web/ ./
RUN pnpm run build

# The server: published for the runtime image, with the interface as its web root.
FROM mcr.microsoft.com/dotnet/sdk:11.0@sha256:d50f6bd1a60bcc7a16eb0ea542e5663a7ddba5308a35f106c53e5c4465873831 AS build
# The version the server reports; the release pipeline passes the real one.
ARG VERSION=0.0.0-dev
WORKDIR /src
# Project files first, so that the restore layer changes only with dependencies.
COPY global.json nuget.config Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/Panoptic.Server/Panoptic.Server.csproj src/Panoptic.Server/
COPY src/Modules/Organization/Panoptic.Organization/Panoptic.Organization.csproj src/Modules/Organization/Panoptic.Organization/
COPY src/Shared/Panoptic.ServiceDefaults/Panoptic.ServiceDefaults.csproj src/Shared/Panoptic.ServiceDefaults/
COPY src/Shared/Panoptic.SharedKernel/Panoptic.SharedKernel.csproj src/Shared/Panoptic.SharedKernel/
RUN dotnet restore src/Panoptic.Server/Panoptic.Server.csproj
COPY src/Panoptic.Server/ src/Panoptic.Server/
COPY src/Modules/ src/Modules/
COPY src/Shared/ src/Shared/
# The OpenAPI description is a development artifact (src/web/src/api): the
# image's build does not write it.
RUN dotnet publish src/Panoptic.Server/Panoptic.Server.csproj \
      --configuration Release --no-restore --output /app \
      -p:Version="${VERSION}" -p:OpenApiGenerateDocuments=false -p:UseAppHost=false
COPY --from=web /src/web/dist/ /app/wwwroot/

# The runtime: chiseled Ubuntu with ASP.NET Core, no shell, no package
# manager, a non-root user. "extra" adds ICU and time zone data.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled-extra@sha256:62902a8f21a98ade71a906ba685357939da9c385528ca7b36a3708f04e676e7f AS final
ARG VERSION=0.0.0-dev
# Links the package to its repository on GHCR, and says what it is.
LABEL org.opencontainers.image.title="Panoptic" \
      org.opencontainers.image.description="Supervises a portfolio of software projects: architecture, technologies, licenses, code quality and security." \
      org.opencontainers.image.source="https://github.com/AdCodicem/panoptic" \
      org.opencontainers.image.licenses="Apache-2.0" \
      org.opencontainers.image.version="$VERSION"
WORKDIR /app
COPY --from=build /app/ ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# The non-root user of the base image (UID 1654), stated so that a scanner
# and a reader see it. The image writes nothing: run it with a read-only root
# file system and a tmpfs on /tmp.
USER $APP_UID
# No shell and no curl in the image: the server checks itself.
HEALTHCHECK --interval=30s --timeout=5s --start-period=30s --retries=3 \
    CMD ["dotnet", "Panoptic.Server.dll", "healthcheck"]
ENTRYPOINT ["dotnet", "Panoptic.Server.dll"]
