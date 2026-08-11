FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dev
WORKDIR /app
COPY . .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore McpServer.csproj
RUN dotnet publish McpServer.csproj -c Release -o /app/publish

FROM base AS production
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "McpServer.dll"]
