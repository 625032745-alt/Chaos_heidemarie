using ChaosHeidemarie.Helper;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Audio;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class HeidemarieFmodSilenceSinglePatch : IPatchMethod
{
    static bool Prefix(string path)
    {
        return !HeidemarieFmodSilenceHelper.ShouldSuppress(path);
    }

    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(NAudioManager), nameof(NAudioManager.PlayOneShot), [typeof(string), typeof(float)])
    ];

    public static string PatchId => "heidemarie_fmod_silence_single";
}

