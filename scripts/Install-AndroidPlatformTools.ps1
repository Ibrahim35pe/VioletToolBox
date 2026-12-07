#requires -Version 5.1
<#
.SYNOPSIS
  Installs Google's official Android SDK Platform-Tools for the current Windows user.
.DESCRIPTION
  Downloads the official, always-current Windows ZIP from dl.google.com, verifies that
  adb.exe and fastboot.exe are present, then copies the files into the standard per-user
  Android SDK location. It does not require administrator rights and does not delete files.
  The user must review and accept Google's SDK terms before running this installer.
#>
[CmdletBinding()]
param(
    [switch]$AddToUserPath
)

$ErrorActionPreference = 'Stop'
$downloadUrl = 'https://dl.google.com/android/repository/platform-tools-latest-windows.zip'
$targetDirectory = Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools'
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ('VioletToolBox-PlatformTools-' + [guid]::NewGuid().ToString('N'))
$zipPath = Join-Path $tempRoot 'platform-tools.zip'
$extractRoot = Join-Path $tempRoot 'extracted'

Write-Host ''
Write-Host 'VioletToolBox - Android Platform-Tools setup' -ForegroundColor Cyan
Write-Host 'This downloads adb.exe and fastboot.exe from Google, not from a third-party mirror.'
Write-Host 'Google SDK terms: https://developer.android.com/studio/terms'
Write-Host ''
$confirmation = Read-Host 'Have you reviewed and agreed to the Google Android SDK terms? Type YES to continue'
if ($confirmation -cne 'YES') {
    Write-Host 'Cancelled. No files were downloaded or changed.' -ForegroundColor Yellow
    exit 2
}

try {
    New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $extractRoot -Force | Out-Null

    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Write-Host 'Downloading the official Google Platform-Tools archive...'
    Invoke-WebRequest -Uri $downloadUrl -OutFile $zipPath -UseBasicParsing

    if (!(Test-Path -LiteralPath $zipPath) -or (Get-Item -LiteralPath $zipPath).Length -lt 1MB) {
        throw 'The downloaded archive is missing or unexpectedly small.'
    }

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [System.IO.Compression.ZipFile]::OpenRead($zipPath)
    try {
        $entryNames = @($archive.Entries | ForEach-Object { $_.FullName.Replace('\', '/') })
        foreach ($requiredName in @('platform-tools/adb.exe', 'platform-tools/fastboot.exe')) {
            if ($entryNames -notcontains $requiredName) {
                throw "The official archive does not contain the expected file: $requiredName"
            }
        }
    }
    finally {
        $archive.Dispose()
    }

    Expand-Archive -LiteralPath $zipPath -DestinationPath $extractRoot -Force
    $sourceDirectory = Join-Path $extractRoot 'platform-tools'
    foreach ($requiredFile in @('adb.exe', 'fastboot.exe')) {
        $candidate = Join-Path $sourceDirectory $requiredFile
        if (!(Test-Path -LiteralPath $candidate -PathType Leaf)) {
            throw "Extraction verification failed: $requiredFile was not found."
        }
    }

    # The standard Android SDK location is already searched by VioletToolBox.
    # Copying is additive: existing files are not removed.
    New-Item -ItemType Directory -Path $targetDirectory -Force | Out-Null
    Copy-Item -Path (Join-Path $sourceDirectory '*') -Destination $targetDirectory -Recurse -Force

    $adbPath = Join-Path $targetDirectory 'adb.exe'
    $fastbootPath = Join-Path $targetDirectory 'fastboot.exe'
    $adbVersion = (& $adbPath version 2>&1 | Out-String).Trim()
    if ($LASTEXITCODE -ne 0 -or !$adbVersion.Contains('Version')) {
        throw 'adb.exe was copied but did not pass its version check.'
    }
    $fastbootVersion = (& $fastbootPath --version 2>&1 | Out-String).Trim()
    if ($LASTEXITCODE -ne 0 -or !$fastbootVersion) {
        throw 'fastboot.exe was copied but did not pass its version check.'
    }

    if ($AddToUserPath) {
        $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
        $parts = @($userPath -split ';' | Where-Object { $_ })
        if ($parts -notcontains $targetDirectory) {
            $newUserPath = (($parts + $targetDirectory) -join ';')
            [Environment]::SetEnvironmentVariable('Path', $newUserPath, 'User')
        }
        if (@($env:Path -split ';') -notcontains $targetDirectory) {
            $env:Path = $env:Path.TrimEnd(';') + ';' + $targetDirectory
        }
    }

    Write-Host ''
    Write-Host 'Installation and executable checks completed.' -ForegroundColor Green
    Write-Host "Install directory: $targetDirectory"
    Write-Host $adbVersion
    Write-Host $fastbootVersion
    Write-Host ''
    Write-Host 'VioletToolBox checks this standard location automatically. Reopen the app before testing ADB/Fastboot.'
}
catch {
    Write-Error ("Platform-Tools setup failed: " + $_.Exception.Message)
    exit 1
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
    }
}
