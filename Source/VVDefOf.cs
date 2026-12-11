using RimWorld;
using Verse;
using Verse.AI;

namespace VVRace
{
    [DefOf]
    public static class VVDamageDefOf
    {
        public static DamageDef VV_ManawaveStun;
        public static DamageDef VV_FairyBlast;

        public static DamageDef VV_GiantNeedlePierce;
        public static DamageDef VV_RuinTrialBlast;
    }

    [DefOf]
    public static class VVStatDefOf
    {
        public static StatDef VV_HoneyGatherSpeed;
        public static StatDef VV_HoneyGatherYield;
        public static StatDef VV_PlantGatherSpeed;
        public static StatDef VV_PlantGatherYield;

        public static StatDef VV_MinGrowthPlantGatherable;
        public static StatDef VV_PlantGatherCooldown;
        public static StatDef VV_PlantHoneyGatherYield;
        public static StatDef VV_TreeResinGatherYield;

        public static StatDef VV_GrowthPointsFactor;
        public static StatDef VV_MeleeWeapon_ManaCost;
        public static StatDef VV_RangedWeapon_ManaCost;
    }

    [DefOf]
    public static class VVWorkTypeDefOf
    {
        public static WorkTypeDef Patient;
        public static WorkTypeDef PatientBedRest;
    }

    [DefOf]
    public static class VVNeedDefOf
    {
        public static NeedDef VV_RoyalJelly;
    }

    [DefOf]
    public static class VVXenotypeDefOf
    {
        public static XenotypeDef VV_Vivi;
    }

    [DefOf]
    public static class VVJobDefOf
    {
        public static JobDef VV_LayViviEgg;

        public static JobDef VV_GatherHoney;
        public static JobDef VV_GatherPropolis;

        public static JobDef VV_FortifyHoneycombWall;

        public static JobDef VV_PlantArcaneSeed;

        public static JobDef VV_MoveEverflower;
        public static JobDef VV_DeliverToEverflower;

        public static JobDef VV_CollectFloralScent;

        public static JobDef VV_ApocryphaWait;
        public static JobDef VV_ApocryphaWander;
        public static JobDef VV_ApocryphaApproach;
        public static JobDef VV_ApocryphaPursue;
        public static JobDef VV_ApocryphaBreath;
        public static JobDef VV_ApocryphaChannel;
        public static JobDef VV_ApocryphaCharge;
        public static JobDef VV_ApocryphaSmash;
        public static JobDef VV_ActivateApocryphaNeedle;

        public static JobDef VV_ResonateFairyFlower;
    }

    [DefOf]
    public static class VVThingDefOf
    {
        public static ThingDef VV_Vivi;
        public static ThingDef VV_ViviEgg;

        public static ThingDef VV_ViviHatchery;

        public static ThingDef VV_RawHoney;
        public static ThingDef VV_FilteredHoney;

        public static ThingDef VV_FilthPollen;

        public static ThingDef VV_Vivicream;
        public static ThingDef VV_Viviwax;
        public static ThingDef VV_Lifestrand;

        public static ThingDef VV_Seed_UnknownPlant;
        public static ThingDef VV_Fertilizer;

        public static ThingDef VV_ArcanePlantPot;

        public static ThingDef VV_EmberBloom;
        public static ThingDef VV_FrostBloom;
        public static ThingDef VV_Shockerbud;
        public static ThingDef VV_Thunderpetals;
        public static ThingDef VV_Waterdrops;
        public static ThingDef VV_Radiantflower;
        public static ThingDef VV_Richflower;
        public static ThingDef VV_Peashooter;
        public static ThingDef VV_Cornlauncher;
        public static ThingDef VV_Shootus;
        public static ThingDef VV_Skyweed;
        public static ThingDef VV_Everflower;

        public static ThingDef VV_ArcanePlantSeedling;

        public static ThingDef VV_ViviCreamWall;
        public static ThingDef VV_SmoothedViviCreamWall;
        public static ThingDef VV_ViviHoneycombWall;
        public static ThingDef VV_ViviHardenHoneycombWall;

        public static ThingDef Plant_Strawberry;
        public static ThingDef Plant_Corn;
        public static ThingDef Plant_Cotton;
        public static ThingDef Plant_Healroot;
        public static ThingDef Plant_Rose;

        public static ThingDef Shelf;
        public static ThingDef ShelfSmall;

        public static ThingDef VV_TitanicHornet;

