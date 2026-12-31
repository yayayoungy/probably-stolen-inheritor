# VaM 插件仓库（vam_plugins）

- **状态**：搁置（最近对话 12-19，文件最后 11-16）
- **路径**：`E:\opencode\vam_plugins`
- **内容**：`ReClothInterCollision`（源码 + DLL）、`ReClothInterCollisionDll`、成品 `opencode.ReClothInterCollision.3.var`、`opencode.ClothingHideSkinNV.1.var`、`bill_prime.ClothingHideSkin.3.var`。
- **最近一次结论（12-19，ReCloth 1.3.0 蒙皮权重）**：
  - 插件本身对「一个顶点受几根骨骼影响」没有限制（不是 Unity 那种最多 4 根）。
  - 限制来自官方 Blender 导出脚本的默认值；另外还有「在 Blender 看着对、到 VaM 不一样」的常见点。
  - 权重文件是稀疏记录（`vertexIdx + boneIdx + mapId + weight`），加载后展平进 batched weight buffer。

## 待办

- 无明确待办。

## 最近会话（点链接直接打开原会话）

- [recloth 1.3.0 蒙皮权重限制](facetime://session?id=ses_d72f811feffe4p32X2bzoSmmu6) · 12-19 14:48 · 2 条
- [ReCloth.5 双衣碰撞体互通插件工作量评估](facetime://session?id=ses_e1d70f317ffe4vnTesIqs61xvd) · 11-16 23:03 · 95 条

## 关键文件

- `ReClothInterCollision\Custom\Scripts\opencode\ReClothInterCollision\src\`
- `meta.json`
- 成品 var 见目录顶层
