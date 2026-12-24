using System.Reflection;
using BaseLib.Config;
using BaseLib.Patches.Saves;
using Godot;
using HarmonyLib;
using LeagueAncients.Core.Models.Multiplayer;
using LeagueAncients.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Saves.Runs;
using TempoLib;

namespace LeagueAncients;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string MOD_ID = "LeagueAncients";
    public const string RES_PATH = $"res://{MOD_ID}";
    public static void Initialize()
    {
        ModLog.Info("Begin init");
        var assembly = Assembly.GetExecutingAssembly();
        
#if !TOOLS
        Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);
#endif
        // Config
        ModConfigRegistry.Register(MOD_ID, new Config());
        RunConfigSaveData.Register();

        // Harmony Patching
        Harmony harmony = new(MOD_ID);
        harmony.PatchAll(assembly);
        Tempo tempo = new(MOD_ID);
        tempo.PatchAll(assembly);
        
        ModLog.Info("Adding SavedProperty support for List<SerializableRelic> through BaseLib.");
        ExtendedSaveTypes.RegisterListSaveType<SerializableRelic>();
        
        ModLog.Info("Init complete");
    }
}