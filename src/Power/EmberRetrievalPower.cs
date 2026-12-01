using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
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

    private sealed class Data
    {
        public int lost;
    }

    public override int DisplayAmount => GetInternalData<Data>().lost;
    protected override object InitInternalData() => new Data();

    public override Task AfterPowerAmountChanged(PlayerChoiceContext ctx, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (amount < 0m && power is ScarletSwordPower && power.Owner == Owner)
        {
            GetInternalData<Data>().lost += (int)-amount;
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        var lost = GetInternalData<Data>().lost;
        if (player != Owner.Player || lost <= 0) return;
        GetInternalData<Data>().lost = 0;
        InvokeDisplayAmountChanged();
        await PowerCmd.Apply<ScarletSwordPower>(ctx, Owner, lost, Owner, null);
    }
}