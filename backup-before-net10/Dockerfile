# Build on the VPS host architecture (Oracle Ampere A1 = linux/arm64).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/SmartParking.Web/SmartParking.Web.csproj", "src/SmartParking.Web/"]
COPY ["src/SmartParking.Application/SmartParking.Application.csproj", "src/SmartParking.Application/"]
COPY ["src/SmartParking.Domain/SmartParking.Domain.csproj", "src/SmartParking.Domain/"]
COPY ["src/SmartParking.Infrastructure/SmartParking.Infrastructure.csproj", "src/SmartParking.Infrastructure/"]
RUN dotnet restore "src/SmartParking.Web/SmartParking.Web.csproj"

COPY . .
RUN dotnet publish "src/SmartParking.Web/SmartParking.Web.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "SmartParking.Web.dll"]
