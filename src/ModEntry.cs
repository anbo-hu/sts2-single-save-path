using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Saves;

namespace SingleSavePath;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private const string HarmonyId = "com.anbo.sts2.singlesavepath";
    private const string LogPrefix = "[SingleSavePath] ";
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;

        try
        {
            var harmony = new Harmony(HarmonyId);

            int patchedCount = 0;
            patchedCount += PatchGetAccountDir(harmony);
            patchedCount += PatchIsRunningModdedGetter(harmony);
            patchedCount += PatchIsRunningModdedSetter(harmony);
            patchedCount += PatchCopyUnmoddedSaveFiles(harmony);

            // Ensure the backing field starts as false.
            UserDataPathProvider.IsRunningModded = false;

            Log.Info($"{LogPrefix}Initialized ({patchedCount}/4 patches active). Modded saves will use the vanilla save path.");
        }
        catch (Exception ex)
        {
            Log.Error($"{LogPrefix}Failed to initialize patches: {ex}");
        }
    }

    private static int PatchGetAccountDir(Harmony harmony)
    {
        MethodInfo? target = AccessTools.Method(typeof(UserDataPathProvider), nameof(UserDataPathProvider.GetAccountDir), [typeof(bool?)]);
        if (target is null)
        {
            Log.Warn($"{LogPrefix}Could not find UserDataPathProvider.GetAccountDir(bool?); skipping.");
            return 0;
        }

        MethodInfo prefix = AccessTools.Method(typeof(ModEntry), nameof(ForceDefaultAccountDirToVanilla));
        harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        return 1;
    }

    private static int PatchIsRunningModdedGetter(Harmony harmony)
    {
        MethodInfo? target = AccessTools.PropertyGetter(typeof(UserDataPathProvider), nameof(UserDataPathProvider.IsRunningModded));
        if (target is null)
        {
            Log.Warn($"{LogPrefix}Could not find UserDataPathProvider.IsRunningModded getter; skipping.");
            return 0;
        }

        MethodInfo prefix = AccessTools.Method(typeof(ModEntry), nameof(ForceIsRunningModdedFalseGetter));
        harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        return 1;
    }

    private static int PatchIsRunningModdedSetter(Harmony harmony)
    {
        MethodInfo? target = AccessTools.PropertySetter(typeof(UserDataPathProvider), nameof(UserDataPathProvider.IsRunningModded));
        if (target is null)
        {
            Log.Warn($"{LogPrefix}Could not find UserDataPathProvider.IsRunningModded setter; skipping.");
            return 0;
        }

        MethodInfo prefix = AccessTools.Method(typeof(ModEntry), nameof(ForceIsRunningModdedFalseSetter));
        harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        return 1;
    }

    private static int PatchCopyUnmoddedSaveFiles(Harmony harmony)
    {
        MethodInfo? target = AccessTools.Method(typeof(ModManager), nameof(ModManager.CopyUnmoddedSaveFilesIfNeeded));
        if (target is null)
        {
            Log.Warn($"{LogPrefix}Could not find ModManager.CopyUnmoddedSaveFilesIfNeeded; skipping.");
            return 0;
        }

        MethodInfo prefix = AccessTools.Method(typeof(ModEntry), nameof(SkipFirstTimeModdedSaveCopy));
        harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        return 1;
    }

    private static void ForceDefaultAccountDirToVanilla(ref bool? __0)
    {
        // When callers do not explicitly request modded/unmodded state,
        // force the vanilla account directory even if IsRunningModded was JIT-inlined.
        if (!__0.HasValue)
        {
            __0 = false;
        }
    }

    private static bool ForceIsRunningModdedFalseGetter(ref bool __result)
    {
        __result = false;
        return false;
    }

    private static void ForceIsRunningModdedFalseSetter(ref bool __0)
    {
        __0 = false;
    }

    private static bool SkipFirstTimeModdedSaveCopy()
    {
        Log.Info($"{LogPrefix}Skipped first-time unmodded -> modded save copy because unified save path is active.");
        return false;
    }
}
