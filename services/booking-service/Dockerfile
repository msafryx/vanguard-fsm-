FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Build.props
COPY Directory.Packages.props Directory.Packages.props
COPY services/booking-service/BookingService.csproj services/booking-service/BookingService.csproj
RUN dotnet restore services/booking-service/BookingService.csproj

COPY services/booking-service/ services/booking-service/
RUN dotnet publish services/booking-service/BookingService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","VanguardFSM.BookingService.dll"]
