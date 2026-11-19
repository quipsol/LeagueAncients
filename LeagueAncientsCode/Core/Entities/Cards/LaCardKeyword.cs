using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace LeagueAncients.Core.Entities.Cards;




public static class LaCardKeyword
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)] public static CardKeyword Sol;
    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)] public static CardKeyword Luna;
}