        public static ThingDef VV_Plant_FireArcaneFlower;
        public static ThingDef VV_Plant_IceArcaneFlower;
        public static ThingDef VV_Plant_LightningArcaneFlower;
        public static ThingDef VV_Plant_LifeArcaneFlower;

        public static ThingDef VV_SteamProjectile;
        public static ThingDef VV_ExplosiveSnowman;

        public static ThingDef VV_ViviFairy;

        public static ThingDef VV_EverflowerAltar;

        public static ThingDef VV_AncientAmberCore;
        public static ThingDef VV_AncientRuinFairyFlowerI;
        public static ThingDef VV_AncientRuinFairyFlowerII;
        public static ThingDef VV_AncientRuinFairyFlowerIII;
        public static ThingDef VV_AncientRuinFairyFlowerIV;
        public static ThingDef VV_AncientRuinAltar;
        public static ThingDef VV_RuinSpatialBarrier;
        public static ThingDef VV_AncientRuinWall;
        public static ThingDef VV_AncientSanctumWall;
        public static ThingDef VV_RuinCreamWall;
        public static ThingDef VV_AncientSanctumLamp;
        public static ThingDef VV_RuinDoomFlower;
        public static ThingDef VV_RuinPuzzlePot;
        public static ThingDef VV_RuinPuzzleFairyFlower;

        public static ThingDef VV_Apocrypha;
        public static ThingDef VV_DyingApocrypha;
        public static ThingDef VV_ApocryphaRebirth;
        public static ThingDef VV_ApocryphaManifestation;
        public static ThingDef VV_HornetManifestation;

        public static ThingDef VV_Mote_ApocryphaAimTarget;
        public static ThingDef VV_Mote_ApocryphaDrainVortex;
        public static ThingDef VV_Mote_ApocryphaRepelCharge;
        public static ThingDef VV_Mote_AsphodelBondShimmer;

        public static ThingDef VV_ApocryphaNeedle;


        public static ThingDef VV_DoomFlower;
        public static ThingDef VV_FairyFlower;
        public static ThingDef VV_FairySigilWard;

        public static ThingDef VV_WindOfRest;
        public static ThingDef VV_RequiemWave;
        public static ThingDef VV_DissolvingHornet;
        public static ThingDef VV_TitanicHornetWing;

        public static ThingDef VV_Mote_EverflowerCircle;

        public static ThingDef VV_FairyTaleBook;
    }

    [DefOf]
    public static class VVAbilityDefOf
    {
        public static AbilityDef VV_FairyMaterialize;
        public static AbilityDef VV_FairyGuard;
        public static AbilityDef VV_FairyConcentration;
        public static AbilityDef VV_FairyExpansion;
    }

    [DefOf]
    public static class VVPawnKindDefOf
    {
        public static PawnKindDef VV_PlayerVivi;
        public static PawnKindDef VV_PlayerExiledRoyalVivi;
        public static PawnKindDef VV_RoyalVivi;

        public static PawnKindDef VV_TitanicHornet;

        public static PawnKindDef VV_Apocrypha;
        public static PawnKindDef VV_ApocryphaAsphodel;
    }

    [DefOf]
    public static class VVRecipeDefOf
    {
        public static RecipeDef VV_GatherHoney;
        public static RecipeDef VV_GatherPropolis;

        public static RecipeDef VV_MakeVivicream;
        public static RecipeDef VV_FilteringHoney;
    }

    [DefOf]
    public static class VVDesignationDefOf
    {
        public static DesignationDef VV_FortifyHoneycombWall;
    }

    [DefOf]
    public static class VVDesignationCategoryDefOf
    {
        public static DesignationCategoryDef VV_Bulidings;
    }

    [DefOf]
    public static class VVMentalBreakDefOf
    {
        public static MentalBreakDef RunWild;
        public static MentalBreakDef GiveUpExit;
    }

    [DefOf]
    public static class VVThoughtDefOf
    {
        public static ThoughtDef VV_AtePollen;

        public static ThoughtDef VV_EverflowerFullBloom;
        public static ThoughtDef VV_AsphodelSalvation;
    }

    [DefOf]
    public static class VVHediffDefOf
    {
        public static HediffDef VV_RoyalVivi;
        public static HediffDef VV_HoneyNeed;
        public static HediffDef VV_CombatHormoneJelly;
        public static HediffDef VV_EverflowerImpact;

        public static HediffDef Flu;
        public static HediffDef Malaria;

