FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Profile.Api/Profile.Api.csproj", "Profile.Api/"]
COPY ["Profile.Contract/Profile.Contract.csproj", "Profile.Contract/"]
COPY ["Profile.Data/Profile.Data.csproj", "Profile.Data/"]
COPY ["Profile.UseCases/Profile.UseCases.csproj", "Profile.UseCases/"]
COPY ["Profile.Domain/Profile.Domain.csproj", "Profile.Domain/"]
COPY ["nuget.config", "nuget.config"]
RUN dotnet restore "Profile.Api/Profile.Api.csproj"
COPY . .
WORKDIR "/src/Profile.Api"
RUN dotnet build "Profile.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Profile.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Profile.Api.dll"]