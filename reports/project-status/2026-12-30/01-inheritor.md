# 继承者 Inheritor（Deep Space Pawnshop: Inheritor's Pack）

- **状态**：手头（最近活跃）
- **版本**：v1.2.0
- **路径**：`E:\opencode\ps-deepspace-pawnshop`
- **最近动静**：2026-12-29 21:26 复核通过——v1.2.0 已更新到 Steam 创意工坊同一公开物品（ID `3865524584`，标题「继承者 Inheritor」，`visibility=0` 公开，`result=1`，`file_size=757375` 字节）；发布目录 `E:\opencode\ps-deepspace-pawnshop-release` 同步更新。
- **本地安装**：游戏目录 `Mods\DeepSpacePawnshopInheritance\` 已为 v1.2.0（DLL 65024 字节，SHA-256 `3A4B1FB6…`；扫描器 `Refused=False / 171 方法 / 0 发现`）。
- **实机测试**：T1、T2、T3、T4 的 0 与 197 边界、T5、T6、T8 场景 1/2、礼盒落点、读档开盒、超科技储藏区放包均已通过。

## 待办（未测 / 暂记）

- T4 平均 -200 / 50% 与取整边界。
- T7 其他 Mod 新增阵营/provider 兼容。
- T8 场景 3 来源无包/空包 404 便签。
- 四处全满进 `pending_wrapped_gifts` 并在腾空后自动补放。
- 拆盒单件 `pending_loose_items` 兜底。
- 礼盒落垃圾桶分支。
- 空包新开局乱流分支。
- 设置窗口早期偶发 NRE 保护。

## 其他

- **清理测试痕迹（可选，用户决定）**：测试存档、`ModData\deepspace_pawnshop_inheritance\` 快照、`backup\` 下备份。
- **多语言**：2026-12-29 用户明确不用再处理；只保留 `Localization/zh.csv` / `en.csv`（各 27 键），其他语言回退英文。
- **后续更新流程**：改代码/版本/文档 → `install.ps1` + 扫描器自检 → 更新 release 与 `workshop` → 重新打包 zip → 改 `workshop.vdf` 的 `changenote`（描述需 ≤7859 字节）→ `C:\steamcmd\steamcmd.exe +login bluemiyaki +workshop_build_item <workshop.vdf路径> +quit`（**不要**把 `publishedfileid` 改回 0）→ Steam API 复核。
- 改 Mod 仍遵守：不要自己启动 `Probably Stolen.exe`，只构建 + 扫描器自检，再通知用户实机验证并读日志。

## 最近会话（点链接直接打开原会话）

- [Probably Stolen 跨存档继承小腰包 mod](facetime://session?id=ses_d497b7814ffdzD3s3vjhAgOzq2) · 12-29 13:06 · 320 条
- [传火接力 · 继承者](facetime://session?id=ses_d3f57b995ffe3Wx05b0sRFAGr8) · 12-29 22:06 · 136 条
- [如何启动 Agent Team](facetime://session?id=ses_d3b185401ffdbU57IR135RmO2R) · 12-30 11:15 · 9 条
- [Skill 是否被入侵自查](facetime://session?id=ses_d3b5e93d9ffdsTa0FhCuzBDKN0) · 12-30 11:54 · 37 条（当前会话）

## 关键文档

- `TODO.zh-CN.md` / `TODO.en.md`
- `TESTING.zh-CN.md`（第 8 节）
- `PROJECT_SUMMARY.zh-CN.md`
- `PUBLISH.zh-CN.md` / `PUBLISH.en.md`