        public static HediffDef VV_EverflowerLink;
        public static HediffDef VV_EverflowerReverberation;
        public static HediffDef VV_ViviFairyFollow;
        public static HediffDef VV_FairyficationSickness;

        public static HediffDef VV_FairyMastery;
        public static HediffDef VV_EverflowerAssimilation;
        public static HediffDef VV_FairyGuarded;
        public static HediffDef VV_FairyConcentrated;
        public static HediffDef VV_ArchiteGermlineImprint;

        public static HediffDef VV_ApocryphaFairyBond;
        public static HediffDef VV_ApocryphaResolve;
        public static HediffDef VV_ApocryphaStuckNeedle;
        public static HediffDef VV_DoomPhantasm;

        public static HediffDef VV_AsphodelBond;
        public static HediffDef VV_DoomBlight_Fear;
        public static HediffDef VV_DoomBlight_Hunger;
        public static HediffDef VV_DoomBlight_Plague;

        public static HediffDef VV_EverflowerQueen;

        public static HediffDef VV_EverflowerBlessing;
        public static HediffDef VV_GeneticUnstability;

        public static HediffDef VV_EverflowerFullAssimilation;
    }

    [DefOf]
    public static class VVMapGeneratorDefOf
    {
        public static MapGeneratorDef VV_Base_ViviFaction;
    }

    [DefOf]
    public static class VVCultureDefOf
    {
        public static CultureDef VV_ViviCulture;
        public static CultureDef Astropolitan;
    }

    [DefOf]
    public static class VVTerrainDefOf
    {
        public static TerrainDef VV_ViviCreamFloor;
        public static TerrainDef VV_HoneycombTile;
        public static TerrainDef VV_SterileHoneycombTile;
    }

    [DefOf]
    public static class VVMentalStateDefOf
    {
        public static MentalStateDef VV_HornetBerserk;
    }

    [DefOf]
    public static class VVMapMeshFlagDefOf
    {
        public static MapMeshFlagDef VV_ManaFluxGrid;
    }

    [DefOf]
    public static class VVEffecterDefOf
    {
        public static EffecterDef VV_PollenEmitting;
        public static EffecterDef VV_Gather_Honey;
        public static EffecterDef VV_EverflowerLink;
        public static EffecterDef VV_StalitFlowerAura;

        public static EffecterDef VV_EverflowerGrow_1_Level;
        public static EffecterDef VV_EverflowerGrow_2_Level;
        public static EffecterDef VV_EverflowerGrow_3_Level;
        public static EffecterDef VV_EverflowerGrow_4_Level;

        public static EffecterDef VV_Effecter_FairyPhase;
        public static EffecterDef VV_Effecter_FairyTargetMarker;

        public static EffecterDef VV_Gather_Scent;
        public static EffecterDef VV_ScentSpray;

        public static EffecterDef VV_Effecter_AltarEnshrine;

        public static EffecterDef VV_Effecter_EndingGoldenWave;

        public static EffecterDef VV_Effecter_AltarEverflowerPulse_5;
        public static EffecterDef VV_Effecter_AltarEverflowerPulse_6;

        public static EffecterDef VV_Effecter_ApocryphaArrive;
        public static EffecterDef VV_Effecter_ApocryphaAim;
        public static EffecterDef VV_Effecter_ApocryphaAimSustain;
        public static EffecterDef VV_Effecter_ApocryphaQueenDeath;
        public static EffecterDef VV_Effecter_ApocryphaTransform;
        public static EffecterDef VV_Effecter_ApocryphaChannel;
        public static EffecterDef VV_Effecter_ApocryphaBreath;
        public static EffecterDef VV_Effecter_ApocryphaDeath;
        public static EffecterDef VV_Effecter_ApocryphaReleaseRefresh;
        public static EffecterDef VV_Effecter_ApocryphaSteal;
        public static EffecterDef VV_Effecter_ApocryphaVanish;
        public static EffecterDef VV_Effecter_ApocryphaSmash;
        public static EffecterDef VV_Effecter_ApocryphaStaggered;
        public static EffecterDef VV_Effecter_ApocryphaShieldBreak;
        public static EffecterDef VV_Effecter_ApocryphaShieldRestore;
        public static EffecterDef VV_Effecter_ApocryphaEmbraceStart;
        public static EffecterDef VV_Effecter_ApocryphaEmbraceCast;
        public static EffecterDef VV_Effecter_ApocryphaEmbrace;
        public static EffecterDef VV_Effecter_ApocryphaNeedleAim;
        public static EffecterDef VV_Effecter_ApocryphaNeedleFire;
        public static EffecterDef VV_Effecter_ApocryphaNeedleHit;
        public static EffecterDef VV_Effecter_ApocryphaNeedleEnd;
        public static EffecterDef VV_Effecter_ApocryphaNeedleVanish;
        public static EffecterDef VV_Effecter_ApocryphaNeedleStick;
        public static EffecterDef VV_Effecter_ApocryphaNeedlePullOut;
        public static EffecterDef VV_Effecter_ApocryphaNeedlePlant;
        public static EffecterDef VV_Effecter_ApocryphaManifestComplete;
        public static EffecterDef VV_Effecter_ApocryphaRepel;
        public static EffecterDef VV_Effecter_ApocryphaManifestLand;

