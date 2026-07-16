FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["source/PropertyViewings.Domain/PropertyViewings.Domain.csproj", "source/PropertyViewings.Domain/"]
COPY ["source/PropertyViewings.Application/PropertyViewings.Application.csproj", "source/PropertyViewings.Application/"]
COPY ["source/PropertyViewings.Infrastructure/PropertyViewings.Infrastructure.csproj", "source/PropertyViewings.Infrastructure/"]
COPY ["source/PropertyViewings.API/PropertyViewings.API.csproj", "source/PropertyViewings.API/"]

RUN dotnet restore "source/PropertyViewings.API/PropertyViewings.API.csproj"

COPY . .

WORKDIR "/src/source/PropertyViewings.API"
RUN dotnet build "PropertyViewings.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PropertyViewings.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PropertyViewings.API.dll"]
