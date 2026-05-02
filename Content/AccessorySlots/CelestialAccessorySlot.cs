using Terraria.ModLoader;
using AccessoryHearts.Content.Players;

namespace AccessoryHearts.Content.AccessorySlots;

public class CelestialAccessorySlot : ModAccessorySlot
{
    public override bool IsEnabled()
    {
        return Player.GetModPlayer<HeartPlayer>().usedCelestialHeart;
    }
}