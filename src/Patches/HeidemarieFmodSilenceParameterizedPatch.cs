using ChaosHeidemarie.Helper;
using MegaCrit.Sts2.Core.Nodes.Audio;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class HeidemarieFmodSilenceParameterizedPatch : IPatchMethod
{
    static bool Prefix(string path)
    {
        return !HeidemarieFmodSilenceHelper.ShouldSuppress(path);
    }

    public static ModPatchTarget[] GetTargets()
    {
        return
        [
            new(typeof(NAudioManager), nameof(NAudioManager.PlayOneShot),
                [typeof(string), typeof(Dictionary<string, float>), typeof(float)]),
        ];
    }

    public static string PatchId => "heidemarie_fmod_silence_parameterized";
}