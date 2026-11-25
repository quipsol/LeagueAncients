using LeagueAncients.Core.Models.Potions;
using MegaCrit.Sts2.Core.Entities.Potions;

namespace LeagueAncients.Core.Extensions;

public static class PotionExtensions
{
    extension(PotionRarity pr)
    {
        public static PotionRarity Ancient => CustomPotionRarity.Ancient;
    }
}