        public static EffecterDef VV_Effecter_DoomBloomCurse;
        public static EffecterDef VV_Effecter_SeedBloomFairy;
        public static EffecterDef VV_Effecter_FairyShellLaunch;
        public static EffecterDef VV_Effecter_FairyShellImpact;
        public static EffecterDef VV_Effecter_DoomWaveCast;
        public static EffecterDef VV_Effecter_FairyFlowerResonance;
        public static EffecterDef VV_Effecter_FairyFlowerResonated;
        public static EffecterDef VV_Effecter_FairyFlowerBurst;
        public static EffecterDef VV_Effecter_FairyFlowerVanish;
        public static EffecterDef VV_Effecter_AsphodelBondAura;
        public static EffecterDef VV_Effecter_FairyReturn;

        public static EffecterDef VV_Effecter_QueenCorpseBloom;
        public static EffecterDef VV_Effecter_QueenRebirth;
        public static EffecterDef VV_Effecter_QueenVerdictSummon;
        public static EffecterDef VV_Effecter_QueenManaBarrier;
        public static EffecterDef VV_Effecter_WindOfRestCleanse;
        public static EffecterDef VV_Effecter_RequiemCorpse;
        public static EffecterDef VV_Effecter_HornetDissolve;
        public static EffecterDef VV_Effecter_HornetAshen;
        public static EffecterDef VV_Effecter_HornetManifestBegin;
        public static EffecterDef VV_Effecter_HornetManifestComplete;

        public static EffecterDef VV_Effecter_AssimilationBegin;
        public static EffecterDef VV_Effecter_AssimilationAbsorb;
    }

    [DefOf]
    public static class VVChemicalDefOf
    {
        public static ChemicalDef Ambrosia;
    }

    [DefOf]
    public static class VVFleckDefOf
    {
        public static FleckDef HeatGlow_Intense;
        public static FleckDef ElectricalSpark;
        public static FleckDef Fleck_VaporizeCenterFlash;

        public static FleckDef VV_Fleck_Steam;
        public static FleckDef VV_Fleck_CompressedWindGust;

        public static FleckDef VV_Fleck_NeedlePierce;
        public static FleckDef VV_Fleck_NeedleShard;

        public static FleckDef VV_Fleck_GoldenWaveRing;
        public static FleckDef VV_Fleck_RequiemWave;
        public static FleckDef VV_Fleck_EndingPetal;

        public static FleckDef VV_Fleck_GoldenBloomPetal;

        public static FleckDef VV_Fleck_ApocryphaToxicGas;
        public static FleckDef VV_Fleck_ApocryphaToxicGasViolet;
        public static FleckDef VV_Fleck_ApocryphaRotGas;
        public static FleckDef VV_Fleck_ApocryphaRotGasBile;
        public static FleckDef VV_Fleck_ApocryphaShockWave;
        public static FleckDef VV_Fleck_ApocryphaAsh;
        public static FleckDef VV_Fleck_ApocryphaEmber;
        public static FleckDef VV_Fleck_ApocryphaStealPetal;
        public static FleckDef VV_Fleck_ApocryphaFairyLight;
        public static FleckDef VV_Fleck_ApocryphaDarkWisp;
        public static FleckDef VV_Fleck_ApocryphaManifestSpark;
        public static FleckDef VV_Fleck_ApocryphaRepelWave;
        public static FleckDef VV_Fleck_ApocryphaAimSpark;
        public static FleckDef VV_Fleck_ApocryphaAimTwinkle;
        public static FleckDef VV_Fleck_ApocryphaBondHex;
        public static FleckDef VV_Fleck_ApocryphaBondShard;
        public static FleckDef VV_Fleck_ApocryphaReleaseWave;

