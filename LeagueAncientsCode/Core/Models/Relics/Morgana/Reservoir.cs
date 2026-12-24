using BaseLib.Utils;
using LeagueAncients.Core.Localization.DynamicVars;
using LeagueAncients.Core.Models;
using LeagueAncients.Util;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace LeagueAncients.Core.Models.Relics;
// TODO: Only lose a third at most. half is too much.
/// Lose max hp. Rest Site heal now heals to full hp
[Pool(typeof(EventRelicPool))]
public class Reservoir : LeagueAncientsRelicModel
{
    private const string MAX_HP = "MaxHp";
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
                .. new CalculatedRelicVar(MAX_HP).WithMultiplier(r => Math.Ceiling(r.Owner.Creature.MaxHp / 2m)).FinalizeWithVars(0, 1)
    ];

    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), Owner.Creature, ((CalculatedRelicVar)DynamicVars[MAX_HP]).Calculate(), null);
    }

    public override decimal ModifyRestSiteHealAmount(Creature creature, decimal amount)
    {
        return creature == Owner.Creature ? Owner.Creature.MaxHp : amount;
    }
} 
// TODO: in compendium "lose half" in event "use calculated to get value" while obtained "You lost X Max Hp."
// TODO: In general, improve Relic text in various states of the game.

// TODO: Change Rest RestSite option text when owning the relic to say "Heal to full HP."