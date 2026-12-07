FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for Docker layer caching
COPY . .
RUN dotnet restore "Presentation/ClientAdmin.Api/ClientAdmin.Api.csproj"
RUN dotnet publish "Presentation/ClientAdmin.Api/ClientAdmin.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/Uploads /app/Logs

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet ClientAdmin.Api.dll"]
