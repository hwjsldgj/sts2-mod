using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using Molin.CardPiles;
using Molin.Characters;
using Molin.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册，并放进 Molin 角色的卡池。
[RegisterCard(typeof(MolinCardPool))]
public sealed class Retrieve : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型（Power：打出后进入打出区）。
    private const CardType CardKind = CardType.Power;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    // 取牌提示语，文本在 static_hover_tips 表。
    private static readonly LocString TakePrompt = new("static_hover_tips", "MOLIN_ARMORY_SELECT_TAKE");

    // 卡图资源，文件名对应 Molin/images/cards/Retrieve.png（需要你自己准备）。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    public Retrieve() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 升级后变成 0 费。
    protected override int CanonicalEnergyCost => IsUpgraded ? 0 : BaseEnergyCost;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var ownerPlayer = Owner;

        var armory = MolinArmory.GetCardPile(ownerPlayer);
        if (armory is { IsEmpty: false })
        {
            var takePrefs = new CardSelectorPrefs(TakePrompt, 1, 1);
            var taken = (await CardSelectCmd.FromCombatPile(choiceContext, armory, ownerPlayer, takePrefs)).ToList();

            foreach (var card in taken)
            {
                await MolinArmory.TakeToHandAsync(card);
            }

            // 取到牌就通知一次「相得益彰」。
            if (taken.Count > 0)
            {
                await MolinSynergyPower.TriggerAsync(choiceContext, ownerPlayer);
            }
        }

        // 复制一张本牌进弃牌堆。
        var clone = CreateCloneForPlayer(ownerPlayer);
        await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Discard, ownerPlayer, CardPilePosition.Bottom);
    }
}
