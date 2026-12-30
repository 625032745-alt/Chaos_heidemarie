using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class DawnshatterPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/DawnshatterPower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/DawnshatterPower_Big.png"
    );

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        var cards = CardFactory.GetDistinctForCombat(player,
            from c in player.Character.CardPool.GetUnlockedCards(player.UnlockState,
                player.RunState.CardMultiplayerConstraint)
            where c.Type == CardType.Attack
            select c, 3, player.RunState.Rng.CombatCardGeneration).ToList();
        var cardModel = await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, player, true);
        if (cardModel != null)
        {
            cardModel.SetToFreeThisTurn();
            await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, Owner.Player);
        }
    }
}