#requires -Version 5.1
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [string]$RepositoryRoot = (Split-Path -Parent $PSScriptRoot)
)
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
$RepositoryRoot = [System.IO.Path]::GetFullPath($RepositoryRoot)
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ('VioletToolBox-ThirdParty-' + [guid]::NewGuid().ToString('N'))
$platformTools = Join-Path $OutputDirectory 'platform-tools'
$aria2Directory = Join-Path $OutputDirectory 'exe'
$licenseDirectory = Join-Path $OutputDirectory 'licenses'
$sourceDirectory = Join-Path $licenseDirectory 'source'

function Get-VerifiedDownload {
    param([string]$Uri, [string]$Destination, [string]$ExpectedSha256, [string]$Label)
    Write-Host "Downloading $Label..."
    Invoke-WebRequest -Uri $Uri -OutFile $Destination -UseBasicParsing
    if (!(Test-Path -LiteralPath $Destination -PathType Leaf)) { throw "$Label download did not create a file." }
    $actual = (Get-FileHash -LiteralPath $Destination -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $ExpectedSha256.ToLowerInvariant()) {
        throw "$Label SHA-256 mismatch. Expected $ExpectedSha256, received $actual."
    }
    Write-Host "Verified $Label SHA-256: $actual" -ForegroundColor Green
}

