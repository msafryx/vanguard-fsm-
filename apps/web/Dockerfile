FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Build.props
COPY Directory.Packages.props Directory.Packages.props

COPY shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj shared/types/VanguardFSM.Shared/VanguardFSM.Shared.csproj
COPY shared/ui/VanguardFSM.RazorLib/VanguardFSM.RazorLib.csproj shared/ui/VanguardFSM.RazorLib/VanguardFSM.RazorLib.csproj
COPY apps/web/VanguardFSM.Web.csproj apps/web/VanguardFSM.Web.csproj
RUN dotnet restore apps/web/VanguardFSM.Web.csproj

COPY shared/ shared/
COPY apps/web/ apps/web/
RUN dotnet publish apps/web/VanguardFSM.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","VanguardFSM.Web.dll"]
