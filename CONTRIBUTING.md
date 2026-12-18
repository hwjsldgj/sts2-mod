# 协作流程

## 角色

- hwjsldgj：方向、需求、规范、文档、仓库管理、AI 原型
- YGG-sudo：主要代码实现

## 分支与合并

- `main`：稳定分支，合并前必须可编译
- `feat/<简短描述>`：功能分支
- `fix/<简短描述>`：修复分支

日常流程：

1. 从最新 `main` 开分支。
2. 完成一个独立任务并本地编译。
3. 推送分支，在 GitHub 开 PR；标题用中文 `类型：描述`，正文写中文。
4. 合并后删除分支。

风险分级：

- 有风险的改动必须开分支并走 PR：构建与工程文件、`Molin.json`、依赖、跨模块重构、影响编译或发布的内容。
- 低风险改动可以直接在 `main` 上做：单篇文档、单张卡牌、单个遗物；推送前先 `git pull`。
- 两人不同时修改同一文件；大改动先对齐范围。

不要使用 `git push --force` 或 `--force-with-lease`。

## 提交信息

格式为 `类型：描述`，描述用中文：

| 类型 | 用途 |
|---|---|
| `功能：` | 新增内容或行为 |
| `修复：` | 修复问题 |
| `重构：` | 不改变行为的代码调整 |
| `文档：` | 文档变更 |
| `杂项：` | 构建、配置、杂务 |
| `合并：` | 合并分支 |
| `流水线：` | CI 配置 |
| `测试：` | 测试相关 |
| `格式：` | 纯格式调整 |

一次提交应只包含一个独立完整任务；不要提交只改注释、只写 C# 没写本地化、编译不通过或夹带无关文件的改动。

## 内容交付

新增卡牌必须完成：

1. `MolinCode/Cards/<类名>.cs`
2. `Molin/localization/zhs/cards.json`
3. `Molin/localization/eng/cards.json`
4. `docs/features.md` 的卡牌表
5. `docs/assets.md` 的卡牌图片段
6. 告知用户准备 `Molin/images/cards/<类名>.png`

新增遗物必须完成：

1. `MolinCode/Relics/<类名>.cs`
2. `Molin/localization/zhs/relics.json`
3. `Molin/localization/eng/relics.json`
4. `docs/features.md` 的遗物表
5. `docs/assets.md` 的遗物图片段
6. 告知用户准备 `Molin/images/relics/<类名>.png`

新增能力必须完成：

1. `MolinCode/Powers/<类名>.cs`
2. `Molin/localization/zhs/powers.json`
3. `Molin/localization/eng/powers.json`
4. `docs/features.md` 的能力表
5. `docs/assets.md` 的能力图片段与本地化文件段
6. 告知用户准备 `Molin/images/powers/<类名>.png`

新增角色或卡池时同步更新 `docs/features.md`、`docs/assets.md`、`ARCHITECTURE.md` 与 `README.md` 中受影响的目录或结构说明。

## 文档同步

| 改动 | 必须更新 |
|---|---|
| 新增卡牌、遗物、能力、角色 | `docs/features.md` 对应表 |
| 新增或替换图片 | `docs/assets.md` 图片段 |
| 新增本地化文件 | `docs/assets.md` 本地化文件段 |
| 改动目录结构 | `ARCHITECTURE.md`、`README.md`、`CONVENTIONS.md` |
| 改动构建方式 | `README.md`、`ARCHITECTURE.md` |
| 改动 API 用法 | `API_NOTES.md` |
| 需要留痕的决策 | `docs/decisions.md` |
| 完成一次回归验证 | `docs/regression.md` |

文档只追加或更新与改动直接相关的条目，不重写整篇，不记录未执行的测试。

## 验证

每次改完 C# 代码，必须运行：

```powershell
dotnet build /p:RunPckExport=false
```

输出必须包含“成功”，否则不能提交。CI 目前只执行 `dotnet restore`、JSON 校验和 csproj XML 校验，不编译 C#，因此合并前的本地编译是必要检查。

## 协作约定

- 每天开工前 `git pull`，推送前再确认一次。
- 涉及游戏核心行为、破坏性变更、跨模块重构时，提交者必须理解并人工复核。
- AI 生成的内容由提交者负责；CI 不调用 AI。
- 发现文档与实现不一致时，先确认代码实际行为，再改文档；不要用文档描述未实现的功能。