try {
    New-Item -ItemType Directory -Path $tempRoot, $platformTools, $aria2Directory, $licenseDirectory, $sourceDirectory -Force | Out-Null

    $scrcpyZip = Join-Path $tempRoot 'scrcpy-win64-v5.0.1.zip'
    Get-VerifiedDownload -Uri 'https://github.com/Genymobile/scrcpy/releases/download/v5.0.1/scrcpy-win64-v5.0.1.zip' -Destination $scrcpyZip -ExpectedSha256 'b12a2c4ee8be317422451fc7dcf8ee20a71b5ea7ef9ad73ddd825a25316227a5' -Label 'scrcpy 5.0.1'
    $scrcpyExtract = Join-Path $tempRoot 'scrcpy'
    Expand-Archive -LiteralPath $scrcpyZip -DestinationPath $scrcpyExtract -Force
    $scrcpyExeSource = Get-ChildItem -LiteralPath $scrcpyExtract -Filter 'scrcpy.exe' -File -Recurse | Select-Object -First 1
    if ($null -eq $scrcpyExeSource) { throw 'Verified scrcpy archive did not contain scrcpy.exe.' }
    Copy-Item -Path (Join-Path $scrcpyExeSource.Directory.FullName '*') -Destination $platformTools -Recurse -Force
    $scrcpyServer = Get-ChildItem -LiteralPath $platformTools -Filter 'scrcpy-server*' -File | Select-Object -First 1
    if (!(Test-Path -LiteralPath (Join-Path $platformTools 'scrcpy.exe')) -or $null -eq $scrcpyServer) {
        throw 'scrcpy runtime verification failed: scrcpy.exe or scrcpy-server is missing.'
    }
    $scrcpyVersion = (& (Join-Path $platformTools 'scrcpy.exe') --version 2>&1 | Out-String).Trim()
    if ($LASTEXITCODE -ne 0 -or $scrcpyVersion -notmatch '5\.0\.1') { throw "scrcpy version check failed: $scrcpyVersion" }

    $aria2Zip = Join-Path $tempRoot 'aria2-1.37.0-win-64bit-build1.zip'
    Get-VerifiedDownload -Uri 'https://github.com/aria2/aria2/releases/download/release-1.37.0/aria2-1.37.0-win-64bit-build1.zip' -Destination $aria2Zip -ExpectedSha256 '67d015301eef0b612191212d564c5bb0a14b5b9c4796b76454276a4d28d9b288' -Label 'aria2 1.37.0'
    $aria2Extract = Join-Path $tempRoot 'aria2'
    Expand-Archive -LiteralPath $aria2Zip -DestinationPath $aria2Extract -Force
    $aria2ExeSource = Get-ChildItem -LiteralPath $aria2Extract -Filter 'aria2c.exe' -File -Recurse | Select-Object -First 1
    if ($null -eq $aria2ExeSource) { throw 'Verified aria2 archive did not contain aria2c.exe.' }
    $aria2Exe = Join-Path $aria2Directory 'aria2c.exe'
    Copy-Item -LiteralPath $aria2ExeSource.FullName -Destination $aria2Exe -Force
    $aria2Version = (& $aria2Exe --version 2>&1 | Out-String).Trim()
    if ($LASTEXITCODE -ne 0 -or $aria2Version -notmatch 'aria2 version 1\.37\.0') { throw "aria2 version check failed: $aria2Version" }

    # aria2 is GPL-2.0-or-later. Include the exact corresponding source archive in the package.
    $aria2Source = Join-Path $sourceDirectory 'aria2-1.37.0.tar.gz'
    Get-VerifiedDownload -Uri 'https://github.com/aria2/aria2/releases/download/release-1.37.0/aria2-1.37.0.tar.gz' -Destination $aria2Source -ExpectedSha256 '8e7021c6d5e8f8240c9cc19482e0c8589540836747744724d86bf8af5a21f0e8' -Label 'aria2 corresponding source archive'

    $magiskbootExe = Join-Path $OutputDirectory 'magiskboot.exe'
    Get-VerifiedDownload -Uri 'https://github.com/deserthouse/magiskboot-build/releases/download/magiskboot-v27.0.27002-r1/magiskboot.exe' -Destination $magiskbootExe -ExpectedSha256 'd4573d525bd0e6623a0b54944440bfa0dc7f2a447898515042ac27f352375530' -Label 'magiskboot v27.0 canary 27002 build r1'
    $magiskSource = Join-Path $sourceDirectory 'magiskboot_b22b6a4_27002-src.tar.xz'
    Get-VerifiedDownload -Uri 'https://github.com/deserthouse/magiskboot-build/releases/download/magiskboot-v27.0.27002-r1/magiskboot_b22b6a4_27002-src.tar.xz' -Destination $magiskSource -ExpectedSha256 '0fb6c910810b396a924a442df8c370fb6d367086d365367f029aad6d94c60897' -Label 'magiskboot corresponding source archive'

    $sourceLicenses = Join-Path $RepositoryRoot 'third_party\licenses'
    if (!(Test-Path -LiteralPath $sourceLicenses -PathType Container)) { throw "Third-party license directory is missing: $sourceLicenses" }
    Copy-Item -Path (Join-Path $sourceLicenses '*') -Destination $licenseDirectory -Recurse -Force

    $manifest = [ordered]@{
        schema_version = 1
        architecture = 'win-x64'
        generated_utc = [DateTime]::UtcNow.ToString('o')
        packages = @(
            [ordered]@{ id='scrcpy'; version='5.0.1'; license='Apache-2.0'; source='https://github.com/Genymobile/scrcpy/releases/tag/v5.0.1'; asset='scrcpy-win64-v5.0.1.zip'; sha256='b12a2c4ee8be317422451fc7dcf8ee20a71b5ea7ef9ad73ddd825a25316227a5'; installed_path='platform-tools/scrcpy.exe' },
            [ordered]@{ id='aria2'; version='1.37.0'; license='GPL-2.0-or-later'; source='https://github.com/aria2/aria2/releases/tag/release-1.37.0'; asset='aria2-1.37.0-win-64bit-build1.zip'; sha256='67d015301eef0b612191212d564c5bb0a14b5b9c4796b76454276a4d28d9b288'; installed_path='exe/aria2c.exe'; source_archive='licenses/source/aria2-1.37.0.tar.gz'; source_sha256='8e7021c6d5e8f8240c9cc19482e0c8589540836747744724d86bf8af5a21f0e8' },
            [ordered]@{ id='magiskboot'; version='v27.0-canary-27002-r1'; license='GPL-3.0'; source='https://github.com/deserthouse/magiskboot-build/releases/tag/magiskboot-v27.0.27002-r1'; asset='magiskboot.exe'; sha256='d4573d525bd0e6623a0b54944440bfa0dc7f2a447898515042ac27f352375530'; source_archive='licenses/source/magiskboot_b22b6a4_27002-src.tar.xz'; source_sha256='0fb6c910810b396a924a442df8c370fb6d367086d365367f029aad6d94c60897'; installed_path='magiskboot.exe' }
        )
        android_platform_tools = [ordered]@{ bundled=$false; reason='Google SDK terms restrict redistribution.'; installer='tools/Install-AndroidPlatformTools.ps1'; official_download='https://developer.android.com/tools/releases/platform-tools'; install_location='%LOCALAPPDATA%/Android/Sdk/platform-tools' }
    }
    $manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'third-party-tools.json') -Encoding UTF8
    Write-Host 'Third-party tool preparation and verification completed.' -ForegroundColor Green
    Write-Host "scrcpy: $scrcpyVersion"
    Write-Host "aria2: $($aria2Version.Split([Environment]::NewLine)[0])"
    Write-Host 'magiskboot: verified by pinned SHA-256'
}
catch {
    Write-Error ("Third-party tool preparation failed: " + $_.Exception.Message)
    exit 1
}
finally {
    if (Test-Path -LiteralPath $tempRoot) { Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue }
}
