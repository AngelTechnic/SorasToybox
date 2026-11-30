using FMOD;
using SorasToybox.CustomEffects;
using SorasToybox.CustomOther;
using System;
using System.Collections.Generic;
using System.Text;
using static SorasToybox.Enemies.Dozer;

namespace SorasToybox.Enemies
{
    public class Zizlet
    {
        //thanks april
        public class ZizletDynamicMusicEffect : EffectSO
        {
            public static int Amount = 0;
            public static void Reset() => Amount = 0;
            public bool Add = true;
            public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
            {
                exitAmount = 0;
                bool GOING = Amount > 0;
                if (Add) Amount++;
                else Amount--;
                if ((Amount > 0) == GOING) return Amount > 0;
                if (Amount > 0)
                {
                    if (changeMusic != null)
                    {
                        try { changeMusic.Abort(); } catch { UnityEngine.Debug.LogWarning("zizlet thread failed to shut down."); }
                    }
                    changeMusic = new System.Threading.Thread(GO);
                    changeMusic.Start();
                }
                else
                {
                    if (changeMusic != null)
                    {
                        try { changeMusic.Abort(); } catch { UnityEngine.Debug.LogWarning("zizlet thread failed to shut down."); }
                    }
                    changeMusic = new System.Threading.Thread(STOP);
                    changeMusic.Start();
                }
                return Amount > 0;
            }

