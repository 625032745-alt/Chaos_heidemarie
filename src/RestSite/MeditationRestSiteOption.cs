using ChaosHeidemarie.Cards.Rare;
using ChaosHeidemarie.Cards.Uncommon;
using ChaosHeidemarie.Cards.Upgrade.SwordRain;
using ChaosHeidemarie.Cards.Upgrade.ThreadLight;
using ChaosHeidemarie.Cards.Upgrade.HeroAll;
using ChaosHeidemarie.Cards.Upgrade.EffulgentExpansion;
using ChaosHeidemarie.Enchantment;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments.Mocks;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.RestSite;

public class MeditationRestSiteOption : ModRestSiteOptionTemplate
{
    public MeditationRestSiteOption(Player owner) : base(owner)
    {
    }

    public override string OptionId => "MEDITATION";

    public override RestSiteOptionAssetProfile AssetProfile =>
        new("res://ArtWorks/images/ui/rest_site/meditation_rest_site_option.png");

    private const int MeditationGoldCost = 50;

    public override bool IsEnabled => Owner.Gold >= MeditationGoldCost &&
                                      PileType.Deck.GetPile(Owner).Cards
                                          .Any(c => IsMeditationCard(c) && c.IsTransformable);

    private static bool IsMeditationCard(CardModel card)
    {
        return card is
            SwordRainCard
            or ThreadLightCard
            or HeroAllCard
            or EffulgentExpansionCard
            or SwordRainCardA
            or SwordRainCardB
            or SwordRainCardC
            or SwordRainCardD
            or ThreadLightCardA
            or ThreadLightCardB
            or ThreadLightCardC
            or ThreadLightCardD
            or HeroAllUpgradeCardA
            or HeroAllUpgradeCardB
            or HeroAllUpgradeCardC
            or HeroAllUpgradeCardD
            or EffulgentExpansionCardA
            or EffulgentExpansionCardB
            or EffulgentExpansionCardC
            or EffulgentExpansionCardD;
    }

    public override async Task<bool> OnSelect()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 0, 1)
        {
            Cancelable = true,
            RequireManualConfirmation = true
        };
        var selectedCards =
            await CardSelectCmd.FromDeckGeneric(Owner, prefs, c => IsMeditationCard(c) && c.IsTransformable);
        var original = selectedCards.FirstOrDefault();
        if (original == null)
            return false;
        var candidates = BuildCandidates(original).TakeRandom(3, original.Owner.RunState.Rng.Niche)
            .ToList();
        if (candidates.Count == 0)
            return false;

        var selectedBranches =
            await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), candidates, Owner, prefs);
        var picked = selectedBranches.FirstOrDefault();
        if (picked == null)
            return false;

        await PlayerCmd.LoseGold(MeditationGoldCost, Owner);
        var addResult = await CardCmd.Transform(original, picked);
        if (addResult is not { success: true } r) return false;
        var newCard = r.cardAdded;
        var myAsm = typeof(DrawEnchantment).Assembly;
        var pool = ModelDb.DebugEnchantments
            .Where(e => !e.IsMock && e.GetType().Assembly == myAsm)
            .OrderBy(e => e.Id.Entry)
            .ToList();
        if (pool.Count > 0)
        {
            var pick = pool.TakeRandom(1, Owner.PlayerRng.Transformations).First();
            CardCmd.Enchant(pick.ToMutable(), newCard, 1);
        }

        return true;
    }

    private List<CardModel> BuildCandidates(CardModel original)
    {
        var runState = Owner.RunState;

        return original switch
        {
            SwordRainCard or SwordRainCardA or SwordRainCardB or SwordRainCardC or SwordRainCardD =>
            [
                runState.CreateCard<SwordRainCardA>(Owner),
                runState.CreateCard<SwordRainCardB>(Owner),
                runState.CreateCard<SwordRainCardC>(Owner),
                runState.CreateCard<SwordRainCardD>(Owner)
            ],

            ThreadLightCard or ThreadLightCardA or ThreadLightCardB or ThreadLightCardC or ThreadLightCardD =>
            [
                runState.CreateCard<ThreadLightCardA>(Owner),
                runState.CreateCard<ThreadLightCardB>(Owner),
                runState.CreateCard<ThreadLightCardC>(Owner),
                runState.CreateCard<ThreadLightCardD>(Owner)
            ],

            HeroAllCard or HeroAllUpgradeCardA or HeroAllUpgradeCardB or HeroAllUpgradeCardC or HeroAllUpgradeCardD =>
            [
                runState.CreateCard<HeroAllUpgradeCardA>(Owner),
                runState.CreateCard<HeroAllUpgradeCardB>(Owner),
                runState.CreateCard<HeroAllUpgradeCardC>(Owner),
                runState.CreateCard<HeroAllUpgradeCardD>(Owner)
            ],

            EffulgentExpansionCard or EffulgentExpansionCardA or EffulgentExpansionCardB or EffulgentExpansionCardC
                or EffulgentExpansionCardD =>
                [
                    runState.CreateCard<EffulgentExpansionCardA>(Owner),
                    runState.CreateCard<EffulgentExpansionCardB>(Owner),
                    runState.CreateCard<EffulgentExpansionCardC>(Owner),
                    runState.CreateCard<EffulgentExpansionCardD>(Owner)
                ]
        };
    }
}