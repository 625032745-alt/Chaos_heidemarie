using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace ChaosHeidemarie.Enchantment;

[RegisterEnchantment]
public class PoisonEnchantment : ModEnchantmentTemplate
{
    public override EnchantmentAssetProfile AssetProfile => new(
        IconPath: $"res://ArtWorks/images/enchantment/{GetType().Name}.png"
    );

    // 是否在卡牌上添加附魔描述
    public override bool HasExtraCardText => true;

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        foreach (var enemy in cardPlay.Card.CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<PoisonPower>(choiceContext, enemy, 5m, Card.Owner.Creature, Card);
        }
    }

    public override bool CanEnchant(CardModel card)
    {
        return card.TargetType is TargetType.AnyEnemy
            or TargetType.AllEnemies;
    }
}