# Nomads (RimWorld 1.7)

Tools for nomadic colonies: carry more, eat on the road, and (with Ideology) live rough and happy.

| Item | Made from | Made at | Effect |
|---|---|---|---|
| Backpack | 40 of any fabric or leather (cloth from cotton works) | Crafting spot, hand or electric tailor bench | Wearer's mass capacity ×1.5 |
| Hand cart | 80 wood logs | Crafting spot | Puller's mass capacity ×5 |
| Salted meat (×16) | 0.625 nutrition of raw meat | Campfire (needs Pemmican research) | Meat-only pemmican: same nutrition, taste and 70-day shelf life |
| Camp chair | 23 wood logs + 10 leather (any) | Architect → Furniture (no research) | Comfort 0.6, weighs 2.5 kg: half a dining chair's wood and weight |
| Travel chest | 20 wood | Architect → Furniture (no research) | A portable shelf: 2x1, 3 stacks per tile, contents never deteriorate even outdoors, 4.5 kg |
| Travel totem | 25 wood, stone or leather | Crafting spot or sculptor's table (Artistic skill, no research) | Portable art: half a small sculpture's beauty and cost, 1.5 kg |

No research needed for the backpack or cart. Both go in a new "pack" apparel slot, so a pawn
uses one or the other. For scale: a human carries 35 kg, so a backpack gives 52.5 kg
and a cart 175 kg. A horse carries 84 kg.

## Zero-house storage: the travel chest

Items left outside deteriorate. The travel chest is a vanilla shelf made nomadic: no research,
wood only, 4.5 kg, and it stores exactly like a shelf (6 stacks, nothing inside deteriorates,
even outdoors). To move camp, uninstall the chests: their contents stay on the ground (storage in
RimWorld holds items on its tiles, not inside it), so the packed chest and each item show up
separately in the caravan dialog and every kilogram is counted once.

## Patchleather at the crafting spot

Vanilla can sew any mix of leathers into **patchleather** (50 in, 50 out), but only at a
tailor bench. Nomads adds the crafting spot to that recipe, nothing else. Patchleather counts as
leather, so it works for anything that takes "leathers" (Camping Stuff's tents, backpacks,
camp chairs, totems), letting a pile of small mismatched hides become one usable material. It's
weaker than any real leather (vanilla design), so keep good furs for clothing.

## Art on the move: the travel totem

"Unsightly environment" comes from the beauty need, which only counts things *placed* near a
colonist: art in a backpack does nothing. The travel totem is small art meant to be packed
(uninstalled) on the road and set down at each camp, where its beauty helps everyone nearby.
It's real art: quality levels, a generated name and description, and beauty that scales with
quality. It's half as beautiful as a small sculpture, at half the cost.

## Ideology additions (requires the Ideology DLC)

Without Ideology these are simply switched off; everything above still works.

**Rough Living (vanilla precept), extended.** Vanilla Rough Living already removes the
penalties for eating without a table, sleeping on the ground, and sleeping in heat or cold.
Nomads adds two things for its followers:
- **No "disturbed sleep" penalty.** Nomads share sleeping space.
- **They eat at the fire.** Instead of looking for a table, followers carry their food to the
  nearest lit campfire (if it's no farther than they'd walk to a table) and eat within 5 tiles
  of it, sitting on a free chair there if there is one. Camp chairs around a campfire make a
  natural dining spot. If the fire is crowded or unreachable, they eat the normal way.
- **"Ate by the fire" (+3 mood, 1 day)** for eating any food (not drugs) within 5 tiles of a
  lit campfire.

The Rough Living precept's in-game description is extended to mention both.

**Wanderer (new meme, medium impact).** For nomad ideoligions: it requires **Rough Living:
Welcomed** and **Temperature: Tough**, the two precepts nomads want from Tree Connection,
without Tree Connection's "Trees: Desired", so wanderers can chop trees freely. Because it
requires Rough Living, every Wanderer ideoligion also gets the Rough Living additions above.
(In vanilla those two precepts are only allowed with Tree Connection or Pain is Virtue; Nomads
adds Wanderer to that list with an XML patch in `Patches/`.)
Wanderer colonies also:
- **start with Pemmican researched** (new games), which also unlocks salted meat. This replaces
  Tree Connection's free Tree sowing.
