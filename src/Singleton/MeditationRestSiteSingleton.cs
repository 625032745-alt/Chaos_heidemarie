using ChaosHeidemarie.RestSite;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace ChaosHeidemarie.Singleton;

[RegisterSingleton]
public class MeditationRestSiteSingleton : HookedSingletonModel
{
    private const string MEDITATION_ID = "MEDITATION";

    public MeditationRestSiteSingleton() : base(HookType.Run)
    {
    }

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        options.Add(new MeditationRestSiteOption(player));
        return true;
    }

    public override bool ShouldDisableRemainingRestSiteOptions(Player player)
    {
        var choices = player.RunState.CurrentMapPointHistoryEntry?.GetEntry(player.NetId).RestSiteChoices;
        if (choices is { Count: > 0 } && choices[^1] == MEDITATION_ID) return false;
        return true;
    }
}