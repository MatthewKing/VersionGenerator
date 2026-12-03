# Builds the NuGet packages into ./artifacts. Run this on Windows.
#
# The tool is published as three packages:
#   VersionGenerator.Tool.win-x64  - Native AOT build for 64-bit Windows.
#   VersionGenerator.Tool.any      - Regular (framework-dependent) build for every other platform.
#   VersionGenerator.Tool          - Top-level package, which just points at the two above.
#
# When publishing, push the win-x64 and any packages BEFORE the top-level package.

$version = "0.6.0"

$ErrorActionPreference = "Stop"

$artifacts = "$PSScriptRoot/artifacts"
$library = "$PSScriptRoot/src/VersionGenerator/VersionGenerator.csproj"
$tool = "$PSScriptRoot/src/VersionGenerator.Tool/VersionGenerator.Tool.csproj"

function Invoke-Pack {
    # Passing the version as a property (rather than --version) also stamps it into
    # the binaries, so that "vgen --version" reports it.
    dotnet pack --configuration Release --output $artifacts "-p:Version=$version" @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet pack failed: $args" }
}

# The library.
Invoke-Pack $library

# The top-level tool package.
Invoke-Pack $tool

# The Native AOT tool package for Windows.
Invoke-Pack $tool -r win-x64

# The regular tool package for every other platform.
Invoke-Pack $tool -r any "-p:PublishAot=false"
