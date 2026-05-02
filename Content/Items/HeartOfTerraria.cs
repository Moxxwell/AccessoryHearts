using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Terraria.UI.Chat;
using System.Collections.Generic;
using AccessoryHearts.Content.Players;

namespace AccessoryHearts.Content.Items;

public class HeartOfTerraria : ModItem
{
    private void PrintCalamityLootContainers()
    {
        if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity))
        {
            Main.NewText("CalamityMod not found.", Color.Red);
            return;
        }

        Main.NewText("=== Calamity loot containers ===", Color.Cyan);

        foreach (ModItem modItem in calamity.GetContent<ModItem>())
        {
            string internalName = modItem.Name;
            string displayName = Lang.GetItemNameValue(modItem.Type);

            if (internalName.Contains("Bag") ||
                internalName.Contains("Treasure") ||
                internalName.Contains("Coffer") ||
                displayName.Contains("Bag") ||
                displayName.Contains("Treasure") ||
                displayName.Contains("Coffer"))
            {
                Main.NewText($"{internalName} | Type: {modItem.Type} | {displayName}", Color.LightGray);
            }
        }
    }

    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.UseSound = SoundID.Item4;
        Item.consumable = true;
        Item.rare = ItemRarityID.Purple;
        Item.value = Item.sellPrice(platinum: 5);
    }

    public override bool CanUseItem(Player player)
    {
        HeartPlayer hp = player.GetModPlayer<HeartPlayer>();

        bool anyHeartUsed =
            player.extraAccessory ||
            hp.usedHeartOfNature ||
            hp.usedCelestialHeart ||
            hp.usedYharonsHeart ||
            hp.usedTerrariaHeart;

        if (anyHeartUsed)
        {
            if (player.whoAmI == Main.myPlayer)
                Main.NewText("The Heart deemed you as unworthy...", Color.DarkRed);

            return false;
        }

        return true;
    }

    public override bool? UseItem(Player player)
    {
        HeartPlayer hp = player.GetModPlayer<HeartPlayer>();

        player.extraAccessory = true;
        hp.usedHeartOfNature = true;
        hp.usedCelestialHeart = true;
        hp.usedYharonsHeart = true;
        hp.usedTerrariaHeart = true;

        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        Player player = Main.LocalPlayer;
        HeartPlayer hp = player.GetModPlayer<HeartPlayer>();

        tooltips.Add(new TooltipLine(Mod, "AccessorySlotText", "Permanently adds 5 accessory slots"));
        tooltips.Add(new TooltipLine(Mod, "FlavorText", "A true test of virtue and strength."));

        bool anyHeartUsed =
            player.extraAccessory ||
            hp.usedHeartOfNature ||
            hp.usedCelestialHeart ||
            hp.usedYharonsHeart ||
            hp.usedTerrariaHeart;

        string conditionText = anyHeartUsed
            ? "A heart has been consumed. How virtueless..."
            : "Your virtue is truly remarkable";

        tooltips.Add(new TooltipLine(Mod, "ConditionText", conditionText)
        {
            OverrideColor = new Color(120, 120, 120)
        });
    }

    public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
    {
        if (line.Name != "ItemName")
            return true;

        string text = line.Text;
        Vector2 position = new Vector2(line.X, line.Y);

        SpriteBatch spriteBatch = Main.spriteBatch;
        DynamicSpriteFont font = FontAssets.MouseText.Value;

        float time = Main.GlobalTimeWrappedHourly;

        float scale = 1f + 0.12f * (float)((System.Math.Sin(time * 5f) + 1f) / 2f);

        Vector2 size = ChatManager.GetStringSize(font, text, Vector2.One);
        Vector2 center = position + size / 2f;

        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            center,
            Color.Black * 0.65f,
            0f,
            size / 2f,
            new Vector2(scale)
        );

        Vector2 drawPos = position;

        Vector2[] outlineOffsets =
        {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
        };

        for (int i = 0; i < text.Length; i++)
        {
            string letter = text[i].ToString();

            float hue = (i * 0.08f - time * 0.8f) % 1f;
            if (hue < 0f)
                hue += 1f;

            Color color = Main.hslToRgb(hue, 1f, 0.6f);

            Vector2 letterSize = ChatManager.GetStringSize(font, letter, Vector2.One);

            foreach (Vector2 offset in outlineOffsets)
            {
                ChatManager.DrawColorCodedString(
                    spriteBatch,
                    font,
                    letter,
                    drawPos + offset,
                    Color.Black,
                    0f,
                    Vector2.Zero,
                    Vector2.One
                );
            }

            ChatManager.DrawColorCodedString(
                spriteBatch,
                font,
                letter,
                drawPos,
                color,
                0f,
                Vector2.Zero,
                Vector2.One
            );

            drawPos.X += letterSize.X;
        }

        return false;
    }
}