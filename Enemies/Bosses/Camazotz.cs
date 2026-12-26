using SorasToybox.CustomEffects;
using SorasToybox.CustomOther;
using System;
using System.Collections.Generic;
using System.Text;

namespace SorasToybox.Enemies
{
    public class Camazotz
    {
        public static void Add()
        {
            MirrorPositionEffect swapMirror = ScriptableObject.CreateInstance<MirrorPositionEffect>();

            
            SwapToSidesEffect swapSides = ScriptableObject.CreateInstance<SwapToSidesEffect>();

            StatusEffectCheckerEffect hasOverclock = ScriptableObject.CreateInstance<StatusEffectCheckerEffect>();
            hasOverclock._status = StatusField.GetCustomStatusEffect("Overclock_ID");

            StatusEffect_Apply_Effect giveOverclock = ScriptableObject.CreateInstance<StatusEffect_Apply_Effect>();
            giveOverclock._Status = StatusField.GetCustomStatusEffect("Overclock_ID");

            ChangeHealthColorEffect turnGrey = ScriptableObject.CreateInstance<ChangeHealthColorEffect>();
            turnGrey.color = Pigments.Grey;

            ChangeHealthColorEffect turnWhite = ScriptableObject.CreateInstance<ChangeHealthColorEffect>();
            turnWhite.color = Pigments.GetPigmentWithID("White");

            DamageWithStatusBonusEffect antiOverclockDamage = ScriptableObject.CreateInstance<DamageWithStatusBonusEffect>();
            antiOverclockDamage._bonusStacking = false;
            antiOverclockDamage._bonusAmount = 5;
            antiOverclockDamage._status = StatusField.GetCustomStatusEffect("Overclock_ID");


            Enemy camazotz = new("Camazotz", "Camazotz_BOSS")
            {
                Health = 300,
                HealthColor = LoadedDBsHandler.PigmentDB.GetPigment("White"),
                Size = 1,
                CombatSprite = ResourceLoader.LoadSprite("TimelineCamazotzBoss", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("noCorpse", new Vector2(0.5f, 0f), 32),
                OverworldAliveSprite = ResourceLoader.LoadSprite("TimelineCamazotzBoss", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/SorasSFX/Enemies/Camazotz/CamazotzHurt",
                DeathSound = "event:/SorasSFX/Enemies/Camazotz/CamazotzDie",
            };
            camazotz.AddPassives([Passives.GetCustomPassive("ST_Deathbound_PA"), Passives.Forgetful, Passives.Slippery]);
            camazotz.PrepareEnemyPrefab("Assets/ToyboxEnemies/Camazotz/Camazotz_BOSS.prefab", SorasToybox.assetbundle, SorasToybox.assetbundle.LoadAsset<GameObject>("Assets/ToyboxEnemies/Camazotz/CamazotzGibs.prefab").GetComponent<ParticleSystem>());

            /*Whitewash
            Change the Opposing party member to Grey. If that fails, deal a Painful amount of damage to them and turn them White.
            Overclocks the Opposing party member.
            */

            Ability whitewash = new("Whitewash", "ST_Whitewash_A")
            {
                Description = "Change the Opposing party member to Grey.\nIf that fails, deal a Painful amount of damage to them and turn them White. Deals more damage to Overclocked party members.\nOverclocks the Opposing party member.",
                Priority = Priority.Normal,
                Rarity = Rarity.Common,
                AnimationTarget = Targeting.Slot_Front,
                Visuals = Visuals.Doused,
                Effects =
                [
                    Effects.GenerateEffect(turnGrey, 1, Targeting.Slot_Front),
                    Effects.GenerateEffect(antiOverclockDamage, 5, Targeting.Slot_Front, Effects.CheckPreviousEffectCondition(false, 1)),
                    Effects.GenerateEffect(turnWhite, 1, Targeting.Slot_Front, Effects.CheckPreviousEffectCondition(false, 2)),
                    Effects.GenerateEffect(giveOverclock, 2, Targeting.Slot_Front),
                    ]
            };
            whitewash.AddIntentsToTarget(Targeting.Slot_Front, ["Mana_Modify", "Damage_3_6", "Status_Overclock"]);
            /*Dogpile
            If the Opposing party member is Overclocked, deals a Painful amount of damage to the Left and Right party members.
            Otherwise, deals a Painful amount of damage to the Opposing party member and Overclocks them.
            Mirrors this enemy's position.
            */
            AnimationVisualsEffect dogpileSuccessVis = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            dogpileSuccessVis._visuals = Visuals.Contusion;
            dogpileSuccessVis._animationTarget = Targeting.Slot_OpponentSides;

            AnimationVisualsEffect dogpileFailVis = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            dogpileFailVis._visuals = Visuals.Contusion;
            dogpileFailVis._animationTarget = Targeting.Slot_Front;


            TargetPerformEffectViaSubaction dogpileSubact = ScriptableObject.CreateInstance<TargetPerformEffectViaSubaction>();
            dogpileSubact.effects =
                [
                    Effects.GenerateEffect(swapMirror, 1, Targeting.Slot_SelfSlot),
                ];

            CheckHasUnitEffect checkFirstFuckface = ScriptableObject.CreateInstance<CheckHasUnitEffect>();


            Ability dogpile = new("Dogpile", "ST_Dogpile_A")
            {
                Description = "If the Opposing party member is Overclocked, deals a Painful amount of damage to the Left and Right party members. Deals more damage to Overclocked party members.\nOtherwise, Overclocks the Opposing party member.\nMirrors this enemy's position.",
                Rarity = Rarity.Common,
                Effects =
                [
                    Effects.GenerateEffect(checkFirstFuckface, 1, Targeting.Slot_Front),
                    Effects.GenerateEffect(hasOverclock, 1, Targeting.Slot_Front, Effects.CheckPreviousEffectCondition(true, 1)),
                    Effects.GenerateEffect(dogpileSuccessVis, 1, Targeting.Slot_SelfSlot, Effects.CheckMultiplePreviousEffectsCondition([true, true], [2, 1])),
                    Effects.GenerateEffect(antiOverclockDamage, 5, Targeting.Slot_OpponentSides, Effects.CheckMultiplePreviousEffectsCondition([true, true], [3, 2])),
                    Effects.GenerateEffect(dogpileFailVis, 1, Targeting.Slot_SelfSlot, Effects.CheckMultiplePreviousEffectsCondition([true, false], [4, 3])),
                    Effects.GenerateEffect(giveOverclock, 2, Targeting.Slot_Front, Effects.CheckMultiplePreviousEffectsCondition([true, false], [5, 4])),
                    Effects.GenerateEffect(dogpileSubact, 1, Targeting.Slot_SelfSlot),

                ]
            };
            dogpile.AddIntentsToTarget(Targeting.Slot_Front, ["Misc_Hidden", "Status_Overclock"]);
            dogpile.AddIntentsToTarget(Targeting.Slot_OpponentSides, ["Damage_3_6"]);
            dogpile.AddIntentsToTarget(TbazTargeting.MirrorAndSelf(true), ["Swap_Mass"]);

            /*Handicap
            Removes all Overclock from the Opposing party member.
            If successful, heals the Opposing party member.
            Gains twice as much Shield.
            */
            RemoveStatusEffectEffect noOverclock = ScriptableObject.CreateInstance<RemoveStatusEffectEffect>();
            noOverclock._status = StatusField.GetCustomStatusEffect("Overclock_ID");

            HealEffect heal = ScriptableObject.CreateInstance<HealEffect>();

            FieldEffect_Apply_Effect getShield = ScriptableObject.CreateInstance<FieldEffect_Apply_Effect>();
            getShield._Field = StatusField.Shield;
            getShield._UsePreviousExitValueAsMultiplier = true;

            SpecificEnemiesTargeting targetCamazotz = ScriptableObject.CreateInstance<SpecificEnemiesTargeting>();
            targetCamazotz.targetUnitAllySlots = true;
            targetCamazotz.getAllUnitSelfSlots = true;
            targetCamazotz._enemies = ["Camazotz_BOSS"];
            targetCamazotz.slotOffsets = [0];

            Ability handicap = new("Handicap", "ST_Handicap_A")
            {
                Description = "Removes all Overclock from the Opposing party member.\nIf successful, heals the Opposing party member.\nApplies twice as much Shield to Camazotz.",
                Rarity = Rarity.Common,
                Visuals = Visuals.UglyOnTheInside,
                AnimationTarget = Targeting.Slot_Front,
                Effects =
                [
                    Effects.GenerateEffect(noOverclock, 1, Targeting.Slot_Front),
                    Effects.GenerateEffect(heal, 6, Targeting.Slot_Front, Effects.CheckPreviousEffectCondition(true, 1)),
                    Effects.GenerateEffect(getShield, 2, targetCamazotz, Effects.CheckPreviousEffectCondition(true, 2)),
                ]
            };
            handicap.AddIntentsToTarget(Targeting.Slot_Front, ["Rem_Status_Overclock", nameof(IntentType_GameIDs.Heal_5_10)]);
            handicap.AddIntentsToTarget(targetCamazotz, ["Field_Shield"]);

            camazotz.AddEnemyAbilities([
                whitewash, dogpile, handicap,
            ]);

            camazotz.AddEnemy(true, false, false);

            //unlcok shit pleaseeeee
            string achievementID = "CamazotzBoss_ACH";
            string unlockID = "Camazotz_BOSS";
            string itemID = "WhiteCollar_SW";


            BackwardsUnlockCompatibility.TryLockItemBehindAchievement(achievementID, itemID);
            UnlockableModData unlockData = new UnlockableModData(unlockID);
            unlockData.hasModdedAchievementUnlock = true;
            unlockData.moddedAchievementID = achievementID;
            unlockData.hasItemUnlock = true;
            unlockData.items = [itemID];

            ListedUnlockCheck unlockCheck = ScriptableObject.CreateInstance<ListedUnlockCheck>();
            unlockCheck.unlockID = unlockID;
            unlockCheck.unlockData = unlockData;
            Unlocks.AddUnlock_BeatBoss(unlockCheck);

            ModdedAchievements erebusAchievement = new ModdedAchievements("The Exterminator", "Slay Camazotz.", ResourceLoader.LoadSprite("Ach_Boss_Camazotz", null, 32, null), achievementID);
            erebusAchievement.AddNewAchievementToInGameCategory(AchievementCategoryIDs.BossesTitleLabel);
            if (SorasToybox.extradebug.Value)
            {
                UnityEngine.Debug.Log("[BOSSES] Added Camazotz.");
            }
        }
    }
}
