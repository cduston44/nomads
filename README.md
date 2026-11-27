# Nomads (RimWorld 1.7)

Tools for nomadic colonies: carry more, eat on the road.

| Item | Made from | Made at | Effect |
|---|---|---|---|
| Backpack | 40 of any fabric or leather (cloth from cotton works) | Crafting spot, hand or electric tailor bench | Wearer's mass capacity ×1.5 |
| Hand cart | 80 wood logs | Crafting spot | Puller's mass capacity ×5 |
| Salted meat (×16) | 0.625 nutrition of raw meat | Campfire (needs Pemmican research) | Meat-only pemmican: same nutrition, taste and 70-day shelf life |

No research needed for the backpack or cart. Both go in a new "pack" apparel slot, so a pawn
uses one or the other. For scale: a human carries 35 kg, so a backpack gives 52.5 kg
and a cart 175 kg. A horse carries 84 kg.

## Layout

```
nomads/
  About/About.xml                  mod metadata; depends on Harmony
  Defs/ApparelLayerDefs/...        the new "pack" slot
  Defs/ThingDefs/...               backpack, cart and salted meat definitions (tune numbers here)
  Defs/RecipeDefs/...              salted meat recipe
  Textures/Things/Item/Nomads/     placeholder 64x64 icons
  Source/Nomads/                   C# source + project
  1.7/Assemblies/                  compiled Nomads.dll goes here (created by the build)
```

RimWorld loads the root folders plus the folder matching the game version (`1.7/`).

## Why there's C# at all

Caravan and inventory mass capacity is hardcoded in `Verse.MassUtility.Capacity`
as body size × 35 kg. No stat feeds into it, so XML alone can't change it. The C#
is a single Harmony postfix: after vanilla computes capacity, it multiplies the
result by the `multiplier` of any worn item carrying the `CarryCapacityMultiplier`
extension. The multipliers themselves live in the XML.

## Build and deploy (WSL)

1. Install the .NET 10 SDK (see Microsoft's "Install .NET on Ubuntu" page).
2. Find the folder that holds the game's DLLs (Windows drives are under `/mnt/c`, `/mnt/d`, ...):
   ```
   find "/mnt/d/Program Files/Steam/steamapps/common/RimWorld" -name Assembly-CSharp.dll
   ```
   On 1.7 this is not the old Unity-era `RimWorldWin64_Data/Managed` folder.
3. Copy `Source/Nomads/Nomads.local.props.example` to `Nomads.local.props` in the same
   folder and set two paths:
   - `RimWorldManaged`: the folder from step 2.
   - `ModDeployDir` (optional): where the game loads the mod from, e.g.
     `.../RimWorld/Mods/Nomads`. The name must end in `Nomads`.

   That file is gitignored, so your paths never get committed.
4. Build:
   ```
   cd Source/Nomads
   dotnet build -c Release
   ```
   This writes `1.7/Assemblies/Nomads.dll`. If `ModDeployDir` is set, it then **replaces**
   that folder with the repo's current files (XML, textures, DLL), so the game never
   runs a stale copy. For XML-only changes you can skip compiling:
   ```
   dotnet msbuild -t:DeployToRimWorld
   ```

## Install

1. Subscribe to **Harmony** on the Steam Workshop.
2. Get the mod into the game's `Mods` folder: either let the build deploy it (above), or copy
   the repo folder there by hand, naming it `Nomads`. (`Source/` and the notes are harmless
   to include.)
3. In the mod list, enable Harmony first and Nomads after it.

## Test

1. Options → enable Development mode. Start a game.
2. Check the debug log for `[Nomads] Carry capacity patch applied.` and for any red errors
   mentioning Nomads.
3. Dev tools → "Spawn thing" → `Nomads_Backpack`, then `Nomads_HandCart`. Have a colonist wear one.
4. Select the colonist → Gear tab. Mass capacity should read 52.5 kg (backpack) or 175 kg (cart).
   Hover the number to see the multiplier line.
5. Form a caravan and confirm the capacity total in the dialog.
6. Stockpile filters should list both items under Apparel.
7. After researching Pemmican: a campfire's bills include "make salted meat".
   Dev tools can spawn `Nomads_SaltedMeat` directly.

## Compatibility

- Requires Harmony. Built against `Lib.Harmony 3.0.0-rc.8` (compile-time only).
- **Combat Extended** replaces vanilla's capacity logic with its own, so the capacity
  part of this mod won't do anything under CE.

## Recommended Mods
- Camping Stuff gets you camping stuff! Tents and a portable stove. There is also Caravan Gear, but that's untested for now.

## Recommended Precepts for Ideaology
- Nature Primacy (plant specialist for planting in repeated camps)
- Tree Connection, which forces both Rough Living (gets rid of penalties for sleeping and eating indoors...I think?) and Temperature Tough

## Tuning

No recompile needed for any of these; redeploy with `dotnet msbuild -t:DeployToRimWorld`.
- `Defs/ThingDefs/Nomads_Apparel.xml`: `<multiplier>` (capacity factor), `costStuffCount` /
  `costList` (materials), `WorkToMake`, and the commented-out `MoveSpeed` offset on the cart.
- `Defs/RecipeDefs/Nomads_Recipes.xml`: salted meat's meat cost (`<count>`) and output.

## Building for 1.6 instead

The C# and XML are the same. Change `supportedVersions` to 1.6, output to `1.6/Assemblies`,
target `net472`, reference the Unity DLLs instead of UnityStubs/Waylith, and use Harmony 2.x.
