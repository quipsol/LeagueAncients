using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LeagueAncients.Core.Models.Potions;

public class Moonshine : RefillablePotionModel
{
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target is null || !target.IsPlayer) return Task.CompletedTask;
        var player = target.Player!;
        foreach (var card in PileType.Hand.GetPile(player).Cards)
            card.EnergyCost.AddThisCombat(-1, true);
        return Task.CompletedTask;
    }

    // TODO: Move the resetting of IsQueued into the getter of IsFilled inside the abstract class.
    public override Task BeforeCombatStart()
    {
        IsFilled = true;
        AfterUsageCanceled(); // Only sets `IsQueued` to false
        return Task.CompletedTask;
        
        // IsQueued has to be false to make the potion clickable. This means for any potions that are resetting in combat, especially
        // in Multiplayer, this needs to be improved.
    }
}