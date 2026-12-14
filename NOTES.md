# Nomads: development notes

Working notes for whoever works on this mod (Chris, Claude, future contributors).
README.md is for players; this file is for decisions, test results and plans.

## Goal

Make a fully nomadic colony viable: a group that travels the world map for long
stretches instead of building one base. Low-tech, no electricity required.

## Design decisions

- **Capacity is changed with a Harmony postfix on `Verse.MassUtility.Capacity`.**
  Vanilla hardcodes pawn mass capacity as body size × 35 kg; no stat feeds it, so
  XML alone can't change it. The postfix multiplies the result by the
  `CarryCapacityMultiplier` extension on any worn apparel. Multipliers live in XML.
- **Patch arguments are injected by position (`__0`, `__1`), not name**, so a
  parameter rename in a game update doesn't break the patch.
- **The hand cart is worn apparel, not a caravan item.** One human wearing it =
  one human pulling it, for free. It also helps with hauling around camp.
  Considered and rejected (2026-11-26): a packable cart item that adds caravan
  capacity per available puller. It would mean patching the caravan-level
  calculation in `CollectionsMassCalculator`, which runs from several places
  (formation dialog, moving caravan) that must stay consistent. Revisit if wearing
  the cart feels wrong in play.
  - also worth noting the backpack is not really required for the functionality here - it's really the handcart!
- **Backpack and cart share a custom `NomadPack` apparel layer**, so they're
  mutually exclusive and don't compete with the vanilla belt slot (shield belts etc).
- **Backpack material = tribalwear's rule (Fabric or Leathery).** Earliest sources:
  cloth from cotton (no research), leather from hunting.
- **No apparel `tags`** on either item, so raiders and traders don't spawn with them.
- **Build output is not committed.** `1.7/Assemblies/*.dll` is gitignored;
  rebuild from `Source/`. Machine paths go in `Nomads.local.props` (gitignored).
- **Builds deploy themselves** (2026-11-27). If `ModDeployDir` is set in
  `Nomads.local.props`, `dotnet build` replaces the game's copy of the mod with the
  repo's files. Added after salted meat "didn't work" in-game: the most likely cause
  was a stale copy in `Mods`. The target refuses any folder not ending in `Nomads`,
  since it deletes the folder first.
- **Salted meat = meat-only pemmican** (2026-11-27). Same per-piece stats as vanilla
  pemmican (0.05 nutrition, MealSimple taste, 70 days to rot), so it behaves the same
  for mood and caravan food. Recipe: 0.625 meat nutrition → 16 pieces, i.e. 25% more
  input than pemmican's 0.25 meat + 0.25 plant. Campfire only for now; unlocked by the
  vanilla Pemmican research (no new research project). Keeps an ingredients list so
  cannibal/vegetarian/insect-meat rules apply. Human and insect meat are unticked by
  default on the bill but allowed. Salt itself is abstracted (no salt resource).
