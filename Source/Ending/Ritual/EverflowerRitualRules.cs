using HarmonyLib;
using RimWorld;
using System.Reflection;
using Verse;

namespace VVRace
{
    public static class EverflowerRitualRules
    {
        private static readonly FieldInfo RitualTargetField = AccessTools.Field(typeof(RitualRoleAssignments), "ritualTarget");

        public static bool IsEchoEligible(PreceptDef def) =>
            def == VVPreceptDefOf.VV_Attunement || def == VVPreceptDefOf.VV_ChangeWeatherRitual
            || def == VVPreceptDefOf.VV_Fairyfication || def == VVPreceptDefOf.VV_Defairyfication;

        public static string GetProbeWarning()
        {
            var ending = ViviEndingQuest.Current;
            if (ending?.Stage != ViviEndingStage.Resonance || ending.Ruins.RevealPending) { return null; }

            if (Find.Storyteller?.difficulty?.allowBigThreats == false)
            {
                return LocalizeString_Etc.VV_Ritual_EchoProbePeaceful.Translate().Resolve();
            }

            return LocalizeString_Etc.VV_Ritual_EchoProbeWarning.Translate().Resolve().Colorize(ColorLibrary.RedReadable);
        }

        public static string GetEchoExplanation(Precept_Ritual ritual, RitualRoleAssignments assignments = null)
        {
            var ending = ViviEndingQuest.Current;
            if (ritual == null || ending?.Stage != ViviEndingStage.Resonance || ending.Ruins.RevealPending) { return null; }

            var flower = assignments != null && RitualTargetField?.GetValue(assignments) is TargetInfo target
                ? target.Thing as ArcanePlant_Everflower
                : null;
            if (flower != null && !ending.Ruins.CanFlowerAdvanceEcho(flower)) { return null; }

            if (ritual.def == VVPreceptDefOf.VV_Manawave) { return GetProbeWarning(); }
            if (ritual.def == VVPreceptDefOf.VV_Requiem) { return LocalizeString_Etc.VV_Ritual_EchoRequiemExcluded.Translate(); }

            return IsEchoEligible(ritual.def) ? LocalizeString_Etc.VV_Ritual_EchoHint
                .Translate(ending.Ruins.EchoSteps, ViviAncientRuins.RequiredEchoSteps).Resolve() : null;
        }

        public static bool IsBlockedByEnding(ArcanePlant_Everflower everflower)
        {
            var quest = ViviEndingQuest.Current;
            return everflower != null && quest != null && quest.IsEndingActive && quest.IsAnchor(everflower);
        }

        public static bool IsEndingRitual(Precept_Ritual ritual)
        {
            return ritual != null && (ritual.def == VVPreceptDefOf.VV_GrandAttunement || ritual.def == VVPreceptDefOf.VV_QueensCoronation);
        }

        public static bool IsAttunementAllowedDuringEnding(Precept_Ritual ritual)
        {
            return ritual != null && ritual.def == VVPreceptDefOf.VV_Attunement
                && (ViviEndingQuest.Current?.IsAwaitingCoronation ?? false);
        }

        private static bool IsAllowedDuringEnding(Precept_Ritual ritual)
        {
            return IsEndingRitual(ritual) || IsAttunementAllowedDuringEnding(ritual);
        }

        public static string GetBlockReason(ArcanePlant_Everflower everflower, Precept_Ritual ritual)
        {
            if (everflower == null) { return null; }

            if (IsBlockedByEnding(everflower) && !IsAllowedDuringEnding(ritual))
            {
                return LocalizeString_Etc.VV_FailReason_EndingInProgress.Translate();
            }

            if (ritual?.def == VVPreceptDefOf.VV_ChangeWeatherRitual && GoldenBloomUtility.IsHeldByEnding(everflower.MapHeld))
            {
                return LocalizeString_Etc.VV_FailReason_GoldenBloomHoldsWeather.Translate();
            }

            if (ritual != null && ritual.def == VVPreceptDefOf.VV_QueensCoronation
                && GetCoronationBlockReason(everflower) == null) { return null; }

            if (everflower.HasRitualCooldown)
            {
                var cooldownTicksRemaining = everflower.CurRitualCooldownTicks - GenTicks.TicksGame;
                return LocalizeString_Etc.VV_FailReason_RitualCooldown.Translate(cooldownTicksRemaining.ToStringTicksToPeriod());
            }

            return null;
        }

        public static bool CanContinueRitual(ArcanePlant_Everflower everflower, Precept_Ritual ritual)
        {
            return !IsBlockedByEnding(everflower) || IsAllowedDuringEnding(ritual);
        }

        public static string GetEndingStartBlockReason()
        {
            var quest = ViviEndingQuest.Current;
            if (quest == null) { return null; }

            switch (quest.Stage)
            {
                case ViviEndingStage.None:
                case ViviEndingStage.Tales:
                case ViviEndingStage.Resonance:
                case ViviEndingStage.Ruins:
                    return LocalizeString_Etc.VV_FailReason_GrandAttunementLocked.Translate();

                case ViviEndingStage.AltarUnlocked:
                    return null;

                case ViviEndingStage.Completed:
                    return LocalizeString_Etc.VV_FailReason_GrandAttunementCompleted.Translate();

                case ViviEndingStage.Failed:
                    return LocalizeString_Etc.VV_FailReason_GrandAttunementFailed.Translate();

                default:
                    return LocalizeString_Etc.VV_FailReason_GrandAttunementInProgress.Translate();
            }
        }

        public static string GetCoronationBlockReason(ArcanePlant_Everflower everflower)
        {
            var quest = ViviEndingQuest.Current;
            if (quest == null || !quest.IsAnchor(everflower))
            {
                return LocalizeString_Etc.VV_FailReason_CoronationNotAnchor.Translate();
            }

            if (!quest.IsAwaitingCoronation)
            {
                return LocalizeString_Etc.VV_FailReason_CoronationLocked.Translate();
            }

            return null;
        }
    }
}
