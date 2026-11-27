# Nomad Gear (RimWorld 1.7)

Backpacks and hand carts for nomadic colonies.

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
NomadGear/
  About/About.xml                  mod metadata; depends on Harmony
  Defs/ApparelLayerDefs/...        the new "pack" slot
  Defs/ThingDefs/...               backpack, cart and salted meat definitions (tune numbers here)
  Defs/RecipeDefs/...              salted meat recipe
  Textures/Things/Item/NomadGear/  placeholder 64x64 icons
  Source/NomadGear/                C# source + project
  1.7/Assemblies/                  compiled NomadGear.dll goes here (created by the build)
```

RimWorld loads the root folders plus the folder matching the game version (`1.7/`).

## Why there's C# at all

Caravan and inventory mass capacity is hardcoded in `Verse.MassUtility.Capacity`
as body size × 35 kg. No stat feeds into it, so XML alone can't change it. The C#
is a single Harmony postfix: after vanilla computes capacity, it multiplies the
result by the `multiplier` of any worn item carrying the `CarryCapacityMultiplier`
extension. The multipliers themselves live in the XML.

## Build (WSL)

1. Install the .NET 10 SDK (see Microsoft's "Install .NET on Ubuntu" page).
2. Find the folder that holds the game's DLLs (Windows drives are under `/mnt/c`, `/mnt/d`, ...):
   ```
   find "/mnt/c/Program Files (x86)/Steam/steamapps/common/RimWorld" -name Assembly-CSharp.dll
   ```
   On a Windows Steam install this is `.../RimWorld/RimWorldWin64_Data/Managed`.
3. Tell the build where that is. Copy `Source/NomadGear/NomadGear.local.props.example`
   to `NomadGear.local.props` in the same folder and edit the path. That file is
   gitignored, so your local path never gets committed.
4. Build:
   ```
   cd Source/NomadGear
   dotnet build -c Release
   ```
   This writes `1.7/Assemblies/NomadGear.dll`. (Instead of step 3, you can pass
   `-p:RimWorldManaged=/path/to/Managed` on the command line. Note the space before `-p`.)

## Install

1. Subscribe to **Harmony** on the Steam Workshop.
2. Copy the whole `NomadGear` folder into the game's `Mods` folder, e.g.
   `/mnt/c/Program Files (x86)/Steam/steamapps/common/RimWorld/Mods/`.
   (`Source/`, `.git/` and the notes are harmless to include.) To update an existing
   copy after a rebuild:
   ```
   rsync -a --delete --exclude .git --exclude Source ./ "/path/to/RimWorld/Mods/NomadGear/"
   ```
3. In the mod list, enable Harmony first and Nomad Gear after it.

## Test

1. Options → enable Development mode. Start a game.
2. Check the log (dev-mode button, or `Logs/Player.log`) for
   `[Nomad Gear] Carry capacity patch applied.` and for any red errors mentioning NomadGear.
3. Dev tools → "Spawn thing" → `NomadGear_Backpack`, then `NomadGear_HandCart`.
   Have a colonist wear one.
4. Select the colonist → Gear tab. Mass capacity should read 52.5 kg (backpack) or 175 kg (cart).
   Hover the number to see the multiplier line.
5. Form a caravan and confirm the capacity total in the dialog.
6. Check the bills at a crafting spot: both items should be listed.

## Compatibility

- Requires Harmony. Built against `Lib.Harmony 3.0.0-rc.8` (compile-time only).
- **Combat Extended** replaces vanilla's capacity logic with its own, so this mod won't do
  anything under CE.

## Recommended Mods
- Camping Stuff gets you camping stuff! Tents and a portable stove. There is also Caravan Gear, but that's untested for now.

## Recommended Precepts for Ideaology
- Nature Primacy (plant specialist for planting in repeated camps)
- Tree Connection, which forces both Rough Living (gets rid of penalties for sleeping and eating indoors...I think?) and Temperature Tough

## Tuning

All in `Defs/ThingDefs/NomadGear_Apparel.xml`, no recompile needed:
- `<multiplier>`: the capacity factor
- `costStuffCount` / `costList`: material cost
- `WorkToMake`: build time
- The commented-out `MoveSpeed` offset on the cart, if you want pulling a cart to slow you down

## Building for 1.6 instead

The C# and XML are the same. Change `supportedVersions` to 1.6, output to `1.6/Assemblies`,
target `net472`, reference the Unity DLLs instead of UnityStubs/Waylith, and use Harmony 2.x.
