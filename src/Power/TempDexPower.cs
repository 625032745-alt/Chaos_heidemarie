using ChaosHeidemarie.Enchantment;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Combat.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

[RegisterPower]
public class TempDexPower : ModTemporaryAppliedPowerTemplate<SteadfastEnchantment, DexterityPower>
{
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://ArtWorks/images/power/TempDexPower_Small.png",
        BigIconPath: "res://ArtWorks/images/power/TempDexPower_Big.png");
}