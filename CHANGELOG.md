# Changelog

## 0.8.0 — 2026-12-13

- New: **travel chest**, a portable shelf for camps without houses. 2x1, 20 wood, no research,
  4.5 kg. Stores 3 stacks per tile; stored items never deteriorate, even outdoors.

## 0.7.0 — 2026-12-12

- Wanderer meme: new games start with **Pemmican** researched (instead of Tree Connection's
  Tree sowing).
- Wanderer meme: workbenches no longer get the **outdoors** work speed penalty (vanilla x0.8).
  Temperature and other bench penalties are unchanged.

## 0.6.1 — 2026-12-11

- Vanilla's "make patchleather" (any mix of leathers → patchleather, 50:50) can now be done
  at a crafting spot, not just a tailor bench. Patchleather counts as leather, so mismatched
  hides can go into tents and other leather items.

## 0.6.0 — 2026-12-03

- New: **travel totem**, portable art. Wood, stone or leather (25), made at a crafting spot or
  sculptor's table with the Artistic skill. Half a small sculpture's beauty (25 base, scaled by
  quality), work and weight (1.5 kg). Uninstall to carry it; place it at camp to fight
  "unsightly environment".

## 0.5.2 — 2026-12-01

- Fix: Living off the land's butchering bonus didn't work (vanilla yields in testing). It now
  multiplies the butcher's butchery efficiency stat directly, and shows in that stat's tooltip.

## 0.5.1 — 2026-11-29

- Fix: choosing Wanderer now adds Rough Living: Welcomed and Temperature: Tough. In vanilla
  those precepts only allow Tree Connection or Pain is Virtue; an XML patch adds Wanderer
  to their allowed memes (`requiredMemes`).
- Repo: `patches/` renamed to `patch-history/`, so it can't clash with RimWorld's `Patches/`
  folder on case-insensitive systems (Windows, macOS).

## 0.5.0 — 2026-11-29

- New meme **Wanderer** (Ideology, medium impact): requires Rough Living: Welcomed and
  Temperature: Tough, without Tree Connection's tree requirements. Original icon
  (hooded traveler with pack and staff) and its own ideoligion name and story text.

## 0.4.1 — 2026-11-29

- Rough Living followers now carry their food to a nearby lit campfire to eat (preferring a
  free chair within 5 tiles of it), instead of to a table. Toggle: `walkToFire` in
  Nomads_Ideology.xml.
- Repo: pre-commit hook that blocks committing decompiled game code
  (`git config core.hooksPath hooks`).

## 0.4.0 — 2026-11-28

Ideology additions (need the Ideology DLC; switched off without it):
- Rough Living followers no longer get "disturbed sleep".
- Rough Living followers get "ate by the fire" (+3 mood, 1 day) when they eat within
  5 tiles of a lit campfire.
- New precept "Living off the land: Embraced": followers get +50% meat and leather when
  butchering, and +50% from berry bushes and wild healroot when harvesting.

New furniture:
- Camp chair: 23 wood + 10 leather, no research, comfort 0.6, 2.5 kg.

## 0.3.1 — 2026-11-27

**Breaking:** renamed from Nomad Gear to Nomads. New packageId `cduston.nomads`;
item defNames are now `Nomads_Backpack` / `Nomads_HandCart`. Backpacks and carts in
existing saves will disappear. Remove the old `NomadGear` folder from `Mods`.

- Backpack and cart now have an item category, so stockpiles can store them.
- Builds can now deploy straight into the game's `Mods` folder (`ModDeployDir`).

## 0.2.0 — 2026-11-27

- Salted meat: meat-only travel food. Made at a campfire after researching Pemmican;
  0.625 nutrition of raw meat makes 16 pieces. Same nutrition, taste and 70-day shelf
  life as pemmican.

## 0.1.0 — 2026-11-26

First working version, tested on RimWorld 1.7.

- Backpack: 40 fabric or leather, crafting spot or tailor bench, no research. Wearer's mass capacity ×1.5.
- Hand cart: 80 wood logs, crafting spot, no research. Puller (wearer) mass capacity ×5.
- New "pack" apparel slot; a pawn wears a backpack or a cart, not both.
