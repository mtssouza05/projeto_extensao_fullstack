# Runtime base
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia só os csproj primeiro (para usar cache do Docker)
COPY ./Wheater.API/Wheater.API.csproj ./Wheater.API/
COPY ./Domain/Domain.csproj ./Domain/
COPY ./Repository/Repository.csproj ./Repository/

RUN dotnet restore "./Wheater.API/Wheater.API.csproj"

# Agora copia todo o código
COPY . .

WORKDIR "/src/Wheater.API"
RUN dotnet build "./Wheater.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Wheater.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wheater.API.dll"]
