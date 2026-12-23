using BaseLib.Utils;
using LeagueAncients.Core.Models;
using LeagueAncients.Core.Models.Potions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace LeagueAncients.Core.Models.Relics;

///
[Pool(typeof(EventRelicPool))]
public class MoonRocks : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPotion<Moonshine>()];
    public override bool HasUponPickupEffect => true;
    public override async Task AfterObtained() => await PotionCmd.TryToProcure<Moonshine>(Owner);
}