using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieDeathVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_after_death";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterDeath))
    ];

    public static void Postfix(IRunState runState, object? combatState,
        Creature creature, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == null || !creature.IsPlayer) return;
        if (!LocalContext.IsMe(creature)) return;
        if (!HeidemarieBattleReadyTarget.IsTarget(creature.Player)) return;
        if (wasRemovalPrevented) return;
        HeidemarieVoicePlayer.Play(HeidemarieVoiceProfile.VoiceDefeat);
    }
}