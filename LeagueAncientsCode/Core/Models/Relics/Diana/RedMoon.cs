using System.Diagnostics.Tracing;
using BaseLib.Utils;
using LeagueAncients.Core.Models;
using LeagueAncients.Core.Models.Cards;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace LeagueAncients.Core.Models.Relics;

///
[Pool(typeof(EventRelicPool))]
public class RedMoon : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CrescentStrike>(), HoverTipFactory.FromCard<LunarRush>()];
    public override bool HasUponPickupEffect => true;
    public override async Task AfterObtained()
    
    {
        var strikes = Owner.Deck.Cards.Where(c => c.Rarity is CardRarity.Basic && c.Tags.Contains(CardTag.Strike)).ToList();
        var transformations = strikes.Select(c => new CardTransformation(c, CreateCrescentStrikeFromOriginal(c, true)));
        await CardCmd.Transform(transformations, Owner.PlayerRng.Transformations);
        
        
        for (var i = 0; i < DynamicVars.Cards.BaseValue; i++) 
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(Owner.RunState.CreateCard<LunarRush>(Owner), PileType.Deck), 2f);

    }
    
    private CardModel CreateCrescentStrikeFromOriginal(CardModel original, bool forPreview)
    {
        var cardModel = (forPreview ? ModelDb.Card<CrescentStrike>().ToMutable() : Owner.RunState.CreateCard<CrescentStrike>(Owner));
        cardModel.Owner = original.Owner;
        if (original.IsUpgraded && cardModel.IsUpgradable)
        {
            if (forPreview)
                cardModel.UpgradeInternal();
            else
                CardCmd.Upgrade(cardModel);
        }

        if (original.Enchantment == null) return cardModel;
        var enchantmentModel = (EnchantmentModel)original.Enchantment.MutableClone();
        if (!enchantmentModel.CanEnchant(cardModel)) return cardModel;
        if (forPreview)
        {
            cardModel.EnchantInternal(enchantmentModel, enchantmentModel.Amount);
            enchantmentModel.ModifyCard();
        }
        else
        {
            CardCmd.Enchant(enchantmentModel, cardModel, enchantmentModel.Amount);
        }
        return cardModel;
    }
}