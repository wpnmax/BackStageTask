FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5192

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BackStageAbfStore.Api/BackStageAbfStore.Api.csproj", "BackStageAbfStore.Api/"]
RUN dotnet restore "BackStageAbfStore.Api/BackStageAbfStore.Api.csproj"
COPY . .
WORKDIR "/src/BackStageAbfStore.Api"
RUN dotnet build "./BackStageAbfStore.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BackStageAbfStore.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:5192
ENV ASPNETCORE_HTTP_PORT=5192
ENV ASPNETCORE_ENVIRONMENT "Docker"

ENTRYPOINT ["dotnet", "BackStageAbfStore.Api.dll"]
