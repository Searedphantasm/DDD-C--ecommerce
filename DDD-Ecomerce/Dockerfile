FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 7070
EXPOSE 7071

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DDD-Ecomerce/DDD-Ecomerce.csproj", "DDD-Ecomerce/"]
RUN dotnet restore "DDD-Ecomerce/DDD-Ecomerce.csproj"
COPY . .
WORKDIR "/src/DDD-Ecomerce"
RUN dotnet build "./DDD-Ecomerce.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DDD-Ecomerce.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DDD-Ecomerce.dll"]
