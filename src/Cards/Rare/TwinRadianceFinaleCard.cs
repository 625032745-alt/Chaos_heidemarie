using ChaosHeidemarie.Content;
using ChaosHeidemarie.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Cards.Rare;

[RegisterCard(typeof(HeidemarieCardPool))]
public class TwinRadianceFinaleCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");

    protected override bool HasEnergyCostX => true;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9m, ValueProp.Move)];

    public TwinRadianceFinaleCard() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var num = ResolveEnergyXValue();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(num)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (Owner.Creature.GetPower<InherentMemoryPower>() is { Amount: > 0 } memoryPower)
        {
            var amount = Math.Min(memoryPower.Amount, num);
            if (amount > 0m)
            {
                await memoryPower.ConsumeAsync(choiceContext, amount, Owner.Creature, this);
                await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, amount * 6m, Owner.Creature, this);
            }
        }

        if (Owner.Creature.GetPower<ScarletSwordPower>() is { Amount: > 0 } scarletPower)
        {
            var amount = Math.Min(scarletPower.Amount, num);
            if (amount > 0m)
            {
                var slipperyAmount = Math.Ceiling(amount / 2m);
                await scarletPower.ConsumeAsync(choiceContext, amount, Owner.Creature, this);
                await PowerCmd.Apply<SlipperyPower>(choiceContext, Owner.Creature, slipperyAmount, Owner.Creature, this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        AddKeyword(CardKeyword.Retain);
    }
}