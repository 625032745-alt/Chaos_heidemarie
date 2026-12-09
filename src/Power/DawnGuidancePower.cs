using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class DawnGuidancePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/DawnGuidancePower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/DawnGuidancePower_Big.png"
    );

    private decimal _grantedThisTurn;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack) return;
        if (Owner?.Player == null || cardPlay.Card.Owner != Owner.Player) return;

        var before = Owner.GetPower<InherentMemoryPower>()?.Amount ?? 0m;
        await PowerCmd.Apply<InherentMemoryPower>(choiceContext, Owner, Amount, Owner, cardPlay.Card);
        var after = Owner.GetPower<InherentMemoryPower>()?.Amount ?? 0m;
        if (after > before) _grantedThisTurn += after - before;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || side != CombatSide.Player) return;

        var granted = _grantedThisTurn;
        _grantedThisTurn = 0m;

        var memory = Owner.GetPower<InherentMemoryPower>();
        if (memory != null && granted > 0m && memory.Amount > 0m)
        {
            var deduct = Math.Min(granted, memory.Amount);
            await PowerCmd.ModifyAmount(choiceContext, memory, -deduct, Owner, null);
        }

        await PowerCmd.Remove(this);
    }
}