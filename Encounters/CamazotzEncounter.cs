using System;
using System.Collections.Generic;
using System.Text;

namespace SorasToybox.Encounters
{
    public class CamazotzEncounter
    {
        public static void Add()
        {
            EnvironmentTools.PrepareCombatEnvPrefab("Assets/ToyboxEnvs/Camazotz/Camazotz_CombatEnvironment.prefab", "CamazotzEnv", SorasToybox.assetbundle);
            string camazotzSign = "Camazotz_Sign";
            Portals.AddPortalSign(camazotzSign, ResourceLoader.LoadSprite("TimelineCamazotzBoss", new Vector2(0.5f, 0f), 32), Portals.BossIDColor);
            EnemyEncounter_API camazotzBoss = new EnemyEncounter_API(EncounterType.Random, "Camazotz_BOSS", camazotzSign)
            {
                MusicEvent = "event:/SorasMusic/Enemies/Bosses/CamazotzMusic/Ringmaster",
                RoarEvent = "event:/SorasSFX/Enemies/Camazotz/CamazotzBossIntro",
                BossID = "Camazotz_BOSS",
                SpecialEnvironmentID = "CamazotzEnv",
                UsesSpecialEnvironment = true,
            };
            camazotzBoss.AddSpecialEnvironment("CamazotzEnv");
            camazotzBoss.SimpleAddEncounter(5, "Camazotz_BOSS");
            camazotzBoss.AddEncounterToDataBases();
            Misc.AddCustom_VSAnimationData("Camazotz_BOSS", new VsBossData
            {
                animation = SorasToybox.assetbundle.LoadAsset<AnimationClip>("Assets/ToyboxEnemies/Camazotz/vsBoss_PopUpCamazotz.anim"),
                roarTime = 6f,
                arenaSprite = ResourceLoader.LoadSprite("CamazotzEnv", null, 32, null),
                //extraArenaSprite = ResourceLoader.LoadSprite("AcolyteTimeline", null, 32, null),
                bossSprite = ResourceLoader.LoadSprite("CamazotzSplash", null, 32, null),
                signatureSprite = ResourceLoader.LoadSprite("CamazotzNameplate", null, 32, null),
                //extraSignatureSprite = ResourceLoader.LoadSprite("AcolyteTimeline", null, 32, null)
            });

            LoadedDBsHandler._PortalDB.AddBackgroundPortal("Camazotz_BOSS", ResourceLoader.LoadSprite("CamazotzPortal", new Vector2?(new Vector2(0.5f, 0f)), 50, null));

            EnemyEncounterUtils.AddEncounterToZoneSelector("Camazotz_BOSS", 10, ZoneType_GameIDs.Orpheum_Hard, BundleDifficulty.Boss);
        }
    }
}
