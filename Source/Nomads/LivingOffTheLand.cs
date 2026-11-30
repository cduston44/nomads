using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Nomads
{
    // ==================================================================
    // LIVING OFF THE LAND (new Ideology precept)
    //
    // For followers of an ideoligion with "Living off the land: Embraced":
    //   - Butchering: more meat and leather (butcher efficiency x factor).
    //   - Foraging: more yield from listed wild plants (berry bushes,
    //     wild healroot), when the follower is the one harvesting.
    // All numbers and the plant list are in Defs/Ideology/Nomads_Ideology.xml.
    // ==================================================================

    public class LivingOffTheLandSettings : DefModExtension
    {
        public float butcherYieldFactor = 1.5f;
        public float forageYieldFactor = 1.5f;
        public List<string> forageablePlantDefNames = new List<string>();
    }

    public static class LivingOffTheLand
    {
        public static PreceptDef precept;
        public static LivingOffTheLandSettings settings;
        public static HashSet<ThingDef> forageablePlants = new HashSet<ThingDef>();

        public static void Initialize()
        {
            precept = DefDatabase<PreceptDef>.GetNamedSilentFail("Nomads_LivingOffTheLand_Embraced");
            if (precept == null)
            {
                return; // Ideology not active.
            }
            settings = precept.GetModExtension<LivingOffTheLandSettings>();

            foreach (string defName in settings.forageablePlantDefNames)
            {
                ThingDef plantDef = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
                if (plantDef != null)
                {
                    forageablePlants.Add(plantDef);
                }
                else
                {
                    Log.Warning("[Nomads] Living off the land: plant '" + defName + "' not found; skipping it.");
                }
            }
            Log.Message("[Nomads] Living off the land precept loaded (" + forageablePlants.Count + " forageable plants).");
        }

        public static bool Follows(Pawn pawn)
        {
            return precept != null && pawn != null && pawn.Ideo != null && pawn.Ideo.HasPrecept(precept);
        }
    }

    // ------------------------------------------------------------------
    // Butchering. Pawn.ButcherProducts(Pawn butcher, float efficiency) makes
    // the meat and leather from a corpse's inner pawn; both amounts scale with
    // `efficiency` (normally the butcher's butchery efficiency stat).
    // A PREFIX runs before the original and can change its arguments: we
    // multiply efficiency when the butcher follows the precept.
    // Only for flesh creatures, so smelting mechanoids is unaffected.
    // ------------------------------------------------------------------
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.ButcherProducts))]
    public static class Pawn_ButcherProducts_Patch
    {
        public static void Prefix(Pawn __instance, Pawn __0, ref float __1)
        {
            Pawn butcher = __0;

            if (!LivingOffTheLand.Follows(butcher))
            {
                return;
            }
            if (__instance.RaceProps == null || !__instance.RaceProps.IsFlesh)
            {
                return;
            }

            __1 *= LivingOffTheLand.settings.butcherYieldFactor;
        }
    }

    // ------------------------------------------------------------------
    // Foraging. Plant.YieldNow() returns how many items a harvest gives. It
    // doesn't know who is harvesting, so we look for the pawn whose current
    // job targets this plant. If that pawn follows the precept and the plant
    // is on the forageable list, multiply the yield.
    // (YieldNow is also used for UI text; with nobody harvesting, nothing changes.)
    // ------------------------------------------------------------------
    [HarmonyPatch(typeof(Plant), nameof(Plant.YieldNow))]
    public static class Plant_YieldNow_Patch
    {
        public static void Postfix(Plant __instance, ref int __result)
        {
            if (LivingOffTheLand.precept == null || __result <= 0)
            {
                return;
            }
            if (!LivingOffTheLand.forageablePlants.Contains(__instance.def))
            {
                return;
            }
            Map map = __instance.Map;
            if (map == null)
            {
                return;
            }

            Pawn harvester = null;
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (pawn.CurJob != null && pawn.CurJob.targetA.Thing == __instance)
                {
                    harvester = pawn;
                    break;
                }
            }
            if (!LivingOffTheLand.Follows(harvester))
            {
                return;
            }

            // RoundRandom keeps the average exact: 10 * 1.5 = 15; 7 * 1.5 = 10.5 gives 10 or 11.
            __result = GenMath.RoundRandom(__result * LivingOffTheLand.settings.forageYieldFactor);
        }
    }
}
