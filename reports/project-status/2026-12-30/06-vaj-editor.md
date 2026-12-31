# VAJ 编辑器（VajEditor）

- **状态**：搁置（4 天前动过）
- **路径**：`E:\opencode\vaj_editor`
- **最近动静**：2026-12-25 20:03 更新 `src\MainWindow.cs`、`src\ParamRules.cs`、`tests\TestRunner.cs`、`tests\ui_smoke.ps1`、`README.md`。
- **程序位置**：`E:\opencode\vaj_editor\VajEditor.exe`（WPF，.NET Framework 4.8，约 110 KB，免安装）。
- **功能**：可视化修改 VaM `.vaj`——材质贴图替换、平铺/偏移、参数/HSV 颜色/其它设置；保序 JSON；保存前 `.bak` 滚动备份 + 原子替换。
- **最近改动**：参数/HSV/平铺偏移/渲染队列的数值输入不再限制最小最大值；超范围照常写入，滑块自动扩展跟随当前值；步进与快捷按钮不截断；平铺允许负数。
- **验证**：`build.ps1` 通过，`VajEditor.exe` 已更新；核心测试 257 项全部通过；UI 冒烟测试通过（Gloss=12.5/-3.25、renderQueue=-500 等）。

## 待办

- 无明确待办。

## 最近会话（点链接直接打开原会话）

- [VAJ 编辑器](facetime://session?id=ses_d534676e6ffeQijrs1i45miUff) · 12-25 20:04 · 2 条
- [VAJ 编辑器修改](facetime://session?id=ses_d63a605fcffepzwXO1tNZsuH3J) · 12-22 16:20 · 23 条
- [Vaj 编辑器会话消失](facetime://session?id=ses_d534ec0faffeWwPAyUYzpGNyWF) · 12-25 18:24 · 4 条

## 关键文档

- `README.md`
- `tests\ui_smoke.ps1`
