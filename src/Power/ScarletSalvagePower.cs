using ChaosHeidemarie.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class ScarletSalvagePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/ScarletSalvagePower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/ScarletSalvagePower_Big.png"
    );

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;
        Flash();
        var pile = PileType.Discard.GetPile(Owner.Player);
        var source = pile.Cards.Where(c => c.Type == CardType.Skill && !c.Keywords.Contains(RestKeyword.REST));
        var enumerable = source.ToList()
            .UnstableShuffle(Owner.Player.RunState.Rng.CombatCardSelection).Take(Amount);
        foreach (var card in enumerable)
        {
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}