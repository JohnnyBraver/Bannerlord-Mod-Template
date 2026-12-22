# Example Mod

A Bannerlord single-player module. See [verification](docs/testing.md) and
[release notes](CHANGELOG.md).

From this repository inside Bannerlord-Mods, use PowerShell.

```powershell
../scripts/build.ps1 -Repository .
../scripts/test.ps1 -Repository .
../scripts/package.ps1 -Repository . -OutputDirectory ../.tmp/packages
../scripts/deploy.ps1 -Repository . -WhatIf
```

For standalone builds set `BannerlordGameRoot` in the environment and use
the .NET 8 SDK with .NET Framework 4.7.2 on Windows. Install dependencies
listed in ExampleMod/SubModule.xml or provide their sibling checkouts.

```powershell
dotnet build ExampleMod/ExampleMod.csproj -c Release
dotnet test tests/ExampleMod.Tests/ExampleMod.Tests.csproj -c Release
```

Keep ExampleMod.csproj and SubModule.xml versions in sync. On main, the
shared workflow validates changes and tags releases. Packaging is separate.
