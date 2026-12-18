using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyCancelPlayCardPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_cancel_play_card";
    public static string Description => "Battle ready overlay cancel play card";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NCardPlay), nameof(NCardPlay.CancelPlayCard)),
    ];

    public static void Postfix(NCardPlay __instance)
    {
        try
        {
            CardModel? card = __instance.Holder?.CardModel;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            HeidemarieBattleReadyOverlay.NotifyCanceled(card!);
            HeidemarieBattleReadyBodyHoldController.NotifyCanceled(card!);
        }
        catch
        {
        }
    }
}