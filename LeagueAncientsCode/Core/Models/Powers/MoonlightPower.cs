using MegaCrit.Sts2.Core.Entities.Powers;
using LeagueAncients.Core.Models.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models.Powers;


public class MoonlightPower : LeagueAncientsPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    
    public override CardLocation ModifyCardPlayResultLocation(CardModel card, bool isAutoPlay, ResourceInfo resources, CardLocation cardLocation)
    {
        if (card is not LunarRush || card.Owner.Creature != Applier) return cardLocation;
        cardLocation.pileType = PileType.Hand;
        PowerCmd.Remove(this);
        return cardLocation;
    }
}