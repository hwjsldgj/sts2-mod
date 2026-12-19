# 接口速查

当前工程的游戏与 RitsuLib API 速查。不确定的枚举、签名或行为，先读同类代码、查 `<用户目录>\.nuget\packages\sts2.ritsulib\0.6.3\lib\net9.0\*.xml`，或反射 `sts2.dll` 确认；版本约束见文末。

## 基类与注册

| 内容 | 基类 | 自动注册特性 |
|---|---|---|
| 卡牌 | `ModCardTemplate` | `[RegisterCard(typeof(卡池))]` |
| 遗物 | `ModRelicTemplate` | `[RegisterRelic(typeof(遗物池))]` |
| 能力 | `ModPowerTemplate` | `[RegisterPower]`（无参数） |
| 角色 | `ModCharacterTemplate<卡池, 遗物池, 药水池>` | `[RegisterCharacter]` |
| 卡池 | `TypeListCardPoolModel` | 由角色泛型参数引用 |
| 遗物池 | `TypeListRelicPoolModel` | 由角色泛型参数引用 |
| 药水池 | `TypeListPotionPoolModel` | 由角色泛型参数引用 |

初始内容：`MolinStrike` 4 张、`MolinDefend` 5 张，均使用 `[RegisterCharacterStarterCard(typeof(MolinCharacter), 数量)]`；初始遗物使用 `[RegisterCharacterStarterRelic(typeof(MolinCharacter))]`。

## 入口

`[ModInitializer(nameof(Initialize))]` 标记入口；`Entry.ModId` 与 `Molin.json` 的 `id` 一致，`ResPath` 为 `res://Molin`。初始化顺序与注册流程见 `ARCHITECTURE.md`。

## AssetProfile

| 内容 | 类型 |
|---|---|
| 卡牌 | `CardAssetProfile(PortraitPath)` |
| 遗物 | `RelicAssetProfile(IconPath, IconOutlinePath, BigIconPath)` |
| 能力 | `PowerAssetProfile(IconPath, BigIconPath)` |
| 角色 | `CharacterAssetProfile(Scenes: CharacterSceneAssetSet(...))` |

路径统一使用 `Entry.ResPath`；文件命名与目录规则见 `CONVENTIONS.md`，资源清单见 `docs/assets.md`。

## 常用命名空间

| 命名空间 | 用途 |
|---|---|
| `MegaCrit.Sts2.Core.Commands` | 伤害、格挡、抽牌、生命值指令 |
| `MegaCrit.Sts2.Core.GameActions.Multiplayer` | `PlayerChoiceContext` |
| `MegaCrit.Sts2.Core.Entities.Cards` | 卡牌实体、`CardPlay` |
| `MegaCrit.Sts2.Core.Entities.Creatures` | `Creature`、`DamageResult` |
| `MegaCrit.Sts2.Core.Entities.Players` | `Player` |
| `MegaCrit.Sts2.Core.Entities.Powers` | `PowerModel`、`PowerType`、`PowerStackType` |
| `MegaCrit.Sts2.Core.Entities.Relics` | `RelicModel` |
| `MegaCrit.Sts2.Core.Localization.DynamicVars` | 动态数值与本地化占位符 |
| `MegaCrit.Sts2.Core.Models` | 遗物基类与模型 |
| `MegaCrit.Sts2.Core.Nodes.Combat` | `NCreatureVisuals` |
| `MegaCrit.Sts2.Core.ValueProps` | `ValueProp` |
| `STS2RitsuLib.Interop.AutoRegistration` | 自动注册特性 |
| `STS2RitsuLib.Scaffolding.Content` | 内容基类 |
| `STS2RitsuLib.Scaffolding.Characters` | 角色基类 |
| `STS2RitsuLib.Scaffolding.Godot` | Godot 节点工厂 |

## 攻击与伤害

`FromCard(卡牌, CardPlay)` 是游戏 API `0.111.0` 才有的重载；编译引用旧版 `sts2.dll` 会报 `CS1501`，编译引用新版而运行旧版会抛 `MissingMethodException`。

```csharp
await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
    .FromCard(this, cardPlay)
    .Targeting(cardPlay.Target)
    .Execute(choiceContext);
```

直接造成伤害：

```csharp
await CreatureCmd.Damage(
    choiceContext,
    CombatState.HittableEnemies,
    damage,
    ValueProp.Unpowered,
    Owner);
```

`ValueProp` 的语义以游戏安装目录的 `sts2.xml` 或反射 `sts2.dll` 为准。当前工程按以下口径使用：

| 值 | 含义 |
|---|---|
| `Move` | 攻击牌与敌人攻击的伤害 |
| `Unpowered` | 遗物、药水、能力造成的伤害 |
| `Unblockable` | 类似中毒的生命流失 |

## 遗物钩子

遗物钩子来自游戏基类 `AbstractModel`，不是 RitsuLib。遗物通过 `RelicModel.Owner`（`Player`）取所属玩家，再用 `Owner.Creature` 取生物。

```csharp
// 任何生物死亡后触发，包含玩家自己，需要自行判断是否为敌人。
public override async Task AfterDeath(
    PlayerChoiceContext choiceContext,
    Creature creature,
    bool wasRemovalPrevented,
    float deathAnimLength)

// 任何生物可能受到伤害后触发。
public override async Task AfterDamageReceived(
    PlayerChoiceContext choiceContext,
    Creature target,
    DamageResult result,
    ValueProp props,
    Creature? dealer,
    CardModel? cardSource)
```

