using Godot;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;

namespace Molin.Characters;

public sealed class MolinCardPool : TypeListCardPoolModel
{
    private static readonly Material? _poolFrameTintMaterial =
        MaterialUtils.CreateReplaceHueShaderMaterial(
            MolinCharacter.ThemeColor.R,
            MolinCharacter.ThemeColor.G,
            MolinCharacter.ThemeColor.B,
            MolinCharacter.ThemeColor.A);

    // Title 和 EnergyColorName 是池子的稳定标识，不是玩家看到的角色名。
    // 自定义角色卡、遗物、药水池保持同一个 EnergyColorName，方便实验室和文本统一读取能量图标。
    public override string Title => Entry.ModId;
    public override string EnergyColorName => Entry.ModId;

    // 这里指定卡牌文本和大图使用的能量图标路径。
    // res://Molin/... 里的 Molin 是 PCK 资源目录，不是 C# namespace。
    public override string? BigEnergyIconPath => $"{Entry.ResPath}/images/characters/energy_big.png";
    public override string? TextEnergyIconPath => $"{Entry.ResPath}/images/characters/energy_text.png";

    public override Color DeckEntryCardColor => MolinCharacter.ThemeColor;
    public override Color EnergyOutlineColor => MolinCharacter.EnergyOutlineTint;
    public override Material? PoolFrameMaterial => _poolFrameTintMaterial;

    // false 表示这是角色专属卡池，不是事件/状态那类无色卡池。
    public override bool IsColorless => false;
}