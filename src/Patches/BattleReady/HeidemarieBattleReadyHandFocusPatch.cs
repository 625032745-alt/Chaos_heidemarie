using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyHandFocusPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_hand_focus";
    public static string Description => "Battle ready overlay hand focus";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NHandCardHolder), "OnFocus"),
    ];

    public static void Postfix(NHandCardHolder __instance)
    {
        try
        {
            CardModel? card = __instance.CardModel;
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