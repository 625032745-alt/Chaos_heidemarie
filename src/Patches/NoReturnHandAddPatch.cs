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
        [
            typeof(IEnumerable<CardModel>),
            typeof(CardPile),
            typeof(CardPilePosition),
            typeof(AbstractModel),
            typeof(bool),
            typeof(bool),
        ]),
    ];

    static bool Prefix(
        IEnumerable<CardModel> cards,
        CardPile newPile,
        CardPilePosition position,
        AbstractModel? clonedBy,
        bool skipVisuals,
        bool isChangingOwners,
        ref Task<IReadOnlyList<CardPileAddResult>> __result)
    {
        if (newPile.Type != PileType.Hand) return true;

        var source = cards.ToList();
        var blocked = new HashSet<CardModel>();
        foreach (var card in source)
        {
            if (card.Pile?.Type == PileType.Discard && NoReturnThisTurn.IsBlocked(card))
                blocked.Add(card);
        }

        if (blocked.Count == 0) return true;

        __result = AddWithBlocked(source, blocked, newPile, position, clonedBy, skipVisuals, isChangingOwners);
        return false;
    }

    // 被拦的牌直接给出 success=false 的结果，其余牌照常走原方法，结果按原顺序合并。
    private static async Task<IReadOnlyList<CardPileAddResult>> AddWithBlocked(
        List<CardModel> source,
        HashSet<CardModel> blocked,
        CardPile newPile,
        CardPilePosition position,
        AbstractModel? clonedBy,
        bool skipVisuals,
        bool isChangingOwners)
    {
        var allowed = source.Where(c => !blocked.Contains(c)).ToList();
        IReadOnlyList<CardPileAddResult> added;
        if (allowed.Count == 0)
        {
            added = Array.Empty<CardPileAddResult>();
        }
        else
        {
            // 重新进入本补丁时列表里没有可拦的牌，会直接放行到原方法。
            added = await CardPileCmd.Add(allowed, newPile, position, clonedBy, skipVisuals, isChangingOwners);
        }

        var merged = new List<CardPileAddResult>(source.Count);
        var index = 0;
        foreach (var card in source)
        {
            if (blocked.Contains(card))
            {
                merged.Add(new CardPileAddResult
                {
                    success = false,
                    cardAdded = card,
                    oldPile = card.Pile,
                    targetPile = PileType.Hand,
                    modifyingModels = null,
                });
            }
            else
            {
                merged.Add(added[index++]);
            }
        }

        return merged;
    }
}