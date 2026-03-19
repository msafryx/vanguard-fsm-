FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Build.props
COPY Directory.Packages.props Directory.Packages.props
COPY shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj
COPY services/auth-service/AuthService.csproj services/auth-service/AuthService.csproj
RUN dotnet restore services/auth-service/AuthService.csproj

COPY shared/ shared/
COPY services/auth-service/ services/auth-service/
RUN dotnet publish services/auth-service/AuthService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","VanguardFSM.AuthService.dll"]
