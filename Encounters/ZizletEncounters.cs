using System;
using System.Collections.Generic;
using System.Text;

namespace SorasToybox.Encounters
{
    public class ZizletEncounters
    {
        //Ziz encounter rules:
        //Only the egg.
        //Don't ever pair one with a nowhere man. please.
        public static void Add()
        {
            string zizletSign = "Zizlet_Sign";
            Portals.AddPortalSign(zizletSign, ResourceLoader.LoadSprite("TimelineZizEgg.png", new Vector2(0.5f, 0f), 32), Portals.EnemyIDColor);

            EnemyEncounter_API zizMedium = new EnemyEncounter_API(0, Abyss.H.Zizlet.Med, zizletSign)
            {
                //Where would we be without good music?
                MusicEvent = "event:/SorasMusic/Enemies/ZizletMusic/ZizletTheme",
                RoarEvent = "event:/SorasSFX/Enemies/Zizlet/ZizletRoar",

            };
            zizMedium.SimpleAddEncounter(1, "ZizletEgg_EN", 2, "Wug_EN");

            zizMedium.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.Zizlet.Med, 10, "TheAbyss_Zone3", BundleDifficulty.Medium);

            EnemyEncounter_API zizHard = new EnemyEncounter_API(0, Abyss.H.Zizlet.Hard, zizletSign)
            {
                MusicEvent = "event:/SorasMusic/Enemies/ZizletMusic/ZizletTheme",
                RoarEvent = "event:/SorasSFX/Enemies/Zizlet/ZizletRoar",
            };

            zizHard.SimpleAddEncounter(1, "ZizletEgg_EN", 2, Enemies.Darling);
            zizHard.SimpleAddEncounter(1, "ZizletEgg_EN", 2, Enemies.Yinimro.Gear);
            zizHard.SimpleAddEncounter(1, "ZizletEgg_EN", 1, "TheHandOfGod_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 1, Enemies.Shambler, 1, Jumble.Mythos);
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 3, "Plugin_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 2, Enemies.Wander);
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 1, Enemies.Polyp, 1, Spoggle.Mythos);
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 1, Enemies.Darling, 2, "Plugin_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 1, Enemies.Darling, 2, "Streetlight_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 4, "Wug_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 2, "YesMan_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 1, Enemies.Darling, 1, "YesMan_EN", 1, "Sycophant_EN");
            zizHard.SimpleAddEncounter(1, Enemies.Ziz, 2, "Parfait_EN");


            zizHard.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.Zizlet.Hard, 7, "TheAbyss_Zone3", BundleDifficulty.Hard);
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENCOUNTERS] Zizlet Encounter loaded.");
            }
        }
    }
}
