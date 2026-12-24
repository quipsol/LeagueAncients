using HarmonyLib;
using LeagueAncients.Logging;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;

namespace LeagueAncients.Core.Models.Potions;


public class AngelicTear : RefillablePotionModel
{
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public override IEnumerable<IHoverTip> ExtraHoverTips => [];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        // Only exhausted from hand
        if (target is null || !target.IsPlayer) return;
        var cards = target.Player!.Piles
                    .SelectMany(p => p.Type is PileType.Deck or PileType.Exhaust ? [] : p.Cards)
                    .Where(c => c.Type is CardType.Curse or CardType.Status)
                    .ToList();

        foreach (var card in cards)
            await CardCmd.Exhaust(choiceContext, card);
    }

    // TODO: Move the resetting of IsQueued into the getter of IsFilled inside the abstract class.

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType is not RoomType.RestSite) return Task.CompletedTask;
        IsFilled = true;
        AfterUsageCanceled(); // Only sets `IsQueued` to false
        return Task.CompletedTask;
        // IsQueued has to be false to make the potion clickable. This means for any potions that are resetting in combat, especially
        // in Multiplayer, this needs to be improved.
    }

    [HarmonyPatch]
    private static class CardPileAddResultPatch
    {
        [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.Add))]
        [HarmonyPatch([typeof(IEnumerable<CardModel>), typeof(CardPile), typeof(CardPilePosition), typeof(AbstractModel), typeof(bool), typeof(bool)])]
        [HarmonyPostfix]
        private static async Task<IReadOnlyList<CardPileAddResult>> CheckForAddCurseToDeck(Task<IReadOnlyList<CardPileAddResult>> __result)
        {
            var results = await __result;
            foreach (var result in results)
            {
                if (result.cardAdded?.Type is not CardType.Curse || result.targetPile is not PileType.Deck) continue;
                foreach (var potion in result.cardAdded.Owner.Potions.OfType<AngelicTear>())
                {
                    potion.IsFilled = true;
                    potion.AfterUsageCanceled(); // Only sets `IsQueued` to false
                }
            }
            return results;
        }
    }
}