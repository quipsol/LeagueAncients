using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;

namespace LeagueAncients.Core.Models.Relics;

/// Gain 1 Energy. Diana plays your first turn for you.
[Pool(typeof(EventRelicPool))]
public class DaughterOfTheMoon : LeagueAncientsRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount) => player != Owner ? amount : amount + DynamicVars.Energy.BaseValue;

    
    
    /// <remarks>
    /// We do this in Late because we want this to trigger after all other triggers fire (i.e. <see cref="T:MegaCrit.Sts2.Core.Models.Enchantments.Imbued" />).
    /// </remarks>
    public override async Task AfterAutoPrePlayPhaseEnteredLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return;
        var combatState = player.Creature.CombatState;
        if (combatState is null || Owner.PlayerCombatState is null || Owner.PlayerCombatState.TurnNumber > 1) return;
        
        Flash();
        bool flag;
        using (RunManager.Instance.CardSelectorStack.PushSelector(Owner, new VakuuCardSelector()))
        {
            var cardsPlayed = 0;
            var startTurn = Owner.PlayerCombatState.TurnNumber;
            for (; cardsPlayed < WhisperingEarring.maxCardsToPlay; cardsPlayed++)
            {
                if (CombatManager.Instance.IsOverOrEnding) break;
                if (CombatManager.Instance.IsPlayerReadyToEndTurn(player)) break;
                if (Owner.PlayerCombatState.TurnNumber != startTurn) break;
                
                var pile = PileType.Hand.GetPile(Owner);
                var card = GetCard(pile.Cards);
                if (card == null) break;
                
                var target = GetTarget(card, combatState);
                await card.SpendResources();
                await CardCmd.AutoPlay(choiceContext, card, target, AutoPlayType.Default, true);
            }
            flag = cardsPlayed >= WhisperingEarring.maxCardsToPlay;
            if (cardsPlayed == 0) return;
        }
        var line = flag ?
                    new LocString("relics", "LEAGUEANCIENTS-DAUGHTER_OF_THE_MOON.warning") : 
                    new LocString("relics", "LEAGUEANCIENTS-DAUGHTER_OF_THE_MOON.approval");
        TalkCmd.Play(line, Owner.Creature, VfxColor.Purple);
    }

    private static CardModel? GetCard(IReadOnlyList<CardModel> cards)
    {
        var playableCards = cards.Where(c => c.CanPlay()).ToList();
        if (playableCards.Count == 0) return null;
        var ordered = playableCards.OrderByDescending(c => c.EnergyCost.GetWithModifiers(CostModifiers.All));
        return ordered.FirstOrDefault();
    }
    

#if TOOLS
    // Call the GetTarget function from WhisperingEarrings because I assume if someone adds TargetTypes they might patch it.
    // So it is preferable to use that function over just copying it into our class.
    // Release currently does just copy it because it's safer due to this using an Unsafe.As.
    
    // I am not convinced going with either one yet. UnsafeAs can provide some great mod compatibility support, but is more prone to crashing if someone
    // patches GetTarget in a weird way. However, it is better for parity if no one does questionable things in their patches.
    private static Func<WhisperingEarring, CardModel, ICombatState, Creature?> GetTargetFunc => field ??=
                HarmonyLib.AccessTools.MethodDelegate<Func<WhisperingEarring, CardModel, ICombatState, Creature?>>
                (HarmonyLib.AccessTools.Method(typeof(WhisperingEarring), "GetTarget", [typeof(CardModel), typeof(ICombatState)]));
    private Creature? GetTarget(CardModel card, ICombatState combatState)
        => GetTargetFunc(System.Runtime.CompilerServices.Unsafe.As<WhisperingEarring>(this), card, combatState);
#else
    // Copy of WhisperingEarrings.GetTarget.
    private Creature? GetTarget(CardModel card, ICombatState combatState)
    {
        var combatTargets = Owner.RunState.Rng.CombatTargets;
        
        return card.TargetType switch
        {
                    TargetType.AnyEnemy => combatState.HittableEnemies.FirstOrDefault(),
                    TargetType.AnyAlly => combatTargets.NextItem(combatState.Allies.Where(c => c is { IsAlive: true, IsPlayer: true } && c != Owner.Creature)), 
                    TargetType.AnyPlayer => Owner.Creature, 
                    _ => null, 
        };
    }
#endif
}