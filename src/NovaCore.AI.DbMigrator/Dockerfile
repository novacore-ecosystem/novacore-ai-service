# Build from the repository root:
#   docker build -f src/NovaCore.AI.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.AI.Application/NovaCore.AI.Application.csproj", "src/NovaCore.AI.Application/"]
COPY ["src/NovaCore.AI.Domain/NovaCore.AI.Domain.csproj", "src/NovaCore.AI.Domain/"]
COPY ["src/NovaCore.AI.Infrastructure/NovaCore.AI.Infrastructure.csproj", "src/NovaCore.AI.Infrastructure/"]
COPY ["src/NovaCore.AI.Persistence/NovaCore.AI.Persistence.csproj", "src/NovaCore.AI.Persistence/"]
COPY ["src/NovaCore.AI.DbMigrator/NovaCore.AI.DbMigrator.csproj", "src/NovaCore.AI.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.AI.DbMigrator/NovaCore.AI.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.AI.DbMigrator/NovaCore.AI.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.AI.DbMigrator.dll"]
