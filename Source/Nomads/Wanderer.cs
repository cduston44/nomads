using RimWorld;
using Verse;

namespace Nomads
{
    // ==================================================================
    // WANDERER MEME: no outdoors work penalty.
    //
    // Vanilla (decompiled 1.7, RimWorld.StatPart_WorkTableOutdoors): a workbench
    // whose room is "psychologically outdoors" gets x0.8 on its
    // WorkTableWorkSpeedFactor stat (that's the "Outdoors" part of the placement
    // warning). The stat's other parts (unpowered, room role, temperature) are
    // separate StatParts and are untouched here.
    //
    // Our StatPart sits on the same stat (added by Patches/Nomads_Stats.xml) and
    // divides that factor back out for benches whose faction's primary ideoligion
    // has the Wanderer meme. It uses vanilla's own Applies() check, so we always
    // agree with vanilla about what counts as outdoors. The tooltip shows both
    // lines: "Outdoors: x80%" then "Wanderer: x125%", netting to 100%.
    //
    // The penalty belongs to the bench, not the worker, so this goes by the
    // bench's owner (its faction's ideoligion), not by who's working at it.
    // ==================================================================
    public static class Wanderer
    {
        public static MemeDef meme;

        public static void Initialize()
        {
            meme = DefDatabase<MemeDef>.GetNamedSilentFail("Nomads_Wanderer");
            if (meme != null)
            {
                Log.Message("[Nomads] Wanderer meme loaded.");
            }
        }

        // True if the thing belongs to a faction whose primary ideoligion has the Wanderer meme.
        public static bool OwnerIsWanderer(Thing thing)
        {
            if (meme == null || thing == null || thing.Faction == null || thing.Faction.ideos == null)
            {
                return false;
            }
            Ideo ideo = thing.Faction.ideos.PrimaryIdeo;
            return ideo != null && ideo.HasMeme(meme);
        }
    }

    public class StatPart_WandererWorksOutdoors : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (Cancels(req))
            {
                val /= StatPart_WorkTableOutdoors.WorkRateFactor;
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (Cancels(req))
            {
                float factor = 1f / StatPart_WorkTableOutdoors.WorkRateFactor;
                return "Wanderer (no outdoors penalty): x" + factor.ToStringPercent();
            }
            return null;
        }

        // Only where vanilla's outdoors penalty actually applies, and only for Wanderer benches.
        private static bool Cancels(StatRequest req)
        {
            return req.HasThing
                && StatPart_WorkTableOutdoors.Applies(req.Thing)
                && Wanderer.OwnerIsWanderer(req.Thing);
        }
    }
}
