using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyMouseCardPlayStartPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_mouse_card_play_start";
    public static string Description => "Battle ready overlay mouse card play start";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NMouseCardPlay), nameof(NMouseCardPlay.Start)),
    ];

    public static void Postfix(NMouseCardPlay __instance)
    {
        try
        {
            CardModel? card = __instance.Holder?.CardModel;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            HeidemarieBattleReadyOverlay.NotifyHovered(card!, hovered: true);
            HeidemarieBattleReadyBodyHoldController.NotifyHovered(card!, hovered: true);
        }
        catch
        {
        }
    }
}