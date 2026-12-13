using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using LeagueAncients.Core.Extensions;
using LeagueAncients.HarmonyHelper;
using LeagueAncients.Logging;
using LeagueAncients.ReflectionHelper;
using LeagueAncients.Util;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Potions;
using MegaCrit.Sts2.Core.Odds;

namespace LeagueAncients.Core.Models.Relics;

public class BottledMoonlight : LeagueAncientsRelicModel
{
    private const string LOSE_POTION_AMOUNT = "LosePotionAmount";
    private const string POTION_CHANCE_MULTIPLIER = "PotionChanceMultiplier";
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(LOSE_POTION_AMOUNT, 1), new(POTION_CHANCE_MULTIPLIER, 2)];


    public override async Task AfterObtained()
    {
        if (Owner.MaxPotionCount > 1)
            await PlayerCmd.LoseMaxPotionCount(DynamicVars[LOSE_POTION_AMOUNT].IntValue, Owner);
        else
            ModLog.Info("Max Potion Slot count is 1 (or worse, zero!). Refused removal. (Currently going to 0 creates an 'Index was out of range' exception somewhere)", LogTopic.GameState);
    }

    private float GetMultiplier() => (float)DynamicVars[POTION_CHANCE_MULTIPLIER].BaseValue;
    

    [HarmonyPatch]
    private static class PotionHolderUiFix
    {
        private const string HOLDERS_FIELD = "_holders";
        
        [HarmonyPrepare]
        private static bool Prepare(MethodBase? original) => PatchPreparation.TryPrepare(original, typeof(PotionHolderUiFix), 
                    () => PrivateFieldWrapper<NPotionContainer, List<NPotionHolder>>.Validate(HOLDERS_FIELD));
        
        
        [HarmonyPatch(typeof(NPotionContainer), "GrowPotionHolders")]
        [HarmonyPrefix]
        private static void RemovePotionsIfNecessary(NPotionContainer __instance, int newMaxPotionSlots)
        {
            var holders = __instance.PrivateFieldWrapper<NPotionContainer, List<NPotionHolder>>(HOLDERS_FIELD).Value;
            if (holders is null || holders.Count == 0 || newMaxPotionSlots >= holders.Count) return;
            var lastHolder = holders.Last();
            holders.Remove(lastHolder);
            lastHolder.QueueFreeSafely();
        }
    }

    [HarmonyPatch]
    private static class PotionChanceMultiplier
    {
        [HarmonyPatch(typeof(PotionRewardOdds), "Roll")]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> MultiplyByBottledMoonlight(IEnumerable<CodeInstruction> instructions)
        {
            var getMultiplier = AccessTools.Method(typeof(PotionChanceMultiplier), nameof(GetMultiplier));
            var matcher = new CodeMatcher(instructions)
                        .MatchStartForward(new CodeMatch(OpCodes.Mul), new CodeMatch(OpCodes.Add), new CodeMatch(OpCodes.Stloc_3))
                        .ThrowIfInvalid("Could not find correct place")
                        .Advance(2)
                        .Insert(new CodeInstruction(OpCodes.Call, getMultiplier), new CodeInstruction(OpCodes.Mul));
            return matcher.InstructionEnumeration();
        }

        private static float GetMultiplier()
        {
            if (!GameHelper.TryGetRunState(out var runState)) return 1.0f;
            var localPlayer = LocalContext.GetMe(runState.Players);
            return localPlayer is null
                        ? 1.0f
                        : localPlayer.Relics
                                    .OfType<BottledMoonlight>()
                                    .Aggregate(1f, (current, bottledMoonlight) => current * bottledMoonlight.GetMultiplier());
        }
    }
}