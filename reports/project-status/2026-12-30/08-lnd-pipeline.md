# LnD 角色管线（Love and Deepspace）

- **状态**：搁置（4 天前动过）
- **版本**：v7.3
- **路径**：`E:\opencode`（`agent.md`、`out\parts_package`、`StudioDev`、`M4_Retarget`、`test`、`tmp`）
- **最近动静**：2026-12-25 20:08 更新 `E:\opencode\LnD\agent.md`；最近一次会话在查 `FY004S_Card_HD` 的服装引用材质/贴图（`Assets/Build/Art/Character/Prefabs/Cloth/FY004S_Card_HD.prefab`，bundle `49\12\2a38d75204a8e4955bbb914f5497.ab`，7 个 SkinnedMeshRenderer）。
- **当前成果**：
  - FY：`out\110\FY005C_STUDIO_HD_Complete_Morph.fbx`、`FY005C_STUDIO_HD_Complete_ClothBody.blend`；独立目录 `out\parts_package\FY`。
  - RY：`RY013C_STUDIO_HD_Complete_v3.blend`、`RY013C_STUDIO_HD_Complete_NoHair.blend` / `.fbx`、带头发的 `..._Hair.blend`；独立目录 `out\parts_package\RY`。
  - 插件 `lnd_animation_importer` 1.2.10（新 ST profile）。
  - 环境：Blender 4.2.5 LTS；游戏资源 `D:\com.papegames.lysk.cn\base 20261106`（近期会话用 `base 261216`）。

## 待办 / 留意（来自 agent.md 与最近会话）

- `BODY_SCALAR_APPLY = False`：已临时关闭 body shape key 自动应用。
- 原因：FY/RBFData 的字符串顺序不是简单 Collider/Arm/Body 三元组线性排列；按 raw string order 建 map 会导致 shoulder / left chest 撕裂。
- 这些文件只能用于映射调试，不要作为最终结果。
- 进一步解析确认：RBFData 是「输入骨骼姿态 → 目标 shape weights」的 RBF 映射；body clip 的 scalar 不是可以直接当成 shape key 权重使用的数据。

## 最近会话（点链接直接打开原会话）

- [从游戏AB包提取动作文件并导入Blender](facetime://session?id=ses_e46d5e26cffel4iOP6Tm6lS6gy) · 12-23 21:36 · 398 条
- [恢复误删的 FY004S_C02_C04 服装文件](facetime://session?id=ses_d6460549affe86wq73CAEQOqv9) · 12-22 11:11 · 2 条

## 关键文档

- `E:\opencode\LnD\agent.md`（完整规则/陷阱/当前状态）
- `E:\opencode\LnD\out\parts_package\FY\README.md`
- `E:\opencode\LnD\out\parts_package\RY\README.md`
