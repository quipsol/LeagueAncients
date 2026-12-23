using BaseLib.Abstracts;
using LeagueAncients.Core.Entities.Cards;
using LeagueAncients.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models.Singletons;

public class SolLunaSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override void ModifyShuffleOrder(Player player, List<CardModel> cards, bool isInitialShuffle)
    {
        var solCards = cards.Where(c => c.Keywords.Contains(LaCardKeyword.Sol)).ToList();
        foreach (var solCard in solCards)
        {
            cards.Remove(solCard);
            cards.Insert(0, solCard);
        }

        var lunaCards = cards.Where(c => c.Enchantment is Luna).ToList();
        var insertLast = cards.Count - 1;
        foreach (var lunaCard in lunaCards)
        {
            cards.Remove(lunaCard);
            cards.Insert(insertLast, lunaCard);
        }
    }
}