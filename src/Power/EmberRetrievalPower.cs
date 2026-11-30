using MegaCrit.Sts2.Core.Commands;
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
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player && AmountOnTurnStart != 0)
        {
            await PowerCmd.Apply<ScarletSwordPower>(new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null);
            await PowerCmd.Remove(this);
        }
    }
}