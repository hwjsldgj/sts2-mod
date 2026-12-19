# Molin

《杀戮尖塔2》模组，基于 RitsuLib。当前是模板工程：包含 Molin 角色、两张基础卡、一件遗物和一项能力；具体内容与实现状态见 `docs/features.md`。

## 技术栈

- C# 13 / .NET 9.0
- Godot 4.5.1（Mono 版）
- STS2 游戏 API 0.111.0
- RitsuLib 0.6.3
- 模组 ID：`Molin`

版本兼容范围见 `API_NOTES.md`。

## 目录

- `Molin/` — Godot 资源：图片、中英文文本、场景
- `MolinCode/` — C# 源码：入口、卡牌、角色与卡池、能力、遗物
- `docs/` — 功能、资源、决策与回归记录
- `Molin.csproj`、`Molin.sln`、`Molin.json` — 工程、解决方案与模组清单
- `project.godot`、`export_presets.cfg` — Godot 工程与导出配置
- `local.props.template` — 本机路径模板，复制为 `local.props` 后使用

模块划分与构建管线见 `ARCHITECTURE.md`。

## 构建

### 前置

1. 复制 `local.props.template` 为 `local.props`。
2. 填写 `Sts2Dir`（游戏根目录）和 `Sts2DataDir`（`sts2.dll` 所在目录）。
3. 填写 `RitsuLibDir`（本机 RitsuLib 安装目录，需包含 `RitsuLib.References.props`、`compat/`、`shared/`）。
4. 需要导出 PCK 时填写 `GodotExe`。
5. 可选填写 `RitsuLibDeployDir`，覆盖 RitsuLib 的本机部署目录。

`Sts2Dir`/`Sts2DataDir` 是必填项；仓库不提供默认 Steam 路径，未设置时构建会直接失败。本机路径只放在被忽略的 `local.props`。

### 命令

```powershell
# 编译并复制 DLL 与 Molin.json 到 $(Sts2Dir)/mods/Molin，不导出 PCK
dotnet build /p:RunPckExport=false

# 完整构建：编译、导出 PCK、复制到 mods 目录
dotnet build

# 只编译，不复制到游戏目录，不导出 PCK
dotnet build /p:RunPckExport=false /p:CopyModOnBuild=false
```

## 文档

| 文件 | 职责 |
|---|---|
| `ARCHITECTURE.md` | 模块划分、初始化流程、资源与构建管线 |
| `API_NOTES.md` | RitsuLib 与游戏 API 速查、版本约束 |
| `CONVENTIONS.md` | 命名、编码与文件约定 |
| `CONTRIBUTING.md` | 分支、PR、提交、交付物与验证流程 |
| `AGENTS.md` | AI 协作规则与输出约束 |
| `docs/features.md` | 当前玩法内容与实现状态 |
| `docs/assets.md` | 图片、文本、场景资源清单与状态 |
| `docs/decisions.md` | 已确认的工程与规则决策 |
| `docs/regression.md` | 实际测试结果与未覆盖项 |

## 参考

- [本仓库](https://github.com/hwjsldgj/sts2-mod)
- [RitsuLib 仓库](https://github.com/BAKAOLC/STS2-RitsuLib)
- [RitsuLib 文档](https://github.com/GlitchedReme/SlayTheSpire2ModdingTutorials/tree/master/RitsuLib)

## 作者

- [YGG-sudo](https://github.com/YGG-sudo)
- [hwjsldgj](https://github.com/hwjsldgj)
