# Blender → Daz → VaM 流水线

- **状态**：搁置（3 天前动过）
- **版本**：v1.3
- **路径**：`E:\opencode\daz_fbx_pipeline`
- **最近动静**：2026-12-26 16:28 更新 `README.md`、`daz_pipeline\vam_package.py`、`tests\test_vam_package.py`。
- **功能**：Blender 4.2.5 当前选中 mesh 按 `vam.py` 预设导出 FBX → 自动启动 Daz Studio 6 静默导入并保存 DUF → 在 VaM 服装目录创建同名文件夹并查漏补缺同步材质贴图（含 `_N` 法线图、`_A` alpha 图）。
- **最近改动**：法线图与所有贴图不再从备份文件夹取——路径任意一段含 `bak`、`backup`、`old`、`prev`、`备份`、`副本` 会被跳过；根目录贴图优先；只有备份文件夹有 `_N` 时按缺失处理（跳过，不拿旧图）；基础贴图缺源报错并注明「备份路径，已忽略」。79 个单元测试全部通过。
- **入口**：`run.cmd run` / `/todaz`（`C:\Users\terry\.config\opencode\commands\todaz.md`）。

## 待办

- 无明确待办。

## 最近会话（点链接直接打开原会话）

- [Blender 导出 FBX 并导入 Daz Studio](facetime://session?id=ses_d69ca2ba5ffeQl1bCfZgFh7y79) · 12-26 16:29 · 98 条

## 关键文档

- `README.md`
- `docs\naming-spec.md`
