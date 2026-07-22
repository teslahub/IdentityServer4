$ErrorActionPreference = "Stop";

New-Item -ItemType Directory -Force -Path ./nuget

Write-Host "Explicit shutdown dotnet build-server to avoid cache issues"
dotnet build-server shutdown

dotnet tool restore

$version = dotnet minver || throw 'dotnet minver'

#$substitution = '${open}' + $version + '${close}'
#Write-Host "Update version by expression: $substitution"
#function UpdateVersion($targetFile, $substitution) {
#$content = [System.IO.File]::ReadAllText($targetFile) -Replace '(?<open><IdentityServerVersion>)[^<]+(?<close></IdentityServerVersion>)', $substitution || throw "Read from $targetFile"
#[System.IO.File]::WriteAllText($targetFile, $content) || throw "Write to $targetFile"
#}
#UpdateVersion ([System.IO.Path]::GetFullPath('src/Shared/Directory.Build.override.targets')) $substitution
#UpdateVersion ([System.IO.Path]::GetFullPath('Directory.Build.override.targets')) $substitution

function UpdateVersion($targetFile, $version) {
  $content = @"
<Project>

    <PropertyGroup>
      <IdentityServerVersion>$version</IdentityServerVersion>
    </PropertyGroup>

  </Project>

"@
  [System.IO.File]::WriteAllText($targetFile, $content) || throw "Write to $targetFile"
}

UpdateVersion ([System.IO.Path]::GetFullPath('Directory.Build.version.targets')) $version

Push-Location ./src/Storage
$global:LASTEXITCODE = 0
Invoke-Expression "./build.ps1 $args"
$success = $global:LASTEXITCODE
Pop-Location
if($success -ne 0) { exit 1 }

Push-Location ./src/IdentityServer4
$global:LASTEXITCODE = 0
Invoke-Expression "./build.ps1 $args"
$success = $global:LASTEXITCODE
Pop-Location
if($success -ne 0) { exit 1 }

Push-Location ./src/EntityFramework.Storage
$global:LASTEXITCODE = 0
Invoke-Expression "./build.ps1 $args"
$success = $global:LASTEXITCODE
Pop-Location
if($success -ne 0) { exit 1 }

Push-Location ./src/EntityFramework
$global:LASTEXITCODE = 0
Invoke-Expression "./build.ps1 $args"
$success = $global:LASTEXITCODE
Pop-Location
if($success -ne 0) { exit 1 }

Push-Location ./src/AspNetIdentity
$global:LASTEXITCODE = 0
Invoke-Expression "./build.ps1 $args"
$success = $global:LASTEXITCODE
Pop-Location
if($success -ne 0) { exit 1 }
