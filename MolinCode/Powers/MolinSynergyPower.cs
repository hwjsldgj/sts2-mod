using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Molin.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Powers;

// 「相得益彰」打出后挂在自己身上的能力：从武器库取牌时给子弹层数。
[RegisterPower]
public sealed class MolinSynergyPower : ModPowerTemplate
{
    // 每次取牌获得的子弹层数。
    private const int StacksPerTake = 1;

    // 增益（绿色）。
    public override PowerType Type => PowerType.Buff;

    // 可叠加，图标上显示层数。
    public override PowerStackType StackType => PowerStackType.Counter;

    // 能力图标。文件名对应 Molin/images/powers/MolinSynergyPower.png。
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png");

    // 从武器库取走牌之后调用：自己身上有这能力就获得子弹层数。
    public static async Task TriggerAsync(PlayerChoiceContext choiceContext, Player player)
    {
        var creature = player.Creature;

        if (!creature.Powers.OfType<MolinSynergyPower>().Any())
        {
            return;
        }

        await PowerCmd.Apply<MolinBulletStacks>(choiceContext, creature, StacksPerTake, creature, null, false);
    }
}
