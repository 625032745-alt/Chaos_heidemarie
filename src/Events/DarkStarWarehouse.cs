using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Events;

[RegisterSharedEvent]
public class DarkStarWarehouse : ModEventTemplate
{
    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://ArtWorks/images/events/dark_star_warehouse_1.png"
    );

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        new(this, NextPage, InitialOptionKey("NEXT_PAGE")),
        new(this, Finished, InitialOptionKey("FINISHED"))
    ];

    private void SwapPortrait()
    {
        if (!LocalContext.IsMe(Owner) || NEventRoom.Instance?.Layout == null) return;
        NEventRoom.Instance.SetPortrait(
            PreloadManager.Cache.GetTexture2D("res://ArtWorks/images/events/dark_star_warehouse_2.png"));
    }

    private Task NextPage()
    {
        SwapPortrait();
        SetEventState(L10NLookup($"{Id.Entry}.pages.CHOOSE_TYPE.description"), [
            new EventOption(this, TransformCommonToRare, ModOptionKey("CHOOSE_TYPE", "TRANSFORM_CARDS")),
            new EventOption(this, GainGold, ModOptionKey("CHOOSE_TYPE", "GAIN_GOLD")),
            new EventOption(this, Hp, ModOptionKey("CHOOSE_TYPE", "GAIN_HP"))
        ]);
        return Task.CompletedTask;
    }

    private async Task TransformCommonToRare()
    {
        var commons = PileType.Deck.GetPile(Owner).Cards
            .Where(c => c.Rarity == CardRarity.Common && c.IsTransformable && c.Type != CardType.Quest)
            .ToList();
        if (commons.Count == 0)
        {
            SetEventFinished(L10NLookup($"{Id.Entry}.pages.NO_CARD"));
            return;
        }

        var pick = (await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), commons, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1))).FirstOrDefault();
        if (pick == null) return;
        var options = CardFactory.GetDefaultTransformationOptions(pick, isInCombat: false)
            .Where(c => c.Rarity is CardRarity.Uncommon or CardRarity.Rare);

        await CardCmd.Transform(new CardTransformation(pick, options).Yield(),
            Rng, CardPreviewStyle.EventLayout);
        await PlayerCmd.GainGold(40, Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.TRANSFORM_CARD_FINISHED.description"));
    }

    private Task Finished()
    {
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.LEAVE.description"));
        return Task.CompletedTask;
    }

    private async Task GainGold()
    {
        await PlayerCmd.GainGold(180, Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.GAIN_GOLD_FINISHED.description"));
    }

    private async Task Hp()
    {
        await CreatureCmd.GainMaxHp(Owner.Creature, 10);
        await CreatureCmd.Heal(Owner.Creature, 10);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.GAIN_HP_FINISHED.description"));
    }
}