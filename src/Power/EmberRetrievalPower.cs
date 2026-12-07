using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class EmberRetrievalPower : ModPowerTemplate
{
    private const string LostKey = "Lost";
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/EmberRetrievalPower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/EmberRetrievalPower_Big.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(LostKey, 0m)];

    public override int DisplayAmount => DynamicVars[LostKey].IntValue;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext ctx, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (amount < 0m && power is ScarletSwordPower && power.Owner == Owner)
        {
            DynamicVars[LostKey].BaseValue += -amount;
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        var lost = DynamicVars[LostKey].IntValue;
        if (player != Owner.Player) return;
        if (lost > 0)
        {
            Flash();
            DynamicVars[LostKey].BaseValue = 0m;
            InvokeDisplayAmountChanged();
            await PowerCmd.Apply<ScarletSwordPower>(ctx, Owner, lost, Owner, null);
        }
        await PowerCmd.Remove(this);
    }
}