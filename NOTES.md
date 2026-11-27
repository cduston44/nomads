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

## Test log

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

- [ ] Test salted meat: research Pemmican, add the bill at a campfire, check the
      debug log for red errors (especially the `EatVegetarian` / `Meal_Eat` /
      `Recipe_CookMeal` / `Meat_Megaspider` names, which weren't checked against 1.7's
      files), check that caravans auto-pack it like pemmican.

- [ ] Play a normal start: how hard is it to actually reach backpacks and carts?
      (cotton or leather, enough wood, crafting time). Adjust costs if needed.

## Ideas backlog

- **Curing / salting station.** Salted meat exists now (campfire recipe). A dedicated,
  packable workstation could come later; the recipe would just gain a second `recipeUsers` entry.
- **Foraging plants.** New wild harvestable plants added to biomes. Pure XML.
- **Campsite.** When a caravan stops for a night or a few days, pawns automatically
  set up camp and pack it up again on departure. Likely C#; needs design.
- **Tents** and/or a way for colonists to sleep outside without mood penalties.
  Check what Ideology already offers (memes or precepts about sleeping outdoors,
  nomadic or tribal ideoligions) and build on it rather than duplicating it.
- Also, they should LIKE eating around a fire, and DISLIKE eating around a table. And sleeping outside?
- ~~The cart and backpack don't see to be able to be placed in a stockpile zone. Like there is no category for them or something.~~ Fixed in 0.3.1 (they had no item category).
- What about art? Can we turn the crafting spot into an art station, for producing "native art" that has the same positive properties as regular art but is meant to be carried?
- **Recreation?** Nomads don't need recreation!
- **Food** is a real problem - Pemmecian must be veggie and meat, but "meals" can be only one or the other. This is just a restatement of the first goal!
- Carrying items - maybe one of the stockpiles can be the stuff that the tride carries around, which defaults when you create the caravan? It's annoying to pick the stuff that goes into the Caravan.
- Map tracking - keep track of where you've been on the map?
- Extra button "drop all" to make it easier when you arrive?
- Some way to ignore alerts for your former camp? Or original colony?
- "Caravan detected" messages are annoying...they just come get me?
- Need the tree lovers to get the outside buff gone...but you gotta cut trees to survive! 

## Open questions

- Should a cart slow its puller on the map? (Commented-out `MoveSpeed` offset in the cart Def.)
- License for the repo, if others will use or build on it.
