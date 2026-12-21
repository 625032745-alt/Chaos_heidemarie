using ChaosHeidemarie.Settings;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class ChaosModSharedSettingsUiOpenPatch : IPatchMethod
{
    public static string PatchId => "chaos_mod_shared_settings_ui_open";
    
    public static void Postfix(NSettingsScreen __instance)
    {
        ChaosModSharedSettingsUiPatch.TryInject(__instance, "OnSubmenuOpened");
    }

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NSettingsScreen), nameof(NSettingsScreen.OnSubmenuOpened))
    ];
}