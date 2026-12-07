# RunSchedulerAsAdmin.ps1


# Dynamically get the path to BackGroundServices.exe relative to this script's folder
$exePath = Join-Path $PSScriptRoot "..\bin\Debug\net8.0\BackGroundServices.exe"
$exePath = (Resolve-Path $exePath).Path

# Run KPI schedule
Start-Process -FilePath $exePath -ArgumentList "--schedule-kpi" -Verb RunAs -Wait

# Run IMPORTER schedule
Start-Process -FilePath $exePath -ArgumentList "--schedule-importer" -Verb RunAs
