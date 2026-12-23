using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class EmberRetrievalPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/EmberRetrievalPower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/EmberRetrievalPower_Big.png"
    );

    public override int DisplayAmount => (int)Math.Ceiling(_pending);
    private decimal _pending;

    public override Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner)
            return Task.CompletedTask;

        var state = Owner.CombatState;
        if (state == null)
            return Task.CompletedTask;

        var lost = CombatManager.Instance.History.Entries
            .OfType<PowerReceivedEntry>()
            .Where(e => e.HappenedThisTurn(state) && e.Power.Owner == Owner && e.Power is ScarletSwordPower &&
                        e.Amount < 0m)
            .Sum(e => -e.Amount);

        SetPending(_pending + lost);
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        if (player != Owner.Player || _pending <= 0m)
            return;

        var amount = _pending;
        SetPending(0m);
        await PowerCmd.Apply<ScarletSwordPower>(ctx, Owner, amount, Owner, null);
    }

    private void SetPending(decimal value)
    {
        _pending = value;
        InvokeDisplayAmountChanged();
    }
}