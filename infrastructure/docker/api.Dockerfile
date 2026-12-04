# Build context: ./backend
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY src/ ./src/
RUN dotnet restore src/UkweliCheck.API/UkweliCheck.API.csproj
RUN dotnet publish src/UkweliCheck.API/UkweliCheck.API.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "UkweliCheck.API.dll"]
