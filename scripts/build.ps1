cd "$PSScriptRoot/.."

# Stop the apps this solution builds, so their DLLs/EXEs aren't locked during the copy step.
# They all run elevated (requireAdministrator in their manifests), so a non-elevated
# Stop-Process can't touch them - relaunch just that step elevated (one UAC prompt) when needed.
$appNames = @("SteamController", "PowerControl", "PerformanceOverlay", "FanControl", "Updater")
$running = Get-Process -Name $appNames -ErrorAction SilentlyContinue
if ($running) {
    $names = ($running | Select-Object -ExpandProperty Name -Unique) -join ', '
    $isElevated = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if ($isElevated) {
        echo "Stopping running apps before build: $names"
        $running | Stop-Process -Force -ErrorAction SilentlyContinue
    } else {
        echo "Stopping running apps before build (elevating, approve the UAC prompt): $names"
        $killCmd = "Get-Process -Name " + (($appNames | ForEach-Object { "'$_'" }) -join ',') + " -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue"
        Start-Process powershell -ArgumentList '-NoProfile','-Command',$killCmd -Verb RunAs -Wait
    }
    Start-Sleep -Milliseconds 500
}

$configuration = "Release"
if ($args[0]) {
    $configuration = $args[0]
}

$path = "build-$configuration"
if ($args[1]) {
    $path = $args[1]
}

$majorVer = Get-Content VERSION
if (Get-Command "git.exe" -ErrorAction SilentlyContinue) {
    $lastVer = git tag --sort version:refname --list "$majorVer.*" | Select -last 1
}

echo "Configuration: $configuration"
echo "BuildPath: $path"
echo "Major: $majorVer"
echo "lastVer: $lastVer"

if ($lastVer) {
    $nextVer = $lastVer.Split('.')
    $lastItem = $nextVer.Length-1
    $nextVer[$lastItem] = [int]$nextVer[$lastItem] + 1
    $nextVer = $nextVer -Join '.'
} else {
    $nextVer="$majorVer.0"
}
echo "nextVer: $nextVer"

dotnet --list-sdks -or winget install Microsoft.DotNet.SDK.6
dotnet build --configuration "$configuration" "/property:Version=$nextVer" --output "$path"
