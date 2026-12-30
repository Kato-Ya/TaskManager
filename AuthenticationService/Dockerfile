#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8090
EXPOSE 8091

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AuthenticationService/AuthenticationService.csproj", "AuthenticationService/"]
COPY ["Common.Auth/Common.Auth.csproj", "Common.Auth/"]
COPY ["AuthenticationService/Domain/AuthenticationService.Domain.csproj", "AuthenticationService/Domain/"]
COPY ["AuthenticationService/Application/AuthenticationService.Application.csproj", "AuthenticationService/Application/"]
COPY ["AuthenticationService/Infrastructure/AuthenticationService.Infrastructure.csproj", "AuthenticationService/Infrastructure/"]
RUN dotnet restore "./AuthenticationService/./AuthenticationService.csproj"
COPY . .
WORKDIR "/src/AuthenticationService"
RUN dotnet build "./AuthenticationService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AuthenticationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuthenticationService.dll"]