- **Renamed Nomad Gear → Nomads** (2026-11-27, v0.3.1), before any long playthrough:
  packageId `cduston.nomads`, defNames `Nomads_*`, namespace/assembly/Harmony ID
  `Nomads`, folders and files. The `NomadPack` apparel layer kept its name (layers
  aren't stored in saves, and the name is distinctive enough).
- **Backpack and cart have `thingCategories` Apparel** (explicit, `Inherit="False"`).
  Without it they had no category, so stockpile filters couldn't list them.
- **Tents: use Camping Stuff for now** rather than building our own. It already
  deploys real walls, roof and floor from a packed bag. If we ever write our own:
  interior sizes 2×3 and 3×3 (footprints 4×5 and 5×5), wood + fabric/leather, thinner-
  than-a-cell walls as a stretch goal.
- **Eat-at-the-fire precept: shelved.** Ideology's Tree Connection meme brings in
  Rough Living, which covers most of it.

- **Rough Living is found by behavior, not by name** (2026-11-28). Its defName isn't
  documented anywhere we could check, so at startup the code takes the precept that vanilla
  uses to cancel both `AteWithoutTable` and `SleptOnGround` (each ThoughtDef's
  `nullifyingPrecepts` list), logs its name, adds it to `SleepDisturbed`'s list, and appends
  a line to its description. Override with `<preceptDefNames>` in Nomads_Ideology.xml.
- **"Ate by the fire" is a mood memory, not a behavior change.** Postfix on `Thing.Ingested`:
  food (not drugs), Rough Living follower, lit fire within 5 tiles. Pawns don't seek out
  the fire to eat; that would mean patching meal-spot selection (fragile). Fires are a defName
  list in XML (`Campfire` for now; Camping Stuff's stove could be added).
- **Living off the land works on whoever does the work.** Butchering: prefix on
  `Pawn.ButcherProducts` multiplies the efficiency argument (meat and leather both scale
  with it); flesh only, so mech smelting is unaffected. Foraging: postfix on
  `Plant.YieldNow`, which doesn't know the harvester, so we find the pawn whose current job
  targets the plant. Plant list (`Plant_Berry`, `Plant_HealrootWild`) is XML.
- **Ideology content uses `MayRequire="Ludeon.RimWorld.Ideology"`** on each Def instead
  of a LoadFolders.xml; the C# checks that the Defs exist before doing anything.
- **Camp chair**: 23 wood (half a dining chair's 45) + 10 leather as stuff (chair is tinted
  and named by the leather). Comfort 0.6 (between stool 0.5 and dining chair 0.7), 2.5 kg,
  no research or skill, so it isn't a free dining-chair upgrade. Easy to retune.

- **Walking to the fire: prefix on `Toils_Ingest.TryFindChairOrSpot`** (2026-11-29). Read
  from the decompiled 1.7 `RimWorld.Toils_Ingest`: `CarryIngestibleToChewSpot`'s initAction
  calls `TryFindChairOrSpot(pawn, food, out cell)`, then itself reserves the cell
  (`ReserveSittableOrSpot` + `pawnDestinationReservationManager`) and paths there. So we
  only replace the *cell choice*; all reservation/pathing stays vanilla. Max distance to the
  fire = the food's `chairSearchRadius` (how far vanilla walks to a table). Cells are scanned
  nearest-the-fire first: free chair (vanilla's chair rules minus "next to a table"), then a
  standing cell. Falls back to vanilla if nothing fits.
- **Decompiled code never goes in the repo.** Keep it in `~/rimworld-decompiled/`. The
  `hooks/pre-commit` hook blocks staged `.cs` files declaring RimWorld/Verse/Waylith/
  UnityEngine namespaces (tested: one-line and braces forms, file names with spaces).
  Each clone must run `git config core.hooksPath hooks` once. Claude also scans the repo
  for such files whenever it syncs.

- **Wanderer meme** (2026-11-29, v0.5.0). Structure copied from vanilla Tree Connection
  (`Data/Ideology/Defs/MemeDefs/Memes_Misc.xml`): `impact` 2 = medium (Tree Connection is 3),
  `requireOne` is a list of one-item lists, so two entries = both precepts required.
  Vanilla defNames confirmed from game files: `RoughLiving_Welcomed` (issue `RoughLiving`),
  `Temperature_Tough` (issue `Temperature`). Rough Living auto-detection found the same
  name, so it's left on auto. Icon is an original hooded traveler, not a hobbit (Tolkien's).
  Name and story text (`generalRules`, `descriptionMaker`) use vanilla's keys and symbols
  with our own wording. Roles: none yet.

- **Precepts can be locked to memes** (2026-11-29, v0.5.1). A precept's `requiredMemes` list
  means "only allowed if the ideoligion has one of these memes". `RoughLiving_Welcomed` and
  `Temperature_Tough` list Tree Connection and Pain is Virtue, so Wanderer's `requireOne`
  silently couldn't add them (0.5.0 bug). Fix: `Patches/Nomads_Ideology.xml` appends
  `Nomads_Wanderer` to both lists (PatchOperationAdd inside PatchOperationFindMod "Ideology").
  Lesson: any new meme that requires a vanilla precept must also unlock that precept.
- **`patches/` → `patch-history/`.** RimWorld XML patches must be in `Patches/`; two folders
  differing only in case break clones on Windows/macOS.

- **Butchering bonus is a StatPart, not a Harmony patch** (2026-12-01, v0.5.2). Decompiled
  1.7: `Corpse.ButcherProducts` → `Pawn.ButcherProducts(butcher, efficiency)`, meat and leather
  = `RoundRandom(amount * efficiency)`; efficiency = butcher's `ButcheryFleshEfficiency`. The
  v0.4.0 Harmony prefix on that method was correct on paper but had no effect in-game. Likely
  cause: it's a tiny `yield` stub, and 1.7's modern .NET JIT can inline tiny methods into
  callers, bypassing Harmony. Now `StatPart_LivingOffTheLand` is added to the stat via
  `Patches/Nomads_Stats.xml`: RimWorld applies it itself, and it shows in the tooltip.
  **Lesson: prefer StatParts/XML over Harmony when a stat already controls the number, and be
  suspicious of Harmony patches on tiny methods (especially `yield` stubs) on 1.7.**

- **Travel totem = vanilla SculptureBase with halved numbers** (2026-12-03, v0.6.0). Vanilla
  art layers (Core `Buildings_Art.xml`): `ArtBuildingBase` (quality, meditation focus) →
  `SculptureBase` (art name/description, Art tab, minifiable, Artistic recipe at
  TableSculpting). We inherit SculptureBase and override recipeUsers (crafting spot +
  sculptor's table), stuff (Woody/Stony/Leathery), and halve SculptureSmall's numbers:
  beauty 50→25, cost 50→25, work 18000→9000, mass 3→1.5, HP 90→45, StyleDominance 10→5.
  Placement, not carrying, is the point: the beauty need only counts nearby placed things.
  Not added: vanilla's meditation bonus for nearby sculptures lists SculptureSmall/Large/
  Grand by name; totems aren't on it (could be patched in later).

- **Mixed leathers → use vanilla patchleather** (2026-12-11, v0.6.1). Stuff-made items take
  one material, so bills can't mix leathers. Vanilla already solves this: `Leather_Patch`
  (weaker than any leather: insulation 9 vs plain 16, sharp 0.45 vs 0.81, value 1.5) and
  `Make_Patchleather` (50 mixed → 50, Crafting, mixing allowed, no human leather, thrumbo
  unticked) at tailor benches only. `Patches/Nomads_Recipes.xml` adds CraftingSpot to its
  recipeUsers. Camping Stuff tents take "Leathers", so patchleather works for them. If tents
  from it prove too flimsy, patch Leather_Patch's stats rather than adding our own material.

- **Outdoors workbench penalty, cancelled for Wanderers** (2026-12-12, v0.7.0). Vanilla 1.7
  `WorkTableWorkSpeedFactor` parts: Unpowered, RoomRole, Temperature, Outdoors.
  `StatPart_WorkTableOutdoors`: x0.8 (`WorkRateFactor` const) when the bench's room is
  `PsychologicallyOutdoors` (decompiled). Our `StatPart_WandererWorksOutdoors` (Wanderer.cs,
  added to the stat's parts in Nomads_Stats.xml) divides by that same constant when vanilla's
  own `Applies()` says so AND the bench's faction's primary ideoligion has the Wanderer meme.
  It's a bench stat, so it goes by the bench owner, not the worker. Same StatPart-over-Harmony
  approach as butchering. The placement warning still says "outdoors" (it calls vanilla's
  check directly); cosmetic.
- **Wanderer `startingResearchProjects`: Pemmican.** Same field Tree Connection uses for
  TreeSowing; only applies to new games.

- **Travel chest = vanilla StorageShelfBase, made nomadic** (2026-12-13, v0.8.0). From Core
  `Buildings_Furniture.xml`: ShelfBase gives `preventDeteriorationOnTop`, `maxItemsInCell` 3,
  ignore stored beauty, ITab_Storage, research ComplexFurniture; StorageShelfBase gives
  Building_Storage + the shelf storage filters. We inherit StorageShelfBase, clear the research
  (`<researchPrerequisites Inherit="False" />`), restrict stuff to Woody, and match the vanilla
  Shelf (20 stuff, 500 work, 100 HP) except Mass 4.5 (shelf: 8). Leather straps: "any leather"
  can't be a fixed cost, only a specific leather; option is 2 patchleather in costList.
  Caravans: uninstalling storage leaves contents on the ground, so no double-counting is
  possible. Auto-selecting chests in the caravan dialog / travelling with contents inside =
  the future pack-and-unpack camp system.

## Test log

### 2026-12-01: Living off the land, butchering (v0.4.0 code)
- Guinea pig: corpse info card 19 meat / 10 leather; butcher (follower) 90% efficiency.
  Expected vanilla 17 / 9, with precept ~26 / ~14. Got 18 / 9: bonus not applied. Precept
  confirmed loaded and on the butcher's ideoligion. Fixed in 0.5.2 (StatPart).
- Hospitality load-time error on a guest (NullifyingHediff via CompGuest.PostExposeData);
  not ours: no Nomads patches in the trace.

### 2026-11-29:
- Moved out during heat stroke, setting up another colony. There is a mod - Set Up Camp - that we should maybe think about.
- Other colony kept alerting me to things happening there, which was annoying.

### 2026-11-27: salted meat (v0.2.0)
- Research screen does not show salted meat with pemmican; no campfire bill either.
  Old backpack and cart still present.
- Cause: only the DLL was copied into `Mods`, not the new Defs/Textures. Not a bug in
  the defs. Fix: the build now deploys the whole mod (v0.3.1). Retest pending.

### 2026-11-26: first in-game test (RimWorld 1.7)
- Game needed updating to 1.7 first.
- Debug log (dev mode) shows `[Nomad Gear] Carry capacity patch applied.` with no red errors.
  The `drawOrder` field on the custom layer loaded fine.
- Spawned both items; a colonist can wear the backpack, and the cart is worn the same way.
- Caravan capacity reflects the multipliers.
- Both recipes appear in the crafting menu.
- Build gotchas hit: NuGet's Harmony version string is `3.0.0-rc.8`, not `3.0-rc2`;
  `-c Release -p:...` needs the space and dash.

## Next up

- [ ] Test 0.8.0: travel chest buildable from wood with no research; holds 6 stacks; an outdoor
      item's deterioration stops once it's in the chest; uninstall → contents stay, chest shows
      as a 4.5 kg item in the caravan dialog. Check the east/west textures look right.

- [ ] Test 0.7.0: an outdoor workbench in a Wanderer colony shows Outdoors x80% and Wanderer
      x125% in its work speed tooltip (temperature penalty still there when relevant); a new
      Wanderer game starts with Pemmican researched and salted meat available.

- [ ] Test 0.6.1: crafting spot offers "make patchleather"; the bill's ingredient settings
      let you tick which leathers; mixed leathers go in; a tent cover can be made from it.

- [ ] Test 0.6.0: make a travel totem at a crafting spot in wood, stone and leather; check
      quality, Art tab, beauty value on the info card; uninstall + carry + reinstall; a colonist
      near it has a better beauty need.

- [ ] Test 0.5.2: butcher's info card → butchery efficiency tooltip shows "Living off the
      land: x1.5"; repeat the guinea pig test (expect ~1.5x vanilla). Also test foraging:
      follower harvests a mature berry bush → ~15 berries, not 10. If foraging also fails,
      the YieldNow Harmony patch probably has the same inlining problem.

- [ ] Test 0.5.0: Wanderer appears in the meme list with its icon; picking it forces Rough
      Living: Welcomed and Temperature: Tough; no red errors; generate a few random
      ideoligion names/descriptions with Wanderer to see our text show up.

- [ ] Test 0.4.1: with a lit campfire and no table nearby, Rough Living colonists carry meals
      to the fire; with a camp chair within 5 tiles they sit on it; two colonists don't fight
      over one chair; "ate by the fire" appears; a non-follower still uses tables.

- [ ] Test 0.4.0 (needs Ideology): log shows the detected Rough Living precept name and
      "2 forageable plants"; no red errors (unverified names: `FurnitureWithQualityBase`,
      `SleptOnGround`, `SleepDisturbed`, `Plant_Berry`, `Plant_HealrootWild`, IssueDef
      `iconPath`); disturbed sleep gone for Rough Living; "ate by the fire" appears;
      butchering yield up ~50% for a follower (compare with a non-follower or the info card);
      berry harvest 10 → ~15; camp chair buildable and sittable.

- [ ] Test salted meat: research Pemmican, add the bill at a campfire, check the
      debug log for red errors (especially the `EatVegetarian` / `Meal_Eat` /
      `Recipe_CookMeal` / `Meat_Megaspider` names, which weren't checked against 1.7's
      files), check that caravans auto-pack it like pemmican.

- [ ] Play a normal start: how hard is it to actually reach backpacks and carts?
      (cotton or leather, enough wood, crafting time). Adjust costs if needed.

## Ideas backlog

- **Container cart ("permanently packed")** (2026-12-13 discussion). A 2x2 cart that truly
  holds its contents and travels as one load (Harfoot-style). Hard parts: (1) items inside a
  container are invisible to colonists' jobs, so it needs an unload-what's-needed behavior or
  job patches; (2) mass must be cart + contents in the caravan dialog and on the world map,
  without double counting; (3) the caravan dialog must show it as one entry. Core of the future
  pack-and-unpack camp system. Smaller first step if uninstalling chests feels tedious: a button
  that ticks a chest + everything stored on it in the caravan dialog.

- **Curing / salting station.** Salted meat exists now (campfire recipe). A dedicated,
  packable workstation could come later; the recipe would just gain a second `recipeUsers` entry.
- **Foraging plants.** New wild harvestable plants added to biomes. Pure XML.
- **Campsite.** When a caravan stops for a night or a few days, pawns automatically
  set up camp and pack it up again on departure. Likely C#; needs design.
- Also, they should LIKE eating around a fire, and DISLIKE eating around a table. And sleeping outside? (0.4.0: "ate by the fire" bonus for Rough Living; no table penalty yet)
- What about **art**? Can we turn the crafting spot into an art station, for producing "native art" that has the same positive properties as regular art but is meant to be carried?
- **Recreation?** Nomads don't need recreation!
- **Food** is a real problem - Pemmecian must be veggie and meat, but "meals" can be only one or the other. This is just a restatement of the first goal!
- Carrying items - maybe one of the stockpiles can be the stuff that the tride carries around, which defaults when you create the caravan? It's annoying to pick the stuff that goes into the Caravan.
- Map tracking - keep track of where you've been on the map?
- Extra button "drop all" to make it easier when you arrive?
- Single button to uninstall everything?
- Single button on Caravan window to "take all but chunks" or something?
- Some way to ignore alerts for your former camp? Or original colony?
- "Caravan detected" messages are annoying...they just come get me?
- Cold/heat tolerance?
- Had to carry jobs from campfires, manager spot (can be saved!), crafting spot, etc.
- Turn off alerts from other colony?
- Ignore work speed penalties for outside?
- should be able to research at crafting spot. Or have a "research spot" that can only get to the first level of research?
- tents should be MIXED leather, it's hard to get them in single flavors at the beginning.
- Oh what about having them automatically carry anything that can deteriorate? And make it a characteristic trait, like food, apparel, etc?

## Open questions

- Should a cart slow its puller on the map? (Commented-out `MoveSpeed` offset in the cart Def.)
- License for the repo, if others will use or build on it.
