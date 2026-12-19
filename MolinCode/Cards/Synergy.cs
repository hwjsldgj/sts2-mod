using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Molin.Characters;
using Molin.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册，并放进 Molin 角色的卡池。
[RegisterCard(typeof(MolinCardPool))]
public sealed class Synergy : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型（Power：打出后变成能力）。
    private const CardType CardKind = CardType.Power;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    // 打出时施加的能力层数。
    private const int PowerAmount = 1;

    // 卡图资源，文件名对应 Molin/images/cards/Synergy.png（需要你自己准备）。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    // 关键词：虚无；升级后不再有虚无。
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            if (!IsUpgraded)
            {
                yield return CardKeyword.Ethereal;
            }
        }
    }

    public Synergy() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 打出时：给自己挂上相得益彰能力。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var ownerCreature = Owner.Creature;

        await PowerCmd.Apply<MolinSynergyPower>(choiceContext, ownerCreature, PowerAmount, ownerCreature, this, false);
    }
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }

}
