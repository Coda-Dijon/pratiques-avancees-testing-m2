FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Bouchonnois/Bouchonnois.csproj Bouchonnois/
COPY Bouchonnois.Infrastructure/Bouchonnois.Infrastructure.csproj Bouchonnois.Infrastructure/
COPY Bouchonnois.Api/Bouchonnois.Api.csproj Bouchonnois.Api/
RUN dotnet restore Bouchonnois.Api/Bouchonnois.Api.csproj
COPY Bouchonnois/ Bouchonnois/
COPY Bouchonnois.Infrastructure/ Bouchonnois.Infrastructure/
COPY Bouchonnois.Api/ Bouchonnois.Api/
RUN dotnet publish Bouchonnois.Api/Bouchonnois.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Bouchonnois.Api.dll"]
