namespace Goetia.Modules;

/// <summary>DMAD (Territory 1363) shared action/status ids.</summary>
internal static class Dmad
{
    public const uint Territory = 1363;

    public const uint CastKefkaSays = 49884;

    public const uint NeoExdeathP4 = 19510;

    public const uint StatusTruthLie = 2056;
    public const ushort TruthLieExdeathFake = 0x461;
    public const ushort TruthLieExdeathTrue = 0x462;

    public const uint StatusForkedLightning = 5544;
    public const uint StatusCompressedWater = 5545;

    public static readonly IReadOnlySet<uint> Territories = new HashSet<uint> { Territory };

    public static bool AnyForkedOrWater(ModuleContext ctx) =>
        ctx.AnyPartyHasStatus(StatusForkedLightning) || ctx.AnyPartyHasStatus(StatusCompressedWater);
}
