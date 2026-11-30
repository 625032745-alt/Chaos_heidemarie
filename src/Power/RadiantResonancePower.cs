using ChaosHeidemarie.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Power;

[RegisterPower]
public class RadiantResonancePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/RadiantResonancePower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/RadiantResonancePower_Big.png"
    );

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        // 只增加攻击伤害
        if (!props.IsPoweredAttack())
            return 0m;

        // 必须是自己造成的伤害
        if (dealer != Owner)
            return 0m;

        if (cardSource == null || cardPlay == null)
            return 0m;

        // 必须是攻击牌
        if (cardSource.Type != CardType.Attack)
            return 0m;

        // 必须带有连接关键词
        if (!cardSource.Keywords.Contains(LinkKeywords.Link))
            return 0m;

        // 必须是当前打出的这张牌
        if (!ReferenceEquals(cardPlay.Card, cardSource))
            return 0m;

        // 增加伤害，不在这里修改触发状态
        return Amount;
    }
}