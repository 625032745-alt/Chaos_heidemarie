using ChaosHeidemarie.BattleReady;
using Godot;
using MegaCrit.Sts2.Core.ControllerInput;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyControllerInputPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_controller_input";
    public static string Description => "Battle ready overlay controller input";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NControllerCardPlay), "_Input"),
    ];

    public static void Postfix(NControllerCardPlay __instance, InputEvent inputEvent)
    {
        try
        {
            if (inputEvent is not InputEventAction { Pressed: true } action)
                return;
            if (action.Action != MegaInput.cancel)
                return;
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