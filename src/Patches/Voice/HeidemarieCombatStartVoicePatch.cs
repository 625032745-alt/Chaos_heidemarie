using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieCombatStartVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_combat_start";
    public static bool IsCritical => false;
    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.BeforeCombatStart))
    ];
    
    public static void Postfix(IRunState runState, object? combatState)
    {
        var me = LocalContext.GetMe(runState);
        if (!HeidemarieBattleReadyTarget.IsTarget(me)) return;
        HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoiceCombatStartCandidates);
    }
}