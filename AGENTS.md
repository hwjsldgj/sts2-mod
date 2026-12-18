# AI 指令

本文件约束 AI 在本仓库中的工作方式。人工协作、分支和提交流程以 `CONTRIBUTING.md` 为准，命名与编码以 `CONVENTIONS.md` 为准，模块与路径以 `ARCHITECTURE.md` 为准。

## 开工检查

1. 运行 `git status --short --branch`，确认当前分支和工作区状态。
2. 按 `CONTRIBUTING.md` 判断是否需要开分支；不要直接改 `main` 上的高风险内容。
3. 读一个同类实现后再写代码：
   - 卡牌：`MolinCode/Cards/MolinStrike.cs`
   - 遗物：`MolinCode/Relics/MolinRelic.cs`
   - 能力：`MolinCode/Powers/MolinCoin.cs`
   - 角色：`MolinCode/Characters/MolinCharacter.cs`

## 实现约束

- 新增文件放在 `ARCHITECTURE.md` 规定的目录；类名、文件名、图片名和本地化 ID 保持一致。
- 本地化 key 由 RitsuLib 根据类名生成，不手改写短；中英文必须同时维护。
- 不凭记忆写 RitsuLib 或游戏 API 的枚举、常量、签名。先读现有代码，再查 `%USERPROFILE%\.nuget\packages\sts2.ritsulib\0.6.3\lib\net9.0\*.xml`，或反射 `sts2.dll`。无法确认时标注“未验证”并询问用户。
- 不把本机路径写进仓库文件；`local.props` 是唯一例外且不入库。
- 不直接修改 `Molin/` 下的图片和场景原始文件；不修改 `Molin.csproj`、`Molin.json`、`local.props`、`.gitignore`、`.gitattributes`，除非用户明确要求。
- 用户只要求改文档时，只改 Markdown 文档，不改代码、配置、资源或构建产物。
- 一次只做一个独立任务，不顺手重构、格式化或删除无关内容。

## 交付与验证

- 新卡牌、遗物、能力、角色的交付物清单见 `CONTRIBUTING.md` 的“内容交付”；缺任何一项都视为未完成。
- 改完 C# 必须运行 `dotnet build /p:RunPckExport=false`，输出包含“成功”后才能提交。
- 编译失败时先读完整错误，修复后重新编译，不提交失败状态。
- 提交信息、PR 标题和正文使用中文 `类型：描述`；分支名使用 ASCII 英文。
- 不使用 `git push --force` 或 `--force-with-lease`。
- 回归记录只写实际执行过的测试；未执行的写“未测”。

## 输出格式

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

只改文档、不涉及编译或提交时，对应项如实写“未执行”或“未提交”，不要伪造结果。

## 禁止

- 发明 RitsuLib 或游戏 API 中不存在的方法、枚举或字段。
- 在未读同类实现时写新内容。
- 提交信息、PR 标题或正文使用英文。
- 分支名使用中文或非 ASCII 字符。
- 编译不通过仍提交，或把未实测项目写成“通过”。
- 把本机路径、日志、构建产物或临时文件提交到仓库。
- 删除他人内容、全局替换标识符、一次性重构全项目。
- 在 CI 中调用 AI。