        public static FleckDef VV_Fleck_GimmickDoomBloomWave;
        public static FleckDef VV_Fleck_GimmickTwinkle;
        public static FleckDef VV_Fleck_GimmickHalo;
        public static FleckDef VV_Fleck_GimmickPhaseRing;
        public static FleckDef VV_Fleck_GimmickDoomLaunchWave;
        public static FleckDef VV_Fleck_GimmickDoomRing;

        public static FleckDef VV_Fleck_WindOfRestGust;
        public static FleckDef VV_Fleck_HornetDust;

        public static FleckDef VV_Fleck_AssimilationMote;
        public static FleckDef VV_Fleck_AssimilationSoul;
    }

    [DefOf]
    public static class VVDutyDefOf
    {
        public static DutyDef VV_DefendViviBase;

        public static DutyDef VV_TitanicHornetAssault;

        public static DutyDef VV_TitanicHornetEscort;
        public static DutyDef VV_TitanicHornetFlowerGuard;
    }

    [DefOf]
    public static class VVResearchProjectDefOf
    {
        public static ResearchProjectDef VV_ArcanePlantSowing;
        public static ResearchProjectDef VV_ArcaneBotany;
        public static ResearchProjectDef VV_Lifestrand;
    }

    [DefOf]
    public static class VVLifeStageDefOf
    {
        public static LifeStageDef HumanlikePreTeenager_Vivi;
        public static LifeStageDef HumanlikePreTeenager;
        public static LifeStageDef HumanlikeTeenager_Vivi;
        public static LifeStageDef HumanlikeTeenager;
        public static LifeStageDef HumanlikeAdult_Vivi;
    }

    [DefOf]
    public static class VVIncidentDefOf
    {
        public static IncidentDef VV_TitanicHornetSwarm;
        public static IncidentDef VV_TitanicHornetAssault;
    }

    [DefOf]
    public static class VVGameConditionDefOf
    {
        public static GameConditionDef VV_EverflowerWeatherControl;

        public static GameConditionDef VV_OminousSilence;
        public static GameConditionDef VV_ApocryphaPresence;

        public static GameConditionDef VV_GoldenBloom;
    }

    [DefOf]
    public static class VVWeatherDefOf
    {
        public static WeatherDef Clear;
        public static WeatherDef Fog;
        public static WeatherDef Rain;
        public static WeatherDef SnowGentle;

        public static WeatherDef VV_GoldenBloomMist;
    }

    [DefOf]
    public static class VVPreceptDefOf
    {
        public static PreceptDef VV_Attunement;
        public static PreceptDef VV_Manawave;
        public static PreceptDef VV_Requiem;
        public static PreceptDef VV_Fairyfication;
        public static PreceptDef VV_Defairyfication;

        public static PreceptDef VV_ChangeWeatherRitual;

        public static PreceptDef VV_QueensCoronation;

        public static PreceptDef VV_GrandAttunement;
    }

    [DefOf]
    public static class VVSoundDefOf
    {
        public static SoundDef VV_EverflowerRitualCast;
        public static SoundDef VV_EverflowerRitualComplete;
        public static SoundDef VV_Fairyfication;
        public static SoundDef VV_FairyMaterialize;
        public static SoundDef VV_FairyDematerialize;
        public static SoundDef VV_FairyTeleport;
        public static SoundDef VV_ApocryphaSummon;
        public static SoundDef VV_FairyChainDispel;
    }

    [DefOf]
    public static class VVTileMutatorDefOf
    {
        [MayRequireOdyssey]
        public static TileMutatorDef VV_ArcanePlantHabitat;
    }

    [DefOf]
    public static class VVQuestScriptDefOf
    {
        public static QuestScriptDef VV_EndGame_ViviEnding;
    }

    [DefOf]
    public static class VVSitePartDefOf
    {
        public static SitePartDef VV_AncientRuins;
    }

    [DefOf]
    public static class VVWorldObjectDefOf
    {
        public static WorldObjectDef VV_AncientRuins;
    }

    [DefOf]
    public static class VVFactionDefOf
    {
        public static FactionDef VV_ViviFederation;
        public static FactionDef VV_PlayerExiledVivi;
        public static FactionDef VV_PlayerViviRefugee;
    }

    [DefOf]
    public static class VVScenarioDefOf
    {
        public static ScenarioDef VV_ViviStart;
        public static ScenarioDef VV_ViviRefugeeStart;
    }
}
