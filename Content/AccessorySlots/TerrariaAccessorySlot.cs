using Terraria.ModLoader;
using AccessoryHearts.Content.Players;

namespace AccessoryHearts.Content.AccessorySlots;

public class TerrariaAccessorySlot : ModAccessorySlot
{
    public override bool IsEnabled()
    {
        return Player.GetModPlayer<HeartPlayer>().usedTerrariaHeart;
    }
}