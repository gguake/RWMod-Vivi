using RimWorld;
using Verse;

namespace VVRace
{
    public class CompUseEffect_DecodeAmberCore : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p) => ViviEndingQuest.Current?.Ruins.CanDecodeCore(p) ?? false;

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            ViviEndingQuest.Current?.Ruins.DecodeCore(usedBy, parent);
        }
    }
}
