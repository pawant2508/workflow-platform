# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY WorkflowPlatform.sln .
COPY WorkflowPlatform.API ./WorkflowPlatform.API
COPY WorkflowPlatform.Application ./WorkflowPlatform.Application
COPY WorkflowPlatform.Domain ./WorkflowPlatform.Domain
COPY WorkflowPlatform.Infrastructure ./WorkflowPlatform.Infrastructure

RUN dotnet restore
RUN dotnet publish WorkflowPlatform.API -c Release -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "WorkflowPlatform.API.dll"]