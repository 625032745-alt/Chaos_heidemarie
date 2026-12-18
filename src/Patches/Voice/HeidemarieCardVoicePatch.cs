using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Cards.Basic;
using ChaosHeidemarie.Voice;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.Voice;

internal sealed class HeidemarieCardVoicePatch : IPatchMethod
{
    public static string PatchId => "heidemarie_voice_before_card_played";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.BeforeCardPlayed))];

    public static void Prefix(object combatState, CardPlay cardPlay)
    {
        CardModel? card = cardPlay.Card;
        if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card)) return;
        if (card is SwordCurtainCard || card?.Id == ModelDb.GetId<SwordCurtainCard>())
        {
            HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoiceDefendCandidates);
            return;
        }

        if (card!.Type == CardType.Attack)
        {
            HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoiceAttackCandidates);
            return;
        }

        if (card.Type == CardType.Power)
        {
            HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoicePowerCandidates);
            return;
        }

        if (card.Type == CardType.Skill)
            HeidemarieVoicePlayer.PlayRandom(HeidemarieVoiceProfile.VoiceSkillCandidates);
    }
}