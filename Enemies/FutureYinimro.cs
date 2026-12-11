using SorasToybox.CustomEffects;
using SorasToybox.CustomOther;
using System;
using System.Collections.Generic;
using System.Text;
using static SorasToybox.Encounters.Abyss.H;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

namespace SorasToybox.Enemies
{
    public class FutureYinimro
    {
        public static void Add()
        {



            Enemy futureYinimroFast = new Enemy("Future Yinimro", "FutureYinimroFast_EN")
            {
                Health = 48,
                HealthColor = LoadedDBsHandler.PigmentDB.GetPigment("EntropicBase"),
                CombatSprite = ResourceLoader.LoadSprite("TimelineFutureYinimroFast", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("DeadFutureYinimro", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineFutureYinimroFast", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/SorasSFX/Enemies/FutureYinimro/FutureYDamage",
                DeathSound = "event:/SorasSFX/Enemies/FutureYinimro/FutureYDie",
                UnitTypes = ["Zoincaillan", "Robot", "Alien"],
            };
            futureYinimroFast.PrepareEnemyPrefab("Assets/ToyboxEnemies/FutureYinimro/FutureYinimroFast Enemy.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/Freezer/FreezerGibs.prefab").GetComponent<ParticleSystem>());


            Enemy futureYinimroSlow = new Enemy("Future Yinimro", "FutureYinimroSlow_EN")
            {
                Health = 48,
                HealthColor = LoadedDBsHandler.PigmentDB.GetPigment("Iridescent"),
                CombatSprite = ResourceLoader.LoadSprite("TimelineFutureYinimroSlow", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("DeadFutureYinimro", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineFutureYinimroSlow", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/SorasSFX/Enemies/FutureYinimro/FutureYDamage",
                DeathSound = "event:/SorasSFX/Enemies/FutureYinimro/FutureYDie",
                UnitTypes = ["Zoincaillan", "Robot", "Alien"],
            };
            futureYinimroSlow.PrepareEnemyPrefab("Assets/ToyboxEnemies/FutureYinimro/FutureYinimroSlow Enemy.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/Freezer/FreezerGibs.prefab").GetComponent<ParticleSystem>());


            PerformEffectPassiveAbility futureYinimroRebornToSlow = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            futureYinimroRebornToSlow.name = "Reborn_FutureToSlow";
            futureYinimroRebornToSlow._passiveName = Passives.RebornToInHerImage._passiveName;
            futureYinimroRebornToSlow.m_PassiveID = Passives.RebornToInHerImage.m_PassiveID;
            futureYinimroRebornToSlow._characterDescription = "Stop being a fucking poser.";
            futureYinimroRebornToSlow._enemyDescription = "When damaged, this enemy will slow down.";
            futureYinimroRebornToSlow.passiveIcon = ResourceLoader.LoadSprite("passive_rebornFYinimro");
            Passives.AddCustomPassiveToPool("Reborn_FutureToSlow", "Reborn", futureYinimroRebornToSlow);


            PerformEffectPassiveAbility futureYinimroRebornToFast = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            futureYinimroRebornToFast.name = "Reborn_FutureToFast";
            futureYinimroRebornToFast._passiveName = Passives.RebornToInHerImage._passiveName;
            futureYinimroRebornToFast.m_PassiveID = Passives.RebornToInHerImage.m_PassiveID;
            futureYinimroRebornToFast._characterDescription = "Stop being a fucking poser.";
            futureYinimroRebornToFast._enemyDescription = "When damaged, this enemy will speed up.";
            futureYinimroRebornToFast.passiveIcon = ResourceLoader.LoadSprite("passive_rebornFYinimro");
            Passives.AddCustomPassiveToPool("Reborn_FutureToFast", "Reborn", futureYinimroRebornToFast);

            futureYinimroFast.AddPassives([Passives.GetCustomPassive("Diviner_PA"), futureYinimroRebornToSlow]);
            futureYinimroSlow.AddPassives([Passives.GetCustomPassive("Diviner_PA"), futureYinimroRebornToFast]);

            //Abilities:
            //Causality Collapser: Deals a Painful amount of damage to the Opposing, Left, and Right party members for each party member not in these positions.
            //Aeon Gear: Seals and cuts half the health off all party members that didn't manually move this round.
            //Timeshift: Deals an Agonizing amount of damage to the Opposing party member and Seal them. 50% chance to move to an unoccupied position.

            CheckHasUnitEffect whereAreYou = ScriptableObject.CreateInstance<CheckHasUnitEffect>();

            DamageEffect damageFucker = ScriptableObject.CreateInstance<DamageEffect>();

            Ability fastCausality = new("Causality Collapser", "ST_FastCausality_A")
            {
                Description = "Deals a Painful amount of damage to the Opposing, Left, and Right party members if there is a party member in the Far Left or Right positions.",
                AnimationTarget = Targeting.Slot_FrontAndSides,
                Visuals = SorasToybox.CrossMod.SaltEnemies ? LoadedAssetsHandler.GetEnemyAbility("Breakdown_A").visuals : Visuals.Crush,
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(whereAreYou, 1, Targeting.Slot_OpponentFarSides),
                    Effects.GenerateEffect(damageFucker, 5, Targeting.Slot_FrontAndSides, Effects.CheckPreviousEffectCondition(true, 1)),
                ]

            };
            fastCausality.AddIntentsToTarget(Targeting.Slot_OpponentFarSides, ["Misc_Hidden"]);
            fastCausality.AddIntentsToTarget(Targeting.Slot_FrontAndSides, ["Damage_3_6"]);

            TargetingUnit_NotManuallyMoved notManuallyMoved = ScriptableObject.CreateInstance<TargetingUnit_NotManuallyMoved>(); 

            ProportionalCurHealthDamageEffect propDamage = ScriptableObject.CreateInstance<ProportionalCurHealthDamageEffect>();
            
            StatusEffect_Apply_Effect getSealed = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            getSealed._Status = StatusField.GetCustomStatusEffect("Sealed_ID");

            ChangeMaxHealthByCurrentHealthEffect trimHealth = ScriptableObject.CreateInstance<ChangeMaxHealthByCurrentHealthEffect>();

            AnimationVisualsEffect aeonGearVisuals = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            aeonGearVisuals._visuals = LoadedAssetsHandler.GetEnemyAbility("WFNowhere_A").visuals;
            aeonGearVisuals._animationTarget = Targeting.Slot_Front;

            Ability fastAeon = new("Aeon Gear", "ST_FastAeon_A")
            {
                Description = "Seals and cuts half the health off all party members that didn't manually move this round.\nIf that fails, removes all excess health from the Opposing party member.",
                Rarity = Rarity.Common,
                Visuals = LoadedAssetsHandler.GetEnemyAbility("KatExtraction_A").visuals,
                AnimationTarget = notManuallyMoved,
                Effects =
                [
                    Effects.GenerateEffect(getSealed, 2, notManuallyMoved),
                    Effects.GenerateEffect(propDamage, 50, notManuallyMoved),
                    Effects.GenerateEffect(aeonGearVisuals, 1, Targeting.Slot_SelfSlot, Effects.CheckMultiplePreviousEffectsCondition([false, false], [1, 2])),
                    Effects.GenerateEffect(trimHealth, 1, Targeting.Slot_Front, Effects.CheckMultiplePreviousEffectsCondition([false, false], [2, 3])),
                    ]
            };
            fastAeon.AddIntentsToTarget(notManuallyMoved, ["Status_Sealed", "Damage_Prop"]);
            fastAeon.AddIntentsToTarget(Targeting.Slot_Front, [nameof(IntentType_GameIDs.Other_MaxHealth)]);

            StatusEffect_Apply_Effect getWarded = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            getWarded._Status = StatusField.GetCustomStatusEffect("Warded_ID");


            Ability fastTimeshift = new("Timeshift", "ST_FastTimeshift_A")
            {
                Description = "Deals a very Agonizing amount of damage to the Opposing party member and Wards them.\nRelocate to an unoccupied position.",
                Rarity = Rarity.Common,
                AnimationTarget = Targeting.Slot_Front,
                Visuals = LoadedAssetsHandler.GetEnemyAbility("KatDefrag_A").visuals,
                Effects =
                [
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 10, Targeting.Slot_Front),
                    Effects.GenerateEffect(getWarded, 2, Targeting.Slot_Front),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveToRandomEmptyTileEffect>(), 1, Targeting.Slot_SelfSlot),
                ],
            };
            fastTimeshift.AddIntentsToTarget(Targeting.Slot_Front, ["Damage_7_10", "Status_Warded"]);
            fastTimeshift.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Swap_Mass"]);

