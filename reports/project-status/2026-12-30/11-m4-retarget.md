# LnD RY → M4 Retarget

- **状态**：沉睡（最后对话 11-14；最后脚本改动 12-15）
- **路径**：`E:\opencode\M4_Retarget`（独立于 LnD `parts_package` 的 M4 测试目录）
- **最近改动**：2026-12-15 `scripts\fix_cross_mesh_bone_names.py`。
- **当前方案**：Blender 4.2.5 + ARP Remap（旧 toyxyz 方案保留在 `archive`，仅参考）。
  - 正式输出：`arp\output\RY_B_MUI_Act_Other_CloseTouch_01A__M4_ARP_autoscale.blend`
  - 源动画：`input\RY_B_MUI_Act_Other_CloseTouch_01A_...json`（228 frames @30fps，body-only 317 tracks）
  - Root motion 在 M4 `b__ROOT_bind__`，`b__ROOT__` 保持静止；M4 目标 A-pose 未改
  - 已生成 1..228 的 M4 Action，72 个目标骨骼映射；RY 手指 3 段已映射，第 4 段忽略
  - 右脚 Foot/Toe 已在参考 A-pose 校准；左脚暂保持基础 bake
  - 上臂与躯干夹角已逐帧匹配（首帧左 142.1° / 右 133.8°）；夹紧修正只在 `b__L/R_UpperArm__` 加局部 Z 开口，每帧最多 12°

## 待办

- 镜像动作暂未处理。
- 脚底接触/滑移正式方案还需 IK（实验版在 `output\archive\`）；当前正式输出不做脚底接触/滑移平移；不要用全局最低点做 root，直接平移 Foot/Toe 会造成脚掌脚腕异常。

## 最近会话（点链接直接打开原会话）

- 暂无归到该项目的会话（传火未索引到 M4 会话）。

## 关键文档

- `README.md`
- `arp\README.md`
- `reports\foot_contact_experience.md`
