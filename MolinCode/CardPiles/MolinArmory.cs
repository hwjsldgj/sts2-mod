using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using STS2RitsuLib.CardPiles;

namespace Molin.CardPiles;

// 「武器库」牌堆的常用操作，卡牌和能力的逻辑直接调用这里。
public static class MolinArmory
{
    // 本地牌堆名，注册时用的就是它。
    public const string LocalStem = "ARMORY";

    // 运行时解析 PileType，不依赖限定 ID 的拼写方式。
    public static PileType PileType => ResolvePileType();

    private static PileType ResolvePileType()
    {
        foreach (var definition in ModCardPileRegistry.GetDefinitionsSnapshot())
        {
            if (definition.ModId == Entry.ModId &&
                definition.Id.EndsWith(LocalStem, StringComparison.OrdinalIgnoreCase))
            {
                return definition.PileType;
            }
        }

        throw new InvalidOperationException("未找到武器库牌堆的定义，检查 RegisterOwnedCardPile 是否生效。");
    }

    // 把一张牌放进武器库。
    public static async Task PutAsync(CardModel card)
    {
        await CardPileCmd.Add(card, PileType, CardPilePosition.Bottom, null, false);
    }

    // 从武器库取回手牌。
    public static async Task TakeToHandAsync(CardModel card)
    {
        await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom, null, false);
    }

    // 武器库里现有的牌。
    public static IReadOnlyList<CardModel> GetCards(Player player)
    {
        var pile = GetCardPile(player);

        return pile?.Cards ?? Array.Empty<CardModel>();
    }

    // 武器库牌堆本身，需要传给选牌命令时用。
    public static CardPile? GetCardPile(Player player)
    {
        return CardPile.Get(PileType, player);
    }
}
