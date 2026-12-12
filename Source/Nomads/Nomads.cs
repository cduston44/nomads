using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Nomads
{
    // ------------------------------------------------------------------
    // 1. The data hook.
    //
    // A DefModExtension is a blob of extra fields you can hang on any Def
    // from XML. In Nomads_Apparel.xml each item carries:
    //
    //   <li Class="Nomads.CarryCapacityMultiplier">
    //     <multiplier>1.5</multiplier>
    //   </li>
    //
    // At load time RimWorld instantiates this class and fills `multiplier`
    // from the XML. Tuning numbers never requires recompiling.
    // ------------------------------------------------------------------
    public class CarryCapacityMultiplier : DefModExtension
    {
        public float multiplier = 1f;
    }

    // ------------------------------------------------------------------
    // 2. The behavior change.
    //
    // Vanilla computes a pawn's carrying mass capacity (the 35 kg number in
    // the Gear tab, and each pawn's contribution to a caravan) in
    // Verse.MassUtility.Capacity(Pawn p, StringBuilder explanation).
    // It's hardcoded as bodySize * 35, so no stat can change it; we
    // need a Harmony postfix: code that runs right after the original
    // method returns, and can overwrite its return value via __result.
    //
    // Argument injection: __0 and __1 mean "the original method's first and
    // second arguments" by position. Using positions instead of the
    // parameter names (p, explanation) means the patch survives if Ludeon
    // ever renames those parameters.
    // ------------------------------------------------------------------
    [HarmonyPatch(typeof(MassUtility), nameof(MassUtility.Capacity))]
    public static class MassUtility_Capacity_Patch
    {
        public static void Postfix(Pawn __0, StringBuilder __1, ref float __result)
        {
            Pawn pawn = __0;
            StringBuilder explanation = __1;

            // Animals and mechs have no apparel tracker. Nothing to do.
            if (pawn == null || pawn.apparel == null)
            {
                return;
            }

            foreach (Apparel worn in pawn.apparel.WornApparel)
            {
                CarryCapacityMultiplier ext = worn.def.GetModExtension<CarryCapacityMultiplier>();
                if (ext == null)
                {
                    continue;
                }

                __result *= ext.multiplier;

                // The explanation builder feeds the hover tooltip on the
                // capacity number, so the bonus shows up in-game.
                if (explanation != null)
                {
                    explanation.AppendLine();
                    explanation.Append("  " + worn.LabelCap + ": x" + ext.multiplier.ToString("0.##"));
                }
            }
        }
    }

    // ------------------------------------------------------------------
    // 3. Startup.
    //
    // [StaticConstructorOnStartup] makes RimWorld run this static
    // constructor once, after all Defs are loaded. That's where we tell
    // Harmony to find every [HarmonyPatch] class in this assembly (all
    // .cs files) and apply it. (Harmony 3 wants the assembly passed
    // explicitly.) Then the Ideology features look up their Defs; both
    // do nothing if Ideology isn't active.
    // ------------------------------------------------------------------
    [StaticConstructorOnStartup]
    public static class NomadsStartup
    {
        static NomadsStartup()
        {
            Harmony harmony = new Harmony("cduston.nomads");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            Log.Message("[Nomads] Carry capacity patch applied.");

            RoughLiving.Initialize();        // RoughLiving.cs
            LivingOffTheLand.Initialize();   // LivingOffTheLand.cs
            Wanderer.Initialize();           // Wanderer.cs
        }
    }
}
