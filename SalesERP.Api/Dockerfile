FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SalesERP.Api/SalesERP.Api.csproj", "SalesERP.Api/"]
COPY ["SalesERP.Business/SalesERP.Business.csproj", "SalesERP.Business/"]
COPY ["SalesERP.DataAccess/SalesERP.DataAccess.csproj", "SalesERP.DataAccess/"]
COPY ["SalesERP.DTO/SalesERP.DTO.csproj", "SalesERP.DTO/"]
COPY ["SalesERP.Entity/SalesERP.Entity.csproj", "SalesERP.Entity/"]
COPY ["Shared/SalesERP.Shared.csproj", "Shared/"]
RUN dotnet restore "SalesERP.Api/SalesERP.Api.csproj"

COPY . .
RUN dotnet publish "SalesERP.Api/SalesERP.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "SalesERP.Api.dll"]
