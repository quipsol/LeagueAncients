using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace LeagueAncients.Core.Models.Cards;
// TODO: Needs to save cost reduction to run
/// Deal damage to ALL enemies. If Fatal, reduce its cost permanently.
public class Moonfall() : LeagueAncientsCardModel(3, CardType.Attack, CardRarity.Ancient, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(25, DamageProps.card), new EnergyVar(1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Fatal)];
    protected override HashSet<CardTag> CanonicalTags => [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(1).FromCard(this, cardPlay)
                    .TargetingAllOpponents(CombatState!)
                    .Execute(choiceContext);
        if (attackCommand.Results.Any(rl => rl.Any(r => r.WasTargetKilled)))
        {
            EnergyCost.AddThisCombat(-1);
            DeckVersion?.EnergyCost.UpgradeBy(-1);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(8);
    }
}