FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ValeraApi/ValeraApi.csproj ValeraApi/
RUN dotnet restore ValeraApi/ValeraApi.csproj

COPY ValeraApi/ ValeraApi/
WORKDIR /src/ValeraApi
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 10000
ENTRYPOINT ["dotnet", "ValeraApi.dll"]