            public static System.Threading.Thread changeMusic;
            public static void GO()
            {
                int start = 0;
                if (CombatManager.Instance._stats.audioController.MusicCombatEvent.getParameterByName("ZizletHatched", out float num) == RESULT.OK) start = (int)num;
                //UnityEngine.Debug.Log("going: " + start);
                for (int i = start; i <= 100 && Amount > 0; i++)
                {
                    CombatManager.Instance._stats.audioController.MusicCombatEvent.setParameterByName("ZizletHatched", i);
                    System.Threading.Thread.Sleep(20);
                    //if (i > 95) UnityEngine.Debug.Log("we;re getting there properly");
                }
                //UnityEngine.Debug.Log("done");
            }
            public static void STOP()
            {
                int start = 0;
                if (CombatManager.Instance._stats.audioController.MusicCombatEvent.getParameterByName("ZizletHatched", out float num) == RESULT.OK) start = (int)num;
                //UnityEngine.Debug.Log("going: " + start);
                for (int i = start; i >= 0 && Amount <= 0; i--)
                {
                    CombatManager.Instance._stats.audioController.MusicCombatEvent.setParameterByName("ZizletHatched", i);
                    System.Threading.Thread.Sleep(20);
                    //if (i < 5) UnityEngine.Debug.Log("we;re getting there properly");
                }
                //UnityEngine.Debug.Log("done");
            }
        }
        public static void Add()
        {
            //velocity shorthand
            StatusEffect_SO velocity = StatusField.GetCustomStatusEffect("Velocity_ID");

            RemoveAmountStatusEffectEffect sortaNoVelocity = ScriptableObject.CreateInstance<RemoveAmountStatusEffectEffect>();
            sortaNoVelocity.statusId = velocity._StatusID;
            sortaNoVelocity.entryAsPercentage = true;

            StatusEffectCheckerEffect hasVelocity = ScriptableObject.CreateInstance<StatusEffectCheckerEffect>();
            hasVelocity._status = velocity;

            SwapToSidesEffect moveSides = ScriptableObject.CreateInstance<SwapToSidesEffect>();

            SwapToOneSideEffect moveLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            moveLeft._swapRight = false;

            SwapToOneSideEffect moveRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            moveRight._swapRight = true;

            MirrorPositionEffect moveMirror =ScriptableObject.CreateInstance<MirrorPositionEffect>();
            

            TargetPerformEffectViaSubaction wallbugSubact = ScriptableObject.CreateInstance<TargetPerformEffectViaSubaction>();
            wallbugSubact.effects = 
                [
                    Effects.GenerateEffect(moveLeft, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveLeft, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveLeft, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveLeft, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveLeft, 1, Targeting.Slot_SelfSlot),
                ];

            TargetPerformEffectViaSubaction edgebugSubact = ScriptableObject.CreateInstance<TargetPerformEffectViaSubaction>();
            edgebugSubact.effects =
                [
                    Effects.GenerateEffect(moveRight, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveRight, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveRight, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveRight, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(moveRight, 1, Targeting.Slot_SelfSlot),
                ];

            Enemy zizlet = new("Zizlet", "Zizlet_EN")
            {
                Size = 1,
                Health = 72,
                HealthColor = LoadedDBsHandler.PigmentDB.GetPigment("EntropicBase"),
                CombatSprite = ResourceLoader.LoadSprite("TimelineZizlet", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("DeadZizEgg", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineZizlet", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/SorasSFX/Enemies/Zizlet/ZizletHurt",
                DeathSound = "event:/SorasSFX/Enemies/Zizlet/ZizletDie",
                UnitTypes = ["Primal", "Robot", "Bird"],
            };
            zizlet.PrepareEnemyPrefab("Assets/ToyboxEnemies/Zizlet/Zizlet Enemy.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/Freezer/FreezerGibs.prefab").GetComponent<ParticleSystem>());

            ZizletDynamicMusicEffect add = ScriptableObject.CreateInstance<ZizletDynamicMusicEffect>();
            add.Add = true;
            ZizletDynamicMusicEffect remove = ScriptableObject.CreateInstance<ZizletDynamicMusicEffect>();
            remove.Add = false;

            zizlet.AddPassives([Passives.GetCustomPassive("Thrombophilia_PA"), Passives.GetCustomPassive("Speedrunner_PA"), Passives.Infantile]);

            DamageEffect damage = ScriptableObject.CreateInstance<DamageEffect>();

            TargetPerformEffectViaSubaction boxboostSubact = ScriptableObject.CreateInstance<TargetPerformEffectViaSubaction>();
            boxboostSubact.effects =
                [
                    Effects.GenerateEffect(moveSides, 1, Targeting.Slot_SelfSlot),
                ];

            Ability boxboost = new("Boxboost", "ST_ZizBoxboost_A")
            {
                Description = "If this enemy has no Velocity, it gains a Deadly amount via brute force.\nMoves Left or Right.",
                Visuals = SorasToybox.CrossMod.SaltEnemies ? LoadedAssetsHandler.GetEnemyAbility("Scarecrow_Statue_A").visuals : Visuals.Melt,
                AnimationTarget = Targeting.Slot_SelfAll,
                Cost = [Pigments.Purple],
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(hasVelocity, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(damage, 12, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(false, 1)),
                    Effects.GenerateEffect(boxboostSubact, 1, Targeting.Slot_SelfSlot),
                ],
            };
            boxboost.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Status_Velocity", "Damage_11_15", "Swap_Sides"]);



            Ability saveload = new("Saveload", "ST_ZizSaveload_A")
            {
                Description = "Mirrors this enemy's position.\nRemoves half of this enemy's Velocity.",
                Cost = [Pigments.Purple],
                Visuals = LoadedAssetsHandler.GetEnemyAbility("KatExtraction_A").visuals,
                AnimationTarget = TbazTargeting.MirrorAndSelf(true),
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(moveMirror, 1, Targeting.Slot_SelfSlot),
                    Effects.GenerateEffect(sortaNoVelocity, 50, Targeting.Slot_SelfSlot),
                ],
            };
            saveload.AddIntentsToTarget(TbazTargeting.MirrorAndSelf(true), [nameof(IntentType_GameIDs.Swap_Mass)]);
            saveload.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Rem_Status_Velocity"]);

            Targetting_Furthest_Unit_To_Side rightmostAlly = ScriptableObject.CreateInstance<Targetting_Furthest_Unit_To_Side>();
            rightmostAlly.getAllies = true;
            rightmostAlly._rightmost = true;
            rightmostAlly._offset = [0];

            Targetting_Furthest_Unit_To_Side leftmostAlly = ScriptableObject.CreateInstance<Targetting_Furthest_Unit_To_Side>();
            leftmostAlly.getAllies = true;
            leftmostAlly._leftmost = true;
            leftmostAlly._offset = [0];

            Ability wallbug = new("Wallbug", "ST_ZizWallbug_A")
            {
                Description = "Moves the Rightmost enemy as far Left as possible.",
                Visuals = Visuals.Bosch,
                AnimationTarget = rightmostAlly,
                Cost = [Pigments.Red, Pigments.Red],
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(wallbugSubact, 1, rightmostAlly),
                    Effects.GenerateEffect(wallbugSubact, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(false, 1)),

                ],
            };
            wallbug.AddIntentsToTarget(rightmostAlly, ["Swap_Left"]);
            wallbug.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Misc_Hidden"]);
            Ability edgebug = new("Edgebug", "ST_ZizEdgebug_A")
            {
                Description = "Moves the Leftmost enemy as far Right as possible.",
                Visuals = Visuals.Bosch,
                AnimationTarget = leftmostAlly,
                Cost = [Pigments.Red, Pigments.Red],
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(edgebugSubact, 1, leftmostAlly),
                    Effects.GenerateEffect(edgebugSubact, 1, Targeting.Slot_SelfSlot, Effects.CheckPreviousEffectCondition(false, 1)),

                ],
            };
            edgebug.AddIntentsToTarget(leftmostAlly, ["Swap_Right"]);
            edgebug.AddIntentsToTarget(Targeting.Slot_SelfAll, ["Misc_Hidden"]);

