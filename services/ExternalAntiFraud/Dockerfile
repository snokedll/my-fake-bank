FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ExternalAntiFraud.Api/ExternalAntiFraud.Api.csproj ExternalAntiFraud.Api/
RUN dotnet restore ExternalAntiFraud.Api/ExternalAntiFraud.Api.csproj
COPY ExternalAntiFraud.Api/ ExternalAntiFraud.Api/
RUN dotnet publish ExternalAntiFraud.Api/ExternalAntiFraud.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:9000
EXPOSE 9000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ExternalAntiFraud.Api.dll"]
