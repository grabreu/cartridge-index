FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/CartridgeIndex.Api/CartridgeIndex.Api.csproj src/CartridgeIndex.Api/
RUN dotnet restore src/CartridgeIndex.Api

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/CartridgeIndex.Api --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
ENTRYPOINT ["dotnet", "CartridgeIndex.Api.dll"]
