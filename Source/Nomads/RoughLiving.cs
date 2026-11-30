using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Nomads
{
    // ==================================================================
    // ROUGH LIVING ADDITIONS (Ideology)
    //
    // Two changes for followers of an ideoligion with the vanilla Rough
    // Living precept:
    //   1. "Disturbed sleep" no longer affects them.
    //   2. Eating within a few tiles of a lit fire gives "ate by the fire".
    //
    // Finding the precept: we don't hardcode Rough Living's defName.
    // Instead we look for the precept that vanilla already uses to cancel
    // a known set of thoughts ("ate without table", "slept on ground"):
    // each ThoughtDef has a nullifyingPrecepts list, and the precept that
    // appears in all of them is Rough Living. Its defName is printed to the
    // log at startup. If detection ever fails, set the defName by hand in
    // the RoughLivingSettings block of Defs/Ideology/Nomads_Ideology.xml.
    // ==================================================================

    // Settings, read from the modExtensions block on Nomads_AteByTheFire.
    public class RoughLivingSettings : DefModExtension
    {
        // Distance in tiles from the eater to a fire.
        public float fireRadius = 5f;

        // Buildings that count as "a fire". Names that don't exist (e.g. from
        // a mod you don't have) are skipped.
        public List<string> fireDefNames = new List<string>();

        // Explicit Rough Living precept defName(s). Leave empty to auto-detect.
        public List<string> preceptDefNames = new List<string>();

        // Thoughts that Rough Living cancels in vanilla; used for auto-detection.
        public List<string> detectFromThoughts = new List<string>();

        // Extra thoughts that Rough Living should also cancel (disturbed sleep).
        public List<string> alsoCancelThoughts = new List<string>();

        // If true, followers carry their food to a lit fire to eat (see
        // Toils_Ingest_TryFindChairOrSpot_Patch below) instead of to a table.
        public bool walkToFire = true;
    }

    public static class RoughLiving
    {
        public static ThoughtDef ateByTheFire;
        public static RoughLivingSettings settings;
        public static List<PreceptDef> precepts = new List<PreceptDef>();
        public static List<ThingDef> fireDefs = new List<ThingDef>();

        // Called once from NomadsStartup, after all Defs are loaded.
        public static void Initialize()
        {
            // Our thought only loads when Ideology is active (MayRequire in XML).
            ateByTheFire = DefDatabase<ThoughtDef>.GetNamedSilentFail("Nomads_AteByTheFire");
            if (ateByTheFire == null)
            {
                Log.Message("[Nomads] Ideology not active: Rough Living additions skipped.");
                return;
            }
            settings = ateByTheFire.GetModExtension<RoughLivingSettings>();

            // --- Which buildings count as a fire ---
            foreach (string defName in settings.fireDefNames)
            {
                ThingDef fireDef = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
                if (fireDef != null)
                {
                    fireDefs.Add(fireDef);
                }
            }

            // --- Find the Rough Living precept ---
            // (a) Explicit names from XML, if given.
            foreach (string defName in settings.preceptDefNames)
            {
                PreceptDef precept = DefDatabase<PreceptDef>.GetNamedSilentFail(defName);
                if (precept != null)
                {
                    precepts.Add(precept);
                }
                else
                {
                    Log.Warning("[Nomads] Rough Living precept '" + defName + "' (from XML) not found.");
                }
            }

            // (b) Otherwise, the precept(s) that cancel every one of the detection thoughts.
            if (precepts.Count == 0)
            {
                List<PreceptDef> candidates = null;
                foreach (string thoughtName in settings.detectFromThoughts)
                {
                    ThoughtDef thought = DefDatabase<ThoughtDef>.GetNamedSilentFail(thoughtName);
                    if (thought == null)
                    {
                        Log.Warning("[Nomads] Detection thought '" + thoughtName + "' not found; ignoring it.");
                        continue;
                    }

                    List<PreceptDef> cancelledBy = thought.nullifyingPrecepts ?? new List<PreceptDef>();
                    if (candidates == null)
                    {
                        candidates = new List<PreceptDef>(cancelledBy);
                    }
                    else
                    {
                        candidates.RemoveAll(p => !cancelledBy.Contains(p));
                    }
                }
                if (candidates != null)
                {
                    precepts.AddRange(candidates);
                }
            }

            if (precepts.Count == 0)
            {
                Log.Warning("[Nomads] Could not find the Rough Living precept, so its Nomads additions are off. "
                    + "Find its defName (search for 'Rough' in RimWorld/Data/Ideology/Defs) and add it to "
                    + "<preceptDefNames> in Nomads_Ideology.xml.");
                return;
            }

            // --- Also cancel extra thoughts (disturbed sleep) ---
            foreach (string thoughtName in settings.alsoCancelThoughts)
            {
                ThoughtDef thought = DefDatabase<ThoughtDef>.GetNamedSilentFail(thoughtName);
                if (thought == null)
                {
                    Log.Warning("[Nomads] Thought '" + thoughtName + "' not found, so Rough Living can't cancel it.");
                    continue;
                }
                if (thought.nullifyingPrecepts == null)
                {
                    thought.nullifyingPrecepts = new List<PreceptDef>();
                }
                foreach (PreceptDef precept in precepts)
                {
                    if (!thought.nullifyingPrecepts.Contains(precept))
                    {
                        thought.nullifyingPrecepts.Add(precept);
                    }
                }
            }

            // --- Tell players in-game: extend the precept's own description ---
            foreach (PreceptDef precept in precepts)
            {
                precept.description += "\n\n(Nomads) Also: no 'disturbed sleep' penalty, and a mood bonus for "
                    + "eating within " + settings.fireRadius.ToString("0") + " tiles of a lit campfire.";
                Log.Message("[Nomads] Rough Living additions applied to precept '" + precept.defName + "'.");
            }
        }

        public static bool Follows(Pawn pawn)
        {
            if (pawn == null || pawn.Ideo == null)
            {
                return false;
            }
            foreach (PreceptDef precept in precepts)
            {
                if (pawn.Ideo.HasPrecept(precept))
                {
                    return true;
                }
            }
            return false;
        }

        // A fire counts if it's within range and, if it burns fuel, currently has fuel.
        public static bool NearLitFire(Pawn pawn)
        {
            foreach (ThingDef fireDef in fireDefs)
            {
                foreach (Thing fire in pawn.Map.listerThings.ThingsOfDef(fireDef))
                {
                    if (!pawn.Position.InHorDistOf(fire.Position, settings.fireRadius))
                    {
                        continue;
                    }
                    CompRefuelable fuel = fire.TryGetComp<CompRefuelable>();
                    if (fuel != null && !fuel.HasFuel)
                    {
                        continue;
                    }
                    return true;
                }
            }
            return false;
        }
    }

    // ------------------------------------------------------------------
    // Thing.Ingested(Pawn ingester, float nutritionWanted) runs when a pawn
    // finishes eating something. Afterwards: if it was food (not a drug),
    // the eater follows Rough Living, and a lit fire is close by, they get
    // the "ate by the fire" memory.
    // ------------------------------------------------------------------
    [HarmonyPatch(typeof(Thing), nameof(Thing.Ingested))]
    public static class Thing_Ingested_Patch
    {
        public static void Postfix(Thing __instance, Pawn __0)
        {
            Pawn eater = __0;

            if (RoughLiving.ateByTheFire == null || RoughLiving.precepts.Count == 0)
            {
                return;
            }
            if (eater == null || !eater.Spawned || eater.needs == null || eater.needs.mood == null)
            {
                return;
            }
            if (!__instance.def.IsNutritionGivingIngestible || __instance.def.IsDrug)
            {
                return;
            }
            if (!RoughLiving.Follows(eater))
            {
                return;
            }
            if (!RoughLiving.NearLitFire(eater))
            {
                return;
            }

            eater.needs.mood.thoughts.memories.TryGainMemory(RoughLiving.ateByTheFire);
        }
    }

    // ------------------------------------------------------------------
    // Walking to the fire to eat.
    //
    // How vanilla picks where to eat (RimWorld.Toils_Ingest, 1.7):
    //   CarryIngestibleToChewSpot builds the "carry food to an eating spot"
    //   step. When that step starts it calls
    //       Toils_Ingest.TryFindChairOrSpot(Pawn pawn, Thing ingestible, out IntVec3 cell)
    //   which looks for a free chair next to a table within the food's
    //   chairSearchRadius, or else a spot to eat standing up. The caller then
    //   reserves that cell and starts walking there.
    //
    // Our PREFIX runs first. For a Rough Living follower carrying real food,
    // if a lit fire is within the same distance they'd walk to a table, we
    // hand back a cell within fireRadius of that fire and skip the original
    // (return false). Vanilla's caller still does the reserving and pathing,
    // exactly as it would for a table chair. In every other case we return
    // true and vanilla runs unchanged.
    //
    // Cell choice, nearest the fire first:
    //   1. a free chair (camp chair, stool...) within fireRadius of the fire,
    //      checked with the same rules vanilla uses for chairs, minus "next to a table";
    //   2. otherwise a free cell to stand and eat.
    // ------------------------------------------------------------------
    [HarmonyPatch(typeof(Toils_Ingest), nameof(Toils_Ingest.TryFindChairOrSpot))]
    public static class Toils_Ingest_TryFindChairOrSpot_Patch
    {
        public static bool Prefix(Pawn __0, Thing __1, ref IntVec3 __2, ref bool __result)
        {
            Pawn pawn = __0;
            Thing food = __1;

            if (RoughLiving.ateByTheFire == null || RoughLiving.precepts.Count == 0 || !RoughLiving.settings.walkToFire)
            {
                return true;
            }
            if (pawn == null || pawn.Map == null || food == null || food.def == null || food.def.ingestible == null)
            {
                return true;
            }
            // Same food rule as the mood bonus: real food, not drugs.
            if (!food.def.IsNutritionGivingIngestible || food.def.IsDrug)
            {
                return true;
            }
            // chairSearchRadius is how far vanilla would walk to find a table for
            // this food; 0 means "don't look for a seat at all". We use it as the
            // maximum distance to a fire.
            float searchRadius = food.def.ingestible.chairSearchRadius;
            if (searchRadius <= 0f)
            {
                return true;
            }
            if (!RoughLiving.Follows(pawn))
            {
                return true;
            }

            Thing fire = FindNearestLitFire(pawn, searchRadius);
            if (fire == null)
            {
                return true;
            }

            IntVec3 cell;
            if (TryFindCellNearFire(pawn, fire, out cell))
            {
                __2 = cell;
                __result = true;
                return false; // skip vanilla's table search
            }
            return true; // fire is crowded or unreachable: eat the normal way
        }

        private static Thing FindNearestLitFire(Pawn pawn, float searchRadius)
        {
            Thing best = null;
            float bestDistSquared = float.MaxValue;
            foreach (ThingDef fireDef in RoughLiving.fireDefs)
            {
                foreach (Thing fire in pawn.Map.listerThings.ThingsOfDef(fireDef))
                {
                    if (!pawn.Position.InHorDistOf(fire.Position, searchRadius))
                    {
                        continue;
                    }
                    CompRefuelable fuel = fire.TryGetComp<CompRefuelable>();
                    if (fuel != null && !fuel.HasFuel)
                    {
                        continue;
                    }
                    if (pawn.IsColonist && fire.Position.Fogged(fire.Map))
                    {
                        continue;
                    }
                    float distSquared = (pawn.Position - fire.Position).LengthHorizontalSquared;
                    if (distSquared < bestDistSquared)
                    {
                        best = fire;
                        bestDistSquared = distSquared;
                    }
                }
            }
            return best;
        }

        private static bool TryFindCellNearFire(Pawn pawn, Thing fire, out IntVec3 result)
        {
            Map map = pawn.Map;
            float radius = RoughLiving.settings.fireRadius;

            // RadialCellsAround yields cells in order of distance from the fire.
            // Pass 1: a free chair.
            foreach (IntVec3 c in GenRadial.RadialCellsAround(fire.Position, radius, false))
            {
                if (!c.InBounds(map))
                {
                    continue;
                }
                foreach (Thing thing in c.GetThingList(map))
                {
                    if (thing.def.building == null || !thing.def.building.isSittable)
                    {
                        continue;
                    }
                    if (ChairUsable(pawn, thing) && GoodCell(pawn, c))
                    {
                        result = c;
                        return true;
                    }
                }
            }

            // Pass 2: a free cell to stand and eat (skipping chair cells, handled above).
            foreach (IntVec3 c in GenRadial.RadialCellsAround(fire.Position, radius, false))
            {
                if (!c.InBounds(map) || !c.Standable(map))
                {
                    continue;
                }
                bool hasChair = false;
                foreach (Thing thing in c.GetThingList(map))
                {
                    if (thing.def.building != null && thing.def.building.isSittable)
                    {
                        hasChair = true;
                        break;
                    }
                }
                if (hasChair)
                {
                    continue;
                }
                if (GoodCell(pawn, c))
                {
                    result = c;
                    return true;
                }
            }

            result = IntVec3.Invalid;
            return false;
        }

        // Vanilla's chair rules (BaseChairValidator in Toils_Ingest), minus
        // "must be next to a table".
        private static bool ChairUsable(Pawn pawn, Thing chair)
        {
            if (chair.Faction != pawn.Faction && pawn.Faction != null && pawn.Faction.IsPlayer)
            {
                return false;
            }
            if (chair.IsForbidden(pawn))
            {
                return false;
            }
            if (!pawn.CanReserve(chair))
            {
                return false;
            }
            if (!chair.IsSociallyProper(pawn))
            {
                return false;
            }
            if (chair.IsBurning())
            {
                return false;
            }
            if (chair.HostileTo(pawn))
            {
                return false;
            }
            return true;
        }

        // A cell the pawn can actually claim and walk to safely.
        private static bool GoodCell(Pawn pawn, IntVec3 c)
        {
            Map map = pawn.Map;
            if (c.IsForbidden(pawn))
            {
                return false;
            }
            if (pawn.IsColonist && c.Fogged(map))
            {
                return false;
            }
            if (c.GetDangerFor(pawn, map) != Danger.None)
            {
                return false;
            }
            if (!pawn.CanReserveSittableOrSpot(c))
            {
                return false;
            }
            if (!pawn.CanReach(c, PathEndMode.OnCell, Danger.Some))
            {
                return false;
            }
            return true;
        }
    }
}
