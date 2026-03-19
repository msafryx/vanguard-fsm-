FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Build.props
COPY Directory.Packages.props Directory.Packages.props
COPY services/facility-service/FacilityService.csproj services/facility-service/FacilityService.csproj
RUN dotnet restore services/facility-service/FacilityService.csproj

COPY services/facility-service/ services/facility-service/
RUN dotnet publish services/facility-service/FacilityService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","VanguardFSM.FacilityService.dll"]
