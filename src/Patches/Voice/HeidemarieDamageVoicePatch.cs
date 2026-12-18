using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieDamageVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_after_damage_received";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterDamageReceived))];

    public static void Postfix(PlayerChoiceContext choiceContext, IRunState runState,
        object? combatState, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target == null || !target.IsPlayer) return;
        if (!LocalContext.IsMe(target)) return;
        if (!HeidemarieBattleReadyTarget.IsTarget(target.Player)) return;
        if (result.UnblockedDamage <= 0 && result.OverkillDamage <= 0) return;
        HeidemarieVoicePlayer.Play(HeidemarieVoiceProfile.VoiceHit);
    }
}