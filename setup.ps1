# Check for .NET 8 SDK
if (!(Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host ".NET SDK not found. Attempting to install via Chocolatey..." -ForegroundColor Yellow
    choco install dotnet-sdk -y
}

# Install EF Core Tools
Write-Host "Installing EF Core Tools..."
dotnet tool install --global dotnet-ef

# Restore and Build
Write-Host "Restoring packages..."
dotnet restore

Write-Host "Building solution..."
dotnet build

Write-Host "Setup complete. You can now run the migrations."
