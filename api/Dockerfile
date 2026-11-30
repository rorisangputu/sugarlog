FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY Directory.Build.props ./
COPY src/SugarLog.Domain/SugarLog.Domain.csproj src/SugarLog.Domain/
COPY src/SugarLog.Application/SugarLog.Application.csproj src/SugarLog.Application/
COPY src/SugarLog.Infrastructure/SugarLog.Infrastructure.csproj src/SugarLog.Infrastructure/
COPY src/SugarLog.Api/SugarLog.Api.csproj src/SugarLog.Api/

RUN dotnet restore src/SugarLog.Api/SugarLog.Api.csproj

COPY . .
RUN dotnet publish src/SugarLog.Api/SugarLog.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SugarLog.Api.dll"]