# Changelog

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
