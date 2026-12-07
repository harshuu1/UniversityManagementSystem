FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Reduce memory footprint on constrained Docker builders (Render Free Tier)
ENV DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 \
    DOTNET_EnableWriteXorExecute=0 \
    DOTNET_GCServer=0 \
    DOTNET_GCHeapHardLimitPercent=70

COPY . .
RUN dotnet restore "Presentation/ClientAdmin.Api/ClientAdmin.Api.csproj" --disable-parallel
RUN dotnet publish "Presentation/ClientAdmin.Api/ClientAdmin.Api.csproj" \
    -c Release -o /app/publish \
    --no-restore \
    -m:1 \
    /p:UseAppHost=false \
    /p:UseSharedCompilation=false \
    /p:BuildInParallel=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Keep .NET 8 Server GC and JIT within Render's 512 MB Free Tier memory limit
ENV DOTNET_EnableWriteXorExecute=0 \
    DOTNET_GCServer=0 \
    DOTNET_GCHeapHardLimitPercent=70

COPY --from=build /app/publish .
RUN mkdir -p /app/Uploads /app/Logs

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet ClientAdmin.Api.dll"]
