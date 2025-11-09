# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SBGRV.API/SBGRV.API.csproj", "SBGRV.API/"]
COPY ["SBGRV.Application/SBGRV.Application.csproj", "SBGRV.Application/"]
COPY ["SBGRV.Domain/SBGRV.Domain.csproj", "SBGRV.Domain/"]
COPY ["SBGRV.Infrastructure/SBGRV.Infrastructure.csproj", "SBGRV.Infrastructure/"]
COPY ["SBGRV.Shared/SBGRV.Shared.csproj", "SBGRV.Shared/"]
COPY ["SBGRV.Identity/SBGRV.Identity.csproj", "SBGRV.Identity/"]
COPY ["SBGRV.Persistence/SBGRV.Persistence.csproj", "SBGRV.Persistence/"]
RUN dotnet restore "./SBGRV.API/SBGRV.API.csproj"
COPY . .
WORKDIR "/src/SBGRV.API"
RUN dotnet build "./SBGRV.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SBGRV.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SBGRV.API.dll"]