FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Build.props
COPY Directory.Packages.props Directory.Packages.props
COPY shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj
COPY services/maintenance-service/MaintenanceService.csproj services/maintenance-service/MaintenanceService.csproj
RUN dotnet restore services/maintenance-service/MaintenanceService.csproj

COPY shared/ shared/
COPY services/maintenance-service/ services/maintenance-service/
RUN dotnet publish services/maintenance-service/MaintenanceService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","VanguardFSM.MaintenanceService.dll"]
