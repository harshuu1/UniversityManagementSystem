FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

ENV DOTNET_EnableWriteXorExecute=0 \
    DOTNET_GCServer=0 \
    DOTNET_GCHeapHardLimitPercent=70

COPY publish/ .
RUN mkdir -p /app/Uploads /app/Logs

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0: dotnet ClientAdmin.Api.dll"]
