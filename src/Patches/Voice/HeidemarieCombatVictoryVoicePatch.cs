using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieCombatVictoryVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_combat_victory";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterCombatVictory))];

    public static void Postfix(IRunState runState, object? combatState, CombatRoom room)
    {
        var me = LocalContext.GetMe(runState);
        if (!HeidemarieBattleReadyTarget.IsTarget(me)) return;
        HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoiceVictoryCandidates);
    }
}