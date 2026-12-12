using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Molin.Characters;
using Molin.Powers;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册，并放进 Molin 角色的卡池。
[RegisterCard(typeof(MolinCardPool))]
public sealed class Reload : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    // 获得的子弹层数。
    private const decimal StacksAmount = 2m;
    // 获得的子弹强度。
    private const decimal StrengthAmount = 4m;

    // 卡图资源，文件名对应 Molin/images/cards/Reload.png（需要你自己准备）。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    // 关键词：保留。
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    // 卡牌基础数值。
    // 两个能力层数变量分别对上文本里的 {Stacks:diff()} 与 {BulletStrength:diff()}。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.Power<MolinBulletStacks>("Stacks", StacksAmount),
        ModCardVars.Power<MolinBulletStrength>("BulletStrength", StrengthAmount)
    ];

    public Reload() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 效果只在抽到时触发：给自己上「子弹（层数）」和「子弹（强度）」。
    // AfterCardDrawn 对战斗里每张被抽到的牌都会触发，所以先过滤出自己。
    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card != this)
        {
            return;
        }

        var ownerCreature = Owner.Creature;

        await PowerCmd.Apply<MolinBulletStacks>(
            choiceContext, ownerCreature, DynamicVars["Stacks"].BaseValue, ownerCreature, this, false);

        await PowerCmd.Apply<MolinBulletStrength>(
            choiceContext, ownerCreature, DynamicVars["BulletStrength"].BaseValue, ownerCreature, this, false);
    }

    // 升级后：获得的子弹层数从 2 提高到 4。
    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(2m);
    }
}