            futureYinimroFast.AddEnemyAbilities([
                fastCausality,
                fastAeon, 
                fastTimeshift
                ]);


            //Slow Abilities:
            //Causality Collapser: Inflicts a painful amount of Atrophy to the Opposing, Left, and Right party members.\nIf there is any party members in the Far (and Farther) Left or Right positions, do it again.
            //Aeon Gear: Inflicts an Agonizing amount of Collapse to everyone that manually moved this round.
            //Timeshift: Might move to a random position. If not, apply 1 Sealed to the Opposing party member.\nInflict an Agonizing amount of Atrophy to the Opposing party member.


            StatusEffect_Apply_Effect getAtrophy = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            getAtrophy._Status = StatusField.GetCustomStatusEffect("Atrophy_ID");

            StatusEffect_Apply_Effect atrophyByPrevious = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            atrophyByPrevious._Status = StatusField.GetCustomStatusEffect("Atrophy_ID");
            atrophyByPrevious._MultPreviousExitValueForEntry = true;

            Ability slowCausality = new(fastCausality.ability._abilityName, "ST_SlowCausality_A")
            {
                Description = "Deals a Painful amount of damage to the Far Left and Right party members. Inflicts equal Atrophy to the Opposing, Left, and Right party members.",
                AnimationTarget = Targeting.Slot_FrontAndSides,
                Visuals = SorasToybox.CrossMod.SaltEnemies ? LoadedAssetsHandler.GetEnemyAbility("Breakdown_A").visuals : Visuals.Crush,
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(damageFucker, 5, Targeting.Slot_OpponentFarSides),
                    Effects.GenerateEffect(atrophyByPrevious, 1, Targeting.Slot_FrontAndSides),
                ]

            };
            slowCausality.AddIntentsToTarget(Targeting.Slot_OpponentFarSides, ["Damage_3_6"]);
            slowCausality.AddIntentsToTarget(Targeting.Slot_FrontAndSides, ["Status_Atrophy"]);


