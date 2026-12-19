# 架构说明

## 分层

- `Molin/` — Godot 资源：图片、中英文文本、场景，最终打包进 PCK
- `MolinCode/` — C# 源码：入口、卡牌、角色与卡池、能力、遗物
- `Molin.json` — 模组清单，`id` 必须与 `Entry.ModId`、资源目录名一致
- `Molin.csproj` — 引用校验、内容复制与 PCK 导出

## 初始化与注册

1. 游戏加载程序集后调用 `Entry.Initialize()`。
2. `RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger)` 注册 Godot C# 脚本类型，使 PCK 中的脚本能被引擎找到。
3. `ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly)` 扫描程序集，读取自动注册特性。
4. 卡牌、遗物、能力、角色通过对应 `[Register*]` 特性注册；初始卡与初始遗物通过 `[RegisterCharacterStarterCard]`、`[RegisterCharacterStarterRelic]` 追加到角色。

自动注册依赖第 2、3 步同时存在；只注册 Godot 脚本或只扫描程序集都不会得到完整内容。

## 内容模型

- 卡牌、遗物、能力、角色四类内容分别继承 `API_NOTES.md` 中的基类。
- 角色由卡池、遗物池、药水池组合而成；具体泛型与特性见 `API_NOTES.md`。
- 当前内容清单见 `docs/features.md`。

## 资源路径

- 所有资源通过 `Entry.ResPath` 访问，值为 `res://Molin`。
- `res://` 后的目录名必须与 `Molin.json` 的 `id` 一致。
- `Molin/` 下的图片与场景是原始资源，不由 C# 代码生成或覆盖；命名规则见 `CONVENTIONS.md`。

## 构建与打包管线

1. `Molin.csproj` 导入可选的 `local.props`，读取本机游戏目录与 RitsuLib 目录。
2. `ValidateSts2GameInstall` 检查 `Sts2DataDir` 下是否存在 `sts2.dll`。
3. `ValidateRitsuLibReferences` 检查 `RitsuLibDir` 与 `RitsuLib.References.props`。
4. 编译引用 `sts2.dll`、`0Harmony.dll`、`Steamworks.NET.dll`，并通过 `Krafs.Publicizer` 公开 `sts2` 的成员。
5. `SyncManifestDependencies` 将 `Molin.json` 中的 `STS2-RitsuLib` 版本同步为 NuGet 包版本。
6. `CopyMod` 在构建后将 DLL 与 `Molin.json` 复制到 `$(Sts2Dir)/mods/Molin`；可用 `CopyModOnBuild=false` 关闭。
7. `ExportPCK` 在 `RunPckExport=true` 时调用 Godot，以 `Windows Desktop` 预设导出 `Molin.pck`；可用 `RunPckExport=false` 跳过。

PCK 与 DLL/清单分开部署：PCK 包含 `Molin/` 资源，DLL 与 `Molin.json` 由 `CopyMod` 复制到 mods 目录。

## 依赖方向

`MolinCode/` 没有强制分层，但按以下方向组织，避免循环依赖：

- `Cards/`、`Relics/` 可以依赖 `Characters/` 中的卡池、遗物池与角色。
- 所有模块可以依赖 `Entry.cs` 的 `ResPath`、`Logger` 与 `ModId`。
- `Powers/` 只依赖游戏 API 与 RitsuLib，不反向依赖卡牌或角色。

## 关键约束

- 自动注册只扫描当前程序集；新增内容类必须放在 `MolinCode/` 并由入口所在程序集编译。
- 构建产物与资源必须同时更新：改类名、图片名或本地化 key 时，代码、资源与文本要同步。
- 具体 API、版本与注册细节以 `API_NOTES.md` 为准。
