Param(
  [string]$ApiProjectPath = "../Backend/OrderManagement.API",
  [string]$NswagConfig = "nswag.json"
)

Write-Host "Building API..." -ForegroundColor Cyan
dotnet build $ApiProjectPath | Out-Null

Write-Host "Generating C# client via NSwag..." -ForegroundColor Cyan
if (-not (Get-Command "nswag" -ErrorAction SilentlyContinue)) {
  dotnet tool install --global Nswag.ConsoleCore | Out-Null
}
Push-Location $ApiProjectPath
nswag run $NswagConfig
Pop-Location

Write-Host "Done." -ForegroundColor Green

