using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace VVRace
{
    // 진행 단계에 맞는 목표 안내를 설명란에 붙인다. 단계 상태는 퀘스트가 아니라 ViviEndingQuest가 가진다.
    public class QuestPart_ViviEndingJourney : QuestPart
    {
        // 퀘스트 탭은 매 프레임 설명을 읽는다. 틱이 흐르거나 진행 상태가 바뀔 때만 다시 만든다(일시정지 중 재계산 방지).
        private string _cachedDescription;
        private int _cachedTick = -1;
        private int _cachedKey;

        private ViviEndingQuest Ending
        {
            get
            {
                var ending = ViviEndingQuest.Current;
                return ending != null && ending.Quest == quest ? ending : null;
            }
        }

        public override string DescriptionPart
        {
            get
            {
                if (quest.State != QuestState.Ongoing) { return null; }

                var ending = Ending;
                if (ending == null) { return null; }

                var now = Find.TickManager.TicksGame;
                var altar = ending.Stage == ViviEndingStage.AltarUnlocked ? ViviEndingRequirements.AltarProgress() : default;
                var key = DescriptionKey(ending, altar);
                if (_cachedDescription == null || now != _cachedTick || key != _cachedKey)
                {
                    _cachedDescription = BuildDescription(ending, altar) ?? string.Empty;
                    _cachedTick = now;
                    _cachedKey = key;
                }

                return _cachedDescription.Length > 0 ? _cachedDescription : null;
            }
        }

        private static int DescriptionKey(ViviEndingQuest ending, (bool altar, bool enshrined, int attendeeCount) progress)
        {
            var ruins = ending.Ruins;
            var flags = (IsFederationHostile() ? 1 : 0) | (ending.IsCoreLost ? 2 : 0)
                | (ruins.ReadingBonusGranted ? 4 : 0) | (ruins.RevealPending ? 8 : 0)
                | (ruins.CoreExtracted ? 16 : 0) | (ruins.CoreDecoded ? 32 : 0)
                | (progress.altar ? 64 : 0) | (progress.enshrined ? 128 : 0)
                | (Find.Storyteller?.difficulty?.allowBigThreats == false ? 256 : 0);
            var key = Gen.HashCombineInt((int)ending.Stage, ending.Tales.Delivered);
            key = Gen.HashCombineInt(key, ruins.Investigated);
            key = Gen.HashCombineInt(key, ruins.EchoSteps);
            key = Gen.HashCombineInt(key, progress.attendeeCount);
            return Gen.HashCombineInt(key, flags);
        }

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                foreach (var target in base.QuestLookTargets)
                {
                    yield return target;
                }

                var ending = Ending;
                if (ending == null) { yield break; }

                var site = ending.Ruins.Site;
                if (site != null && ending.Stage == ViviEndingStage.Ruins && !ending.Ruins.CoreExtracted)
                {
                    yield return site;
                }
            }
        }

        private static string BuildDescription(ViviEndingQuest ending, (bool altar, bool enshrined, int attendeeCount) progress)
        {
            var sb = new StringBuilder();
            var stage = ending.Stage;
            switch (stage)
            {
                case ViviEndingStage.Tales:
                    var talesText = ending.Tales.AllDelivered
                        ? LocalizeString_Etc.VV_Quest_EndingStageInquiry.Translate().Resolve()
                        : LocalizeString_Etc.VV_Quest_EndingStageTales.Translate(ending.Tales.Delivered, ViviEndingTales.VolumeCount).Resolve();
                    sb.Append(talesText);
                    AppendHostility(sb);
                    break;

                case ViviEndingStage.Resonance:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageResonance.Translate(ViviAncientRuins.RequiredAttunementLevel).Resolve());
                    sb.Append(ViviEndingRequirements.ResonanceStepsText(ending));
                    if (ending.Ruins.RevealPending)
                    {
                        sb.Append("\n\n").Append(LocalizeString_Etc.VV_Quest_EndingStageResonancePending.Translate().Resolve());
                    }
                    else if (Find.Storyteller?.difficulty?.allowBigThreats == false)
                    {
                        sb.Append("\n\n").Append(LocalizeString_Etc.VV_Ritual_EchoProbePeaceful.Translate().Resolve());
                    }
                    else
                    {
                        sb.Append("\n\n").Append(LocalizeString_Etc.VV_Quest_EndingStageResonanceProbe.Translate(ViviAncientRuins.RequiredAttunementLevel).Resolve());
                    }
                    break;

                case ViviEndingStage.Ruins:
                    if (ending.Ruins.AwaitingDecode)
                    {
                        sb.Append(LocalizeString_Etc.VV_Quest_EndingStageRuinsDecode.Translate().Resolve());
                        AppendLostCore(sb, ending);
                        break;
                    }
                    var ruinsText = ending.Ruins.Investigated < ViviAncientRuins.EchoCount
                        ? LocalizeString_Etc.VV_Quest_EndingStageRuins.Translate(
                            ViviAncientRuins.RequiredAttunementLevel, ending.Ruins.Investigated, ViviAncientRuins.EchoCount).Resolve()
                        : LocalizeString_Etc.VV_Quest_EndingStageRuinsExtract.Translate().Resolve();
                    sb.Append(ruinsText);
                    break;

                case ViviEndingStage.AltarUnlocked:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageAltar.Translate(Building_EverflowerAltar.RequiredAttunementLevel).Resolve());
                    sb.Append(ViviEndingRequirements.AltarStepsText(progress));
                    AppendLostCore(sb, ending);
                    break;

                case ViviEndingStage.Siege:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageBloom.Translate().Resolve());
                    break;

                case ViviEndingStage.Calm:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageCalm.Translate().Resolve());
                    break;

                case ViviEndingStage.Boss:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageBoss.Translate().Resolve());
                    break;

                case ViviEndingStage.Coronation:
                    sb.Append(LocalizeString_Etc.VV_Quest_EndingStageCoronation.Translate().Resolve());
                    break;

                default:
                    return null;
            }

            return sb.ToString();
        }

        private static void AppendLostCore(StringBuilder sb, ViviEndingQuest ending)
        {
            if (!ending.IsCoreLost) { return; }
            sb.Append("\n\n").Append(LocalizeString_Etc.VV_Quest_EndingStageAltarCoreLost.Translate().Resolve());
            AppendHostility(sb);
        }

        private static bool IsFederationHostile()
        {
            var federation = ViviEndingUtility.FindFederation(requireNonHostile: false);
            return federation != null && federation.HostileTo(Faction.OfPlayer);
        }

        private static void AppendHostility(StringBuilder sb)
        {
            if (!IsFederationHostile()) { return; }

            sb.Append("\n\n").Append(LocalizeString_Etc.VV_Quest_EndingStageHostile.Translate().Resolve().Colorize(ColorLibrary.RedReadable));
        }
    }
}
