using BaseLib.Utils;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace LeagueAncients.Core.Content.Relics;

/// <summary>
/// Gain Max Hp, in exchange for losing hp at every combat start.
/// </summary>
[Pool(typeof(EventRelicPool))]
public class ForbiddenFruit : LeagueAncientsRelicModel
{
    private const string HP_GAIN = "HpGain";
    private const string HP_LOSS = "HpLoss";
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new MaxHpVar(40), new HpLossVar( 3)];
    public override bool HasUponPickupEffect => true;
    public override async Task AfterObtained()
    {
        await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars.MaxHp.BaseValue);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.PlayerCombatState!.TurnNumber != 1) return;
        Flash();
        VfxCmd.PlayOnCreatureCenters(Owner.Creature.CombatState!.HittableEnemies, "vfx/vfx_attack_slash");
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars.HpLoss.BaseValue, DamageProps.nonCardHpLoss, null, null);
    }
}