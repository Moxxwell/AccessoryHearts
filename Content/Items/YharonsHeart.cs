using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AccessoryHearts.Content.Players;
using System.Collections.Generic;

namespace AccessoryHearts.Content.Items;

public class YharonsHeart : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.UseSound = SoundID.Item4;
        Item.consumable = true;
        Item.rare = ItemRarityID.Red;
        Item.value = Item.sellPrice(platinum: 1);
    }

    public override bool CanUseItem(Player player)
    {
        return !player.GetModPlayer<HeartPlayer>().usedYharonsHeart 
            && !player.GetModPlayer<HeartPlayer>().usedTerrariaHeart;
    }

    public override bool? UseItem(Player player)
    {
        player.GetModPlayer<HeartPlayer>().usedYharonsHeart = true;
        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        float pulse = (float)((System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f) + 1f) / 2f);

        Color pulseColor = Color.Lerp(new Color(255, 80, 30), new Color(255, 200, 80), pulse);

        foreach (var line in tooltips)
        {
            if (line.Name == "ItemName")
            {
                line.OverrideColor = pulseColor;
            }
        }

        tooltips.Add(new TooltipLine(Mod, "AccessorySlotText", "Permanently increases the number of accessory slots"));
        tooltips.Add(new TooltipLine(Mod, "FlavorText", "It burns with the fury of a dragon that refused to die."));
    }
}