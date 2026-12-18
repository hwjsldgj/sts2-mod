# AI 指令

只约束 AI：流程/提交/交付见 `CONTRIBUTING.md`，命名见 `CONVENTIONS.md`，架构/路径见 `ARCHITECTURE.md`，API 见 `API_NOTES.md`。项目 `Molin`（项目原名 `Sts2Mod`）。

## 语言与终端

- 全过程用中文：对话、文档、注释、提交信息、构建报错与提示文案。
- 分支名用 ASCII 英文（GitHub 对非 ASCII 分支名会报 hidden characters 警告）。
- 只有标识符、API 名、文件路径、第三方原文保留英文。
- 中文在 IDE 里显示正常；终端乱码不是改用英文或断定编码坏的理由。
- 提交信息、PR 标题与正文不要写英文，不要写 `update`、`fix bug`。
- 跑命令用当前环境实际可用的 shell（`pwsh`、`powershell.exe` 或 `cmd.exe`）；非交互执行写成 `powershell -NoProfile -Command "<命令>"`，没有 `powershell` 时用 `pwsh -NoProfile -Command "<命令>"`。
- 会话 PATH 可能缺 `git` 等命令：先用 `Get-Command` / `Test-Path` 定位，再在当次命令里临时补 PATH；命令跑不起来时换 shell 或补 PATH 重试，不要改英文提示或提示词。
- 文档、命令、示例和路径引用中不要写本机绝对路径、盘符、用户名或只在本机成立的内容；`local.props` 是唯一允许保存本机路径的文件，且已被忽略、不入库。

## 开工

1. 运行 `git status --short --branch`，确认分支和工作区。
2. 按 `CONTRIBUTING.md` 判断分支：有风险的改动必须开分支、推送、走 PR，不允许直接改 `main`；低风险改动可直接在 `main` 上做。分支命令：`git checkout -b feat/<简短描述>`、`git checkout -b fix/<简短描述>`。
3. 只读完成任务所需文件；优先同类实现和相关 `git diff`，不整库通读。卡牌、遗物、能力、角色分别在 `MolinCode/Cards`、`MolinCode/Relics`、`MolinCode/Powers`、`MolinCode/Characters` 下找现有类。

## 执行

- 文件放置、命名、图片/本地化/场景路径按 `ARCHITECTURE.md` 和 `CONVENTIONS.md`；资源路径固定用 `Entry.ResPath`（`res://Molin`），本地化 key 由 RitsuLib 根据类名生成，不手改写短，中英文必须同时维护。
- 注册特性、基类、入口注册、版本与钩子细节按 `API_NOTES.md`；入口 `Entry.Initialize()` 中的 `EnsureGodotScriptsRegistered` 与 `RegisterModAssembly` 都必须保留。
- 不直接修改 `Molin/` 下的图片和场景原始文件；不修改 `Molin.csproj`、`Molin.json`、`local.props`、`.gitignore`、`.gitattributes`。
- 用户只要求改文档时，只改 Markdown 文档，不改代码、配置、资源或构建产物。
- 一次只做一个独立任务，不顺手重构、格式化或删除无关内容。

## API

- **不凭记忆、不猜测、不发明** RitsuLib / 游戏 API 的枚举值、常量、方法签名。
- 不确定时按顺序核实：读现有代码 → 查 `<用户目录>\.nuget\packages\sts2.ritsulib\0.6.3\lib\net9.0\*.xml` → 反射 `sts2.dll` → 问用户。
- 如果猜了，必须在输出里标注“未验证”，让用户核实后再提交。
- 编译目标固定为游戏 API `0.111.0` 与 RitsuLib `0.6.3`；版本不一致会直接失败，具体报错与 `Molin.json` 最低版本说明见 `API_NOTES.md`。
- `ValueProp`、`InitInternalData`、`IsPrimaryEnemy` / `IsSecondaryEnemy` 等语义按 `API_NOTES.md` 和 `sts2.xml`/反射结果处理；标为未验证的先实测，不要当成既定事实。

## 交付与验证

- 交付物、文档同步、提交类型与 PR 规则按 `CONTRIBUTING.md`；C# 改动必须运行 `dotnet build /p:RunPckExport=false`，输出包含“成功”后才能提交，失败不得提交。
- 改动已有卡牌、遗物、能力的行为或数值时，同步中英文文本与 `docs/features.md`；文本与代码口径必须一致。
- 提交前检查 `git status`、`git diff --stat`；只 `git add <具体文件>`；提交信息用 `类型：描述`（例：`功能：新增火焰斩卡牌`）。
- PR 标题用 `类型：描述`，正文用中文；推送用 `git push -u origin <当前分支名>`，不要用 `--force` 或 `--force-with-lease`。
- 回归记录只写实际执行过的测试；未执行的写“未测”。

## 输出格式

- 不要复述用户需求；不要写“好的”“明白了”“以下是”。
- 不要写“希望能帮到你”“如有问题请告诉我”。
- 不要写“总结”“注意事项”“下一步”。
- 回答精简：不输出完整文件内容（除非用户明确要求）；不解释代码做了什么；不复述规则；不输出过于烦杂的内容。

每次任务回复固定为：

```text
完成：
- <文件路径> — <一句话说明>

编译：成功 / 失败
提交：<commit hash> <提交信息>
分支：<分支名>
推送：<分支名> → origin

需要你做：
- <需要用户处理的事>
```

出错时只报：

```text
错误：<具体错误>
位置：<文件:行号>
原因：<一句话>
修复：<改了什么>
```

只改文档、不涉及编译或提交时，对应项如实写“未执行”或“未提交”，不要伪造结果。

## 禁止

- 删除他人内容、一次重构多个文件或全项目、全局替换标识符。
- 引用别的机器上的文件（例：游戏安装目录的 `sts2.xml`）不注明来源。
- 把日志、构建产物或临时文件提交到仓库。
