# VFE Classical – Through The Ages

Makes the Republic factions of VFE Classical progress through the technological eras with the player, with a per-unit equipment Arsenal tab in the Republic Lectern (separate mod `VFEClassical_RepublicLectern`).

Status: **skeleton** (RimWorld 1.6 first, 1.7 prepared in `Source\1.7`). See [DESIGN.md](DESIGN.md).

## Build (1.6)
Build the Lectern first (this mod references its DLL), then this one:
```
dotnet build ..\VFEClassical_RepublicLectern\Source\VFEC_RepublicLectern.csproj
dotnet build Source\VFEC_ThroughTheAges.csproj
```
Override paths with `-p:RimWorldPath=...`, `-p:RimWorldModPath=...`, `-p:LecternModPath=...` if needed.

## Deploy
Deploy the Lectern mod first, then:
```
.\Deploy-Mod.ps1 -WhatIf
.\Deploy-Mod.ps1
```
