FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5245

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BackStageAbfStore.Blazor/BackStageAbfStore.Blazor.csproj", "BackStageAbfStore.Blazor/"]
RUN dotnet restore "BackStageAbfStore.Blazor/BackStageAbfStore.Blazor.csproj"
COPY . .
WORKDIR "/src/BackStageAbfStore.Blazor"
RUN dotnet build "./BackStageAbfStore.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BackStageAbfStore.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:5245
ENV ASPNETCORE_HTTP_PORT=5245
ENV ASPNETCORE_ENVIRONMENT "Docker"

ENTRYPOINT ["dotnet", "BackStageAbfStore.Blazor.dll"]
