using ChaosHeidemarie.Content;
using ChaosHeidemarie.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Cards.Common;

[RegisterCard(typeof(HeidemarieCardPool))]
public class ChainSlashCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new BlockVar(6, ValueProp.Move),
        ModCardVars.ComputedBlock("ExtraBlock", static ctx =>
        {
            if (!ctx.HasCombatState || !ctx.HasSourceCreature) return 0m;
            var wasDiscardAppliedThisTurn = CombatManager.Instance.History.Entries.OfType<CardDiscardedEntry>()
                .Any(e => e.HappenedThisTurn(ctx.CombatState) && e.Actor == ctx.SourceCreature);
            if (!wasDiscardAppliedThisTurn) return 0m;
            return ctx.BaseValue;
        }, 6m)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [LinkKeywords.Link];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    public ChainSlashCard() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        var blockBaseValue = DynamicVars.Block.BaseValue;
        var extraBlock = DynamicVars.EvaluateValueOrDefault("ExtraBlock");
        await CreatureCmd.GainBlock(Owner.Creature, blockBaseValue + extraBlock, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
        DynamicVars.Block.UpgradeValueBy(4);
    }
}