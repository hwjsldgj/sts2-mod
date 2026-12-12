using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Powers;

// RegisterPower 会把能力注册进 RitsuLib。
[RegisterPower]
public sealed class MolinBulletStrength : ModPowerTemplate
{
    // 增益（绿色）。
    public override PowerType Type => PowerType.Buff;

    // 可叠加，图标上显示层数，层数就是增伤的点数。
    public override PowerStackType StackType => PowerStackType.Counter;

    // 能力图标。文件名对应 Molin/images/powers/MolinBulletStrength.png。
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png");

    // 自己造成的伤害，每一段都 +层数。
    // Unpowered 是「遗物 / 药水 / 能力造成的伤害」，按游戏里 ValueProp 的定义不加，
    // 这样硬币之类的结算不会被二次放大。
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (base.Owner != dealer)
        {
            return 0m;
        }

        if (!props.IsPoweredAttack())
        {
            return 0m;
        }

        return base.Amount;
    }
}
