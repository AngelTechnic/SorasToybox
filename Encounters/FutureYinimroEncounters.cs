using System;
using System.Collections.Generic;
using System.Text;

namespace SorasToybox.Encounters
{
    public class FutureYinimroEncounters
    {
        public static string RandomFuture()
        {
            return UnityEngine.Random.Range(0, 2) == 1 ? Enemies.Yinimro.FutureFast : Enemies.Yinimro.FutureSlow;
        }
        public static void Add()
        {
            //Future Yinimro encounter rules:
            //Treat them like WRKs. or like ministers but weirder.

            string futureYinimroSign = "FutureYinimroSign";
            Portals.AddPortalSign(futureYinimroSign, ResourceLoader.LoadSprite("TimelineFutureYinimroFast.png", new Vector2(0.5f, 0f), 32), Portals.EnemyIDColor);

            EnemyEncounter_API futureYinimroMedium = new EnemyEncounter_API(0, Abyss.H.YinimroF.Med, futureYinimroSign)
            {
                //Where would we be without good music?
                MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/SiriusopolisUptown",
                RoarEvent = "event:/SorasSFX/Enemies/FutureYinimro/FutureYRoar",

            };

            futureYinimroMedium.SimpleAddEncounter(1, RandomFuture(), 1, "YesMan_EN", 1, "Sycophant_EN");
            futureYinimroMedium.SimpleAddEncounter(2, RandomFuture());
            futureYinimroMedium.SimpleAddEncounter(1, RandomFuture(), 1, "TortureMeNot_EN", 1, "Sycophant_EN");
            futureYinimroMedium.SimpleAddEncounter(1, RandomFuture(), 1, "WanderFellow_EN");
            futureYinimroMedium.SimpleAddEncounter(1, RandomFuture(), 1, "CriticalDarling_EN");

            futureYinimroMedium.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.YinimroF.Med, 12, "TheAbyss_Zone3", BundleDifficulty.Medium);

            EnemyEncounter_API futureYinimroHard = new EnemyEncounter_API(0, Abyss.H.YinimroF.Hard, futureYinimroSign)
            {
                MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/Si riusopolisUptown",
                RoarEvent = "event:/SorasSFX/Enemies/FutureYinimro/FutureYRoar",
            };

            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 1, "WanderFellow_EN");
            futureYinimroHard.SimpleAddEncounter(3, RandomFuture());
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 2, "CriticalDarling_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 1, "MechanicalAngel_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 1, "Parfait_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 1, "GearYinimro_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 1, "Faceless_EN", 1, "Plugin_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 2, "Streetlight_EN");
            futureYinimroHard.SimpleAddEncounter(2, RandomFuture(), 2, "YesMan_EN");



            futureYinimroHard.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.YinimroF.Hard, 11, "TheAbyss_Zone3", BundleDifficulty.Hard);
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENCOUNTERS] Future Yinimro Encounter loaded.");
            }
            
        }
    }
}
