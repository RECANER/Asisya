# Multi-stage Dockerfile for ProviderOptimizer.Api
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src
COPY ["src/services/ProviderOptimizer/ProviderOptimizer.Api/ProviderOptimizer.Api.csproj", "src/services/ProviderOptimizer/ProviderOptimizer.Api/"]
COPY ["src/services/ProviderOptimizer/ProviderOptimizer.Infrastructure/ProviderOptimizer.Infrastructure.csproj", "src/services/ProviderOptimizer/ProviderOptimizer.Infrastructure/"]
COPY ["src/services/ProviderOptimizer/ProviderOptimizer.Application/ProviderOptimizer.Application.csproj", "src/services/ProviderOptimizer/ProviderOptimizer.Application/"]
COPY ["src/services/ProviderOptimizer/ProviderOptimizer.Domain/ProviderOptimizer.Domain.csproj", "src/services/ProviderOptimizer/ProviderOptimizer.Domain/"]
RUN dotnet restore "src/services/ProviderOptimizer/ProviderOptimizer.Api/ProviderOptimizer.Api.csproj"

COPY . .
WORKDIR "/src/src/services/ProviderOptimizer/ProviderOptimizer.Api"
RUN dotnet build "ProviderOptimizer.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProviderOptimizer.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "ProviderOptimizer.Api.dll"]
