FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SalesERP.UI/SalesERP.UI.csproj", "SalesERP.UI/"]
COPY ["SalesERP.DataAccess/SalesERP.DataAccess.csproj", "SalesERP.DataAccess/"]
COPY ["SalesERP.DTO/SalesERP.DTO.csproj", "SalesERP.DTO/"]
COPY ["SalesERP.Entity/SalesERP.Entity.csproj", "SalesERP.Entity/"]
COPY ["Shared/SalesERP.Shared.csproj", "Shared/"]

RUN dotnet restore "SalesERP.UI/SalesERP.UI.csproj"

COPY . .

RUN dotnet publish "SalesERP.UI/SalesERP.UI.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .

RUN mkdir -p /app/wwwroot/uploads/users /app/wwwroot/uploads/products \
    && chown -R $APP_UID:$APP_UID /app/wwwroot/uploads

USER $APP_UID

ENTRYPOINT ["dotnet", "SalesERP.UI.dll"]