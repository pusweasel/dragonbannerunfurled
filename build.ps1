param(
    [string]$BannerlordDir = "G:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord"
)

$ErrorActionPreference = "Stop"
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot ".dotnet_cli"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"

$project = Join-Path $PSScriptRoot "Source\DragonBannerUnfurled.csproj"
dotnet build $project -c Release "-p:BannerlordDir=$BannerlordDir"
exit $LASTEXITCODE
