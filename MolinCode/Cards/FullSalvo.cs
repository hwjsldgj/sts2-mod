using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Molin.Characters;
using Molin.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Molin.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册，并放进 Molin 角色的卡池。
[RegisterCard(typeof(MolinCardPool))]
public sealed class FullSalvo : ModCardTemplate
{
	// 基础耗能。
	private const int BaseEnergyCost = 2;
	// 卡牌类型。
	private const CardType CardKind = CardType.Attack;
	// 卡牌稀有度。
	private const CardRarity CardRarityValue = CardRarity.Uncommon;
	// 目标类型（AnyEnemy 表示任意敌人）。
	private const TargetType CardTarget = TargetType.AnyEnemy;
	// 是否在卡牌图鉴中显示。
	private const bool ShowInCardLibrary = true;
	// 每一段的伤害。
	private const decimal DamagePerHit = 4m;

	// 卡图资源，文件名对应 Molin/images/cards/FullSalvo.png（需要你自己准备）。
	public override CardAssetProfile AssetProfile => new(
		PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

	// 卡牌基础数值。段数由场上子弹层数决定，所以这里只有一个每段伤害。
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(DamagePerHit, ValueProp.Move)
	];

	public FullSalvo() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
	{
	}

	// 打出时：读出子弹层数当段数，先打伤害再清掉能力。
	// 伤害算完之前子弹（强度）还在身上，所以这几段都会吃到强度加成。
	// 没有子弹层数就什么都不做（不清强度、也不打伤害）。
	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		ArgumentNullException.ThrowIfNull(cardPlay.Target);

		var ownerCreature = Owner.Creature;
		var stacks = ownerCreature.Powers.OfType<MolinBulletStacks>().FirstOrDefault();
		int hits = stacks?.Amount ?? 0;

		if (hits <= 0)
		{
			return;
		}

		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitCount(hits)
			.Execute(choiceContext);

		// 伤害结算完再消耗层数，同时清掉强度。
		await PowerCmd.Remove<MolinBulletStacks>(ownerCreature);
		await PowerCmd.Remove<MolinBulletStrength>(ownerCreature);
	}

	// 升级后的效果逻辑，留给你自己填。
	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(2);
	}
}