            TargetingUnit_ManuallyMoved manuallyMoved = ScriptableObject.CreateInstance<TargetingUnit_ManuallyMoved>();
            StatusEffect_Apply_Effect getCollapse = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            getCollapse._Status = StatusField.GetCustomStatusEffect("Collapse_ID");

            

            Ability slowAeon = new(fastAeon.ability._abilityName, "ST_SlowAeon_A")
            {
                Description = "Inflicts a very Agonizing amount of Collapse to everyone that manually moved this round.\nIf that fails, greatly heal the Opposing party member.",
                Rarity = Rarity.Common,
                Visuals = LoadedAssetsHandler.GetEnemyAbility("KatExtraction_A").visuals,
                AnimationTarget = manuallyMoved,
                Effects =
                [
                    Effects.GenerateEffect(getCollapse, 10, manuallyMoved),
                    Effects.GenerateEffect(aeonGearVisuals, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(false, 1)),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<HealEffect>(), 14, Targeting.Slot_Front,  Effects.CheckPreviousEffectCondition(false, 2)),
                    ]
            };
            slowAeon.AddIntentsToTarget(manuallyMoved, ["Status_Collapse"]);
            slowAeon.AddIntentsToTarget(Targeting.Slot_Front, [nameof(IntentType_GameIDs.Heal_11_20)]);


            AnimationVisualsEffect slowTimeshiftVisuals = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            slowTimeshiftVisuals._visuals = LoadedAssetsHandler.GetEnemyAbility("KatDefrag_A").visuals;
            slowTimeshiftVisuals._animationTarget = Targeting.Slot_Front;

            Ability slowTimeshift = new(fastTimeshift.ability._abilityName, "ST_SlowTimeshift_A")
            {
                Description = "Might move to a random unoccupied position. If not, Seal the Opposing party member.\nInflicts a very Agonizing amount of Atrophy to the Opposing party member.",
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveToRandomEmptyTileEffect>(), 1, Targeting.Slot_SelfSlot, Effects.ChanceCondition(50)),
                    Effects.GenerateEffect(slowTimeshiftVisuals, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(getSealed, 2, Targeting.Slot_Front, Effects.CheckPreviousEffectCondition(false, 2)),
                    Effects.GenerateEffect(getAtrophy, 10, Targeting.Slot_Front),

                ],
            };

            slowTimeshift.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Swap_Mass"]);
            slowTimeshift.AddIntentsToTarget(Targeting.Slot_Front, ["Status_Atrophy", "Status_Sealed"]);

            futureYinimroSlow.AddEnemyAbilities([
                slowCausality,
                slowAeon,
                slowTimeshift
                ]);

            //now to define the reborns
            PlayCustomSoundEffect woahImInSpaceCuba = ScriptableObject.CreateInstance<PlayCustomSoundEffect>();
            woahImInSpaceCuba._Sound = "event:/SorasSFX/Enemies/FutureYinimro/FutureYSwitch";

            CasterTransformationEffect becomeFast = ScriptableObject.CreateInstance<CasterTransformationEffect>();
            becomeFast._maintainMaxHealth = true;
            becomeFast._maintainTimelineAbilities = true;
            becomeFast._currentToMaxHealth = false;
            becomeFast._fullyHeal = false;
            becomeFast._enemyTransformation = futureYinimroFast.enemy;
            becomeFast._characterTransformation = "Nowak_CH";

            CasterTransformationEffect becomeSlow = ScriptableObject.CreateInstance<CasterTransformationEffect>();
            becomeSlow._maintainMaxHealth = true;
            becomeSlow._maintainTimelineAbilities = true;
            becomeSlow._currentToMaxHealth = false;
            becomeSlow._fullyHeal = false;
            becomeSlow._enemyTransformation = futureYinimroSlow.enemy;
            becomeSlow._characterTransformation = "Nowak_CH";


            futureYinimroRebornToFast.conditions = Passives.RebornToInHerImage.conditions;
            futureYinimroRebornToFast._triggerOn = Passives.RebornToInHerImage._triggerOn;
            futureYinimroRebornToFast.effects =
                [
                Effects.GenerateEffect(woahImInSpaceCuba, 1, Targeting.Slot_SelfSlot),
                Effects.GenerateEffect(becomeFast, 1, Targeting.Slot_SelfSlot),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<FixCasterTimelineIntentsEffect>(), 1, Targeting.Slot_SelfSlot),
                ];

            futureYinimroRebornToSlow.conditions = Passives.RebornToInHerImage.conditions;
            futureYinimroRebornToSlow._triggerOn = Passives.RebornToInHerImage._triggerOn;
            futureYinimroRebornToSlow.effects =
                [
                Effects.GenerateEffect(woahImInSpaceCuba, 1, Targeting.Slot_SelfSlot),
                Effects.GenerateEffect(becomeSlow, 1, Targeting.Slot_SelfSlot),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<FixCasterTimelineIntentsEffect>(), 1, Targeting.Slot_SelfSlot),
                ];

            futureYinimroFast.AddEnemy(true, true, false);
            futureYinimroSlow.AddEnemy(true, true, false);
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENEMIES] Added Future Yinimro.");
            }

        }
    }
}
