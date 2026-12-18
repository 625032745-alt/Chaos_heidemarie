using ChaosHeidemarie.Helper;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class HeidemarieCombatInitialIdleBootstrapPatch : IPatchMethod
{
    private const string PrimeLoopAnimationName = "idle_loop";
    private const string ReadyAnimationName = "battle_start";
    private const string IdleAnimationName = "idle";

    public static string PatchId => "chaos_heidemarie_combat_initial_idle_bootstrap";

    public static string Description =>
        "Bootstrap Heidemarie combat idle animation when the local player creature becomes ready";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return [new(typeof(NCreature), nameof(NCreature._Ready))];
    }

    static void Postfix(NCreature __instance)
    {
        if (!GodotObject.IsInstanceValid(__instance) ||
            !__instance.Entity.IsPlayer ||
            !LocalContext.IsMe(__instance.Entity) ||
            !HeidemarieAnimationPatchHelper.IsTarget(__instance.Entity.Player))
        {
            return;
        }

        Callable.From(() => TryBootstrapInitialIdle(__instance, retries: 4)).CallDeferred();
    }

    private static void TryBootstrapInitialIdle(NCreature creature, int retries)
    {
        if (!GodotObject.IsInstanceValid(creature) ||
            !GodotObject.IsInstanceValid(creature.Visuals) ||
            !creature.HasSpineAnimation ||
            creature.Visuals.SpineBody == null)
        {
            if (retries > 0)
                Callable.From(() => TryBootstrapInitialIdle(creature, retries - 1)).CallDeferred();
            return;
        }

        var spine = creature.Visuals.SpineBody;
        if (spine == null)
            return;

        if (spine.HasAnimation(PrimeLoopAnimationName))
            spine.GetAnimationState().SetAnimation(PrimeLoopAnimationName, loop: true);

        if (spine.HasAnimation(ReadyAnimationName))
        {
            spine.GetAnimationState().SetAnimation(ReadyAnimationName, loop: false);

            if (spine.HasAnimation(IdleAnimationName))
            {
                spine.GetAnimationState().AddAnimation(IdleAnimationName, 0f, loop: true);
                return;
            }

            if (spine.HasAnimation(PrimeLoopAnimationName))
                spine.GetAnimationState().AddAnimation(PrimeLoopAnimationName, 0f, loop: true);

            return;
        }

        if (spine.HasAnimation(IdleAnimationName))
        {
            spine.GetAnimationState().SetAnimation(IdleAnimationName, loop: true);
            return;
        }

        if (spine.HasAnimation(PrimeLoopAnimationName))
            spine.GetAnimationState().SetAnimation(PrimeLoopAnimationName, loop: true);
    }
}