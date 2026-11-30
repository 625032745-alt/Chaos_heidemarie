using ChaosHeidemarie.Cards.Base;
using ChaosHeidemarie.Content;
using ChaosHeidemarie.Power;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Cards.Rare;

[RegisterCard(typeof(HeidemarieCardPool))]
public class DawnbreakSeveranceCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Move)];

    public DawnbreakSeveranceCard() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        var power = Owner.Creature.GetPower<InherentMemoryPower>();
        if (power is { Amount: >= 3 })
        {
            var hand = await CardSelectionHelper.SelectFromPile(choiceContext, Owner, PileType.Hand,
                CardSelectorPrefs.ExhaustSelectionPrompt, 1);
            var handCard = hand.FirstOrDefault();
            if (handCard != null)
            {
                await power.ConsumeAsync(choiceContext, 1, Owner.Creature, this);
                await CardCmd.Exhaust(choiceContext, handCard);
            }

            var draw = await CardSelectionHelper.SelectFromPile(choiceContext, Owner, PileType.Draw,
                CardSelectorPrefs.ExhaustSelectionPrompt, 1);
            var drawCard = draw.FirstOrDefault();
            if (drawCard != null)
            {
                await power.ConsumeAsync(choiceContext, 1, Owner.Creature, this);
                await CardCmd.Exhaust(choiceContext, drawCard);
            }

            var dis = await CardSelectionHelper.SelectFromPile(choiceContext, Owner, PileType.Discard,
                CardSelectorPrefs.ExhaustSelectionPrompt, 1);
            var discard = dis.FirstOrDefault();
            if (discard != null)
            {
                await power.ConsumeAsync(choiceContext, 1, Owner.Creature, this);
                await CardCmd.Exhaust(choiceContext, discard);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}