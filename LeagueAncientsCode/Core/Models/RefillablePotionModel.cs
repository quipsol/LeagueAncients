using HarmonyLib;
using LeagueAncients.Logging;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models;

public abstract class RefillablePotionModel : LeagueAncientsPotionModel
{
    public override string? CustomPackedImagePath => IsFilled ? "res://LeagueAncients/images/potions/refillable_full.png" : "res://LeagueAncients/images/potions/refillable_empty.png";

    public bool IsFilled
    {
        get;
        set
        {
            field = value;
            IsFilledChanged();
        }
    }

    protected virtual void IsFilledChanged()
    {
        ModLog.Info($"IsFilled changed to: {IsFilled}.", LogTopic.Model | LogTopic.Logic);
        
    }
 
    #region Patches

    // Only stops disappearance. Still gets grayed out and disabled.
    [HarmonyPatch]
    private static class PotionModelPatches
    {
        [HarmonyPatch(typeof(PotionModel), nameof(PotionModel.RemoveBeforeUse))]
        [HarmonyPrefix]
        private static bool RefuseRemoval(PotionModel __instance)
        {
            if (__instance is not RefillablePotionModel refillablePotion) return true;
            refillablePotion.IsFilled = false;
            return false;
        }
    }
    #endregion Patches
}