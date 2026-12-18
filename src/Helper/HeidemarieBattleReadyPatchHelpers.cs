using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace ChaosHeidemarie.Helper;

internal static class HeidemarieBattleReadyPatchHelpers
{
    private static int _combatAnimToken;

    public static void TryPlayCombatStartAnimation(Player? player)
    {
        if (player == null)
            return;
        int token = ++_combatAnimToken;
        TryApplyPlayerAnimation(player, "battle_start", "idle_loop", token, retries: 8);
    }

    public static void TryPlayVictoryAnimation(Player? player)
    {
        if (player == null)
            return;
        int token = ++_combatAnimToken;
        TryApplyPlayerAnimation(player, "victory_ready", "victory_loop", token, retries: 8);
    }

    private static void TryApplyPlayerAnimation(Player player, string firstAnim, string? loopAnim, int token,
        int retries)
    {
        try
        {
            if (token != _combatAnimToken)
                return;
            NCombatRoom? room = NCombatRoom.Instance;
            if (room == null)
                return;
            NCreature? creatureNode = room.GetCreatureNode(player.Creature);
            if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode) || !creatureNode.HasSpineAnimation)
            {
                if (retries > 0)
                    Callable.From(() => TryApplyPlayerAnimation(player, firstAnim, loopAnim, token, retries - 1))
                        .CallDeferred();
                return;
            }

            var state = creatureNode.SpineAnimation.GetAnimationState();
            if (state == null)
            {
                if (retries > 0)
                    Callable.From(() => TryApplyPlayerAnimation(player, firstAnim, loopAnim, token, retries - 1))
                        .CallDeferred();
                return;
            }

            creatureNode.SpineAnimation.SetAnimation(firstAnim, loop: false);
            if (loopAnim != null)
                creatureNode.SpineAnimation.AddAnimation(loopAnim, 0f, loop: true);
        }
        catch
        {
        }
    }

    public static void TryPlayDefendAnimation(Player? player)
    {
        if (player == null)
            return;
        NCombatRoom? room = NCombatRoom.Instance;
        if (room == null)
            return;
        NCreature? creatureNode = room.GetCreatureNode(player.Creature);
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode) || !creatureNode.HasSpineAnimation)
            return;
        try
        {
            creatureNode.SpineAnimation.SetAnimation("defend", loop: false);
        }
        catch
        {
            return;
        }

        try
        {
            creatureNode.SpineAnimation.AddAnimation("idle_loop", 0f, loop: true);
        }
        catch
        {
        }
    }
}