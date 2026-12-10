using RimWorld;
using System.Collections.Generic;
using Verse;

namespace VVRace
{
    public class CompUsable_AmberCore : CompUsable
    {
        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn myPawn)
        {
            if (ViviEndingQuest.Current?.Ruins.AwaitingDecode != true) { yield break; }
            foreach (var option in base.CompFloatMenuOptions(myPawn))
            {
                yield return option;
            }
        }
    }
}
