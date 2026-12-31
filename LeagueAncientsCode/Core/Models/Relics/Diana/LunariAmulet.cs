using BaseLib.Utils;
using LeagueAncients.Core.Models;
using LeagueAncients.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace LeagueAncients.Core.Models.Relics;

/// Enchant cards with Luna
[Pool(typeof(EventRelicPool))]
public class LunariAmulet : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..HoverTipFactory.FromEnchantment<Luna>()];
    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, DynamicVars.Cards.IntValue);
        var canoncialLuna = ModelDb.Enchantment<Luna>();
        foreach (var item in await CardSelectCmd.FromDeckForEnchantment(Owner, canoncialLuna, 1, prefs))
        {
            CardCmd.Enchant(canoncialLuna.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
    }
}