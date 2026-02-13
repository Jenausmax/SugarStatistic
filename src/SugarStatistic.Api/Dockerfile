FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SugarStatistic.Api/SugarStatistic.Api.csproj", "SugarStatistic.Api/"]
RUN dotnet restore "SugarStatistic.Api/SugarStatistic.Api.csproj"
COPY . .
WORKDIR "/src/SugarStatistic.Api"
RUN dotnet build "SugarStatistic.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SugarStatistic.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SugarStatistic.Api.dll"]
