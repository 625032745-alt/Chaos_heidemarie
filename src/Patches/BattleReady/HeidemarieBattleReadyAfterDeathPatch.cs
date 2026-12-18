using ChaosHeidemarie.BattleReady;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyAfterDeathPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_after_death";
    public static string Description => "Battle ready overlay after death";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterDeath)),
    ];

    public static void Postfix(
        IRunState runState,
        object? combatState,
        Creature creature,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        try
        {
            if (creature == null ||
                !creature.IsPlayer ||
                !LocalContext.IsMe(creature) ||
                !HeidemarieBattleReadyTarget.IsTarget(creature.Player) ||
                wasRemovalPrevented)
            {
                return;
            }

            HeidemarieBattleReadyOverlay.NotifyCombatEnded();
            HeidemarieBattleReadyBodyHoldController.NotifyCombatEnded();
            HeidemarieBattleDeadOverlay.Play();
        }
        catch
        {
        }
    }
}