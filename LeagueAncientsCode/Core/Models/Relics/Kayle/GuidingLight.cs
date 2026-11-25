using BaseLib.Utils;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace LeagueAncients.Core.Models.Relics;

/// <summary>
///     Reduces the cost of the first attack each turn
/// </summary>
[Pool(typeof(EventRelicPool))]
public class GuidingLight : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    // TODO: Make it be only the first
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal currentCost, out decimal modifiedCost)
    {
        if (card.Type is CardType.Attack)
        {
            modifiedCost = currentCost - 1;
            return true;
        }

        modifiedCost = currentCost;
        return false;
    }
}