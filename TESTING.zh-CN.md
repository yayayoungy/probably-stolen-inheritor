# 「深空当铺：继承者包」实机测试清单

游戏版本：Probably Stolen **1.0.2.2**；Mod 版本：**1.1.0**；测试环境：你本机（同时启用 48 个 Mod，其中 47 个创意工坊 + 本 Mod）。

> 当前待测的是 **v1.1.0**：优先看 **第 7 节（时空乱流模式 T1–T6）**；第 6 节（N1–N5）是 1.0.3/1.0.4 的测试记录。下面第 1–5 节是 1.0.0/1.0.1 时期的历史记录，其中“继承腰包”旧名、旧 T3/T9 规则已被 v1.0.3/v1.0.4 取代（现在包内只禁储物类；包本身可放进别的背包/储藏区；设置里有自动发放开关和「再领一次包」按钮）。

---

## 0. 当前环境状态（我已经处理好的部分）

- **Mod 已安装并启用**：`C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\`
  包含 `manifest.xml`、`DeepSpacePawnshopInheritance.dll`（最终构建）、`Localization/{zh,en}.csv`、`Textures/Items/pouch_perk_icon.png`、`preview.png`、`README*.md`。
- **已在「改装件」里重新批准了最终构建**：启动日志为 `running=True trust=Match caps=none hash=afdda9a0…`，**不是**靠开发者模式。开发者模式当前为「关」。
- **官方扫描器结果**：`Refused=False`、`Capabilities` 为空、`Findings=0 / HardFlags=0`、扫描 94 个方法。Harmony 自动补丁 2 个方法（`MindReprogrammerHelper.GetEditablePerks` 和 `.Apply`）。
- **测试痕迹已清理**：我测试用的存档（槽 12–15）已删除，`saves_index.es3` 已还原到测试前备份；`ModData\deepspace_pawnshop_inheritance\` 里的测试快照已清空（文件夹已删除）；游戏目录下的 `dev.txt` 已删除。你的原存档（槽 0/1/3/7/9/11）没有被改动。
- 启动游戏后如果先看到 Pa 的 Modding 面板，直接关闭/退出即可；点主菜单「改装件」默认打开的是 Pa 的面板，想用原版界面就点左上角「开启原版UI」。

> ⚠️ **测试前必读**
> - 本 Mod 会给**任何被载入的存档**自动发一只空腰包，并在该存档的模组数据里记一个 `granted` 标记——这是**永久写入该存档**的。**不要直接载入你的主力旧档来测 T8**，先用游戏里的「复制存档」功能复制一份再测。
> - 测试中产生的测试档可以随便删；「上一个档」是按**最近保存时间**在所有槽里挑的，所以测完记得把自己不想要的测试档删掉。
> - 想彻底清空继承历史（等价于"从未保存过腰包"）：关闭游戏后删除
>   `C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\` 整个文件夹。

### 怎么查看运行日志和快照

- 日志文件：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`（UTF-8；在 PowerShell 里用 `Select-String -Path <log> -Encoding UTF8 -Pattern '继承腰包|pouch|Inheritance|snapshot'` 看，或直接用支持 UTF-8 的编辑器打开）。
- 本 Mod 的日志行前缀：`[深空当铺：继承腰包]:`。
- 继承快照文件（每次保存都会更新）：
  `C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`
  （Base64 文本；旁边会自动保留上一版 `inheritance_snapshots.bak.dat`。只关心日志也行，不一定要看这个文件。）
- 调试控制台 F8 / 开发菜单 F9 需要游戏目录下有 `dev.txt` 才会启用；当前环境里 F8/F9 似乎被别的 Mod 占用，本清单**不依赖**它们，全部用游戏正常界面即可。

### 怎么区分「继承腰包」和普通腰包

- 两者图标相同（普通腰包的像素图）。鼠标悬停时，**继承腰包**的提示框标题是「继承腰包」，并且多两行：
  - 蓝色：`不能放进其他储存器（背包、箱子、储物柜等）。`
  - 绿色：`装满并保存进度后，以「继承者」特征开始新游戏，它会带着里面的物品一起过去。`
  - 提示框最底部有来源行：`深空当铺：继承腰包`。
- 提示框里的"预估价值"会把腰包内物品的价值算进去（1.1.0 起包本身价格为 0；每放一件东西，预估价值按包内物品价值增加；旧版本空包是 50），可以快速判断包里有没有东西。

---

## 1. 我已在实机验证通过的项目（可跳过，或快速复验）

