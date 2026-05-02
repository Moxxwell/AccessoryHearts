using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AccessoryHearts.Content.Players;

public class HeartPlayer : ModPlayer
{
    public bool usedHeartOfNature;
    public bool usedYharonsHeart;
    public bool usedCelestialHeart;
    public bool usedTerrariaHeart;

    public override void SaveData(TagCompound tag)
    {
        tag["usedHeartOfNature"] = usedHeartOfNature;
        tag["usedYharonsHeart"] = usedYharonsHeart;
        tag["usedCelestialHeart"] = usedCelestialHeart;
        tag["usedTerrariaHeart"] = usedTerrariaHeart;
    }

    public override void LoadData(TagCompound tag)
    {
        usedHeartOfNature = tag.GetBool("usedHeartOfNature");
        usedYharonsHeart = tag.GetBool("usedYharonsHeart");
        usedCelestialHeart = tag.GetBool("usedCelestialHeart");
        usedTerrariaHeart = tag.GetBool("usedTerrariaHeart");
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        HeartPlayer clone = (HeartPlayer)targetCopy;

        clone.usedHeartOfNature = usedHeartOfNature;
        clone.usedYharonsHeart = usedYharonsHeart;
        clone.usedCelestialHeart = usedCelestialHeart;
        clone.usedTerrariaHeart = usedTerrariaHeart;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
    }
}