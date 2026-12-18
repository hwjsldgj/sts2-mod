# Molin

《杀戮尖塔2》模组，基于 RitsuLib。当前是模板工程：包含 Molin 角色、两张基础卡、一件遗物和一项能力；具体内容与实现状态见 `docs/features.md`。

## 技术栈

- C# 13 / .NET 9.0
- Godot 4.5.1（Mono 版）
- STS2 游戏 API 0.111.0
- RitsuLib 0.6.3
- 模组 ID：`Molin`

## 目录结构

- `Molin/` — Godot 资源目录，打包进 PCK
  - `images/` — 卡牌、角色、遗物、能力图片
  - `localization/` — 中英文文本
  - `scenes/` — 角色、能量表、商店、篝火场景
- `MolinCode/` — C# 源码
  - `Entry.cs` — Mod 入口、`ResPath`、`Logger`
  - `Cards/` — 卡牌
  - `Characters/` — 角色、卡池、遗物池、药水池
  - `Powers/` — 能力
  - `Relics/` — 遗物
- `docs/` — 功能、资源、决策与回归记录
- `Molin.csproj`、`Molin.sln` — 工程与解决方案
- `Molin.json` — 模组清单
- `project.godot`、`export_presets.cfg` — Godot 工程与导出配置
- `local.props.template` — 本机路径模板，复制为 `local.props` 后使用

## 文档

| 文件 | 职责 |
|---|---|
| `ARCHITECTURE.md` | 模块划分、初始化流程、资源与构建管线 |
| `API_NOTES.md` | RitsuLib 与游戏 API 速查、版本约束 |
| `CONVENTIONS.md` | 命名、编码、文件与资源约定 |
| `CONTRIBUTING.md` | 分支、PR、提交、交付物与验证流程 |
| `AGENTS.md` | AI 协作规则与输出约束 |
| `docs/features.md` | 当前玩法内容与实现状态 |
| `docs/assets.md` | 图片、文本、场景资源清单与状态 |
| `docs/decisions.md` | 已确认的工程与规则决策 |
| `docs/regression.md` | 实际测试结果与未覆盖项 |

## 构建

### 前置

1. 复制 `local.props.template` 为 `local.props`。
2. 填写 `Sts2Dir`（游戏根目录）和 `Sts2DataDir`（`sts2.dll` 所在目录）。
3. 填写 `RitsuLibDir`（本机 RitsuLib 安装目录，需包含 `RitsuLib.References.props`、`compat/`、`shared/`）。
4. 需要导出 PCK 时填写 `GodotExe`。
5. 可选填写 `RitsuLibDeployDir`，覆盖 RitsuLib 的本机部署目录。

`Molin.csproj` 不保存任何本机路径。游戏程序集从 `Sts2DataDir` 引用，RitsuLib 编译引用由 `RitsuLibDir/RitsuLib.References.props` 导入，NuGet 包 `STS2.RitsuLib` 只用于本机部署与 `Molin.json` 版本同步。

### 版本约束

- 编译目标为 `RitsuLibReferenceTarget=0.111.0`，对应 `RitsuLibDir/compat/0.111.0`。
- 两台机器必须使用同一版本的 `sts2.dll` 和同一份 RitsuLib。
- `Molin.json` 当前声明 `min_game_version` 为 `0.106.0`；发布前需要确认它与实际编译目标 `0.111.0` 的兼容范围一致。

### 命令

```powershell
# 编译并复制 DLL 与 Molin.json 到 $(Sts2Dir)/mods/Molin，不导出 PCK
dotnet build /p:RunPckExport=false

# 完整构建：编译、导出 PCK、复制到 mods 目录
dotnet build

# 只编译，不复制到游戏目录，不导出 PCK
dotnet build /p:RunPckExport=false /p:CopyModOnBuild=false
```

CI 目前只校验 JSON/XML 并执行 `dotnet restore`，不编译 C#；合并前必须在本机完成编译验证。

## 参考

- [本仓库](https://github.com/hwjsldgj/sts2-mod)
- [RitsuLib 仓库](https://github.com/BAKAOLC/STS2-RitsuLib)
- [RitsuLib 文档](https://github.com/GlitchedReme/SlayTheSpire2ModdingTutorials/tree/master/RitsuLib)

## 作者

- [YGG-sudo](https://github.com/YGG-sudo)
- [hwjsldgj](https://github.com/hwjsldgj)