| 项目 | 结果 |
|---|---|
| Mod 加载、扫描、信任状态 | 通过：`trust=Match`、`caps=none`、无拒绝；本地化 12 条、物品图标 1 张正常载入 |
| 新游戏特征列表 | 「继承腰包」图标（绿色腰包）出现，名称、描述、`-2 特性点数` 正确；选中后可用点数 3 → 1、已选 1/4 |
| 新游戏选特征进入新档（无历史快照） | 自动获得一只空腰包（`fresh_empty`）；工具提示/打开窗口均正常 |
| 往腰包拖物品 + 容量限制 | 放进 2×2 的「日用品霓虹灯牌」和 1×2 的「外用药膏绷带」后，再拖入 2×2 的罐头被拒绝，物品留在原背包 |
| 保存 → 快照 | F5 保存后日志 `Saved pouch snapshot for slot N: 2 item stack(s), 0 feature(s).`，快照文件更新 |
| 保存后开新档并选特征 | 新档直接继承腰包，打开后里面两个物品及 3×3 内摆放位置完全一致；日志 `Decoded the pouch from save slot 12 (2 item stack(s), 0 feature(s)) ... from_snapshot` |
| 不开特征的新档 | 只得到空腰包（3×3 为空、1.1.0 起估值 0；旧版 50），不继承任何东西；日志 `A fresh inheritance pouch was granted to this save (new game).` |
| 「上一个档」按最近保存选择 | 槽 13 保存了 2 件物品，之后槽 14 只放了 1 件物品并保存；带「继承者」特征的新档继承的是**槽 14 的 1 件**（`sourceSlot=14`），不是槽 13 |
| 载入带特征但尚未结算的存档 | 日志 `Inheritance delivered (save loaded with perk active): fresh_empty`，腰包正常放进背包 |

---

## 2. 需要你测试的项目（按优先级排序）

每个测试建议记下：**做了什么 → 看到了什么 → Player.log 里 `[深空当铺：继承腰包]` 开头的最后几行**。出问题时把这几行（文字即可）+ 截图发我。

### T1（必测）完整正常流程：上一个档放东西 → 保存 → 新档选特征继承

1. 主菜单 → **新游戏** → 专精随便（例如学徒）→ 特征页**不选**任何特征 → 难度页勾「跳过开场」→ 开始游戏。（这是“上一个档”。）
2. 进入后按 `0` 关掉教程提示（如果出现）。在背包里找到「继承腰包」（悬停确认那两行蓝/绿提示）。此时它应是**空**的。
3. 双击打开腰包，往里拖 2–3 样不同的东西：建议一样占 2×2、一样占 1×2，再放一个 1×1 或任意能塞进剩余格子的东西（尽量把 3×3 塞满或接近塞满）。关闭或保持窗口打开都行。
4. **保存**（`F5`，或 Esc → 保存游戏）。确认日志出现：
   `Saved pouch snapshot for slot <N>: <数量> item stack(s), ... feature(s).`
5. Esc → 主菜单 → **新游戏** → 专精随便 → 特征页选中「**继承者**」（确认点数 3 → 1）→ 勾「跳过开场」→ 开始游戏。
6. 进入新档后找到「继承腰包」，悬停看预估价值是否包含包内物品；双击打开。

**预期：**
- 新档背包里出现一只「继承腰包」，里面**正好**是第 3 步放进去的物品，数量、堆叠、在 3×3 中的相对位置一致；原有普通腰包不受影响。
- 日志类似：
  ```
  [深空当铺：继承腰包]: Decoded the pouch from save slot <N> (<数量> item stack(s), <词条数> feature(s)) via new game with starting perk.
  [深空当铺：继承腰包]: Inheritance delivered (new game with starting perk): from_snapshot, sourceSlot=<N>, carrierUid=<X>, deliveredUid=<X>.
  [深空当铺：继承腰包]: Saved pouch snapshot for slot <M>: <数量> item stack(s), ... feature(s).
  ```

### T2（必测）容量是硬限制

1. 在任意带腰包的存档里打开腰包。
2. 先放一个 2×2 的物品（或两个不同形状的物品占掉大部分格子），让剩余空格**不足以**容纳下一件物品，再拖一件明显放不下的东西进去。
3. 再试：把一件 1×3 的长条物品在 3×3 里换方向/位置（拖拽时按 Q/E/F 旋转翻转），看是否能找到合法的摆法。

**预期：** 放不下的物品**不会**进入腰包，也不会消失或卡在窗口里，而是回到原背包/原位置；腰包永远只有 3×3 格，不会出现第 10 格或重叠。

### T3（必测）腰包不能放进其他储存器

在当前存档（学徒开局会送一个「储藏区」`storage_bay`，背包里那个像架子/储物柜的物品）里：

1. 双击「储藏区」打开它的储存格。
2. 把背包里的「**继承腰包**」拖进储藏区的格子里。
3. 再试：拖进**普通腰包**（背包里另一只）的 3×3 窗口里；如果有别的容器（锁箱、背包、走私仓、冰箱、机器等）也分别试一下。
4. 反向确认：腰包仍然可以正常双击打开、可以拖动位置、可以装备（如果游戏里能装备背包）/被放进你的主背包。

**预期：** 2、3 全部**被拒绝**（腰包弹回原处，容器格子里不出现腰包）；4 正常。若某类容器竟然接受了继承腰包，请记下容器名称/来源。

### T4（快速复验，必测）没有特征就不继承

1. 在前一个存档的腰包里放几件东西并保存（保证它是最新保存的档）。
2. 开一个新档，特征页**什么都不选**，直接开始。
3. 打开新档的腰包。

