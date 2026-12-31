# OpenCode 语音助手（voice-bridge）

- **状态**：已部署运行（最近对话 12-22）
- **路径**：`E:\opencode\voice-bridge`
- **最近动静**：12-22 更新 README；12-27 `data\state.json` 有写入；服务由启动项 + 计划任务 `OpenCodeVoiceBridgeWatchdog`（每 5 分钟）常驻拉起。
- **已完成**：iPhone 本地语音网页（HTTPS/PIN），faster-whisper 本机转写 → 可编辑草稿 → 发送到本机 OpenCode 后台（`127.0.0.1:28894`）；项目/会话切换面板、授权卡片、看门狗、开机自启。
- **最近解决的问题**：iPhone Wi-Fi 的「配置代理」被设为手动导致请求发往旧代理，改为关闭后恢复；证书已下载，需确认 iPhone 已信任本地 CA。

## 待办

- 无明确待办（README 无 TODO 章节）。

## 最近会话（点链接直接打开原会话）

- [iPhone 语音输入本地网页服务](facetime://session?id=ses_d7365fb8dffeexv7LJz0DSkSCv) · 12-21 11:08 · 30 条

## 关键文档

- `README.md`
- `docs\verification.md`
- `docs\plan.md`
- 环境：`E:\opencode\voice-bridge\.venv`（Blender 4.2.5 Python 3.11）
