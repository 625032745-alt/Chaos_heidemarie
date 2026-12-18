using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Helper;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyAfterCombatVictoryPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_after_combat_victory";
    public static string Description => "Battle ready overlay combat victory";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterCombatVictory)),
    ];

    public static void Postfix(IRunState runState, object? combatState, CombatRoom room)
    {
        try
        {
            Player? me = LocalContext.GetMe(runState);
            if (!HeidemarieBattleReadyTarget.IsTarget(me))
                return;
            HeidemarieBattleReadyOverlay.NotifyCombatEnded();
            HeidemarieBattleReadyBodyHoldController.NotifyCombatEnded();
            HeidemarieBattleReadyPatchHelpers.TryPlayVictoryAnimation(me);
        }
        catch
        {
        }
    }
}