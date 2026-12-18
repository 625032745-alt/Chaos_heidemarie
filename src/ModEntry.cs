using System.Reflection;
using System.Text.Json;
using ChaosHeidemarie.Keywords;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Core;
using STS2RitsuLib.Scaffolding.Cards.HandOutline;
using GodotFileAccess = Godot.FileAccess;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace ChaosHeidemarie;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public static Logger Logger { get; private set; } = null!;

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();

        Logger = RitsuLibFramework.CreateLogger(ModInfo.Id);
        ModTypeDiscoveryHub.RegisterModAssembly(ModInfo.Id, assembly);

        var patcher = RitsuLibFramework.CreatePatcher(ModInfo.Id, "main");
        patcher.RegisterPatch<Patches.LocManagerSetLanguagePatch>();
        patcher.RegisterPatch<Patches.HeidemarieCharacterSelectDiagnosticsPatch>();
        patcher.RegisterPatch<Patches.HeidemarieCombatInitialIdleBootstrapPatch>();
        patcher.RegisterPatch<Patches.HeidemarieFmodSilenceParameterizedPatch>();
        patcher.RegisterPatch<Patches.HeidemarieCharacterSelectAnimationLoopPatch>();
        patcher.RegisterPatch<Patches.HeidemarieFmodSilenceSinglePatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyBeforeCombatStartPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyAfterCombatVictoryPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyAfterDeathPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyAfterCurrentHpChangedPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyMouseCardPlayStartPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyHandFocusPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyHandUnfocusPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyHandMousePressedPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyHandHoverEffectsPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyBeforeCardPlayedPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyCancelPlayCardPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyControllerPlayStartPatch>();
        patcher.RegisterPatch<Patches.HeidemarieBattleReadyControllerInputPatch>();
        patcher.RegisterPatch<Patches.NoReturnHandAddPatch>();

        RitsuLibFramework.ApplyRequiredPatcher(patcher, DisableMod);

        ModCardHandOutlineRegistry.Register(typeof(CardModel), ModCardHandOutlineRules.Switch(
            card => card.Keywords.Contains(LinkKeywords.Link) ? Colors.Blue : null,
            visibleWhenUnplayable: true));
    }

    public static void RegisterLocalizationFallback(LocManager locManager)
    {
        if (locManager is null)
            return;

        foreach (var table in new[]
                 {
                     "characters", "cards", "relics", "card_keywords", "card_selection", "powers", "rest_site_ui",
                     "enchantments", "events"
                 })
        {
            MergeLocalizationTable(locManager, table, "eng");
            if (!string.Equals(locManager.Language, "eng", StringComparison.OrdinalIgnoreCase))
                MergeLocalizationTable(locManager, table, locManager.Language);
        }
    }

    private static void MergeLocalizationTable(LocManager locManager, string table, string language)
    {
        if (string.IsNullOrWhiteSpace(language))
            return;

        var path = $"res://ChaosHeidemarie/Localization/{table}/{language}.json";
        if (!GodotFileAccess.FileExists(path))
            return;

        try
        {
            using var file = GodotFileAccess.Open(path, GodotFileAccess.ModeFlags.Read);
            if (file is null)
                return;

            var entries = JsonSerializer.Deserialize<Dictionary<string, string>>(file.GetAsText());
            if (entries is null || entries.Count == 0)
                return;

            locManager.GetTable(table).MergeWith(entries);
            Logger.Info($"[Localization] Merged {entries.Count} fallback entries from {language}/{table}.json.");
        }
        catch (Exception ex)
        {
            Logger.Warn($"[Localization] Failed to merge fallback table {language}/{table}.json: {ex.Message}");
        }
    }

    private static void DisableMod()
    {
        Logger.Error("Chaos Heidemarie disabled because a required RitsuLib patch could not be applied.");
    }
}