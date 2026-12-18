using ChaosHeidemarie.BattleReady;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyHandHoverEffectsPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_hand_hover_effects";
    public static string Description => "Battle ready overlay hand hover effects";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NHandCardHolder), "DoCardHoverEffects"),
    ];

    public static void Postfix(NHandCardHolder __instance, bool isHovered)
    {
        try
        {
            CardModel? card = __instance.CardModel;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            if (isHovered)
            {
                HeidemarieBattleReadyOverlay.NotifyHovered(card!, hovered: true);
                HeidemarieBattleReadyBodyHoldController.NotifyHovered(card!, hovered: true);
                return;
            }
            if (__instance.HasFocus() || Input.IsMouseButtonPressed(MouseButton.Left))
                return;
            HeidemarieBattleReadyOverlay.NotifyHovered(card!, hovered: false);
            HeidemarieBattleReadyBodyHoldController.NotifyHovered(card!, hovered: false);
        }
        catch
        {
        }
    }
}