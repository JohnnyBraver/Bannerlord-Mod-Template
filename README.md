# Example Mod

A Bannerlord single-player module. See [verification](docs/testing.md) and
[release notes](CHANGELOG.md).

Keep the module ID, assembly name, namespace and manifest in sync. Test
changes to save data and dependencies against an existing campaign. Leave
game assemblies, local paths, build output and player data out of Git.

Clone this repository directly inside your
[Bannerlord-Dev-Environment](https://github.com/JohnnyBraver/Bannerlord-Dev-Environment)
checkout. Run these PowerShell commands from the mod repository root.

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

Write full release notes under a version heading such as `## v0.1.0` in
`CHANGELOG.md`. From a clean branch at the pushed tag, run
`../scripts/release.ps1 -Repository .` to test, package and commit the
inventory under `releases/`. Keep the ignored ZIP and `release.json` in
`artifacts/<version>/` until you create the GitHub draft with
`../scripts/release.ps1 -Repository . -Draft`. Push the inventory separately.
