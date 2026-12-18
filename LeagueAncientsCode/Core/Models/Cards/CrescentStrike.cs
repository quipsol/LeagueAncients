using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using LeagueAncients.Core.Models;
using LeagueAncients.Core.Models.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace LeagueAncients.Core.Models.Cards;


public class CrescentStrike() : LeagueAncientsCardModel(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
{

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, DamageProps.card), new PowerVar<MoonlightPower>(1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => []; // TODO
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                    .WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        await PowerCmd.Apply<MoonlightPower>(choiceContext, cardPlay.Target, DynamicVars[nameof(MoonlightPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}