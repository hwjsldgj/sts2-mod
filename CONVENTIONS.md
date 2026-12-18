# 命名与编码规范

## C# 命名

- 类、方法、属性、常量：PascalCase
- 私有字段：`_camelCase`
- 局部变量、参数：camelCase
- 接口：`I` 前缀
- 异步方法：`Async` 后缀
- 枚举与枚举值：PascalCase；枚举值不使用匈牙利前缀

## 文件与内容命名

- C# 文件名为类名，例如 `MolinCode/Cards/MolinStrike.cs` 对应 `MolinStrike`。
- 图片文件名为类名，例如 `Molin/images/cards/MolinStrike.png`。
- 资源路径统一通过 `Entry.ResPath` 拼接，不写死 `res://Molin` 之外的根路径。
- 本地化 key 由 RitsuLib 自动生成，类名决定 key 的 ID 部分；不要手动缩短或改写双前缀。
- 中英文文件使用相同文件名，分别放在 `Molin/localization/zhs/` 与 `Molin/localization/eng/`。

## 编码与格式

- 文本文件使用 UTF-8，无 BOM。
- 换行符使用 LF，文件末尾保留换行。
- 缩进使用 4 个空格，不使用制表符。
- 行尾不保留多余空格。
- `C#` 代码遵循 `.editorconfig`；两者的规则冲突时以 `.editorconfig` 为准。

## 引用与依赖

- 游戏程序集从 `local.props` 的 `Sts2DataDir` 引用，不把本机路径写进仓库文件。
- RitsuLib 编译引用来自 `local.props` 的 `RitsuLibDir`；NuGet 包 `STS2.RitsuLib` 只用于本机部署与清单版本同步。
- 不新增第三方依赖，除非两人确认必要性、版本与部署方式。
- 使用游戏或 RitsuLib API 前先读现有同类代码或 XML 文档，不凭记忆猜枚举、常量与方法签名。

## 修改纪律

- 不直接改写 `Molin/` 下的图片与场景原始文件；需要替换时按资源清单流程处理。
- 本地化 JSON 可以按内容更新，但必须同时维护中英文文件与对应 key。
- 不使用 `sed` 等工具全局替换标识符。
- 不一次性重构全项目；跨模块或破坏性改动先开分支并说明影响范围。
- 不为无关文件做格式化、重命名或顺带修改。
- 提交前确认 `git diff` 只包含本次任务需要的文件。
