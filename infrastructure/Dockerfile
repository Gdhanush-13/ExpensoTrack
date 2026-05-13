# Multi-stage build for ExpensoTrack API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/ExpensoTrack.API/ExpensoTrack.API.csproj", "ExpensoTrack.API/"]
COPY ["src/ExpensoTrack.Application/ExpensoTrack.Application.csproj", "ExpensoTrack.Application/"]
COPY ["src/ExpensoTrack.Domain/ExpensoTrack.Domain.csproj", "ExpensoTrack.Domain/"]
COPY ["src/ExpensoTrack.Infrastructure/ExpensoTrack.Infrastructure.csproj", "ExpensoTrack.Infrastructure/"]
RUN dotnet restore "ExpensoTrack.API/ExpensoTrack.API.csproj"

COPY src/ .
WORKDIR /src/ExpensoTrack.API
RUN dotnet publish -c Release -o /app/publish --no-restore

# Angular build
FROM node:20-alpine AS frontend-build
WORKDIR /frontend
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ .
RUN npx ng build --configuration production

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 80 443

COPY --from=build /app/publish .
COPY --from=frontend-build /frontend/dist/expensotrack/browser ./wwwroot

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "ExpensoTrack.API.dll"]
