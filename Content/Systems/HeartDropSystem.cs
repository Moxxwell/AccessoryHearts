using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using AccessoryHearts.Content.Items;
using AccessoryHearts.Content.Conditions;

namespace AccessoryHearts.Content.Systems;

public class HeartDropSystem : GlobalItem
{
    public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
    {
        if (item.type == ItemID.PlanteraBossBag)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeartOfNature>()));
        }

        if (item.type == ItemID.MoonLordBossBag)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CelestialHeart>()));
        }

        if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
        {
            if (calamity.TryFind<ModItem>("YharonBag", out ModItem yharonBag) &&
                item.type == yharonBag.Type)
            {
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<YharonsHeart>()));
            }

            if (calamity.TryFind<ModItem>("CalamitasCoffer", out ModItem scalBag) &&
                item.type == scalBag.Type)
            {
                itemLoot.Add(ItemDropRule.ByCondition(
                    new NoHeartsUsedCondition(),
                    ModContent.ItemType<HeartOfTerraria>()
                ));
            }
        }
    }
}