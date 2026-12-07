using ChaosHeidemarie.Content;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Cards.Rare;

[RegisterCard(typeof(HeidemarieCardPool))]
public class FragmentedDawnCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");

    protected override IEnumerable<DynamicVar> CanonicalVars => [new("FragmentedDawn", 3)];

    private static readonly LocString SelectFromHand =
        new("card_selection", "CHAOS_HEIDEMARIE_SELECT_FROM_HAND_TO_CLONE");

    public FragmentedDawnCard() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var baseValue = DynamicVars["FragmentedDawn"].IntValue;
        var selected =
            (await CardSelectCmd.FromHand(choiceContext, Owner, new CardSelectorPrefs(SelectFromHand, baseValue), c =>
                c.Type != CardType.Status && c is not FragmentedDawnCard
                                          && c.Type != CardType.Curse
                                          && c.Type != CardType.Quest
                                          && !c.IsClone
                                          && !c.EnergyCost.CostsX, this)).ToList();
        foreach (var card in selected)
        {
            var clone = card.CreateClone();
            clone.AddKeyword(CardKeyword.Exhaust);
            clone.SetToFreeThisCombat();
            await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Draw, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
        EnergyCost.UpgradeBy(-1);
    }
}