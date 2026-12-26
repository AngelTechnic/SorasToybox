using BrutalAPI;
using SorasToybox.CustomEffects;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;


namespace SorasToybox.Enemies
{
    public class SEARCH
    {
        public static void Add()
        {
            //Basic damage
            DamageEffect damage = ScriptableObject.CreateInstance<DamageEffect>();
            damage._indirect = false;

            //Proportional damage to split self with. Also here's the hidden Pomni
            ProportionalCurHealthDamageEffect propDamage = ScriptableObject.CreateInstance<ProportionalCurHealthDamageEffect>();
            propDamage._indirect = false;

            //sound events maybe?
            PlayCustomSoundEffect singleCelledOrganism = ScriptableObject.CreateInstance<PlayCustomSoundEffect>();
            singleCelledOrganism._Sound = "event:/SorasSFX/Enemies/SEARCH/SEARCHExtra"; 

            Enemy search = new Enemy("SEARCH", "SEARCH_EN")
            {
                Health = 10,
                HealthColor = Pigments.Red,
                Size = 1,
                CombatSprite = ResourceLoader.LoadSprite("timelineSEARCH.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("tango_dead.png", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("timelineSEARCH.png", new Vector2(0.5f, 0f), 32),
                UnitTypes = ["Zoincaillan"],
                DamageSound = "event:/SorasSFX/Enemies/SEARCH/SEARCHHurt",
                DeathSound = "event:/SorasSFX/Enemies/SEARCH/SEARCHDie",
            };
            search.PrepareEnemyPrefab("Assets/ToyboxEnemies/SEARCH/SEARCH_Enemy.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/SEARCH/Ichor_Gibs.prefab").GetComponent<ParticleSystem>());
            search.AddPassives([Passives.GetCustomPassive("SearchParty_PA"), Passives.Absorb]);

            //Checking if still alive
            CheckIsAliveEffect amIAlive = ScriptableObject.CreateInstance<CheckIsAliveEffect>();

            //The actual becoming two effect, defined after the enemy is defined.
            CloneEnemyEffect splitMe = ScriptableObject.CreateInstance<CloneEnemyEffect>();


            //SPLIT ability
            Ability searchSplit = new Ability("SPLIT", "ST_SEARCHSplit_A")
            {
                Description = "Deals direct damage to this unit equal to half of its current health. If it survives, spawn an exact copy of this unit.",
                Cost = [Pigments.Purple, Pigments.Red, Pigments.Blue,],
                Visuals = Visuals.Mitosis,
                AnimationTarget = Targeting.Slot_SelfSlot,
                Effects =
                [
                    Effects.GenerateEffect(propDamage, 50, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(amIAlive, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(splitMe, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(true, 1)),
                    Effects.GenerateEffect(singleCelledOrganism, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(true, 1)),
                ],
                Rarity = Rarity.Rare,
                Priority = Priority.Normal
            };
            searchSplit.AddIntentsToTarget(Targeting.Slot_SelfSlot, ["Damage_Prop", nameof(IntentType_GameIDs.Other_Spawn)]);

            AnimationVisualsEffect shardsliverVisuals = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            shardsliverVisuals._visuals = Visuals.Crush;
            shardsliverVisuals._animationTarget = Targeting.Slot_Front;

            SwapToSidesEffect swapToSides = ScriptableObject.CreateInstance<SwapToSidesEffect>();


            //SHARD ability
            Ability searchShard = new Ability("SHARD", "ST_SEARCHShard_A")
            {
                Description = "Moves Left or right. Deals a Painful amount of damage to the Opposing party member.",
                Cost = [Pigments.Red, Pigments.Red],
                Effects =
                [
                    Effects.GenerateEffect(swapToSides, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(shardsliverVisuals, 1, Targeting.Slot_Front),
                    Effects.GenerateEffect(damage, 3, Targeting.Slot_Front),
                ],
                Rarity = Rarity.Common,
                Priority = Priority.Normal
            };
            searchShard.AddIntentsToTarget(Targeting.Slot_SelfSlot, [nameof(IntentType_GameIDs.Swap_Sides)]);
            searchShard.AddIntentsToTarget(Targeting.Slot_OpponentLeft, [nameof(IntentType_GameIDs.Damage_3_6)]);



            search.AddEnemyAbilities
            (
                [
                    searchSplit, searchShard
                ]
            );

            search.AddEnemy(true, true, true);
            //LoadedAssetsHandler.GetEnemy("SEARCH_EN").enemyTemplate = LoadedAssetsHandler.GetEnemy("JumbleGuts_Hollowing_EN").enemyTemplate;
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENEMIES] Added SEARCH.");
            }
        }
    }
}
