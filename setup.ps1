# GitTalk - Quick Start Script

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  GitTalk MCP Server - Quick Start  " -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Restore packages
Write-Host "1. Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore GitTalk/GitTalk.csproj
if ($LASTEXITCODE -ne 0) {
    Write-Host "? Failed to restore packages" -ForegroundColor Red
    exit 1
}
Write-Host "? Packages restored successfully" -ForegroundColor Green
Write-Host ""

# Build project
Write-Host "2. Building project..." -ForegroundColor Yellow
dotnet build GitTalk/GitTalk.csproj --configuration Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "? Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "? Build successful" -ForegroundColor Green
Write-Host ""

# Run tests (if any)
Write-Host "3. Checking project..." -ForegroundColor Yellow
dotnet build GitTalk/GitTalk.csproj --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "? Check failed" -ForegroundColor Red
    exit 1
}
Write-Host "? Project is ready" -ForegroundColor Green
Write-Host ""

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  Setup Complete!                   " -ForegroundColor Green
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "To run the server:" -ForegroundColor White
Write-Host "  dotnet run --project GitTalk/GitTalk.csproj" -ForegroundColor Cyan
Write-Host ""
Write-Host "To publish:" -ForegroundColor White
Write-Host "  dotnet publish GitTalk/GitTalk.csproj -c Release -o ./publish" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Configure your IDE (see README.md)" -ForegroundColor White
Write-Host "  2. Start the server" -ForegroundColor White
Write-Host "  3. Use natural language to execute Git commands!" -ForegroundColor White
Write-Host ""
