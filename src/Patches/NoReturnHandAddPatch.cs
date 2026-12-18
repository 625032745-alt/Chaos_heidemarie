using ChaosHeidemarie.Content;
using ChaosHeidemarie.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class NoReturnHandAddPatch : IPatchMethod
{
    public static string PatchId => "chaos_heidemarie_no_return_hand_add";
    public static string Description => "Block Rest cards from entering hand this turn";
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
            if (card.Pile?.Type == PileType.Discard
                && card.Keywords.Contains(RestKeyword.REST)
                && NoReturnThisTurn.IsBlocked(card))
                blocked.Add(card);
        }

        if (blocked.Count == 0) return true;

        __result = AddWithBlocked(source, blocked, newPile, position, clonedBy, skipVisuals, isChangingOwners);
        return false;
    }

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