---
name: msbuild-build
description: Build Visual Studio/.NET solutions by invoking MSBuild from PowerShell, locating MSBuild.exe via vswhere.exe and storing it in $msbuild before execution. Use this when asked to build with msbuild.
license: CC-BY-4.0
---

# MSBuild build (PowerShell + vswhere)

## Rules
- MUST run builds from PowerShell.
- MUST locate MSBuild.exe via vswhere.exe and store in $msbuild, then invoke `& $msbuild ...`.
- Use an **absolute/full path** to the solution file (`.sln`, `.slnx`, etc.).
- The msbuild options below are a minimal baseline; add or adjust options as needed.

## Standard command pattern
Use the following command shape:

```powershell
$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
    -latest -products * -requires Microsoft.Component.MSBuild `
    -find "MSBuild\**\Bin\MSBuild.exe"

if (-not $msbuild) {
    throw "MSBuild.exe not found. Ensure Visual Studio (or Build Tools) with MSBuild is installed."
}

& $msbuild "<FULL_PATH_TO_SOLUTION.sln>" /restore /m /p:Configuration=Debug
````

## Notes / adjustments

* If the build requires a specific platform, add: `/p:Platform=x64` (or `Any CPU`, etc.).
* If you need a specific target, add: `/t:Build` (or `/t:Rebuild`, `/t:Clean`).
* If logs are needed, add: `/v:minimal` or `/bl:<path-to-binlog>`.
