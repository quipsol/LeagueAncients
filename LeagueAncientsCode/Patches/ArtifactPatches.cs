using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LeagueAncients.Patches;

/// <summary>
/// Artifact has some issues regarding certain fights (bricks the crab fight) so these patches fix that
/// </summary>
[HarmonyPatch]
public class ArtifactPatches
{
    // matching IDs and not PowerModels since the models are not the canonical
    private static List<ModelId> ExcludedPowers => 
    [
        ModelDb.Power<SurroundedPower>().Id,
    ];
    
    [HarmonyPatch(typeof(ArtifactPower), nameof(ArtifactPower.TryModifyPowerAmountReceived))]
    [HarmonyPrefix]
    private static bool ExcludePowersFromArtifact(ArtifactPower __instance, PowerModel canonicalPower, Creature target)
    {
        return (target != __instance.Owner || !ExcludedPowers.Contains(canonicalPower.Id));
    }
}