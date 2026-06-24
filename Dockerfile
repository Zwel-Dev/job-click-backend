# ──────────────────────────────────────────────
#  Stage 1 – Build
# ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy .csproj files first so NuGet restore is cached as its own layer.
COPY src/JobClick.Api/JobClick.Api.csproj                       JobClick.Api/
COPY src/JobClick.Application/JobClick.Application.csproj       JobClick.Application/
COPY src/JobClick.Domain/JobClick.Domain.csproj                JobClick.Domain/
COPY src/JobClick.Infrastructure/JobClick.Infrastructure.csproj JobClick.Infrastructure/

RUN dotnet restore JobClick.Api/JobClick.Api.csproj

# Copy all remaining source and publish.
COPY src/ .

RUN dotnet publish JobClick.Api/JobClick.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# ──────────────────────────────────────────────
#  Stage 2 – Runtime
# ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy AS final
WORKDIR /app

COPY --from=build /app/publish .

# Run as non-root for security.
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "JobClick.Api.dll"]
