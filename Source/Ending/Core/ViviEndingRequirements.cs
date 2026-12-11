using RimWorld;
using System.Linq;
using System.Text;
using Verse.AI.Group;
using Verse;

namespace VVRace
{
    public static class ViviEndingRequirements
    {
        private static bool _hasAttendanceCache;
        private static int _attendanceCacheKey;
        private static int _attendanceCacheCount;

        public static void ClearAttendanceCache()
        {
            _hasAttendanceCache = false;
            _attendanceCacheKey = 0;
            _attendanceCacheCount = 0;
        }

        public static int CountPlayerVivi(Pawn exclude = null)
        {
            var count = 0;
            var pawns = PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_OfPlayerFaction;
            for (int i = 0; i < pawns.Count; ++i)
            {
                if (pawns[i] != exclude && pawns[i].IsVivi())
                {
                    ++count;
                }
            }

            return count;
        }

        public static bool CanAttendFullBloom(Pawn pawn) => CanAttendFullBloom(pawn, TargetInfo.Invalid);

        public static bool CanAttendFullBloom(Pawn pawn, TargetInfo target)
        {
            if (pawn == null || !pawn.Spawned || !pawn.IsVivi() || pawn.IsPrisoner || pawn.IsSubhuman
                || pawn.InMentalState || pawn.DevelopmentalStage.Baby() || pawn.GetLord() != null)
            {
                return false;
            }

            var ritual = FindGrandAttunementRitual();
            if (ritual != null && target.IsValid)
            {
                if (!EverflowerRitualDialogUtility.PawnFilter(ritual, target, null)(pawn, true, false))
                {
                    return false;
                }

                return RitualRoleAssignments.PawnNotAssignableReason(pawn, null, ritual, null, target, out _) == null;
            }

            if (!GatheringsUtility.ShouldPawnKeepAttendingRitual(pawn, null)) { return false; }

            if (target.IsValid && target.Map != null && !pawn.SafeTemperatureRange().Includes(target.Cell.GetTemperature(target.Map)))
            {
                return false;
            }

            return true;
        }

        public static int CountAttendableVivi(Map map, Pawn exclude = null)
        {
            if (map == null) { return 0; }
            var count = 0;
            foreach (var pawn in map.mapPawns.FreeColonistsAndPrisonersSpawned)
            {
                if (pawn != exclude && CanAttendFullBloom(pawn)) { ++count; }
            }
            return count;
        }

        public static int CountAttendableVivi(ArcanePlant_Everflower flower)
        {
            if (flower == null || !flower.Spawned || flower.Map == null) { return 0; }
            return CountAttendableViviForTarget(flower.Map, flower, flower);
        }

        public static Pawn ResonatorOnMap(ArcanePlant_Everflower flower, Map map) =>
            flower?.EverflowerComp?.LinkedPawns?.FirstOrDefault(p => p != null && p.Spawned && p.Map == map);

        private static int CountAttendableViviForTarget(Map map, Thing targetThing, ArcanePlant_Everflower flower)
        {
            if (map == null) { return 0; }

            var key = AttendanceFingerprint(map, targetThing, flower);
            if (_hasAttendanceCache && _attendanceCacheKey == key)
            {
                return _attendanceCacheCount;
            }

            int count;
            var ritual = FindGrandAttunementRitual();
            if (ritual != null && targetThing != null && targetThing.Spawned && targetThing.Map == map)
            {
                var target = new TargetInfo(targetThing);
                var filter = EverflowerRitualDialogUtility.PawnFilter(ritual, target, null);
                var assignments = Dialog_BeginRitual.CreateRitualRoleAssignments(
                    ritual,
                    target,
                    map,
                    filter,
                    null,
                    null,
                    null);
                assignments.FillPawns(filter, target);
                count = RitualOutcomeEffectWorker_GrandAttunement.CountViviParticipants(assignments);
            }
            else
            {
                var target = targetThing != null && targetThing.Spawned ? new TargetInfo(targetThing) : TargetInfo.Invalid;
                var exclude = ResonatorOnMap(flower, map);
                count = 0;
                foreach (var pawn in map.mapPawns.FreeColonistsAndPrisonersSpawned)
                {
                    if (pawn != exclude && CanAttendFullBloom(pawn, target)) { ++count; }
                }
            }

            _hasAttendanceCache = true;
            _attendanceCacheKey = key;
            _attendanceCacheCount = count;
            return count;
        }

