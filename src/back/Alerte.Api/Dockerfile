FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Alerte.Api/Alerte.Api.csproj Alerte.Api/
RUN dotnet restore Alerte.Api/Alerte.Api.csproj
COPY Alerte.Api/ Alerte.Api/
RUN dotnet publish Alerte.Api/Alerte.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Alerte.Api.dll"]