**预期：** 新档只得到一只**空**腰包（1.1.0 起预估价值 0；旧版 50），里面没有从上一个档带来的任何东西；日志只有 `A fresh inheritance pouch was granted to this save (new game).`，**没有** `Decoded the pouch ...` / `Inheritance delivered ...`。

### T5 「上一个档」= 最近保存的那个槽

1. 在测试档 X 的腰包里放物品 A（比如一瓶药膏），保存。
2. 另开/载入测试档 Y，腰包里放**不同**的物品 B（比如霓虹灯牌），保存（比 X 晚）。
3. 开新档、选「继承者」特征进入。

**预期：** 继承到的是 Y 里的 B（日志 `sourceSlot` 指向 Y 的槽号）。之后在 X 里再保存一次再开新档，则应继承 X 的 A（`sourceSlot` 指向 X）。Delete/清理测试档后，快照里对应的旧槽条目不会再被选中。

### T6（必测）进行中的存档补特征 — 方式 A：原版「心智重编程器」

**目的：** 验证“已经进行中的档，没有这个特征时不能继承；用心智重编程器补上特征后就能继承”，并验证 Harmony 补丁对原版物品生效。

**准备：** 一个**已有一定进度**的存档（没有「继承者」特征，最好它自己腰包里已经放了点东西，且**另一个存档**的腰包里有你想继承的物品）；一件「心智重编程器」（`mind_reprogrammer`，如果你现在的存档/Mod 里没有，可先用其他方式取得，或先做 T7）。
**注意：** 测试前把目标存档**复制一份**，避免影响你的主力档。

1. 确认当前存档的腰包里有它自己的东西（比如 1–2 件），然后 **F5 保存**一次（让快照更新）。
2. 在**另一个**测试档 Z 的腰包里放一些不一样的物品并保存（Z 要比第 1 步保存得更晚，这样它才是“上一个档”）。
3. 载入第 1 步那个存档，打开「心智重编程器」。
4. 在可改装特征列表里找「**继承腰包**」（绿色腰包图标，与开局特征图标相同）。

**预期 4：** 它出现在列表里，悬停显示名称/描述，费用为 2 格充能；在充能不足时按钮置灰，充能 ≥ 2 且不在冷却时可点。

5. 点击应用「继承腰包」。

**预期 5：**
- 特征被装上；**立即**在背包里多出一只腰包（继承自 Z 的内容），日志类似：
  ```
  [深空当铺：继承腰包]: Decoded the pouch from save slot <Z> (... item stack(s), ... feature(s)) via mind reprogrammer.
  [深空当铺：继承腰包]: Inheritance delivered (mind reprogrammer): from_snapshot, sourceSlot=<Z>, carrierUid=<原carrier>, deliveredUid=<新腰包>.
  ```
- 存档里**原来那只**腰包和它的东西**没有被改动**，仍然是这一局的 `carrier`（下一次保存时快照记录的仍是它）。
- 如果 Z 里没有腰包或 Z 为空：日志 `Inheritance resolved (mind reprogrammer): this save already has its pouch and there is no pouch to inherit from another save.`（只加特征、不重复发空包）。
6. 继续测“不会刷第二只”：用心智重编程器（或读档重装）把「继承腰包」**移除再加回来**，或保存后重新载入。

**预期 6：** 不会再出现新的继承腰包（日志无新的 `Inheritance delivered`）；`inherited` 标记随存档保存。

7. **补测**：如果这一步任何一处不对（列表里没有「继承腰包」、应用后没反应、多刷了腰包、原腰包内容被清空/替换），请把日志里 `[深空当铺：继承腰包]` 和 `[Harmony]` 相关行发我。

### T7（必测）进行中的存档补特征 — 方式 B：其他 Mod 直接加特征 / 方式 C：调用本 Mod API

**方式 B（无需对方知道本 Mod）：**

1. 存档 W：无「继承者」特征，腰包里有它自己的东西；保存一次。
2. 存档 V（或另一个更早的档）：腰包里有不同的东西并保存（V 比 W 晚保存）。
3. 载入 W，用**别的 Mod 或修改器/控制台**往当前局的 `startingPerks` 里直接加上 id：`deepspace_pawnshop_inheritance.inherited_pouch`（不调用本 Mod 的任何接口）。
4. 不重新读档，接着做下面任意一件事触发检查：按 **F5 保存** / 睡到第二天醒来 / 开卷帘门 / 退出重载该存档。

**预期：** 在触发点自动结算继承，日志分别以 `Inheritance delivered (before save / waking up / shutter opened / save loaded with perk active): from_snapshot, sourceSlot=<V> ...` 出现；背包里多出继承自 V 的腰包（原腰包保留）。说明本 Mod 的“口子”对任意能改特征列表的 Mod 都生效。

