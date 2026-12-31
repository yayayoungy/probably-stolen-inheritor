# UnityNormalFix（法线图还原工具）

- **状态**：搁置（3 天前动过）
- **路径**：`E:\opencode\tools\unity_normal_fix`
- **最近动静**：2026-12-26 17:54 更新 `README.md`、`MainForm.cs`、`Program.cs`、`NormalMapCore.cs`，并重新发布 `publish\win-x64\UnityNormalFix.exe`。
- **功能**：把 AssetStudio 导出的 Unity DXT5nm / BC5 / AG 打包法线 PNG 还原为标准切线空间 RGB 法线图（Y+）；批量、三栏预览（原图 / 还原后 / 打光预览）、原位替换、先备份到 `normal bak\`。
- **最近改动**：新增三个并列勾选框——仅法线命名（默认）、`_m / _mr`、处理 `_r`（恢复灰度，取 G 通道）；以及「或后缀」自定义输入。三个都不勾 = 扫全部 PNG。
- **状态**：改好并已发布，exe 位于 `publish\win-x64\UnityNormalFix.exe`（自包含 win-x64）。

## 待办

- 无明确待办。

## 最近会话（点链接直接打开原会话）

- [评估 Unity 法线图修复独立程序](facetime://session?id=ses_d4ef88120ffelBbFMAzSkARWm4) · 12-26 17:54 · 37 条

## 关键文档

- `README.md`
- `publish\win-x64\README.md`
