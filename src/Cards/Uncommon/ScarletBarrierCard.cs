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

namespace ChaosHeidemarie.Cards.Uncommon;

[RegisterCard(typeof(HeidemarieCardPool))]
public class ScarletBarrierCard : ModCardTemplate
{
    public override CardAssetProfile AssetProfile =>
        new(PortraitPath: $"res://ArtWorks/images/cards/{GetType().Name}.png");

    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [LinkKeywords.Link];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(6, ValueProp.Move),
        ModCardVars.ComputedBlock("BlockAmount", static ctx =>
        {
            if (!ctx.HasSourceCreature || !ctx.HasCombatState) return 0m;
            return CombatManager.Instance.History.Entries
                .OfType<CardDiscardedEntry>()
                .Count(e => e.HappenedThisTurn(ctx.CombatState) && e.Actor == ctx.SourceCreature);
        })
    ];

    public ScarletBarrierCard() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var blockBaseValue = DynamicVars.Block.BaseValue;
        var amount = DynamicVars.EvaluateValueOrDefault("BlockAmount");
        await CreatureCmd.GainBlock(Owner.Creature, blockBaseValue + amount, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}