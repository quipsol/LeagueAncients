using LeagueAncients.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Content.Enchantments;

public class Luna : LeagueAncientsEnchantmentModel
{
    public override bool IsStackable => false;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    public override bool CanEnchant(CardModel card) => card.EnergyCost is { CostsX: false, Canonical: > 0 };

    protected override void OnEnchant()
    {
        Card.EnergyCost.UpgradeBy(-DynamicVars.Energy.IntValue);
        Card.AddKeyword(LaCardKeyword.Luna);
    }
}