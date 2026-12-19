# 命名与编码规范

## C# 命名

- 类、方法、属性、常量：PascalCase
- 私有字段：`_camelCase`
- 局部变量、参数：camelCase
- 接口：`I` 前缀
- 异步方法：`Async` 后缀；框架重写方法保持基类签名，不受此规则约束
- 枚举与枚举值：PascalCase；枚举值不使用匈牙利前缀

## 文件与内容命名

- C# 文件名为类名，例如 `MolinCode/Cards/MolinStrike.cs` 对应 `MolinStrike`。
- 卡牌、遗物、能力图片文件名为类名，例如 `Molin/images/cards/MolinStrike.png`；角色图标、立绘和能量球使用现有 `Molin_character_*`、`Molin_energy_*` 前缀，清单见 `docs/assets.md`。
- 本地化 key 由 RitsuLib 自动生成，类名决定 key 的 ID 部分；不要手动缩短或改写双前缀。
- 中英文文件使用相同文件名，分别放在 `Molin/localization/zhs/` 与 `Molin/localization/eng/`；内容变更时同时维护中英文。
- 文件放置与目录职责见 `ARCHITECTURE.md`；资源清单见 `docs/assets.md`。

## 本地化文本风格

- 文本里引用能力名一律不加括号，写「子弹层数」「子弹强度」，不写「子弹（层数）」。
- 「层数」「强度」这类词连它后面的数值一起标蓝，例如「获得子弹[blue]层数 {Stacks:diff()}[/blue]」。

## 编码与格式

- 文本文件使用 UTF-8，无 BOM。
- 换行符使用 LF，文件末尾保留换行。
- 缩进使用 4 个空格，不使用制表符。
- 行尾不保留多余空格；Markdown 硬换行由 `.editorconfig` 的 `*.md` 例外处理。
- C# 代码遵循 `.editorconfig`；规则冲突时以 `.editorconfig` 为准。

## 依赖

- 新增第三方依赖需两人确认必要性、版本与部署方式。
