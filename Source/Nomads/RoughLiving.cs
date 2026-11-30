using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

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
}
