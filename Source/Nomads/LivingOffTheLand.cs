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
    //   - Butchering: more meat and leather (butchery efficiency stat x factor, via a StatPart).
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
    // Butchering: a StatPart on the "butchery efficiency" stat.
    //
    // How vanilla butchers (decompiled 1.7): Corpse.ButcherProducts(butcher, efficiency)
    // hands off to Pawn.ButcherProducts(butcher, efficiency), which makes
    //     meat    = RoundRandom(MeatAmount    * efficiency)
    //     leather = RoundRandom(LeatherAmount * efficiency)
    // where efficiency is the butcher's ButcheryFleshEfficiency stat.
    //
    // v0.4.0 used a Harmony prefix on Pawn.ButcherProducts to raise `efficiency`.
    // In-game it had no effect (guinea pig: 18 meat / 9 leather, vanilla numbers).
    // Likely cause: that method is a tiny `yield` stub, and modern .NET (which 1.7
    // runs on) can inline tiny methods into their callers, where a Harmony patch
    // never runs.
    //
    // A StatPart avoids the question: RimWorld itself applies every StatPart listed
    // on a StatDef whenever it calculates that stat. Patches/Nomads_Ideology.xml adds
    // this one to ButcheryFleshEfficiency. It multiplies the value for followers of
    // the precept, and ExplanationPart() shows a line in the stat's tooltip, so you
    // can see it's active on the pawn's info card before butchering anything.
    // ------------------------------------------------------------------
    public class StatPart_LivingOffTheLand : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            Pawn pawn = req.Thing as Pawn;
            if (!LivingOffTheLand.Follows(pawn))
            {
                return;
            }
            val *= LivingOffTheLand.settings.butcherYieldFactor;
        }

        public override string ExplanationPart(StatRequest req)
        {
            Pawn pawn = req.Thing as Pawn;
            if (!LivingOffTheLand.Follows(pawn))
            {
                return null;
            }
            return "Living off the land: x" + LivingOffTheLand.settings.butcherYieldFactor.ToString("0.##");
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
