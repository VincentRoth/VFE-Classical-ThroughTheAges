# VFE Classical – Through The Ages

Makes the Republic factions of VFE Classical progress through the technological eras with the player, with a per-unit equipment Arsenal tab in the Republic Lectern (separate mod `VFEClassical_RepublicLectern`).

Status: **skeleton** (RimWorld 1.6 and 1.7). See [DESIGN.md](DESIGN.md).

## Build
Build the Lectern first (this mod references its DLL), then this one.

RimWorld 1.7 (`net10.0`, output `1.7\Assemblies\`):
```
dotnet build ..\VFEClassical_RepublicLectern\Source\1.7\VFEC_RepublicLectern.csproj
dotnet build Source\1.7\VFEC_ThroughTheAges.csproj
```
RimWorld 1.6 (`net472`, output `1.6\Assemblies\`; needs the 1.6 game assemblies in `RimWorldWin64_Data\Managed`, gone since the game moved to 1.7):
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
