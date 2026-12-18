using ChaosHeidemarie.Content;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class NoReturnHandAddPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_no_return_hand_add";
    public static string Description => "Block NoReturnThisTurn cards from entering hand";
    public static bool IsCritical => false;
    public static ModPatchTarget[] GetTargets() =>
    [
        new(typeof(CardPileCmd), nameof(CardPileCmd.Add),
            [typeof(CardModel), typeof(CardPile), typeof(CardPilePosition), typeof(AbstractModel), typeof(bool)]),
    ];
    
    static bool Prefix(CardModel card, CardPile newPile, ref Task<CardPileAddResult> __result)
    {
        if (newPile.Type != PileType.Hand) return true;
        if (card.Pile?.Type != PileType.Discard) return true;
        if (!NoReturnThisTurn.IsBlocked(card)) return true;

        // 满手牌也走这里：原版会把目标改成弃牌堆，这里直接返回失败，不进位。
        __result = Task.FromResult(new CardPileAddResult
        {
            success = false,
            cardAdded = card,
            oldPile = card.Pile,
            targetPile = PileType.Hand
        });
        return false;
    }
}