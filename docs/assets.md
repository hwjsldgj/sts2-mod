# 资源清单

只列当前仓库中实际存在的资源及其状态。`.png.import` 是 Godot 生成的导入元数据，随 PNG 一起跟踪，不单独维护。

## 图片

### 卡牌

| 文件 | 用途 | 状态 |
|---|---|---|
| `Molin/images/cards/MolinStrike.png` | 模板打击卡图 | 占位，待替换 |
| `Molin/images/cards/MolinDefend.png` | 模板防御卡图 | 占位，待替换 |

### 遗物

| 文件 | 用途 | 状态 |
|---|---|---|
| `Molin/images/relics/MolinRelic.png` | 模板遗物图标 | 已使用，占位图待替换 |

### 角色

| 文件 | 用途 | 状态 |
|---|---|---|
| `Molin/images/characters/Molin_character_icon.png` | 角色图标 | 已使用 |
| `Molin/images/characters/Molin_character_icon_outline.png` | 角色图标轮廓 | 已使用 |
| `Molin/images/characters/Molin_character_select.png` | 选人立绘 | 已使用 |
| `Molin/images/characters/Molin_character_select_locked.png` | 选人立绘（锁定） | 已使用 |
| `Molin/images/characters/Molin_energy_orb_layer_1.png` | 能量球图层 1 | 已使用 |
| `Molin/images/characters/Molin_energy_orb_layer_2.png` | 能量球图层 2 | 已使用 |
| `Molin/images/characters/Molin_energy_orb_layer_3.png` | 能量球图层 3 | 已使用 |
| `Molin/images/characters/Molin_energy_orb_layer_4.png` | 能量球图层 4 | 已使用 |
| `Molin/images/characters/Molin_energy_orb_layer_5.png` | 能量球图层 5 | 已使用 |
| `Molin/images/characters/Molin_map_marker.png` | 地图角色标记 | 已使用 |
| `Molin/images/characters/energy_big.png` | 大能量图标 | 已使用 |
| `Molin/images/characters/energy_text.png` | 文本能量图标 | 已使用 |

### 能力

| 文件 | 用途 | 状态 |
|---|---|---|
| `Molin/images/powers/MolinCoin.png` | 硬币能力图标 | 已使用 |

### 牌堆

当前没有牌堆图片资源。

### 待补充图片

| 文件 | 用途 |
|---|---|
| `Molin/images/powers/MolinBulletStrength.png` | 子弹（强度）图标 |
| `Molin/images/powers/MolinBulletStacks.png` | 子弹（层数）图标 |
| `Molin/images/powers/MolinSynergyPower.png` | 相得益彰图标 |
| `Molin/images/piles/MolinArmory.png` | 武器库牌堆图标 |

## 音频

当前没有音频资源。

## 本地化文件

| 文件 | 内容 | 状态 |
|---|---|---|
| `Molin/localization/eng/ancients.json` | 英文：远古对话 | 已存在 |
| `Molin/localization/eng/cards.json` | 英文：卡牌文本 | 已存在，覆盖当前卡牌 |
| `Molin/localization/eng/characters.json` | 英文：角色文本 | 已存在 |
| `Molin/localization/eng/powers.json` | 英文：能力文本 | 已存在，覆盖当前能力 |
| `Molin/localization/eng/relics.json` | 英文：遗物文本 | 已存在，覆盖当前遗物 |
| `Molin/localization/eng/static_hover_tips.json` | 英文：牌堆与通用悬浮提示 | 已存在 |
| `Molin/localization/zhs/ancients.json` | 中文：远古对话 | 已存在 |
| `Molin/localization/zhs/cards.json` | 中文：卡牌文本 | 已存在，覆盖当前卡牌 |
| `Molin/localization/zhs/characters.json` | 中文：角色文本 | 已存在 |
| `Molin/localization/zhs/powers.json` | 中文：能力文本 | 已存在，覆盖当前能力 |
| `Molin/localization/zhs/relics.json` | 中文：遗物文本 | 已存在，覆盖当前遗物 |
| `Molin/localization/zhs/static_hover_tips.json` | 中文：牌堆与通用悬浮提示 | 已存在 |

## 场景

| 文件 | 用途 | 状态 |
|---|---|---|
| `Molin/scenes/characters/Molin_character.tscn` | 角色战斗立绘 | 已使用 |
| `Molin/scenes/characters/Molin_character_select_bg.tscn` | 选人背景 | 已使用 |
| `Molin/scenes/characters/Molin_energy_counter.tscn` | 能量表 | 已使用 |
| `Molin/scenes/characters/Molin_merchant.tscn` | 商店立绘 | 已使用 |
| `Molin/scenes/characters/Molin_rest_site.tscn` | 篝火立绘 | 已使用 |

## 更新规则

- 新增或替换图片后，更新本文件的图片段与状态。
- 新增本地化语言或文件后，更新本文件的本地化文件段。
- 文件命名与目录规则见 `CONVENTIONS.md`；原始资源约束见 `ARCHITECTURE.md`。
