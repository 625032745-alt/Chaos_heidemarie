using ChaosHeidemarie.Cards.Base;
using ChaosHeidemarie.Content;
using ChaosHeidemarie.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Cards.Uncommon;

[RegisterCard(typeof(HeidemarieCardPool))]
public class ChainlightReversalCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8, ValueProp.Move), new("ChainlightReversal", 4)];

    private static readonly LocString SelectFromDrawToHand =
        new("card_selection", "CHAOS_HEIDEMARIE_SELECT_FROM_DRAW_TO_HAND");

    public ChainlightReversalCard() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        var drawPile = PileType.Draw.GetPile(Owner);
        if (drawPile.Cards.Count == 0)
        {
            await CardPileCmd.ShuffleIfNecessary(choiceContext, Owner);
        }

        var topCards = drawPile.Cards.Take(DynamicVars["ChainlightReversal"].IntValue).ToList();
        if (topCards.Count == 0)
            return;
        var count = 1;
        var power = Owner.Creature.GetPower<InherentMemoryPower>();
        if (power is { Amount: >= 2 }) count = 2;
        var picked = await CardSelectionHelper.SelectFromPile(choiceContext, Owner, PileType.Draw, SelectFromDrawToHand,
            count, topCards.Contains);
        foreach (var c in picked)
            await CardPileCmd.Add(c, PileType.Hand);

        var rest = topCards.Except(picked).Where(c => c.Pile == drawPile).ToList();
        if (rest.Count > 0)
            await CardPileCmd.Add(rest, drawPile);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["ChainlightReversal"].UpgradeValueBy(1);
    }
}