**方式 C（可选，需要对方 Mod 主动调用）：** 让另一个测试 Mod 调用下面任意一种：
```csharp
// 直接引用本 DLL：
bool ok = DeepSpacePawnshopInheritance.InheritancePouchApi.GrantPerkAndInherit();
// 或者不引用，查暴露的服务：
var grant = ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance", "grant_perk_and_inherit");
var status = ModHelper.Lookup<Func<string>>("deepspace_pawnshop_inheritance", "describe_status");
bool ok2 = grant != null && grant();
```
**预期：** 当前局立刻获得特征并立即结算继承，`ok/ok2 == true`；`status()` 返回包含 `perkActive=True; inherited=True; ... snapshots=[...]` 的诊断字符串；日志以 `via another mod (API)` 结尾。如果你需要，我可以额外写一个只用于测试的“伴侣 Mod”来点这些按钮。

### T8（必测，注意先复制存档）初次载入旧存档自动获得腰包

1. 在载入界面用游戏内的「复制存档」功能复制一个**旧存档**（不要直接拿主力档）。
2. 载入这份副本（它以前从未见过本 Mod）。
3. 在背包里找「继承腰包」。

**预期：** 多出一只**空**腰包；**没有**继承任何内容（即使快照里别的档有东西）；日志 `A fresh inheritance pouch was granted to this save (save loaded).`。
4. 保存并退出，再重新载入该副本。

**预期：** 不会再多发一只（仍只有一只），也没有 `A fresh ...` 日志。

### T9 每局只自动发一次（可选）

1. 在测试档里把「继承腰包」里的东西拿出来（如果它是空的更好），然后设法把它处理掉：放进垃圾桶 / 卖给顾客 / 销毁（能丢进垃圾桶最稳）。
2. 保存 → 重新载入。

**预期：** 腰包不会自动补发（因为它已经发过一次，`granted=true`）。如果你开了 `dev.txt` 且 F9 可用，Spawn 栏里的 `Inheritance Pouch` 按钮仍可手动再生成一只（在当前环境下 F9 被其他 Mod 干扰，此项为可选）。

### T10（重点，尚未在实机验证）带词条/状态的物品继承

**目的：** 验证 `ItemFeature`（物品词条/状态）能被快照并在新档还原。我代码里用游戏自带的 ES3 序列化整组词条，再重新挂到解码后的物品上，但没机会在游戏里用带词条的物品实测。

1. 准备一件**带有词条/状态且能放进 3×3 腰包**的物品。例如（任选其一，按你现有 Mod 和存档里能拿到的）：
   - 有耐久/成色特征（如用过、破损、修过、不同品质等级）的武器/装备/工具；
   - 装了水/液体、有水质/纯度词条的水瓶或其他容器（确认它本身不是"机器/容器"而放得进腰包）；
   - 带弹药、带词条属性、带锁定/特殊标签的可堆叠或不可堆叠物品；
   - 用过的医疗品/带充能/带改装状态的物品。
2. 把它放进「继承腰包」，保存。确认日志中 `feature(s)` 数字 **> 0**：
   `Saved pouch snapshot for slot N: ... item stack(s), K feature(s).`
3. 开新档、选「继承者」特征进入，检查该物品：悬停看词条/成色/水量/数量/估值是否与旧档一致；试用一下（如装水、开火、使用次数、卖价）。

**预期：** 物品保留全部词条与状态；日志 `Decoded the pouch from save slot N (... K feature(s))`，并且**没有** `Restored X of Y item features` 或 `Item features of the pouch snapshot could not be restored` 之类的警告。
**如果失败：** 请提供物品中文名、旧档/新档的 tooltip 截图，以及日志里 `[深空当铺：继承腰包]` 全部相关行——这能直接告诉我问题出在序列化、还原还是挂载环节。

### T11 其他状态/流程侧测（可选，挑着做）

- **自动存档也触发**：放好东西后不按 F5，等自动存档（或睡一觉触发夜间保存），看日志出现 `Saved pouch snapshot for slot N: ...`；随后开新档选特征应能继承。
- **空腰包保存** → 新档得到空腰包（`pouch with 0 item stack(s)`，功能正常）。
- **装备/摆放状态**：如果腰包可以装备到身上或放在别的背包界面，试一下装备后保存 → 新档仍是从随身背包里拿到继承腰包（原版装备状态本身不随存档继承，这是预期）。
- **快照损坏回退**（可选）：关闭游戏 → 把 `inheritance_snapshots.dat` 内容改成乱码再启动、保存一次 → 日志应出现 `Snapshot file was unreadable; restored the previous version from backup.`，且开新档得到的是上一版备份里的腰包，不崩档；把 `.bak.dat` 和 `.dat` 都改乱 → 视为无历史，开新档得空腰包。
- **与整理类 Mod 同开**：开着自动入库/智能整理，放置或移动腰包后再保存，核对日志里的 `item stack(s)` 与实际件数一致。

---

## 3. 测试后怎么反馈

把下面内容发我就行（不用整理得很漂亮）：

