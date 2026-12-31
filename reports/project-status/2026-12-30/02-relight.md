# 传火 · 项目接力台（relight）

- **状态**：今天动过（活跃）
- **版本**：1.0.0
- **路径**：`E:\opencode\relight`
- **最近动静**：2026-12-30 11:13 更新 `app\workspace.py`、`web\app.js`、`README.md`、`docs\verification.md`；后台服务正在运行：`http://127.0.0.1:8765/`（`data\runtime.json`，pid 19268）。
- **功能**：案头（项目卡片 + 状态）、接力卡（六段）、接续项目开新会话、回声检索、足迹、交班备注、文档抽屉、手机宽度适配。
- **数据来源**：扫描 `E:\opencode` 下项目 Markdown；只读本机 OpenCode 数据库 `~/.local/share/opencode/opencode.db`；只监听 `127.0.0.1`。
- **验收记录**（docs/verification.md，2026-12-29）：后端 28 项测试通过；浏览器端到端 59/59 项通过；真实工作区只读冒烟发现 10 个项目。

## 待办

- 无明确 TODO。已知小事见 `docs\verification.md` 第 5 节与 `README.md`「已知边界与维护提示」：
  - 抽取规则对没有明确状态章节的项目会留白提示，不猜测。
  - OpenCode 数据库被桌面端写入时读取偶发锁定，会沿用上次快照。
  - 首次点「开新会话并发送」会真实调用 OpenCode 并开始 AI 回复（产品行为）。

## 最近会话（点链接直接打开原会话）

- 传火自己的会话没有归到项目卡（relight 案头不列自己）；可在 OpenCode 侧栏按标题「传火」搜。

## 关键文档

- `README.md`
- `docs\verification.md`
- `data\config.json`（roots = `E:\opencode`）
