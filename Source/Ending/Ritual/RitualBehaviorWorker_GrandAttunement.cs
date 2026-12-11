using RimWorld;
using UnityEngine;
using Verse;

namespace VVRace
{
    public class RitualBehaviorWorker_GrandAttunement : RitualBehaviorWorker_GeneralEverflowerRitual
    {
        private const int AssimilationStageIndex = 1;
        private const string ResonatorRoleId = "resonator";
        private const int PreAssimilationStreamInterval = 12;
        private const int AssimilationStreamInterval = 6;

        public RitualBehaviorWorker_GrandAttunement() { }
        public RitualBehaviorWorker_GrandAttunement(RitualBehaviorDef def) : base(def) { }

        public override bool PawnCanFillRole(Pawn pawn, RitualRole role, out string reason, TargetInfo ritualTarget)
        {
            if (!base.PawnCanFillRole(pawn, role, out reason, ritualTarget)) { return false; }

            if (role == null && (pawn == null || !pawn.IsVivi()))
            {
                reason = LocalizeString_Etc.VV_FailReason_NotVivi.Translate();
                return false;
            }

            return true;
        }

        public override void Tick(LordJob_Ritual ritual)
        {
            base.Tick(ritual);

            EmitParticipantManaStream(ritual);

            if (ritual.StageIndex < AssimilationStageIndex) { return; }

            var resonator = ritual.PawnWithRole(ResonatorRoleId);
            if (resonator == null || !resonator.Spawned || resonator.Dead || resonator.Downed) { return; }
            if (Hediff_EverflowerAssimilation.IsAssimilated(resonator)) { return; }

            ViviEndingQuest.Current?.BeginAssimilation(resonator, ritual.selectedTarget.Thing as ArcanePlant_Everflower);
        }

        // 참석한 비비들과 영원꽃 사이에 황금빛 마나가 오가는 연출(공명자 홀로 떠안지 않고 함께 파동을 나누어 받음).
        private static void EmitParticipantManaStream(LordJob_Ritual ritual)
        {
            var interval = ritual.StageIndex >= AssimilationStageIndex ? AssimilationStreamInterval : PreAssimilationStreamInterval;
            if (Find.TickManager.TicksGame % interval != 0) { return; }

            var moteDef = VVFleckDefOf.VV_Fleck_AssimilationMote;
            if (moteDef == null || Find.CameraDriver == null) { return; }

            var flower = ritual.selectedTarget.Thing as ArcanePlant_Everflower;
            if (flower == null || !flower.Spawned) { return; }

            var map = flower.Map;
            var bud = flower.DrawPos + flower.EverflowerComp.RitualEffecterOffset;
            if (!bud.ShouldSpawnMotesAt(map, drawOffscreen: false)) { return; }

            var spectators = ritual.assignments?.SpectatorsForReading;
            if (spectators == null || spectators.Count == 0) { return; }

            var pulses = ritual.StageIndex >= AssimilationStageIndex ? 2 : 1;
            for (int p = 0; p < pulses; ++p)
            {
                Pawn chosen = null;
                var eligible = 0;
                for (int i = 0; i < spectators.Count; ++i)
                {
                    var candidate = spectators[i];
                    if (candidate == null || !candidate.Spawned || candidate.Map != map || candidate.Dead || candidate.Downed
                        || !candidate.IsVivi() || !ritual.IsParticipating(candidate))
                    {
                        continue;
                    }

                    if (Rand.Range(0, ++eligible) == 0)
                    {
                        chosen = candidate;
                    }
                }

                if (chosen == null) { return; }

                var pawnPos = chosen.DrawPos + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, 0.35f);
                var fromFlower = Rand.Bool;
                var from = fromFlower ? bud : pawnPos;
                var to = fromFlower ? pawnPos : bud;
                ManifestationRenderer.ThrowConverging(map, moteDef, from, to, Rand.Range(1.05f, 1.15f), Rand.Range(0.32f, 0.52f), null, alignToVelocity: false);
            }
        }
    }
}