1. 做了哪一项（如 T1 / T6 / T10）；
2. 实际看到的现象（成功/失败，越具体越好，配截图更好）；
3. `Player.log` 中 `[深空当铺：继承腰包]` 开头的行（从你开始操作到最后一行，文字复制即可；有 `[Harmony]` 报错也一起）；
4. 如果涉及文件，请说明 `ModData\deepspace_pawnshop_inheritance\` 里文件的大小/时间，或把 `inheritance_snapshots.dat` 复制一份给我。

## 4. 测试完想恢复干净

- 删除测试用的存档（载入界面里删除即可）。
- 关闭游戏后删除 `ModData\deepspace_pawnshop_inheritance\` 文件夹清空所有继承历史（不影响游戏存档本身）。
- 本 Mod 对你的旧存档的唯一改动是：载入过它的存档会多一只「继承腰包」和一条模组数据；不想要的话读档后把腰包丢进垃圾桶并正常保存即可（ModData 里只是两个布尔/整数标记，不影响存档加载）。
- 若要临时关闭本 Mod：改装件（原版 UI）→ 选中「深空当铺：继承腰包」→ 停用 → 重启游戏。**停用前请先把各存档腰包里的东西取出来**（原因见 README 的「卸载前」）。

---

## 5. 1.0.1 修复后的重测单（当前要做的，按顺序）

> 1.0.1 已构建并安装到游戏 `Mods\DeepSpacePawnshopInheritance\`；DLL 哈希变了，且开发者模式当前是关的，所以**第一次启动时**请到「改装件」（原版 UI）里对「深空当铺：继承腰包」点一次「审核并启用 / 激活」，并建议顺手把「**开发者模式**」打开——之后我如果再改代码重编译，你只需要重启游戏，不再需要重新批准。启动日志应显示 `trust=Match`（或 `DeveloperMode`）、`Harmony: 7 method(s) patched`。

### 1.0.0 测试结论与 1.0.1 的对应修改

| 你反馈的现象 | 原因 | 1.0.1 的修改 |
|---|---|---|
| 新档继承后第一次保存日志报 `The pouch of slot 17 could not be snapshotted: Object reference not set...`，且 `feature(s)` 从 2 变 4 | ① 新游戏首次保存时 `PlayerStore.savedItemFeatureList` 还是 null，编码带词条的腰包时报空引用；② 解码时物品工厂会依据标签重建词条（梦尘的 `chemical_purity`），随后又把快照里的 2 条挂上去，变成 4 条 | ① 快照编码前确保该列表非 null（游戏随后会重置它）；② 解码完成后先清掉工厂重建的词条，再挂回快照里的词条；`feature(s)` 应保持 2 |
| 把普通腰包/背包拖进「继承腰包」被接受（套娃） | 腰包内部网格的通用容器规则被绕过/被 OR 合并（原版路径、自动整理/性能优化 Mod 的槽位搜索都可能不经过它） | ① 腰包内部网格改用专用规则：**按标签排除储藏类物品**（`BACKPACK_TAG`、`CONTAINER_TAG`、`POUCH_TAG`、`STORABLE_PACKAGE_TAG`、`PRE_CONTAINER_TAG`、`SAFE_TAG`、`backpack`），其他物品（机器/工具/瓶罐等）只要放得下就允许；② 3 个 Harmony 闸门（`MayHaveValidInventorySlot` 后置、`TryFindOneValidInventorySlot` 后置、`UncheckedAccept` 前置）拦截任何绕过；③ 快照与解码时剔除储藏类节点，老存档里已经套进去的包不会再传给新档 |
| 没找到心智重编程器 | 这个存档/阶段没有该物品，不是 Bug | 暂缓；需要的话我可以写一个只用于测试的“伴侣 Mod”来模拟“其他 Mod 给进行中存档补特征 / 调用 API” |
| 改良种子不显示特性；空白钥匙卡破解记录还在但没箱子可测 | **不是继承丢失**：继承后的快照里种子的 `PLANT_TRAIT_purifying=21 / dense=1 / hardy=1 / nutrient_poor=8 / unappetizing=24`、`MODIFIED_SEED` 与钥匙卡的 `HACKED_KEYCARD_CHARGES_STRING`（`LOCK_ID_MED=15;LOCK_ID_SER=14;LOCK_ID_SEC=17;LOCK_ID_ENG=4;LOCK_ID_COMMAND=2`）都完整存在。种子特性行只在 `isGeneScannerScanning=true`（基因扫描仪开启）时显示，新开的学徒档没有该状态，所以任何种子都不显示特性 | 无需修改；按下面 R2 / R3 验证即可 |

### R1（必测）确认 1.0.1 已加载 + 新特征名

1. 启动游戏（如提示模组已更改：原版「改装件」→ 选中「深空当铺：继承腰包」→「审核并启用」，建议顺手把「开发者模式」打开 → 重启）。
2. 开新档走到「初始特性」页：第 2 个图标（绿色腰包）悬停。
   **预期**：名称显示「**继承者**」，描述为“你继承了一些东西，这不是来自于大自然的馈赠，而是你自己的努力。”，费用 `-2 特性点数`。

### R2（必测）套娃拦截：腰包内部不能放任何储藏类物品

在一个有「继承腰包」的测试档里（新建一个最干净；**不要用之前已经把普通腰包套进去的那个存档继续当继承源**，除非先把里面的普通腰包拖出来）：

1. 打开继承腰包。
2. 依次尝试把下列东西**拖进继承腰包**：普通「腰包」、任意背包/袋子/箱子（如储藏区、锁箱等）、种子包/收纳容器（如果手头有）。
   **预期**：全部被拒绝（拖过去显示红色/弹回原处），腰包内不出现任何带 `BACKPACK_TAG` / `CONTAINER_TAG` 等标签的物品；不会出现“包套包”。
3. 再拖入**非储藏类**物品：钥匙卡、药膏、种子、梦尘、水瓶、食物等（只要放得下）→ 应正常放入；如果找到「瓶子打印机」（1.0.1 中它带 `CONTAINER_TAG`，按规则会被拒绝）——若你希望它放行请告诉我。
4. 确认 3×3 容量仍生效（先放 2×2 占位，再放不下的 2×2 仍被拒绝）。

### R3（必测）词条不再翻倍 + 种子/钥匙卡数据正确继承

1. 用一个干净的测试档（比如新建一档不选特征）：把带词条的物品放进继承腰包——建议：**1×1「一小瓶“梦尘”」×2**（带化学纯度词条）、**改良的水培芦苇种子**、**空白钥匙卡（已破解）**、药膏等；必要时可像上次一样先载入有基因扫描仪的旧档拿物品。
2. `F5` 保存。日志应为 `Saved pouch snapshot for slot N: <合法件数> item stack(s), 2 feature(s).`（2 条词条，而不是 4）。
3. 开新档，特征页选中「**继承者**」进入。日志核对：
   - `Decoded the pouch from save slot N (<件数> item stack(s), 2 feature(s)) via new game with starting perk.`
   - 若出现 `Discarded 2 feature(s) that item factories re-created during decode; restoring the snapshot's 2 feature(s) instead.` 属正常（说明去重生效）。
   - 之后（首存时）`Saved pouch snapshot for slot M: <件数> item stack(s), 2 feature(s).`——**feature(s) 仍是 2，没有变成 4，也没有空引用警告**。
