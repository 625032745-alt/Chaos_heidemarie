using ChaosHeidemarie.Helper;
using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using STS2RitsuLib.Patching.Models;

namespace ChaosHeidemarie.Patches;

internal sealed class HeidemarieCharacterSelectAnimationLoopPatch : IPatchMethod
{
    private const string BgContainerNodeName = "AnimatedBg";
    private const string LoopAnimationName = "animation";

    public static string PatchId => "chaos_heidemarie_character_select_animation_loop";

    public static string Description =>
        "Start the Heidemarie character select Spine background loop after selection";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return [new(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))];
    }

    static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        if (charSelectButton.IsLocked || !HeidemarieAnimationPatchHelper.IsTarget(charSelectButton.Character))
            return;

        var bgContainer = __instance.GetNodeOrNull<Control>(BgContainerNodeName);
        if (bgContainer == null)
        {
            ModEntry.Logger.Warn($"[CharacterSelect] Missing bg container '{BgContainerNodeName}'.");
            return;
        }

        foreach (Node child in bgContainer.GetChildren())
            ForceLoopAnimationOnAllSpineSprites(child);
    }

    private static void ForceLoopAnimationOnAllSpineSprites(Node root)
    {
        Stack<Node> stack = new();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var node = stack.Pop();
            foreach (Node child in node.GetChildren())
                stack.Push(child);

            if (node is not CanvasItem)
                continue;

            try
            {
                MegaSprite sprite = new(node);
                if (sprite.HasAnimation(LoopAnimationName))
                    sprite.GetAnimationState().SetAnimation(LoopAnimationName, loop: true);
            }
            catch
            {
                if (string.Equals(node.GetType().Name, "SpineSprite", System.StringComparison.Ordinal))
                    ModEntry.Logger.Warn($"[CharacterSelect] Failed to start animation on '{node.Name}'.");
            }
        }
    }
}