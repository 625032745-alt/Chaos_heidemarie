using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieCharacterSelectVoicePatch : IPatchMethod
{
    static bool _prewarmed;
    public static string PatchId => "heidemarie_voice_character_select";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [new(typeof(NCharacterSelectButton), nameof(NCharacterSelectButton.Select))];

    public static void Postfix(NCharacterSelectButton __instance)
    {
        if (HeidemarieBattleReadyTarget.IsTarget(__instance.Character))
        {
            if (!_prewarmed)
            {
                _prewarmed = true;
                HeidemarieVoicePlayer.Prewarm(HeidemarieVoiceProfile.VoicePrewarmCandidates);
            }

            HeidemarieVoicePlayer.Play(HeidemarieVoiceProfile.VoiceSelect);
            return;
        }

        HeidemarieVoicePlayer.FadeOutForCharacterSwitch(0.3f);
    }
}