4. 在新档检查：梦尘的 tooltip 词条/估值与旧档一致；钥匙卡 tooltip 仍显示破解记录；种子仍显示 [改良种子]（特性行需要基因扫描仪状态，见下）。
5. 种子特性可选验证：在旧档（有基因扫描仪并开启扫描）或把种子带回有扫描仪的档，确认特性行仍有“净化水质 / 密集 / 耐旱 …”；或者直接看日志里的 `feature(s)` 数字与 R3-3 一致即可。

### 后续（R4，需要时再做）：进行中存档的“口子”

你手头没有心智重编程器，所以这块先不卡住。如果你愿意测，我可以马上给你一个**只用于测试的伴侣 Mod**（不随正式 Mod 发布），它做两件事：
- 方式 B：往当前局的 `startingPerks` 里直接加 `deepspace_pawnshop_inheritance.inherited_pouch`（模拟“别的 Mod 给进行中存档补特征”）；
- 方式 C：通过 `ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance", "grant_perk_and_inherit")` 调用本 Mod 的 API。

操作会是：读入一个没有「继承者」特征的旧档 → 触发伴侣 Mod → 看背包是否多出继承腰包。等你说要做，我再把伴侣 Mod 装好并弹通知。

### R4 / R5 实测结果（2026-12-27，均通过）

