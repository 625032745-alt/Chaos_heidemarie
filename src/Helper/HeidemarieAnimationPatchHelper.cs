using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace ChaosHeidemarie.Helper;

internal static class HeidemarieAnimationPatchHelper
{
    public static bool IsTarget(CharacterModel? character)
    {
        return character != null && character.Id == ModelDb.GetId<Characters.Heidemarie>();
    }

    public static bool IsTarget(Player? player)
    {
        return IsTarget(player?.Character);
    }
}