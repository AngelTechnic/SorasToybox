using SorasToybox.CustomEffects;
using System;
using System.Collections.Generic;
using System.Text;
using static SorasToybox.Encounters.Garden.H.Reminder;

namespace SorasToybox.Enemies
{
    public class CLOTH
    {
        public static void Add()
        {
            //Scars application
            StatusEffect_Apply_Effect applyScars = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            applyScars._Status = StatusField.Scars;

            //Shield application
            FieldEffect_Apply_Effect applyShield = ScriptableObject.CreateInstance<FieldEffect_Apply_Effect>();
            applyShield._Field = StatusField.Shield;


            //Max health please
            ChangeMaxHealthEffect maxHealth = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            
            DamageFieldEffectBlockedEffect shieldBlockedDamage = ScriptableObject.CreateInstance<DamageFieldEffectBlockedEffect>();
            shieldBlockedDamage._Field = StatusField.Shield;

            SwapToSidesEffect swapToSides = ScriptableObject.CreateInstance<SwapToSidesEffect>();

            SpawnEnemyAnywhereEffect spawnSearch =ScriptableObject.CreateInstance<SpawnEnemyAnywhereEffect>();
            spawnSearch.enemy = LoadedAssetsHandler.GetEnemy("SEARCH_EN");
            spawnSearch._spawnTypeID = CombatType_GameIDs.Spawn_Basic.ToString();
            spawnSearch.givesExperience = false;

            Enemy cloth = new Enemy("CLOTH", "CLOTH_EN")
            {
                Health = 10,
                HealthColor = Pigments.Blue,
                Size = 1,
                CombatSprite = ResourceLoader.LoadSprite("TimelineCLOTH.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("tango_dead.png", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineCLOTH.png", new Vector2(0.5f, 0f), 32),
                UnitTypes = ["Zoincaillan"],
                DamageSound = "event:/SorasSFX/Enemies/SEARCH/SEARCHHurt",
                DeathSound = "event:/SorasSFX/Enemies/SEARCH/SEARCHDie",
            };
            cloth.PrepareEnemyPrefab("Assets/ToyboxEnemies/CLOTH/CLOTH Enemy.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/SEARCH/Ichor_Gibs.prefab").GetComponent<ParticleSystem>());
            cloth.AddPassives([Passives.GetCustomPassive("SearchParty_PA"), Passives.Withering]);

            //SHED ability
            Ability shed = new("SHED", "ST_CLOTHShed_A")
            {
                Description = "Deals almost no damage to this enemy. This damage is blocked by Shield.\nIf no damage was dealt, gain a Scar.\nMold a SEARCH.",
                Rarity = Rarity.Uncommon,
                Priority = Priority.Normal,
                Visuals = Visuals.Mould,
                AnimationTarget = Targeting.Slot_SelfSlot,
                Effects =
                [
                    Effects.GenerateEffect(shieldBlockedDamage, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(applyScars, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(false, 1)),
                    Effects.GenerateEffect(spawnSearch, 1),
                ]
            };
            shed.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Damage_1_2", "Status_Scars", nameof(IntentType_GameIDs.Other_Spawn)]);



            //SHELL ability
            Ability searchShell = new Ability("SHELL", "ST_SEARCHShell_A")
            {
                Description = "Applies 3 Shield to the Left and Right positions.\nMoves Left or Right.",
                Cost = [Pigments.Red, Pigments.Blue],
                Visuals = Visuals.Shield,
                AnimationTarget = Targeting.Slot_AllySides,
                Effects =
                [
                    Effects.GenerateEffect(applyShield, 3, Targeting.Slot_AllySides),
                    Effects.GenerateEffect(swapToSides, 1, Targeting.Slot_SelfSlot),
                ],
                Rarity = Rarity.Uncommon,
                Priority = Priority.Normal
            };
            searchShell.AddIntentsToTarget(Targeting.Slot_AllySides, [nameof(IntentType_GameIDs.Field_Shield)]);
            searchShell.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Swap_Sides"]);

            //setting up healing cuz i forgor :skull:
            HealEffect heal = ScriptableObject.CreateInstance<HealEffect>();
            heal._directHeal = true;

            //SUBSTANCE ability
            Ability searchSubstance = new Ability("SUBSTANCE", "ST_SEARCHSubstance_A")
            {
                Description = "Scars all enemies, and increases their max and current health.",
                Cost = [Pigments.Blue, Pigments.Blue],
                Visuals = Visuals.Genesis,
                AnimationTarget = Targeting.Unit_AllAllies,
                Effects =
                [
                    Effects.GenerateEffect(applyScars, 1, Targeting.Unit_AllAllies),
                    Effects.GenerateEffect(maxHealth, 2, Targeting.Unit_AllAllies),
                    Effects.GenerateEffect(heal, 2, Targeting.Unit_AllAllies),
                ],
                Rarity = Rarity.Rare,
                Priority = Priority.Normal
            };
            searchSubstance.AddIntentsToTarget(Targeting.Unit_AllAllies, [nameof(IntentType_GameIDs.Status_Scars), nameof(IntentType_GameIDs.Heal_1_4)]);


            cloth.AddEnemyAbilities
            (
                [
                    shed, searchShell, searchSubstance,
                ]
            );

            cloth.AddEnemy(true, true, true);
            //LoadedAssetsHandler.GetEnemy("SEARCH_EN").enemyTemplate = LoadedAssetsHandler.GetEnemy("JumbleGuts_Hollowing_EN").enemyTemplate;
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENEMIES] Added CLOTH.");
            }
        }
    }
}
