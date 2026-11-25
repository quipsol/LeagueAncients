using BaseLib.Utils;
using LeagueAncients.Core.Models.Cards;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace LeagueAncients.Core.Models.Relics;

/// <summary>
///     Gain the other two Ancient offers. Obtain the curse <see cref="SoulShackles" />
/// </summary>
[Pool(typeof(EventRelicPool))]
public class SoulShacklesRelic : LeagueAncientsRelicModel
{
    private IEnumerable<RelicModel> _relics = null!;
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<SoulShackles>();

    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(Owner.RunState.CreateCard<SoulShackles>(Owner), PileType.Deck), 2f);
        foreach (var relicModel in _relics) await RelicCmd.Obtain(relicModel, Owner);
    }

    public void SetRewardRelics(IEnumerable<RelicModel?> relics)
    {
        _relics = relics.OfType<RelicModel>(); // Get rid of possible nulls
    }
}