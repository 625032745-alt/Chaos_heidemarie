using MegaCrit.Sts2.Core.Models;

namespace ChaosHeidemarie.Content;

public class NoReturnThisTurn
{
    private static readonly Dictionary<CardModel, int> Stamps = new();
    private static int _currentTurn;

    private static CardModel Key(CardModel card) => card.DeckVersion ?? card;
    private static int TurnOf(CardModel card) => card.Owner?.PlayerCombatState?.TurnNumber ?? 0;

    // 卡牌 OnPlay 里调用：打出的牌本回合封锁
    public static void Block(CardModel card)
    {
        var turn = TurnOf(card);
        if (turn == 0) return;
        if (turn != _currentTurn)
        {
            Stamps.Clear();
            _currentTurn = turn;
        }

        Stamps[Key(card)] = turn;
    }

    public static bool IsBlocked(CardModel card)
    {
        var turn = TurnOf(card);
        if (turn == 0 || turn != _currentTurn) return false;
        return Stamps.TryGetValue(Key(card), out var stamped) && stamped == turn;
    }
}