using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class QuietRadiancePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/QuietRadiancePower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/QuietRadiancePower_Big.png"
    );

    private static readonly LocString SelectPrompt =
        new("card_selection", "CHAOS_HEIDEMARIE_SELECT_CARD_TO_RETAIN");

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        Flash();
        var picked = await CardSelectCmd.FromHand(choiceContext, player,
            new CardSelectorPrefs(SelectPrompt, Amount), c => c.Type == CardType.Skill, this);
        foreach (var card in picked)
            CardCmd.ApplySingleTurnRetain(card);
    }
}