- **R4（其他 Mod 通过 `ModHelper.Lookup` 调 API）**：探针载入槽 19（第 100 天副本，无「继承者」特征，自带腰包 `carrierUid=56935` / 2 件），`ARMED[api]: service grant=True; before: perkActive=False; inherited=False; pending=False` → `grant_perk_and_inherit() = True` → `The starting perk was added to the current run.` → `Discarded 2 feature(s) ... restoring the snapshot's 2 feature(s) instead.` → `Decoded the pouch from save slot 20 (5 item stack(s), 2 feature(s)) via another mod (API).` → `Inheritance delivered (another mod (API)): from_snapshot, sourceSlot=20, carrierUid=56935, deliveredUid=59355.`；F5 保存 `Saved pouch snapshot for slot 19: 2 item stack(s), 0 feature(s).`（原腰包仍是 carrier）；重载后 `perkActive=True; inherited=True; pending=False`，无新的 Decoded/Delivered（不重复发放）。
- **R5（其他 Mod 直接往 `startingPerks` 加 `deepspace_pawnshop_inheritance.inherited_pouch`，不调 API）**：探针 `ARMED[direct]: added perk ... directly (no API call)` → 槽 16 按 F5 时本 Mod 自动发现并结算：`Decoded the pouch from save slot 19 (2 item stack(s), 0 feature(s)) via before save.` + `Inheritance delivered (before save): from_snapshot, sourceSlot=19, carrierUid=23, deliveredUid=185.`；快照 `Saved pouch snapshot for slot 16: 5 item stack(s), 2 feature(s).`（carrier 仍是本位原腰包 23）。
- 测试用探针模组（`Mods\DSInheritanceProbe\`、`ModData\ds_inheritance_probe\`）已卸掉；源码留在工作区 `tools/probe/` 仅作记录。

---

## 6. 1.0.3 / 1.0.4 复测单（当前版本 v1.0.4，待实机测试）

> v1.0.4 已构建安装到 `Mods\DeepSpacePawnshopInheritance\`（`manifest.xml` 版本 1.0.4），扫描器自检 `Refused=False / 能力空 / 118 方法 / 0 发现`。重启游戏后生效（开发者模式已开，不需要重新批准；启动日志应出现 `Harmony: 6 method(s) patched`，Mod 版本 1.0.4）。

### N1 名称与提示框
- 新游戏特征页应显示「**继承者**」+ 原描述 + `-2 特性点数`。
- 任意存档里悬停「**继承者包**」：白色说明为“一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你。不要小看它哦。”；蓝色为“储物类（背包、储藏区、暗格等）禁止放入此包。”；绿色为“装入物品并保存进度后，以[继承者]的特征开始新游戏。它会带着里面的物品一起过去。”
- Mod 列表里本模组显示为「继承者」，Mod 列表里能看到设置按钮；发放的物品名称为「继承者包」。

### N2 包内规则（方案 A）
1. 打开继承者包，尝试拖入：普通腰包、任意背包、储藏区（`storage_bay` 等）、锁箱/工具箱？——**预期：腰包/背包/储藏区/锁箱被拒绝**。
   - 注：按方案 A 只有包类标签 + 真正储物容器 ID（储藏区系列、走私仓系列、暗格、锁箱/柜子）被禁；**工具箱 `toolbox` 按“工具/机器”放行**（能放进 3×3 的话）。
2. 尝试拖入：种子包（如营养果种子包）、瓶子打印机、加热板、搅拌机、义体扫描仪、报废机器、普通工具等 3×3 能放下的东西——**预期：能放下就接受**（不再因为带 `CONTAINER_TAG` 被拒）。
3. 3×3 容量拒绝仍生效；放不下的物品弹回原处。

### N3 继承者包本身可以放进别处
1. 把继承者包从主背包拖进**普通腰包**或**背包**的网格里——**预期：接受**（可以放下就放）。
2. 把继承者包拖进**储藏区/走私仓/暗格**——**预期：接受**。
3. 尝试拖进锁箱/储物柜/工具箱/机器等特殊容器——**预期：按原版规则拒绝**（不能放进这些地方）。
4. 把继承者包放进另一个包/储藏区后保存，再新档选「继承者」——**预期：继承的是包里装的东西，包在哪儿不影响结算**。

### N4 设置开关「自动发放继承者包」
1. 打开本 Mod 设置：应看到「自动发放继承者包」开关（**默认开启**）和「再领一次包」按钮。
2. 复制一份**没有继承者包**的旧档（或新建不带特征的档），把开关**关掉**并点「应用」；确认设置写入 `ModData` 旁的 `ModConfigs/deepspace_pawnshop_inheritance.json`（`auto_grant=false`）。
3. 进入这个没有包的存档——**预期：不会自动发包**（日志没有 `A fresh inheritance pouch was granted...`）。
4. 重新打开开关、应用并读档/触发早晨或卷帘门——**预期：恢复自动发一只空包**。
5. 开关关着时新开一局、选「继承者」特征——**预期：正常继承上一个档的包（特征的继承不受开关影响）**。

### N5 「再领一次包」按钮（重点：只能有一只）
1. 在某个带包的存档里（存档内）打开本 Mod 设置：状态文字应显示“当前存档已有一只继承者包…”。点「再领一次包」——**预期：提示未重复发放，背包里仍然只有一只**；连点多次结果相同。
2. 把这个存档的继承者包丢进垃圾桶并**回收/清空垃圾桶**（确认包里已没有任何继承者包），保存并重新载入；此时自动发放不会补包（本局已发过）。
3. 打开设置：状态文字应显示“当前存档没有继承者包…”。点一次「再领一次包」——**预期：补发一只空的继承者包**，状态文字变为“已补发一只继承者包…”，日志出现 `A replacement inheritance pouch was granted (settings button), uniqueId=...`；再点一次——**预期：提示已有一只，不再补发**。
4. 如果补发的是带「继承者」待结算的档，应走正常继承（日志 `Reissue request ... resolved through the pending inheritance`）。
5. 在**主菜单**（未进存档）打开本 Mod 设置：状态显示“进入一个存档后，才能补发…”；点按钮不崩、提示先进入存档。


---

## 7. 1.1.0 复测单：时空乱流模式

> 1.1.0 已构建安装到 `Mods\DeepSpacePawnshopInheritance\`（`manifest.xml` 版本 1.1.0）；扫描器 `Refused=False / 153 方法 / 0 发现`。重启游戏并在「模组」设置里应看到第三项「时空乱流模式」开关（默认关闭），提示文案为“新开局继承者包内的物品会按所有阵营的综合声望随机减少。但至少会保留一件。”

### T1 默认关闭：正常继承
- 开关保持关闭，在上一个档包里放 2 件以上不同物品并保存；新开局选「继承者」。
- **预期**：完整继承包和全部内容，不丢东西、不给便签；日志无 `Turbulence:` 行。

### T2 开启乱流：随机减少堆叠 + 固定种子
1. 打开「时空乱流模式」并点「应用」；确认 `ModConfigs\deepspace_pawnshop_inheritance.json` 出现 `turbulence_mode=true`。
2. 在上一个档包里放可堆叠物品（如 5 个以上同种物品）和至少 2 个其他堆叠，保存；新开局选「继承者」。
3. **预期**：继承后包内物品总件数减少（但至少保留 1 个物品单位）；日志有 `Turbulence: lowerRep=..., lossRatio=...%, totalUnits=..., targetLost=..., lostUnits=..., seed=0x..., lost=[...]` 及 `Turbulence notice note granted (postit)`；背包出现「时空乱流告知单」。
4. **固定种子**：不改上一个档，重新开一局选「继承者」——**预期**丢失结果、日志 seed 完全一致，不能靠重开新档刷结果。
5. 检查告知单 tooltip：标题「时空乱流告知单」，正文“你遭遇了时空乱流，发生了一些意外。时空管理局深表遗憾。”，flavor“可能是敷衍。”。

### T3 至少保留 1 件 & 不丢时无便签
- 包里只放 1 个物品单位（例如 1 件工具，或 1 个可堆叠物品只剩 1 个），开乱流模式后新开局继承。
- **预期**：该物品保留，不丢、不给便签；日志 `Turbulence: nothing lost (...)`。
- 空包同理：只得到空包，无便签。

### T4 阵营综合声望边界
- 公式：保存时存在的所有阵营声望等权平均（原版 8 个 + 其他 Mod 新增阵营）；平均 +200 时按 20% 比例向下取整丢失（最多丢 20%，至少保留 80% 的物品单位；例如 5 件丢 1 件、3 件丢 0 件）；平均 0 约丢 40%；平均 -200 约丢 60%。
- 若能用旧档把阵营声望调到接近 200（或 -200）后保存，再新开局验证对应比例；单个阵营变化也会影响平均值，全部阵营的 id+声望还参与固定种子（日志 `reps=[FACTION_...=...]` 包含当时所有阵营）。
- 旧版本保存的历史快照（无 `factionReps` 列表）回退旧 8 个固定字段（全缺省=0）：平均 0，约 40% 丢失比例，仍至少留 1 件；重新保存后记录当时全部阵营声望。
- 注意：声望取“上一个档保存时”的值；新档初始声望不参与。

### T7 其他 Mod 新增阵营声望的兼容
- 如果同时启用了会新增阵营声望的 Mod（它把新阵营加入 `PlayerStore.storeReputations`）：保存后看日志 `Turbulence: reps=[...]` 是否包含该 Mod 的 `factionId`；修改该阵营声望再保存，新开局的丢失结果/种子应随之变化。
- 若某 Mod 的阵营不在 `storeReputations` 中：它可以在 `OnEnable` 调用 `InheritancePouchApi.RegisterTurbulenceReputationProvider("ID", () => value)` 或 `ModHelper.Lookup<Action<string, Func<int>>>("deepspace_pawnshop_inheritance", "register_turbulence_reputation_provider")` 注册；`OnDisable` 注销。保存日志应出现该 id，且其值参与平均与种子。

### T5 生效范围
- 开关打开时：进行中旧档用心智重编程器 / 其他 Mod / API 补特征继承 → **不触发乱流**；点「再领一次包」→ 只补空包，**不触发乱流**。
- 只有新开局选「继承者」继承上一个档的快照时才触发。

### T6 告知单/日志异常排查
- 若没有出现告知单但确实丢了东西：查看日志是否有 `Could not give the turbulence notice note` 或 `Could not place the turbulence notice note`（通常是背包已满）。
- 若乱流计算异常：日志会出现 `Turbulence roll failed and was skipped: ...`，继承本身仍按正常流程完成。


### T8 已有包时的继承（不追加第二只包）
1. **B 档有空包 + 心智重编程器补「继承者」**（A 档包里有几件东西并已保存）：装上特征后，B 档不出现第二只包，A 档包里的东西出现在 B 档原来那只空包里（摆放位置、堆叠、词条保留）；背包多一张便签「时空管理局便签」：“我们发现你已经有一个包了。 ——by 时空管理局”；日志 `merged_into_existing` 与 `Notice note granted (already-has-pack, postit)`。
2. **B 档已有非空包**：A 档包里的东西依次落到柜台/随身栏，满了则进垃圾箱；仍不多出包，并给同样的便签；日志 `spilled_to_store`。
3. **A 档没有包 / 没保存过 / 包是空的**：B 档（无论原来有没有包）不会多出包/东西；给便签「时空管理局便签」：“似乎什么都没有发生。”；日志 `Notice note granted (nothing-happened, postit)`。
4. 保存后开新档 C 选「继承者」：继承的都是 B 档原来那只包（carrier 不变），不会凭空多出包。
