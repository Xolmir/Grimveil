FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Companion.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ENV RequirePostgres=true ASPNETCORE_URLS=http://0.0.0.0:10000
WORKDIR /app
COPY --from=build --chown=app:app /app/ ./
USER app
ENTRYPOINT ["dotnet", "Companion.dll"]
