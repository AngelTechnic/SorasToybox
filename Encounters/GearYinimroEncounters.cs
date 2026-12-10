using BrutalAPI;
using System;
using System.Collections.Generic;
using System.Text;
using SorasToybox;
using UnityEngine;


namespace SorasToybox.Encounters
{
    public class GearYinimroEncounters
    {
        public static void Add()
        {
            //rules for Gear Yinimro encounters:
            //Try to play with the fact that they produce red, but milking them for it is dangerous
            //mix them with enemies that have unreliable pigment production like iridescent health or whatever.

            //Gear Sign!
            Portals.AddPortalSign("GearYinimro_Sign", ResourceLoader.LoadSprite("TimelineGearYinimro.png", new Vector2(0.5f, 0f), 32), Portals.EnemyIDColor);

            //initializing Garden Gear Yinimro encounters, here's the sound events too.
            EnemyEncounter_API gearYinimroGardenMedium = new EnemyEncounter_API(0, Garden.H.YinimroG.Med, "GearYinimro_Sign")
            {
                MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/Blackberry",
                RoarEvent = "event:/IntrusiveRoar",
            };

            //Won't somebody please help me?
            gearYinimroGardenMedium.SimpleAddEncounter(1, "GearYinimro_EN", 1, "InHerImage_EN", 1, "InHisImage_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "SkeweringHomunculus_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(1, "GearYinimro_EN", 1, "Icon_EN", 1, "Children6_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "ParkingSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "YieldSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "StopSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "HospitalSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "WildlifeSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "ExitSign_EN");
            gearYinimroGardenMedium.SimpleAddEncounter(2, "GearYinimro_EN", 2, "Attrition_EN");

            gearYinimroGardenMedium.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToZoneSelector(Garden.H.YinimroG.Med, 13, ZoneType_GameIDs.Garden_Hard, BundleDifficulty.Medium);


            EnemyEncounter_API gearYinimroGardenHard = new EnemyEncounter_API(0, Garden.H.YinimroG.Hard, "GearYinimro_Sign")
            {
                MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/Blackberry",
                RoarEvent = "event:/IntrusiveRoar",
            };
            gearYinimroGardenHard.SimpleAddEncounter(3, "GearYinimro_EN");
            gearYinimroGardenHard.SimpleAddEncounter(2, "GearYinimro_EN", 1, "Psychopomp_EN");

            gearYinimroGardenHard.AddEncounterToDataBases();
            EnemyEncounterUtils.AddEncounterToZoneSelector(Garden.H.YinimroG.Hard, 7, ZoneType_GameIDs.Garden_Hard, BundleDifficulty.Hard);

            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENCOUNTERS] Garden Gear Yinimro Encounters loaded.");
            }


            if (Abyss.Exists)
            {
                //initializing Abyss Gear Yinimro encounters, here's the sound events too.
                EnemyEncounter_API gearYinimroAbyssMedium = new EnemyEncounter_API(0, Abyss.H.YinimroG.Med, "GearYinimro_Sign")
                {
                    MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/Blackberry",
                    RoarEvent = "event:/IntrusiveRoar", //LoadedAssetsHandler.GetEnemyBundle("H_ZoneAbyss_Streetlight_Medium_EnemyBundle")._roarReference.roarEvent,
                };

                //Medium yinimro encounts go down here
                gearYinimroAbyssMedium.SimpleAddEncounter(1, "GearYinimro_EN", 1, "Wug_EN");
                gearYinimroAbyssMedium.SimpleAddEncounter(1, "GearYinimro_EN", 1, "Wug_EN", 1, "BurningShame_EN");
                gearYinimroAbyssMedium.SimpleAddEncounter(1, "GearYinimro_EN", 2, "AbandonedPuppet_EN");
                gearYinimroAbyssMedium.SimpleAddEncounter(2, "GearYinimro_EN");
                gearYinimroAbyssMedium.SimpleAddEncounter(1, "GearYinimro_EN", 1, "YesMan_EN", 1, "Sycophant_EN");
                gearYinimroAbyssMedium.SimpleAddEncounter(2, "GearYinimro_EN", 1, "Sycophant_EN");


                gearYinimroAbyssMedium.AddEncounterToDataBases();
                EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.YinimroG.Med, 13, "TheAbyss_Zone3", BundleDifficulty.Medium);

                EnemyEncounter_API gearYinimroAbyssHard = new EnemyEncounter_API(0, Abyss.H.YinimroG.Hard, "GearYinimro_Sign")
                {
                    MusicEvent = "event:/SorasMusic/Enemies/YinimroMusic/Blackberry",
                    RoarEvent = "event:/IntrusiveRoar",
                };

                gearYinimroAbyssHard.SimpleAddEncounter(3, Enemies.Yinimro.Gear);
                gearYinimroAbyssHard.SimpleAddEncounter(1, Enemies.Yinimro.Gear, 2, Enemies.Shame, 1, "Sycophant_EN");
                gearYinimroAbyssHard.SimpleAddEncounter(2, Enemies.Yinimro.Gear, 1, "MachineGnomes_EN", 1, "SynestheticJumbleGuts_EN");
                gearYinimroAbyssHard.SimpleAddEncounter(2, Enemies.Yinimro.Gear, 1, Enemies.Darling, 1, "Streetlight_EN");
                gearYinimroAbyssHard.SimpleAddEncounter(2, Enemies.Yinimro.Gear, 2, Enemies.Darling);
                gearYinimroAbyssHard.SimpleAddEncounter(2, Enemies.Yinimro.Gear, 3, Enemies.Plugin);

                gearYinimroAbyssHard.AddEncounterToDataBases();
                EnemyEncounterUtils.AddEncounterToCustomZoneSelector(Abyss.H.YinimroG.Hard, 7, "TheAbyss_Zone3", BundleDifficulty.Hard);
                if (SorasToybox.extradebug.Value)
                {
                    UnityEngine.Debug.Log("[ENCOUNTERS] Abyss Gear Yinimro Encounters loaded.");
                }
            }
        }
    }
}
