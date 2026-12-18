# 决策记录

## 2026-10-01 模组统一改名为 Molin

**背景：** 工程最初基于 RitsuLib 官方模板，内部 ID、命名空间、资源路径和本地化前缀都沿用 `Sts2Mod`。项目确定正式名称后，需要一次性统一，避免后期改名成本继续扩大。

**结论：** 同意。内部 ID、显示名、命名空间、资源目录和本地化前缀统一为 `Molin`。

**理由：** 早期修改成本最低；后期类名、资源路径和本地化 key 遍布全仓库，再改会同时影响代码、资源和发布清单。

**执行人：** hwjsldgj

**影响范围：**

- 顶层目录：`Sts2Mod/` → `Molin/`，`Sts2ModCode/` → `MolinCode/`
- 工程文件：`Sts2Mod.csproj`、`Sts2Mod.sln`、`Sts2Mod.json` → `Molin.*`
- 命名空间：`Sts2Mod` → `Molin`
- 类名前缀：`Sts2Mod*` → `Molin*`
- 本地化 key 前缀：`STS2_MOD_*` → `MOLIN_*`
- 资源路径：`res://Sts2Mod/` → `res://Molin/`

## 2026-10-02 RitsuLib 引用改为本机安装目录

**背景：** `Molin.csproj` 曾写死某一台机器的 RitsuLib 路径，另一台机器无法编译。

**结论：** 同意。仓库内不保存本机路径；各机器通过 `local.props` 的 `RitsuLibDir` 指向本机 RitsuLib 安装目录，编译目标统一为游戏 API `0.111.0`。

**理由：** 两台机器的安装位置不同，但必须使用同一版本的 `sts2.dll` 和同一份 RitsuLib。把路径放进被忽略的 `local.props`，可以避免把环境差异带进仓库。

**执行人：** hwjsldgj

**影响范围：**

- `Molin.csproj`：通过 `RitsuLibReferenceTarget=0.111.0` 选择 compat 版本
- `local.props.template`：新增 `RitsuLibDir` 等本机路径说明
- 构建前置写入 `README.md`；版本约束见 `API_NOTES.md`

## 2026-10-02 本地化 key 保留双前缀

**背景：** 改名后出现 `MOLIN_CARD_MOLIN_STRIKE` 这类看起来重复的 key。

**结论：** 同意保留。key 继续由“模组 ID + 内容类型 + 类名”自动生成，不手改写短。

**理由：** 手改 key 会与 RitsuLib 的自动生成规则不一致，导致文本无法绑定。双前缀是框架规则的结果，不是命名错误。

**执行人：** hwjsldgj

**影响范围：**

- `Molin/localization/zhs/*.json`
- `Molin/localization/eng/*.json`
- 新增内容时的 key 命名与核对流程

## 2026-10-02 硬币能力的结算规则

**背景：** “硬币”的需求存在多种读法：是每轮结算还是仅层数为 1 的那一轮结算；累计攻击牌的牌面值还是实际伤害；结算伤害是否再次吃力量或易伤加成。

**结论：** 修改后按以下规则实现：

- 仅当层数为 1 时结算；层数大于 1 时只累计，不结算，也不按轮清零。
- 累计值取攻击牌实际造成的伤害总和，即 `DamageResult.TotalDamage`。
- 结算伤害使用 `ValueProp.Unpowered`，避免再次吃力量类加成。
- 层数 -1 放在玩家回合开始（`AfterPlayerTurnStart`），结算放在敌人回合结束（`AfterSideTurnEnd` + `CombatSide.Enemy`）。

**理由：** 这组规则与需求方确认的口径一致；层数为 1 的硬币会在同一轮的敌人回合结束时结算，随后在下一回合开始时消失。

**执行人：** YGG-sudo

**影响范围：**

- `MolinCode/Powers/MolinCoin.cs`
- `Molin/localization/zhs/powers.json`
- `Molin/localization/eng/powers.json`

**未采纳方案：** 若改为“每轮结算当轮伤害”，需要把累计值改为每轮清零，并重新验证层数递减与结算时序。
