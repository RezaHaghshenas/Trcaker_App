FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/GPS.Api/GPS.Api.csproj src/GPS.Api/
COPY src/GPS.Application/*.csproj src/GPS.Application/
COPY src/GPS.Domain/*.csproj src/GPS.Domain/
COPY src/GPS.Infrastructure/*.csproj src/GPS.Infrastructure/
COPY src/GPS.Persistence/*.csproj src/GPS.Persistence/

RUN dotnet restore src/GPS.Api/GPS.Api.csproj

COPY . .

RUN dotnet publish src/GPS.Api/GPS.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "GPS.Api.dll"]