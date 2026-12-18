using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models.Enchantments;

public class Sol : LeagueAncientsEnchantmentModel
{
    public override bool IsStackable => false;
    public override bool HasExtraCardText => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    public override bool CanEnchant(CardModel card)
    {
        return card.EnergyCost is { CostsX: false };
    }

    protected override void OnEnchant()
    {
        Card.EnergyCost.UpgradeBy(DynamicVars.Energy.IntValue);
        //TODO: How to do replay
    }
}