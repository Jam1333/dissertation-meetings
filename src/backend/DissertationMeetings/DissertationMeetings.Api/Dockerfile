# Playwright integration
FROM mcr.microsoft.com/playwright/dotnet:v1.57.0-noble AS base

RUN sed -i 's/deb.debian.org/mirrors.aliyun.com/g' /etc/apt/sources.list \
    && apt-get update && apt-get install -y \
    curl \
    telnet \
    procps \
    iputils-ping \
    --no-install-recommends \
    && curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --install-dir /usr/share/dotnet --channel 9.0 \
    && apt-get clean \
    && rm -rf /var/lib/apt/lists/* \
    && chmod u+s /bin/ping

USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/backend/DissertationMeetings/DissertationMeetings.Api/DissertationMeetings.Api.csproj", "src/backend/DissertationMeetings/DissertationMeetings.Api/"]
RUN dotnet restore "./src/backend/DissertationMeetings/DissertationMeetings.Api/DissertationMeetings.Api.csproj"
COPY . .
WORKDIR "/src/src/backend/DissertationMeetings/DissertationMeetings.Api"
RUN dotnet build "./DissertationMeetings.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DissertationMeetings.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DissertationMeetings.Api.dll"]