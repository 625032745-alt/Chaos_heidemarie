using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyControllerPlayStartPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_controller_play_start";
    public static string Description => "Battle ready overlay controller play start";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NControllerCardPlay), nameof(NControllerCardPlay.Start)),
    ];

    public static void Postfix(NControllerCardPlay __instance)
    {
        try
        {
            CardModel? card = __instance.Holder?.CardNode?.Model;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            HeidemarieBattleReadyOverlay.NotifyUiFocused(card!, focused: true);
            HeidemarieBattleReadyBodyHoldController.NotifyUiFocused(card!, focused: true);
        }
        catch
        {
        }
    }
}