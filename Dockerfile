FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app
ARG env=dev

ADD . .
RUN dotnet publish
RUN cd /app/src/AIOService.Web.Host/bin/Debug/net6.0/publish/ && cp appsettings-${env}.json appsettings.json && ls -l . && rm appsettings-*.json

FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
EXPOSE 5000
COPY --from=build /app/src/AIOService.Web.Host/bin/Debug/net6.0/publish/ ./
ENTRYPOINT ["dotnet","AIOService.Web.Host.dll"]