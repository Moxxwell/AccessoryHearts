using Terraria;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using AccessoryHearts.Content.Players;

namespace AccessoryHearts.Content.Conditions;

public class NoHeartsUsedCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info)
    {
        Player player = info.player;
        HeartPlayer hp = player.GetModPlayer<HeartPlayer>();

        return !player.extraAccessory
            && !hp.usedHeartOfNature
            && !hp.usedCelestialHeart
            && !hp.usedYharonsHeart
            && !hp.usedTerrariaHeart;
    }

    public bool CanShowItemDropInUI() => true;

    public string GetConditionDescription()
    {
        return "Drops only if no hearts have been consumed";
    }
}