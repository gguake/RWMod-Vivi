using RimWorld;
using UnityEngine;
using Verse;

namespace VVRace
{
    public class ViviEndingAmbience
    {
        private static readonly IntRange AltarPulseIntervalTicks = new IntRange(420, 660);
        private static readonly IntRange TrembleIntervalTicks = new IntRange(75, 115);
        private static readonly IntRange SettledIntervalTicks = new IntRange(120, 180);

        private const float EndingFlashFadeInSeconds = 0.6f;
        private const float EndingFlashHoldSeconds = 0.67f;     // 1배속 40틱에 해당하는 실시간 유지 시간. 일시정지 중에도 흐른다.
        private const float EndingFlashFadeOutSeconds = 3f;

        private static readonly Color EndingFlashColor = new Color(1f, 0.85f, 0.45f, 0.55f);

        private readonly ViviEndingQuest _ending;

        private int _nextAltarPulseTick = -1;
        private int _nextEnshrinedPulseTick = -1;

        private float _fadeBackRealtime = -1f;

        public ViviEndingAmbience(ViviEndingQuest ending)
        {
            _ending = ending;
        }

        public void Tick(int now)
        {
            if (_ending.Stage == ViviEndingStage.AltarUnlocked)
            {
                _nextAltarPulseTick = -1;
                TickEnshrinedAmbience(now);
                return;
            }

            _nextEnshrinedPulseTick = -1;

            if (!_ending.IsEndingActive)
            {
                _nextAltarPulseTick = -1;
                return;
            }

            if (_nextAltarPulseTick < 0)
            {
                _nextAltarPulseTick = now + AltarPulseIntervalTicks.RandomInRange;
                return;
            }

            if (now < _nextAltarPulseTick) { return; }

            _nextAltarPulseTick = now + AltarPulseIntervalTicks.RandomInRange;
            PlayAltarPulse();
        }

        private void TickEnshrinedAmbience(int now)
        {
            if (_nextEnshrinedPulseTick < 0)
            {
                _nextEnshrinedPulseTick = now + TrembleIntervalTicks.RandomInRange;
                return;
            }

            if (now < _nextEnshrinedPulseTick) { return; }

            var map = Find.CurrentMap;
            var flower = Building_EverflowerAltar.FindOnMap(map)?.EnshrinedEverflower;
            if (flower == null || !flower.Spawned || flower.AttunementLevel != Building_EverflowerAltar.RequiredAttunementLevel
                || ViviEndingQuest.IsGrandAttunementRunningOn(flower))
            {
                _nextEnshrinedPulseTick = now + 90;
                return;
            }

            var bud = flower.DrawPos + flower.EverflowerComp.RitualEffecterOffset;
            if (Find.CameraDriver == null || !bud.ShouldSpawnMotesAt(map, drawOffscreen: false))
            {
                _nextEnshrinedPulseTick = now + 90;
                return;
            }

            var settled = ViviEndingRequirements.CountAttendableVivi(flower) >= RitualOutcomeEffectWorker_GrandAttunement.MinViviParticipants;
            if (!settled)
            {
                _nextEnshrinedPulseTick = now + TrembleIntervalTicks.RandomInRange;
                var petalDef = VVFleckDefOf.VV_Fleck_GoldenBloomPetal;
                if (petalDef == null) { return; }

                var count = Rand.RangeInclusive(1, 2);
                for (int i = 0; i < count; ++i)
                {
                    map.flecks.CreateFleck(new FleckCreationData
                    {
                        def = petalDef,
                        spawnPosition = bud + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.3f, 0.4f)),
                        scale = Rand.Range(0.55f, 0.85f),
                        rotation = Rand.Range(0f, 360f),
                        rotationRate = Rand.Range(-180f, 180f),
                        velocityAngle = Rand.Range(145f, 215f),
                        velocitySpeed = Rand.Range(0.35f, 0.85f),
                        ageTicksOverride = -1,
                    });
                }
            }
            else
            {
                _nextEnshrinedPulseTick = now + SettledIntervalTicks.RandomInRange;
                var twinkleDef = VVFleckDefOf.VV_Fleck_GimmickTwinkle;
                if (twinkleDef == null) { return; }

                for (int i = 0; i < 2; ++i)
                {
                    map.flecks.CreateFleck(new FleckCreationData
                    {
                        def = twinkleDef,
                        spawnPosition = bud + new Vector3(Rand.Range(-0.55f, 0.55f), 0f, Rand.Range(-0.25f, 0.35f)),
                        scale = Rand.Range(0.3f, 0.5f),
                        rotation = Rand.Range(0f, 360f),
                        velocityAngle = Rand.Range(-25f, 25f),
                        velocitySpeed = Rand.Range(0.35f, 0.7f),
                        instanceColor = new Color(1f, 0.91f, 0.62f, 0.9f),
                        ageTicksOverride = -1,
                    });
                }
            }
        }

        public void Update()
        {
            if (_fadeBackRealtime < 0f || Time.realtimeSinceStartup < _fadeBackRealtime) { return; }

            _fadeBackRealtime = -1f;
            ScreenFader.StartFade(Color.clear, EndingFlashFadeOutSeconds);
        }

        public void PlayEndingFlash()
        {
            ScreenFader.StartFade(EndingFlashColor, EndingFlashFadeInSeconds);
            _fadeBackRealtime = Time.realtimeSinceStartup + EndingFlashHoldSeconds;
        }

        private void PlayAltarPulse()
        {
            var anchor = _ending.AnchorEverflower;
            if (anchor == null || !anchor.Spawned || anchor.Map != Find.CurrentMap) { return; }

            var comp = anchor.EverflowerComp;
            if (comp == null || !comp.IsEnshrined) { return; }

            var effecterDef = AltarPulseEffecterFor(comp.AttunementLevel);
            effecterDef?.Spawn(anchor.Position, anchor.Map).Cleanup();
        }

        private static EffecterDef AltarPulseEffecterFor(int attunementLevel)
        {
            if (attunementLevel >= CompEverflower.MaxAttunementLevel)
            {
                return VVEffecterDefOf.VV_Effecter_AltarEverflowerPulse_6;
            }

            if (attunementLevel == RitualOutcomeEffectWorker_GrandAttunement.GrandAttunementLevel)
            {
                return VVEffecterDefOf.VV_Effecter_AltarEverflowerPulse_5;
            }

            return null;
        }
    }
}