- `Creature.IsPrimaryEnemy` / `IsSecondaryEnemy` 用于判断敌人；具体语义尚未在游戏内逐项验证。
- `DamageResult.UnblockedDamage` 是未格挡伤害，`BlockedDamage`、`TotalDamage` 同理。

## 生命值与格挡

| 方法 | 说明 |
|---|---|
| `CreatureCmd.GainMaxHp(Creature, decimal)` | 只提升最大生命值，不改变当前生命值 |
| `CreatureCmd.LoseMaxHp(PlayerChoiceContext, Creature, decimal, bool isFromCard)` | 降低最大生命值 |
| `CreatureCmd.Heal(Creature, decimal, bool playAnim)` | 回复当前生命值 |
| `CreatureCmd.SetCurrentHp(Creature, decimal)` | 直接设定当前生命值 |
| `CreatureCmd.SetMaxHp(Creature, decimal)` | 直接设定最大生命值 |
| `CreatureCmd.SetMaxAndCurrentHp(Creature, decimal)` | 同时设定最大与当前生命值 |
| `CreatureCmd.GainBlock(Creature, DynamicVar, CardPlay)` | 获得格挡，需要传入本次出牌 |

## 能力

基类 `ModPowerTemplate`，使用 `[RegisterPower]`。必须实现：

| 成员 | 说明 |
|---|---|
| `PowerType Type` | `Buff` / `Debuff` / `None` |
| `PowerStackType StackType` | `Counter`（显示层数）/ `Single` / `None` |
| `PowerAssetProfile AssetProfile` | `new(IconPath, BigIconPath)` |
| `object InitInternalData()` | 返回私有数据对象；能力克隆时重新创建 |

`GetInternalData<T>()` 取回私有数据。涉及累计状态时，不要假设重复施加一定保留或重置数据，先实测 RitsuLib 的实际调用时机。

常用钩子：

```csharp
// 任何生物攻击后触发，需要按 Owner、CardPlay 和牌型过滤。
public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)

// 某一方回合结束；CombatSide 为 None / Player / Enemy。
public override async Task AfterSideTurnEnd(
    PlayerChoiceContext choiceContext,
    CombatSide side,
    IEnumerable<Creature> participants)

// 每个玩家回合开始时各触发一次。
public override async Task AfterPlayerTurnStart(
    PlayerChoiceContext choiceContext,
    Player player)
```

常用成员与指令：

| 成员/方法 | 说明 |
|---|---|
| `PowerModel.Amount` | 当前层数（`int`） |
| `PowerModel.Owner` | 能力所在生物（`Creature`） |
| `PowerModel.CombatState` | 当前战斗，`HittableEnemies` 为可攻击敌人 |
| `PowerCmd.Decrement(PowerModel)` | 层数 -1，降到 0 时移除 |
| `PowerCmd.ModifyAmount(...)` | 修改层数，参数为增量 |

## 本地化 key

- 卡牌：`MOLIN_CARD_<类名大写>.title` / `.description` / `.smartDescription`
- 遗物：`MOLIN_RELIC_<类名大写>.title` / `.description` / `.flavor`
- 能力：`MOLIN_POWER_<类名大写>.title` / `.description`
- 角色：`MOLIN_CHARACTER_<类名大写>.<字段名>`
- 远古对话：`<远古名>.talk.MOLIN_CHARACTER_<类名大写>.<对话序号>-<行序号>.<char|next|ancient>`，例如 `NEOW.talk.MOLIN_CHARACTER_MOLIN_CHARACTER.0-0.char`

key 由 RitsuLib 根据“模组 ID + 内容类型 + 类名”生成，因此会出现 `MOLIN_CARD_MOLIN_DEFEND` 这类双前缀，不要手动改短。本地化文件清单见 `docs/assets.md`。

## 版本约束

- 游戏 API：`0.111.0`
- RitsuLib：`0.6.3`
- 编译目标：`RitsuLibReferenceTarget=0.111.0`
- `Molin.json` 当前 `min_game_version=0.111.0`，与编译目标一致

## 卡牌牌堆（RitsuLib）

自定义牌堆用 `[RegisterOwnedCardPile("STEM", ...)]` 标在程序集里的一个具体类上；该类可选实现
`IModCardPileHandler` 接管打开行为，不实现就用框架默认的卡牌列表视图。

| 属性 | 取值 |
|---|---|
| `Scope` | `CombatOnly` / `RunPersistent` |
| `Style` | `TopBarDeck` / `BottomLeft` / `BottomRight` / `ExtraHand` / `Headless` |
| `AnchorKind` | 摆放位置，`StyleDefault` 表示跟同样式牌堆自动排列 |
| `IconPath` | 牌堆按钮图标 |

本地化写在 `static_hover_tips` 表（`Molin/localization/<语言>/static_hover_tips.json`），
key 为「限定后的牌堆 ID」加 `.title` / `.description` / `.empty`。

运行时操作：

| 需求 | 写法 |
|---|---|
| 拿 `PileType` | 遍历 `ModCardPileRegistry.GetDefinitionsSnapshot()`（**静态方法**）按 `ModId` + `Id` 匹配 |
| 放进牌堆 | `await CardPileCmd.Add(card, pileType, CardPilePosition.Bottom, null, false)` |
| 取回手牌 | `await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom, null, false)` |
| 读内容 | `CardPile.Get(pileType, player).Cards`（`Get` 是静态方法，返回可空） |

坑：`GetDefinitionsSnapshot()` 用实例调用报 `CS0176`；`CardPile.Get` 返回可空，直接解引用报 `CS8602`。

## 参考

- RitsuLib 仓库：https://github.com/BAKAOLC/STS2-RitsuLib
- 教程站：https://tutorials.sts2modding.com/
