using BaseLib.Utils;
using LeagueAncients.Core.Models.Enchantments;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace LeagueAncients.Core.Models.Relics;

/// <summary>
///     Enchant some cards with <see cref="Rue" />
/// </summary>
[Pool(typeof(EventRelicPool))]
public class Bauble : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Rue>();

    public override async Task AfterObtained()
    {
        foreach (var item in await CardSelectCmd.FromDeckForEnchantment(Owner, ModelDb.Enchantment<Rue>(), 1,
                             new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, DynamicVars.Cards.IntValue)))
        {
            CardCmd.Enchant<Rue>(item, 1m);
            var nCardEnchantVfx = NCardEnchantVfx.Create(item);
            if (nCardEnchantVfx != null)
                NRun.Instance?.GlobalUi.CardPreviewContainer.AddChildSafely(nCardEnchantVfx);
        }
    }
}