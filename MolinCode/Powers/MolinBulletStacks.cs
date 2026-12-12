using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Powers;

// RegisterPower 会把能力注册进 RitsuLib。
[RegisterPower]
public sealed class MolinBulletStacks : ModPowerTemplate
{
    // 增益（绿色）。
    public override PowerType Type => PowerType.Buff;

    // 可叠加，图标上显示剩余层数。
    public override PowerStackType StackType => PowerStackType.Counter;

    // 能力图标。文件名对应 Molin/images/powers/MolinBulletStacks.png。
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/{GetType().Name}.png");

    // 打出攻击牌后层数 -1；层数不会小于 0。
    // 减到 0 时，把自己和「子弹（强度）」一起清除。
    // 判层数用的是 1：Amount 为 1 时再减就是 0，直接走清除分支，不会落到负数。
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Player.Creature != Owner)
        {
            return;
        }

        if (Amount > 1)
        {
            await PowerCmd.Decrement(this);
            return;
        }

        await PowerCmd.Remove<MolinBulletStrength>(Owner);
        await PowerCmd.Remove(this);
    }
}
