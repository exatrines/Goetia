using Dalamud.Game.ClientState.Objects.Types;

namespace Goetia.Modules;

/// <summary>DMAD P4 Kefka Says — Grand Cross spread highlight.</summary>
internal sealed class KefkaSaysModule : GoetiaModule
{
    private readonly bool[] _classified = new bool[ModuleContext.MaxPartySize];
    private readonly bool[] _spread = new bool[ModuleContext.MaxPartySize];

    private bool _active;
    private bool _sawDebuff;
    private bool? _exdeathTrue;

    public override string Id => Configuration.ModuleIdKefkaSays;
    public override string DisplayName => "Kefka Says";
    public override IReadOnlySet<uint>? ValidTerritories => Dmad.Territories;

    private KefkaSaysConfig Config => GetConfig<KefkaSaysConfig>();

    public override void OnReset()
    {
        _active = false;
        _sawDebuff = false;
        _exdeathTrue = null;
        Array.Clear(_classified);
        Array.Clear(_spread);
    }

    public override void OnUpdate(ModuleContext ctx)
    {
        var truth = TryGetExdeathTruth();
        if (truth != null)
            _exdeathTrue = truth;

        TickActive(ctx);
        LatchSpreads(ctx);
        if (!_active || !_sawDebuff)
            return;

        var c = Config;
        for (var i = 0; i < ModuleContext.MaxPartySize; i++)
        {
            if (!ctx.IsOccupied(i) || !_spread[i])
                continue;

            if (ctx.IsSupport(i))
                ctx.SetHighlight(i, c.SupportSpreadHotbar, c.SupportSpreadColor);
            else
                ctx.SetHighlight(i, c.DpsSpreadHotbar, c.DpsSpreadColor);
        }
    }

    public override void DrawConfig()
    {
        var c = Config;
        MirageUi.SubHeader("Rules");
        MirageUi.Text("Territory: DMAD (1363)", MirageUi.Color.Secondary);
        MirageUi.Text(
            $"Start: Kefka Says cast ({Dmad.CastKefkaSays})",
            MirageUi.Color.Secondary);
        MirageUi.Text(
            $"End: after Forked Lightning/Compressed Water ({Dmad.StatusForkedLightning}/{Dmad.StatusCompressedWater}) has appeared once, then none remain on party",
            MirageUi.Color.Secondary);
        ImGui.Dummy(new Vector2(0f, ImGui.GetStyle().ItemSpacing.Y));
        MirageUi.Text("Rule:", MirageUi.Color.Secondary);
        MirageUi.Text(
            "Spread: true Grand Cross + Forked Lightning, or fake Grand Cross + Compressed Water",
            MirageUi.Color.Secondary);
        MirageUi.Text(
            $"1. Spread Support → {MarkRoleNames.Label(c.SupportSpreadHotbar)}",
            MirageUi.Color.Secondary);
        MirageUi.Text(
            $"2. Spread DPS → {MarkRoleNames.Label(c.DpsSpreadHotbar)}",
            MirageUi.Color.Secondary);

        MirageUi.SubHeader("Options");
        var changed = false;
        if (DrawMarkHotbar(
                "Spread Support",
                ref c.SupportSpreadHotbar,
                ref c.SupportSpreadColor,
                DefaultColorPurple))
            changed = true;
        if (DrawMarkHotbar(
                "Spread DPS",
                ref c.DpsSpreadHotbar,
                ref c.DpsSpreadColor,
                DefaultColorYellow))
            changed = true;
        if (changed)
            SaveConfig(c);
    }

    private void TickActive(ModuleContext ctx)
    {
        if (ctx.IsEnemyCasting(Dmad.CastKefkaSays))
            _active = true;

        if (!_active)
            return;

        if (Dmad.AnyForkedOrWater(ctx))
            _sawDebuff = true;

        if (!_sawDebuff)
            return;

        if (Dmad.AnyForkedOrWater(ctx))
            return;

        OnReset();
    }

    private void LatchSpreads(ModuleContext ctx)
    {
        if (!_active)
            return;

        for (var i = 0; i < ModuleContext.MaxPartySize; i++)
        {
            var lightning = ctx.IsOccupied(i) && ctx.HasStatus(i, Dmad.StatusForkedLightning);
            var water = ctx.IsOccupied(i) && ctx.HasStatus(i, Dmad.StatusCompressedWater);

            if (!lightning && !water)
            {
                _classified[i] = false;
                _spread[i] = false;
            }
            else if (!_classified[i] && _exdeathTrue is bool truth)
            {
                _spread[i] = (lightning && truth) || (water && !truth);
                _classified[i] = true;
            }
        }
    }

    private static bool? TryGetExdeathTruth()
    {
        foreach (var obj in PluginServices.ObjectTable)
        {
            if (obj.DataId != Dmad.NeoExdeathP4 || obj.Address == IntPtr.Zero || obj is not IBattleChara chara)
                continue;

            foreach (var status in chara.StatusList)
            {
                if (status.StatusId != Dmad.StatusTruthLie)
                    continue;
                if (status.Param == Dmad.TruthLieExdeathTrue)
                    return true;
                if (status.Param == Dmad.TruthLieExdeathFake)
                    return false;
            }
        }

        return null;
    }

    public sealed class KefkaSaysConfig
    {
        public MarkRole SupportSpreadHotbar = MarkRole.Bind;
        public Vector4 SupportSpreadColor = DefaultColorPurple;
        public MarkRole DpsSpreadHotbar = MarkRole.Attack;
        public Vector4 DpsSpreadColor = DefaultColorYellow;
    }
}
