FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dev
WORKDIR /app
COPY . .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore AiLearningPlatform.sln
RUN dotnet build AiLearningPlatform.sln -c Release --no-restore
RUN dotnet publish Api/Api.csproj -c Release -o /app/publish --no-build

FROM base AS production
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Api.dll"]