        private static int AttendanceFingerprint(Map map, Thing targetThing, ArcanePlant_Everflower flower)
        {
            var tickBucket = Find.TickManager != null ? Find.TickManager.TicksGame / 60 : 0;
            var key = Gen.HashCombineInt(map.uniqueID, tickBucket);
            key = Gen.HashCombineInt(key, targetThing?.thingIDNumber ?? -1);
            key = Gen.HashCombineInt(key, flower?.thingIDNumber ?? -1);

            if (targetThing != null && targetThing.Spawned && targetThing.Map == map)
            {
                key = Gen.HashCombineInt(key, targetThing.Position.GetHashCode());
                key = Gen.HashCombineInt(key, Mathf.RoundToInt(targetThing.Position.GetTemperature(map) * 2f));
            }

            if (flower?.EverflowerComp != null)
            {
                var comp = flower.EverflowerComp;
                key = Gen.HashCombineInt(key, comp.AttunementLevel);
                key = Gen.HashCombineInt(key, comp.IsEnshrined ? 1 : 0);
                foreach (var linked in comp.LinkedPawns)
                {
                    key = Gen.HashCombineInt(key, linked?.thingIDNumber ?? -1);
                }
            }

            var pawns = map.mapPawns.FreeColonistsAndPrisonersSpawned;
            key = Gen.HashCombineInt(key, pawns.Count);
            for (int i = 0; i < pawns.Count; ++i)
            {
                var p = pawns[i];
                if (p == null) { continue; }
                var flags = (p.Downed ? 1 : 0)
                    | (p.InMentalState ? 2 : 0)
                    | (p.Drafted ? 4 : 0)
                    | (p.IsPrisoner ? 8 : 0)
                    | (p.IsSlave ? 16 : 0)
                    | (p.IsSubhuman ? 32 : 0)
                    | (p.GetLord() != null ? 64 : 0)
                    | ((int)p.DevelopmentalStage << 7);
                key = Gen.HashCombineInt(key, p.thingIDNumber);
                key = Gen.HashCombineInt(key, flags);
            }

            return key;
        }

        private static Precept_Ritual FindGrandAttunementRitual()
        {
            var def = VVPreceptDefOf.VV_GrandAttunement;
            if (def == null) { return null; }

            var found = FindRitualInIdeo(Faction.OfPlayer?.ideos?.PrimaryIdeo, def);
            if (found != null) { return found; }

            var ideos = Find.IdeoManager?.IdeosListForReading;
            if (ideos != null)
            {
                for (int i = 0; i < ideos.Count; ++i)
                {
                    found = FindRitualInIdeo(ideos[i], def);
                    if (found != null) { return found; }
                }
            }

            return null;
        }

        private static Precept_Ritual FindRitualInIdeo(Ideo ideo, PreceptDef def)
        {
            var precepts = ideo?.PreceptsListForReading;
            if (precepts == null) { return null; }

            for (int i = 0; i < precepts.Count; ++i)
            {
                if (precepts[i] is Precept_Ritual ritual && ritual.def == def)
                {
                    return ritual;
                }
            }

            return null;
        }

        public static string ResonanceStepsText(ViviEndingQuest ending)
        {
            var sb = new StringBuilder();
            AppendPlainLine(sb, LocalizeString_Etc.VV_Quest_EndingStepEchoRitual.Translate().Resolve());
            AppendPlainLine(sb, LocalizeString_Etc.VV_Quest_EndingStepEchoReading.Translate().Resolve());
            return sb.ToString();
        }

        internal static (bool altar, bool enshrined, int attendeeCount) AltarProgress()
        {
            var flower = ViviEndingUtility.FindEndingCandidate();
            var altar = ViviEndingUtility.AltarOf(flower);
            if (altar == null)
            {
                foreach (var otherMap in Find.Maps)
                {
                    altar = Building_EverflowerAltar.FindOnMap(otherMap);
                    if (altar != null) { break; }
                }
            }

            flower = altar?.EnshrinedEverflower ?? flower;
            var map = altar?.Map ?? flower?.Map;
            var targetThing = (Thing)flower ?? altar;
            bool enshrined = flower?.EverflowerComp.IsEnshrined == true && flower.AttunementLevel >= Building_EverflowerAltar.RequiredAttunementLevel;
            return (altar != null, enshrined, CountAttendableViviForTarget(map, targetThing, flower));
        }

        public static string AltarStepsText() => AltarStepsText(AltarProgress());

        internal static string AltarStepsText((bool altar, bool enshrined, int attendeeCount) progress)
        {
            var sb = new StringBuilder();
            AppendLine(sb, progress.altar, LocalizeString_Etc.VV_Quest_EndingStepAltar.Translate().Resolve());
            AppendLine(sb, progress.enshrined, LocalizeString_Etc.VV_Quest_EndingStepEnshrine.Translate(Building_EverflowerAltar.RequiredAttunementLevel).Resolve());
            var need = RitualOutcomeEffectWorker_GrandAttunement.MinViviParticipants;
            AppendLine(sb, progress.attendeeCount >= need, LocalizeString_Etc.VV_Quest_EndingStepAttendees.Translate(progress.attendeeCount, need).Resolve());
            sb.Append("\n\n").Append(LocalizeString_Etc.VV_Quest_EndingStageAltarWarning.Translate().Resolve());
            return sb.ToString();
        }

        private static void AppendPlainLine(StringBuilder sb, string text)
        {
            sb.AppendLine();
            sb.Append("  - ");
            sb.Append(text);
        }

        private static void AppendLine(StringBuilder sb, bool met, string text)
        {
            sb.AppendLine();
            sb.Append("  - ");
            sb.Append(text.Colorize(met ? ColorLibrary.LightGreen : ColorLibrary.RedReadable));
        }
    }
}