- **don't get the "outdoors" work speed penalty** (vanilla x0.8) on workbenches. Other workbench
  penalties, like bad temperature, still apply. The bench's work speed tooltip shows
  "Outdoors: x80%" and "Wanderer: x125%", which cancel out. (The placement warning may still
  mention "outdoors"; the tooltip shows the real number.)

No special roles yet.

**Living off the land: Embraced (new precept).** Add it in the ideoligion editor. Followers get:
- **+50% meat and leather** from animals they butcher. This raises the butcher's "butchery
  efficiency" stat, so you can check it on their info card: the stat's tooltip shows a
  "Living off the land: x1.5" line.
- **+50% harvest** from berry bushes and wild healroot that they pick.

Bonuses depend on who does the work: the butcher or harvester must follow the precept.

## Layout

```
nomads/
  About/About.xml                  mod metadata; depends on Harmony
  Defs/ApparelLayerDefs/...        the new "pack" slot
  Defs/ThingDefs/...               backpack, cart and salted meat definitions (tune numbers here)
  Defs/RecipeDefs/...              salted meat recipe
  Defs/Ideology/...                Ideology-only meme, thought, issue and precept (+ their settings)
  Patches/                         XML patches to vanilla Defs (adds to them, never replaces):
                                   Wanderer precept unlocks, butchery StatPart, patchleather at
                                   the crafting spot
  Textures/...                     placeholder 64x64 icons
  Source/Nomads/                   C# source + project: Nomads.cs (carry capacity, startup),
                                   RoughLiving.cs, LivingOffTheLand.cs, Wanderer.cs
  1.7/Assemblies/                  compiled Nomads.dll goes here (created by the build)
  patch-history/                   .patch files from development (not part of the mod; not deployed)
```

RimWorld loads the root folders plus the folder matching the game version (`1.7/`).

## Why there's C# at all

Caravan and inventory mass capacity is hardcoded in `Verse.MassUtility.Capacity`
as body size × 35 kg. No stat feeds into it, so XML alone can't change it. The C#
is a single Harmony postfix: after vanilla computes capacity, it multiplies the
result by the `multiplier` of any worn item carrying the `CarryCapacityMultiplier`
extension. The multipliers themselves live in the XML.

The Ideology features also need C#: noticing where someone ate, and changing butchering
and harvest yields depending on who does the work. Each is a small Harmony patch, described
at the top of its file.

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
8. Architect → Furniture has "camp chair". Colonists can sit on it at tables.
   A crafting spot offers "make travel totem" (Artistic); the result has a quality and an
   Art tab, can be uninstalled and carried, and adds beauty where placed.
9. With Ideology, the debug log should also show `[Nomads] Rough Living additions applied to
   precept '...'` and `[Nomads] Living off the land precept loaded (2 forageable plants)`.
   With a lit campfire nearby, Rough Living colonists carry their meals to it (camp chairs
   there get used first) and get "ate by the fire".
10. In the ideoligion editor, the Wanderer meme is offered; picking it adds Rough Living:
    Welcomed and Temperature: Tough as required precepts.

## Working on the code: decompiling, and the safety hook

RimWorld has no modding API docs; the game's code *is* the documentation. To read a class:
```
dotnet tool install -g ilspycmd
mkdir -p ~/rimworld-decompiled
ilspycmd -t RimWorld.Toils_Ingest "/path/to/RimWorld/Assembly-CSharp.dll" > ~/rimworld-decompiled/Toils_Ingest.cs
```
(`ilspycmd -l c <dll> | grep Name` finds a class's full name.)

**Never put decompiled files inside this repo.** It's Ludeon's code and the repo is public.
Keep them in `~/rimworld-decompiled/`. As a safety net, the repo has a pre-commit hook that
refuses any commit containing a `.cs` file in the game's namespaces (`RimWorld`, `Verse`, ...);
all of our code is `namespace Nomads`. Turn it on once per clone:
```
git config core.hooksPath hooks
```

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
- `Defs/ThingDefs/Nomads_Furniture.xml`: camp chair cost, comfort, weight.
- `Defs/Ideology/Nomads_Ideology.xml`: the fire bonus (mood, radius, which buildings count
  as a fire, `walkToFire` on/off) and Living off the land (yield factors, which plants count
  as foraging).

## Building for 1.6 instead

The C# and XML are the same. Change `supportedVersions` to 1.6, output to `1.6/Assemblies`,
target `net472`, reference the Unity DLLs instead of UnityStubs/Waylith, and use Harmony 2.x.
