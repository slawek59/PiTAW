# Base runtime image (Visual Studio uses this stage for fast debugging)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build stage: restore and publish the web app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first so restore is cached between builds
COPY ["PiTAW/PiTAW.csproj", "PiTAW/"]
COPY ["PiTAW.Core/PiTAW.Core.csproj", "PiTAW.Core/"]
COPY ["Directory.Build.props", "global.json", "./"]
RUN dotnet restore "PiTAW/PiTAW.csproj"

COPY . .
RUN dotnet publish "PiTAW/PiTAW.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage: runtime image with only the published app
FROM base AS final
COPY --from=build /app/publish .

# The app does not run as root, so it needs its own writable folder for the database
RUN mkdir /data && chown $APP_UID /data
ENV ConnectionStrings__Default="Data Source=/data/pitaw.db"

USER $APP_UID
ENTRYPOINT ["dotnet", "PiTAW.dll"]
