using ChaosHeidemarie.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;

namespace ChaosHeidemarie.Content;

public static class NoReturnThisTurn
{
    public static bool IsBlocked(CardModel card)
    {
        var state = card.CombatState;
        if (state == null)
            return false;

        var key = card.DeckVersion ?? card;

        return CombatManager.Instance.History.CardPlaysFinished.Any(e =>
            e.HappenedThisTurn(state)
            && e.CardPlay.Player == card.Owner
            && e.CardPlay.Card.Keywords.Contains(RestKeyword.REST)
            && SameCard(e.CardPlay.Card, card, key));
    }

    private static bool SameCard(CardModel played, CardModel card, CardModel key) =>
        played == card
        || played == key
        || played.DeckVersion == key
        || (card.DeckVersion != null && played == card.DeckVersion);
}