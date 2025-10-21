FROM mcr.microsoft.com/dotnet/core/sdk:2.1 as Builder
WORKDIR /app 
ARG env=dev

ADD . .
RUN dotnet publish
RUN cd /app/src/AIOService.Web.Host/bin/Debug/netcoreapp2.1/publish/ && cp  appsettings-${env}.json appsettings.json && ls -l . && rm appsettings-*.json


FROM mcr.microsoft.com/dotnet/core/aspnet:2.1
WORKDIR /app
EXPOSE 5000
COPY --from=Builder /app/src/AIOService.Web.Host/bin/Debug/netcoreapp2.1/publish/ ./
ENTRYPOINT ["dotnet","AIOService.Web.Host.dll"]