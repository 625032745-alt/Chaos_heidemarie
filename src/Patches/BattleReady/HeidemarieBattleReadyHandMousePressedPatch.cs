using ChaosHeidemarie.BattleReady;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyHandMousePressedPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_hand_mouse_pressed";
    public static string Description => "Battle ready overlay hand mouse pressed";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NHandCardHolder), "OnMousePressed"),
    ];

    public static void Postfix(NHandCardHolder __instance, InputEvent inputEvent)
    {
        try
        {
            if (inputEvent is not InputEventMouseButton { ButtonIndex: MouseButton.Left })
                return;
            CardModel? card = __instance.CardModel;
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