using STS2RitsuLib.CardPiles;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Molin.CardPiles;

// 注册「武器库」牌堆：战斗内的牌堆按钮，样式与战斗内其它牌堆一致。
// 不实现 IModCardPileHandler，点开就是框架默认的卡牌列表（只读查看）。
// 本地化文本在 static_hover_tips 表，key 为「限定后的牌堆 ID + .title / .description / .empty」。
[RegisterOwnedCardPile(
    MolinArmory.LocalStem,
    Scope = ModCardPileScope.CombatOnly,
    Style = ModCardPileUiStyle.BottomRight,
    AnchorKind = ModCardPileAnchorKind.StyleDefault,
    IconPath = $"{Entry.ResPath}/images/piles/MolinArmory.png")]
public sealed class MolinArmoryPile
{
}
