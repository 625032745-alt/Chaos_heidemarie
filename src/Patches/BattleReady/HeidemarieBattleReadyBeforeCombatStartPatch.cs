using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Helper;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyBeforeCombatStartPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_before_combat_start";
    public static string Description => "Battle ready overlay combat start";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.BeforeCombatStart)),
    ];

    public static void Postfix(IRunState runState, object? combatState)
    {
        try
        {
            Player? me = LocalContext.GetMe(runState);
            if (!HeidemarieBattleReadyTarget.IsTarget(me))
                return;
            HeidemarieBattleReadyBodyHoldController.NotifyCombatEnded();
            HeidemarieBattleReadyOverlay.Preload();
            HeidemarieBattleDeadOverlay.Preload();
            HeidemarieBattleReadyPatchHelpers.TryPlayCombatStartAnimation(me);
            HeidemarieBattleReadyBodyHoldController.NotifyCombatStarted(me);
        }
        catch
        {
        }
    }
}