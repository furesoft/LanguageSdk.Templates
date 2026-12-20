$folder = ".\MyLanguage.Build.Tasks"

dotnet build "$folder\MyLanguage.Sdk.csproj"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$dotnetPath = (Get-Command dotnet).Source | Split-Path -Parent

$latestVersion = (Get-ChildItem "$dotnetPath\sdk" -Directory | Sort-Object { [version]($_.Name -replace '-.*$', '') } -Descending | Select-Object -First 1).Name

$targetPath = "$dotnetPath\sdk\$latestVersion\Sdks\MyLanguage.Sdk"
New-Item -ItemType Directory -Force -Path $targetPath | Out-Null

Copy-Item -Path "$folder\Sdk" -Destination $targetPath -Recurse -Force
Copy-Item -Path "$folder\Core" -Destination $targetPath -Recurse -Force
Copy-Item -Path "$folder\Tasks" -Destination $targetPath -Recurse -Force

# AppendTargetFrameworkToOutputPath is false in this project, so the assemblies are directly in bin\Debug.
$debugPath = "$folder\bin\Debug"
$tasksBinPath = "$targetPath\Tasks\bin"
New-Item -ItemType Directory -Force -Path $tasksBinPath | Out-Null
Copy-Item -Path "$debugPath\*" -Destination $tasksBinPath -Recurse -Force

Write-Host "Installation successful"
