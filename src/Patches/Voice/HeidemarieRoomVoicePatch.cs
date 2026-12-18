using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieRoomVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_room_entered";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.AfterRoomEntered))];

    public static void Postfix(IRunState runState, AbstractRoom room)
    {
        if (room == null || room.RoomType != RoomType.RestSite) return;
        var me = LocalContext.GetMe(runState);
        if (!HeidemarieBattleReadyTarget.IsTarget(me)) return;
        HeidemarieVoicePlayer.Play(HeidemarieVoiceProfile.VoiceRest);
    }
}