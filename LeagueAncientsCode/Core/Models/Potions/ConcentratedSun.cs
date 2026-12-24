using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LeagueAncients.Core.Models.Potions;

public class ConcentratedSun : RefillablePotionModel
{
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(4)];
    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target is null || !target.IsPlayer) return;
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, target.Player!);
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