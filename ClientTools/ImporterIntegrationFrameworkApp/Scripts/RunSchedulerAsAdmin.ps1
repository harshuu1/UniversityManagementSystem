$exePath = Join-Path $PSScriptRoot "..\bin\Release\net8.0\ImporterIntegrationFrameworkApp.exe"
$exePath = (Resolve-Path $exePath).Path
Start-Process -FilePath $exePath -ArgumentList "--schedule-File" -Verb RunAs -Wait
Start-Process -FilePath $exePath -ArgumentList "--schedule-XmlFile" -Verb RunAs -Wait
Start-Process -FilePath $exePath -ArgumentList "--schedule-RestPull" -Verb RunAs -Wait
Start-Process -FilePath $exePath -ArgumentList "--schedule-RestPush" -Verb RunAs -Wait

