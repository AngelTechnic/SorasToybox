using BrutalAPI.Items;
using SorasToybox.CustomEffects;
using SorasToybox.CustomOther;
using System;
using System.Collections.Generic;
using System.Text;

namespace SorasToybox.Items
{
    public class WhiteCollar
    {
        public static void Add()
        {
            //White Collar, shop 5
            //"Because I said so."
            //Turn all grey enemies white on combat start. Consume 5 pigment when you use an ability.
            SpecificOpponentsByHealthColorIDTargeting greyEnemies = ScriptableObject.CreateInstance<SpecificOpponentsByHealthColorIDTargeting>();
            greyEnemies._colorID = "Grey";
            greyEnemies.getAllUnitSelfSlots = false;
            greyEnemies.targetUnitAllySlots = true;
            greyEnemies.slotOffsets = [0];

            ChangeHealthColorEffect notGrey = ScriptableObject.CreateInstance<ChangeHealthColorEffect>();
            notGrey.color = Pigments.GetPigmentWithID("White");

            ConsumeRandomManaEffect spoggleLarp = ScriptableObject.CreateInstance<ConsumeRandomManaEffect>();

            DoublePerformEffect_Item whiteCollar = new("ST_WhiteCollar_ID")
            {
                Item_ID = "WhiteCollar_SW",
                Name = "White Collar",
                Flavour = "\"Look at how *little* you matter to me.\"",
                Description = "Turn all Grey enemies White at the start of the fight.\nConsume 5 pigment when you use an ability.",
                ShopPrice = 3,
                IsShopItem = true,
                StartsLocked = true,
                Icon = ResourceLoader.LoadSprite("item_whitecollar"),
                TriggerOn = TriggerCalls.OnCombatStart,
                Effects =
                [
                    Effects.GenerateEffect(notGrey, 1, greyEnemies),
                ],
                SecondaryTriggerOn = [TriggerCalls.OnAbilityUsed],
                SecondaryEffects = [Effects.GenerateEffect(spoggleLarp, 5, Targeting.Slot_SelfSlot)],
                OnUnlockUsesTHE = true,
            };

            //Unlock this
            ItemUtils.AddItemToShopStatsCategoryAndGamePool(whiteCollar.item, new ItemModdedUnlockInfo(whiteCollar.Item_ID, ResourceLoader.LoadSprite("item_whitecollar_locked", null, 32, null), "CamazotzBoss_ACH"));
            if (SorasToybox.extradebug.Value)
            {
                Debug.Log("[ITEMS] Added the White Collar.");
            }
        }
    }
}
