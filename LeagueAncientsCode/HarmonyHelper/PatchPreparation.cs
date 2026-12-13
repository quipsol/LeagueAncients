using System.Reflection;
using LeagueAncients.Logging;

namespace LeagueAncients.HarmonyHelper;

public static class PatchPreparation
{
    private const string DEFAULT_MESSAGE = "disabled";

    /// <summary>
    /// Runs all <paramref name="checks"/> on Harmony's first Prepare call (where the original MethodBase is null).
    /// Logs every failing check and returns false if any failed, which disables only this patch class.
    /// </summary>
    /// <param name="original">The MethodBase from the Prepare method arguments</param>
    /// <param name="patchClass">The type of the class this method is in</param>
    /// <param name="checks">every check that needs to run</param>
    public static bool TryPrepare(MethodBase? original, Type patchClass, params Action[] checks)
        => TryPrepare(original, patchClass, DEFAULT_MESSAGE, checks);

    /// <summary>
    /// Runs all <paramref name="checks"/> on Harmony's first Prepare call (where the original MethodBase is null).
    /// Logs every failing check and returns false if any failed, which disables only this patch class.
    /// </summary>
    /// <param name="original">The MethodBase from the Prepare method arguments</param>
    /// <param name="patchClass">The type of the class this method is in</param>
    /// <param name="message">Shown before the exception message.</param>
    /// <param name="checks">every check that needs to run</param>
    public static bool TryPrepare(MethodBase? original, Type patchClass, string message, params Action[] checks)
    {
        // Harmony calls Prepare once with null, then once per target. Only validate on the first call.
        if (original is not null) return true;

        var ok = true;
        foreach (var check in checks)
        {
            try
            {
                check();
            }
            catch (Exception e)
            {
                ModLog.Error($"[{patchClass.Name}] {message}: {e.Message}", LogTopic.Initialization);
                ok = false; // keep going so every broken member is logged, not just the first one
            }
        }
        return ok;
    }
}