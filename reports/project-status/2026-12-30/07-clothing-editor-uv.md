# ClothingEditorUV（VaM 插件）

- **状态**：搁置（4 天前动过）
- **版本**：v19（`opencode.ClothingEditorUV.19.var`，1,426,224 字节）
- **路径**：`E:\opencode\ClothingEditorUV`（已装到 `E:\Virt_A_Mate_vamcn0929\AddonPackages\opencode.ClothingEditorUV.19.var`）
- **最近动静**：2026-12-25 20:04 更新 README；项目总结已追加到 `E:\opencode\LnD\agent.md` 末尾。
- **功能**：基于 `Regguise.ClothingEditor.10.var` 的独立改版（原版未改动可共存）：
  - **Linked UV**：按 `DAZMesh.UVTriangles` 做 UV 孤岛选择。
  - **Current Wrapped**：从 `_wrapCalls.ActiveGuideWrapStore` / `ActiveWrapExStore` / `_skinWrap.wrapStore` 读取当前实际选中。
  - **Clear Sel. Wrap**：只清当前选中顶点的 guide wrap 数据，不碰原生 `_skinWrap.wrapStore`。
  - **Clear All Wrap Data**：清全部 guide wrap/wrap 数据（下次手动 Save 时移除对应 vab section）。
- **日志**：`[ClothingEditorUV] Current Wrapped selection: N vertices (source=guideWrap(live))`

## 待办

- 无明确待办。

## 最近会话（点链接直接打开原会话）

- [ClothingEditor 按UV孤岛选取功能优化](facetime://session?id=ses_e162fd63effeeDynKl5d5CszuC) · 12-25 20:08 · 72 条

## 关键文档

- `README.md`
- `E:\opencode\LnD\agent.md` 末尾「VaM ClothingEditorUV 插件」章节
