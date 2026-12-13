using BaseLib.Utils;
using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace LeagueAncients.Core.Models.Relics;

/// <summary>
///     Limits the amount of damage you can take in one hit.
/// </summary>
[Pool(typeof(EventRelicPool))]
public class DivineHelmet : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new("DamageCap", 8)];

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        return CombatManager.Instance.IsInProgress && target == Owner.Creature ? Math.Min(DynamicVars["DamageCap"].BaseValue, amount) : amount;
    }
    public override Task AfterModifyingHpLostAfterOsty()
    {
        Flash();
        return Task.CompletedTask;
    }

    // This caps the damage the enemies do, even before block
    // public override Decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource)
    // {
    //     return target != Owner.Creature ? Decimal.MaxValue : DynamicVars["DamageCap"].BaseValue;
    // }

    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }
}