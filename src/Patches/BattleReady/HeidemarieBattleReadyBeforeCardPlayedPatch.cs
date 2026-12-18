using ChaosHeidemarie.BattleReady;
using ChaosHeidemarie.Cards.Basic;
using ChaosHeidemarie.Helper;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches.BattleReady;

internal sealed class HeidemarieBattleReadyBeforeCardPlayedPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_battle_ready_before_card_played";
    public static string Description => "Battle ready overlay before card played";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.AsyncMethod(typeof(Hook), nameof(Hook.BeforeCardPlayed)),
    ];

    public static void Prefix(object combatState, CardPlay cardPlay)
    {
        try
        {
            CardModel? card = cardPlay.Card;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            HeidemarieBattleReadyOverlay.NotifyBeforeCardPlayed(cardPlay);
            HeidemarieBattleReadyBodyHoldController.NotifyBeforeCardPlayed(cardPlay);
        }
        catch
        {
        }
    }

    public static void Postfix(object combatState, CardPlay cardPlay)
    {
        try
        {
            CardModel? card = cardPlay.Card;
            if (!HeidemarieBattleReadyTarget.IsMineTargetCard(card))
                return;
            if (card is not SwordCurtainCard && card?.Id != ModelDb.GetId<SwordCurtainCard>())
                return;
            HeidemarieBattleReadyPatchHelpers.TryPlayDefendAnimation(card.Owner);
        }
        catch
        {
        }
    }
}