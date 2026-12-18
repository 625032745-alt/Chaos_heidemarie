using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyHandUnfocusPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_hand_unfocus";
    public static string Description => "Battle ready overlay hand unfocus";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NHandCardHolder), "OnUnfocus"),
    ];

    public static void Postfix(NHandCardHolder __instance)
    {
        try
        {
            CardModel? card = __instance.CardModel;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            HeidemarieBattleReadyOverlay.NotifyUiFocused(card!, focused: false);
            HeidemarieBattleReadyBodyHoldController.NotifyUiFocused(card!, focused: false);
        }
        catch
        {
        }
    }
}