            zizlet.CombatEnterEffects = new EffectInfo[]
            {
                Effects.GenerateEffect(add,1),
                //Effects.GenerateEffect(ScriptableObject.CreateInstance<AmalgaDropFishEffect>(), 3)
            };
            zizlet.CombatExitEffects = new EffectInfo[]
            {
                Effects.GenerateEffect(remove,1),
                //Effects.GenerateEffect(ScriptableObject.CreateInstance<AmalgaDropFishEffect>(), 3)
            };


            zizlet.AddEnemyAbilities([
                boxboost,
                saveload,
                wallbug,
                edgebug,
                ]);
            zizlet.AddEnemy(true, true, false);



            //Egg here
            CasterTransformationEffect hatch = ScriptableObject.CreateInstance<CasterTransformationEffect>();
            hatch._fullyHeal = false;
            hatch._maintainMaxHealth = true;
            hatch._currentToMaxHealth = false;
            hatch._enemyTransformation = zizlet.enemy;

            Enemy zizletEgg = new("Zizlet Egg", "ZizletEgg_EN")
            {
                Size = 1,
                Health = 72,
                HealthColor = LoadedDBsHandler.PigmentDB.GetPigment("EntropicBase"),
                CombatSprite = ResourceLoader.LoadSprite("TimelineZizEgg", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("DeadZizEgg", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineZizEgg", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/SorasSFX/Enemies/Zizlet/ZizletHurt",
                DeathSound = "event:/SorasSFX/Enemies/Zizlet/ZizletDie",
                UnitTypes = ["Primal", "Robot", "Bird"],
            };
            zizletEgg.PrepareEnemyPrefab("Assets/ToyboxEnemies/Zizlet/Zizlet Egg.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/Freezer/FreezerGibs.prefab").GetComponent<ParticleSystem>());

            zizletEgg.AddPassives([Passives.Inanimate, Passives.Infantile]);

            Ability architect = new("Architect", "ST_ZizEggHatch_A")
            {
                Description = "\"With barely any time to register its own sapience, this offspring of a mechanical planetary guardian is thrust into battle.\"",
                Visuals = Visuals.Egg,
                AnimationTarget = Targeting.Slot_SelfAll,
                Rarity = Rarity.Impossible,
                Effects =
                [
                    Effects.GenerateEffect(hatch),
                ],
            };
            architect.AddIntentsToTarget(Targeting.Slot_SelfAll, [nameof(IntentType_GameIDs.Other_Transform_Instument)]);

            QueueTimelineAbilityByNameEffect napTime = ScriptableObject.CreateInstance<QueueTimelineAbilityByNameEffect>();
            napTime._abilityName = architect.ability._abilityName;

            //Setting up patient here
            PerformEffectPassiveAbility patientPassive = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            patientPassive.name = "ST_PatientZizEgg_PA";
            patientPassive._passiveName = architect.ability._abilityName;
            patientPassive.m_PassiveID = "Patient";
            patientPassive.passiveIcon = ResourceLoader.LoadSprite("IconPatient");
            patientPassive._characterDescription = "party members can't queue into the timeline, ya know - maybe it could work like windup, though...";
            patientPassive._enemyDescription = "When the player turn ends, this enemy queues the ability \"Architect\".";
            patientPassive._triggerOn = [TriggerCalls.OnPlayerTurnEnd_ForEnemy];
            patientPassive.effects = [
                Effects.GenerateEffect(napTime, 1, Targeting.Slot_SelfSlot),
            ];
            Passives.AddCustomPassiveToPool("ST_PatientZizEgg_PA", "Architect", patientPassive);
            zizletEgg.AddPassive(patientPassive);

            zizletEgg.AddEnemyAbilities([architect]);
            zizletEgg.AddEnemy(false, false, false);

            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[ENEMIES] Added Birds.");
            }

        }
    }
}
