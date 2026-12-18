using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyAfterCurrentHpChangedPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_after_hp_changed";
    public static string Description => "Battle ready overlay hp changed";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterCurrentHpChanged)),
    ];

    public static void Postfix(IRunState runState, object? combatState, Creature creature, decimal delta)
    {
        try
        {
            if (creature == null || !creature.IsPlayer)
                return;
            if (!LocalContext.IsMe(creature))
                return;
            if (!HeidemarieBattleReadyTarget.IsTarget(creature.Player))
                return;
            HeidemarieBattleReadyBodyHoldController.NotifyCurrentHpChanged(creature);
        }
        catch
        {
        }
    }
}