using HarmonyLib;
using LeagueAncients.Logging;
using LeagueAncients.ReflectionHelper;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Potions;

namespace LeagueAncients.Core.Models;

public abstract class RefillablePotionModel : LeagueAncientsPotionModel
{
    // TODO: The "potion fly to target" animation uses the empty potion art because it has already updated
    
    public override string? CustomPackedImagePath => IsFilled ? "res://LeagueAncients/images/potions/refillable_full.png" : "res://LeagueAncients/images/potions/refillable_empty.png";

    public bool IsFilled
    {
        get;
        protected set
        {
            field = value;
            IsFilledChanged();
        }
    } = true;

    private static RefSetter<NPotionHolder, bool> SetDisabledUntilPotionRemoved => field ??= Members.CreateFieldSetter<NPotionHolder, bool>("_disabledUntilPotionRemoved");
    private static Action<NPotion> NPotionReload => field ??= AccessTools.MethodDelegate<Action<NPotion>>(AccessTools.Method(typeof(NPotion), "Reload", []));

    protected virtual void IsFilledChanged()
    {
        ModLog.Info($"IsFilled changed to: {IsFilled}.", LogTopic.Model | LogTopic.Logic);
        UpdateNTopBarPotionHolder(this);
    }

    /// <summary>
    /// Updates the NTopBar potion holder if the potion belongs to the Player.
    /// </summary>
    /// <param name="potion">The Refillable potion to update</param>
    private static void UpdateNTopBarPotionHolder(RefillablePotionModel potion)
    {
        if (!LocalContext.IsMe(potion.Owner)) return;
        var nPotionHolder = NRun.Instance?.GlobalUi.TopBar.PotionContainer.Holders.FirstOrDefault(holder => holder.Potion?.Model == potion);
        if (nPotionHolder is null) return;
        var nPotion = nPotionHolder.Potion;
        if (nPotion is null) return;
        NPotionReload(nPotion);
        if(potion.IsFilled) SetDisabledUntilPotionRemoved(ref nPotionHolder, false);
        // TODO: Flash Potion
    }
 
    #region Patches

    [HarmonyPatch]
    private static class PotionModelPatches
    {
        // Only stops disappearance. Still gets grayed out and disabled.
        [HarmonyPatch(typeof(PotionModel), nameof(PotionModel.RemoveBeforeUse))]
        [HarmonyPrefix]
        private static bool RefuseRemoval(PotionModel __instance)
        {
            if (__instance is not RefillablePotionModel refillablePotion) return true;
            refillablePotion.IsFilled = false;
            return false;
        }
        
        // Stops Graying
        [HarmonyPatch(typeof(NPotionHolder), "GrayPotionHolderUntilPlayedAfterDelay")]
        [HarmonyPrefix]
        private static bool StopGraying(NPotionHolder __instance, ref Task __result)
        {
            if (__instance.Potion?.Model is not RefillablePotionModel)
                return true;
            __result = Task.CompletedTask;
            return false;
        }
    }
    #endregion Patches
}