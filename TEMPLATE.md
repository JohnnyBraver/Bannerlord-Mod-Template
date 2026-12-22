# Creating a module

Clone this repository as Bannerlord-Mod-Template beside the environment
scripts. Run `./scripts/new-mod.ps1 -Id CaravanTools -Name 'Caravan Tools'`
from the environment root. The example is a working module, excluded from
workspace discovery. The generator omits this file and uses tracked files
only. Change shared build and release behavior in Bannerlord-Dev-Environment.

Use `-Local` for sibling projects and `-External` for installed modules.
Neither requires registering a new first-party module in the template.

```powershell
./scripts/new-mod.ps1 -Id TradeJournal -Name 'Trade Journal' -Local CaravanTools -External Harmony,MCM
```

The example assumes the CaravanTools checkout created above. Qualify a
duplicate ID as `Repository/ModuleId`. External aliases include Harmony,
ButterLib, MCM and UIExtenderEx. Other installed modules with one distinct
DLL can be selected by folder name or module ID.

Review the generated files and commit from the new module directory.
Keep personal workflow preferences in your own workspace. For a public
module, confirm a fresh checkout can build using only the documented
dependencies. Check the reusable workflow reference before enabling CI.
