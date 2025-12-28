# Clean Build Script for PRN232 News Project
# Run this script after restarting VS Code

Write-Host "Starting clean build process..." -ForegroundColor Green

# Navigate to the solution directory
Set-Location "d:\Ky 8\PRN231\Project\PRN232_News_Project"

Write-Host "Cleaning solution..." -ForegroundColor Yellow
dotnet clean

Write-Host "Removing obj and bin folders..." -ForegroundColor Yellow
Get-ChildItem -Path . -Recurse -Directory -Name "obj" | ForEach-Object { 
    $path = Join-Path $PWD $_
    Write-Host "Removing: $path"
    Remove-Item -Recurse -Force $path -ErrorAction SilentlyContinue
}

Get-ChildItem -Path . -Recurse -Directory -Name "bin" | ForEach-Object { 
    $path = Join-Path $PWD $_
    Write-Host "Removing: $path"
    Remove-Item -Recurse -Force $path -ErrorAction SilentlyContinue
}

Write-Host "Restoring packages..." -ForegroundColor Yellow
dotnet restore

Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build

Write-Host "Build process completed!" -ForegroundColor Green
