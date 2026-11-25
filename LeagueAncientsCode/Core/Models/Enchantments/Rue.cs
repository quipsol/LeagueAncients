using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LeagueAncients.Core.Models.Enchantments;

/// <summary>
///     Set the cards base cost to 0. Increaes its cost for the combat by 1 with each play.
/// </summary>
public class Rue : LeagueAncientsEnchantmentModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override bool CanEnchantCardType(CardType cardType)
    {
        return cardType is not CardType.Power;
    }

    protected override void OnEnchant()
    {
        Card.EnergyCost.SetCustomBaseCost(0); // "Be VeRy CaReFuL uSiNg ThIs!"
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card) return Task.CompletedTask;
        Card.EnergyCost.AddThisCombat(1);
        return Task.CompletedTask;
    }
}