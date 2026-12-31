using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LeagueAncients.Core.Models.Potions;


public class LiquidRage : RefillablePotionModel
{
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyAlly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(10)];
    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target is null) return;
        await PowerCmd.Apply<VigorPower>(choiceContext, target, DynamicVars[nameof(VigorPower)].BaseValue, Owner.Creature, null);
    }

    // TODO: Move the resetting of IsQueued into the getter of IsFilled inside the abstract class.
    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        IsFilled = true;
        AfterUsageCanceled(); // Only sets `IsQueued` to false
        return Task.CompletedTask;
        
        // IsQueued has to be false to make the potion clickable. This means for any potions that are resetting in combat, especially
        // in Multiplayer, this needs to be improved.
    }
}