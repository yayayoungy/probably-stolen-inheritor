# 「深空当铺：继承者包」实机测试清单

游戏版本：Probably Stolen **1.0.2.2**；当前已安装Mod版本：**1.2.1**（2027-01-01 仅本地构建安装，**待实机验证**，测试单见第 9 节；创意工坊线上仍为 v1.2.0）；测试环境：你本机（同时启用48个Mod，其中47个创意工坊+本Mod）。  
Steam 创意工坊：**已发布并公开**（物品 ID `3865524584`）https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584

> 当前待测版本是**v1.2.1**（2027-01-01 新增「轮椅模式」开关，第 9 节是它的实机测试单）。v1.2.0 的测试记录：第7节是1.1.0时空乱流复测单，第8节记录 19:00–21:15 的实机结果与尚未测试项（条件暂不具备）；第6节（N1–N5）是1.0.3/1.0.4的复测单。下面第1–5节是1.0.0/1.0.1时期的历史记录，其中“继承腰包”旧名、旧T3/T9规则已被v1.0.3/v1.0.4取代（现在包内只禁储物类；包本身可放进别的背包/储藏区；设置里有「每局自动发 1 个包」开关和「再领一次包」按钮）。

---

## 0. 当前环境状态（我已经处理好的部分）

> **最新状态（2026-12-29 21:26）**：本Mod **v1.2.0 已更新到 Steam 创意工坊同一物品并公开**（物品 ID `3865524584`，物品页 https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584 ；API 复核 `result=1`、`visibility=0`、`file_size=757375` 字节、`time_updated=2026-12-29 21:26:36`）。DLL 65024 字节（SHA-256 `3A4B1FB6…`）；扫描器 `Refused=False / 171 方法 / 0 发现`、6个Harmony补丁类、能力空。本节余下几条是 1.0.1 时期的环境记录（当时批准的构建指纹 `afdda9a0…`、扫描94个方法、Harmony 2个方法；下面的日志查看方式与 Pa 面板提示仍适用）。

- **Mod已安装并启用**：`C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\`
  包含`manifest.xml`、`DeepSpacePawnshopInheritance.dll`（最终构建）、`Localization/{zh,en}.csv`、`Textures/Items/pouch_perk_icon.png`、`preview.png`、`README*.md`。
- **已在「改装件」里重新批准了最终构建**：启动日志为`running=True trust=Match caps=none hash=afdda9a0…`，**不是**靠开发者模式。开发者模式当前为「关」。
- **官方扫描器结果**：`Refused=False`、`Capabilities`为空、`Findings=0 / HardFlags=0`、扫描94个方法。Harmony自动补丁2个方法（`MindReprogrammerHelper.GetEditablePerks`和`.Apply`）。
- **测试痕迹已清理**：我测试用的存档（槽12–15）已删除，`saves_index.es3`已还原到测试前备份；`ModData\deepspace_pawnshop_inheritance\`里的测试快照已清空（文件夹已删除）；游戏目录下的`dev.txt`已删除。你的原存档（槽0/1/3/7/9/11）没有被改动。
- 启动游戏后如果先看到Pa的Modding面板，直接关闭/退出即可；点主菜单「改装件」默认打开的是Pa的面板，想用原版界面就点左上角「开启原版UI」。

> ⚠️ **测试前必读**
> - 本Mod会给**任何被载入的存档**自动发一只空腰包，并在该存档的模组数据里记一个`granted`标记——这是**永久写入该存档**的。**不要直接载入你的主力旧档来测T8**，先用游戏里的「复制存档」功能复制一份再测。
> - 测试中产生的测试档可以随便删；「上一个档」是按**最近保存时间**在所有槽里挑的，所以测完记得把自己不想要的测试档删掉。
> - 想彻底清空继承历史（等价于"从未保存过腰包"）：关闭游戏后删除
>   `C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\`整个文件夹。

### 怎么查看运行日志和快照

- 日志文件：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`（UTF-8；在PowerShell里用`Select-String -Path <log> -Encoding UTF8 -Pattern '继承腰包|pouch|Inheritance|snapshot'`看，或直接用支持UTF-8的编辑器打开）。
- 本Mod的日志行前缀：`[深空当铺：继承腰包]:`。
- 继承快照文件（每次保存都会更新）：
  `C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`
  （Base64文本；旁边会自动保留上一版`inheritance_snapshots.bak.dat`。只关心日志也行，不一定要看这个文件。）
- 调试控制台F8 /开发菜单F9需要游戏目录下有`dev.txt`才会启用；当前环境里F8/F9似乎被别的Mod占用，本清单**不依赖**它们，全部用游戏正常界面即可。

### 怎么区分「继承腰包」和普通腰包

- 两者图标相同（普通腰包的像素图）。鼠标悬停时，**继承腰包**的提示框标题是「继承腰包」，并且多两行：
  - 蓝色：`不能放进其他储存器（背包、箱子、储物柜等）。`
  - 绿色：`装满并保存进度后，以「继承者」特征开始新游戏，它会带着里面的物品一起过去。`
  - 提示框最底部有来源行：`深空当铺：继承腰包`。
- 提示框里的"预估价值"会把腰包内物品的价值算进去（1.1.0起包本身价格为0；每放一件东西，预估价值按包内物品价值增加；旧版本空包是50），可以快速判断包里有没有东西。

---

## 1. 我已在实机验证通过的项目（可跳过，或快速复验）

| 项目 | 结果 |
|---|---|
| Mod加载、扫描、信任状态 | 通过：`trust=Match`、`caps=none`、无拒绝；本地化12条、物品图标1张正常载入 |
| 新游戏特征列表 | 「继承腰包」图标（绿色腰包）出现，名称、描述、`-2 特性点数`正确；选中后可用点数3 → 1、已选1/4 |
| 新游戏选特征进入新档（无历史快照） | 自动获得一只空腰包（`fresh_empty`）；工具提示/打开窗口均正常 |
| 往腰包拖物品+容量限制 | 放进2×2的「日用品霓虹灯牌」和1×2的「外用药膏绷带」后，再拖入2×2的罐头被拒绝，物品留在原背包 |
| 保存→快照 | F5保存后日志`Saved pouch snapshot for slot N: 2 item stack(s), 0 feature(s).`，快照文件更新 |
| 保存后开新档并选特征 | 新档直接继承腰包，打开后里面两个物品及3×3内摆放位置完全一致；日志`Decoded the pouch from save slot 12 (2 item stack(s), 0 feature(s)) ... from_snapshot` |
| 不开特征的新档 | 只得到空腰包（3×3为空、1.1.0起估值0；旧版50），不继承任何东西；日志`A fresh inheritance pouch was granted to this save (new game).` |
| 「上一个档」按最近保存选择 | 槽13保存了2件物品，之后槽14只放了1件物品并保存；带「继承者」特征的新档继承的是**槽14的1件**（`sourceSlot=14`），不是槽13 |
| 载入带特征但尚未结算的存档 | 日志`Inheritance delivered (save loaded with perk active): fresh_empty`，腰包正常放进背包 |

---

## 2. 需要你测试的项目（按优先级排序）

每个测试建议记下：**做了什么→看到了什么→ Player.log里`[深空当铺：继承腰包]`开头的最后几行**。出问题时把这几行（文字即可）+截图发我。

### T1（必测）完整正常流程：上一个档放东西→保存→新档选特征继承

1. 主菜单→ **新游戏** →专精随便（例如学徒）→特征页**不选**任何特征→难度页勾「跳过开场」→开始游戏。（这是“上一个档”。）
2. 进入后按`0`关掉教程提示（如果出现）。在背包里找到「继承腰包」（悬停确认那两行蓝/绿提示）。此时它应是**空**的。
3. 双击打开腰包，往里拖2–3样不同的东西：建议一样占2×2、一样占1×2，再放一个1×1或任意能塞进剩余格子的东西（尽量把3×3塞满或接近塞满）。关闭或保持窗口打开都行。
4. **保存**（`F5`，或Esc →保存游戏）。确认日志出现：
   `Saved pouch snapshot for slot <N>: <数量> item stack(s), ... feature(s).`
5. Esc →主菜单→ **新游戏** →专精随便→特征页选中「**继承者**」（确认点数3 → 1）→勾「跳过开场」→开始游戏。
6. 进入新档后找到「继承腰包」，悬停看预估价值是否包含包内物品；双击打开。

**预期：**
- 新档背包里出现一只「继承腰包」，里面**正好**是第3步放进去的物品，数量、堆叠、在3×3中的相对位置一致；原有普通腰包不受影响。
- 日志类似：
  ```
  [深空当铺：继承腰包]: Decoded the pouch from save slot <N> (<数量> item stack(s), <词条数> feature(s)) via new game with starting perk.
  [深空当铺：继承腰包]: Inheritance delivered (new game with starting perk): from_snapshot, sourceSlot=<N>, carrierUid=<X>, deliveredUid=<X>.
  [深空当铺：继承腰包]: Saved pouch snapshot for slot <M>: <数量> item stack(s), ... feature(s).
  ```

### T2（必测）容量是硬限制

1. 在任意带腰包的存档里打开腰包。
2. 先放一个2×2的物品（或两个不同形状的物品占掉大部分格子），让剩余空格**不足以**容纳下一件物品，再拖一件明显放不下的东西进去。
3. 再试：把一件1×3的长条物品在3×3里换方向/位置（拖拽时按Q/E/F旋转翻转），看是否能找到合法的摆法。

**预期：**放不下的物品**不会**进入腰包，也不会消失或卡在窗口里，而是回到原背包/原位置；腰包永远只有3×3格，不会出现第10格或重叠。

### T3（必测）腰包不能放进其他储存器

在当前存档（学徒开局会送一个「储藏区」`storage_bay`，背包里那个像架子/储物柜的物品）里：

1. 双击「储藏区」打开它的储存格。
2. 把背包里的「**继承腰包**」拖进储藏区的格子里。
3. 再试：拖进**普通腰包**（背包里另一只）的3×3窗口里；如果有别的容器（锁箱、背包、走私仓、冰箱、机器等）也分别试一下。
4. 反向确认：腰包仍然可以正常双击打开、可以拖动位置、可以装备（如果游戏里能装备背包）/被放进你的主背包。

**预期：** 2、3全部**被拒绝**（腰包弹回原处，容器格子里不出现腰包）；4正常。若某类容器竟然接受了继承腰包，请记下容器名称/来源。

### T4（快速复验，必测）没有特征就不继承

1. 在前一个存档的腰包里放几件东西并保存（保证它是最新保存的档）。
2. 开一个新档，特征页**什么都不选**，直接开始。
3. 打开新档的腰包。

**预期：**新档只得到一只**空**腰包（1.1.0起预估价值0；旧版50），里面没有从上一个档带来的任何东西；日志只有`A fresh inheritance pouch was granted to this save (new game).`，**没有** `Decoded the pouch ...` / `Inheritance delivered ...`。

### T5 「上一个档」=最近保存的那个槽

1. 在测试档X的腰包里放物品A（比如一瓶药膏），保存。
2. 另开/载入测试档Y，腰包里放**不同**的物品B（比如霓虹灯牌），保存（比X晚）。
3. 开新档、选「继承者」特征进入。

**预期：**继承到的是Y里的B（日志`sourceSlot`指向Y的槽号）。之后在X里再保存一次再开新档，则应继承X的A（`sourceSlot`指向X）。Delete/清理测试档后，快照里对应的旧槽条目不会再被选中。

### T6（必测）进行中的存档补特征—方式A：原版「心智重编程器」

**目的：**验证“已经进行中的档，没有这个特征时不能继承；用心智重编程器补上特征后就能继承”，并验证Harmony补丁对原版物品生效。

**准备：**一个**已有一定进度**的存档（没有「继承者」特征，最好它自己腰包里已经放了点东西，且**另一个存档**的腰包里有你想继承的物品）；一件「心智重编程器」（`mind_reprogrammer`，如果你现在的存档/Mod里没有，可先用其他方式取得，或先做T7）。
**注意：**测试前把目标存档**复制一份**，避免影响你的主力档。

1. 确认当前存档的腰包里有它自己的东西（比如1–2件），然后**F5保存**一次（让快照更新）。
2. 在**另一个**测试档Z的腰包里放一些不一样的物品并保存（Z要比第1步保存得更晚，这样它才是“上一个档”）。
3. 载入第1步那个存档，打开「心智重编程器」。
4. 在可改装特征列表里找「**继承腰包**」（绿色腰包图标，与开局特征图标相同）。

**预期4：**它出现在列表里，悬停显示名称/描述，费用为2格充能；在充能不足时按钮置灰，充能≥ 2且不在冷却时可点。

5. 点击应用「继承腰包」。

**预期5：**
- 特征被装上；**立即**在背包里多出一只腰包（继承自Z的内容），日志类似：
  ```
  [深空当铺：继承腰包]: Decoded the pouch from save slot <Z> (... item stack(s), ... feature(s)) via mind reprogrammer.
  [深空当铺：继承腰包]: Inheritance delivered (mind reprogrammer): from_snapshot, sourceSlot=<Z>, carrierUid=<原carrier>, deliveredUid=<新腰包>.
  ```
- 存档里**原来那只**腰包和它的东西**没有被改动**，仍然是这一局的`carrier`（下一次保存时快照记录的仍是它）。
- 如果Z里没有腰包或Z为空：日志`Inheritance resolved (mind reprogrammer): this save already has its pouch and there is no pouch to inherit from another save.`（只加特征、不重复发空包）。
6. 继续测“不会刷第二只”：用心智重编程器（或读档重装）把「继承腰包」**移除再加回来**，或保存后重新载入。

**预期6：**不会再出现新的继承腰包（日志无新的`Inheritance delivered`）；`inherited`标记随存档保存。

7. **补测**：如果这一步任何一处不对（列表里没有「继承腰包」、应用后没反应、多刷了腰包、原腰包内容被清空/替换），请把日志里`[深空当铺：继承腰包]`和`[Harmony]`相关行发我。

### T7（必测）进行中的存档补特征—方式B：其他Mod直接加特征/方式C：调用本Mod API

**方式B（无需对方知道本Mod）：**

1. 存档W：无「继承者」特征，腰包里有它自己的东西；保存一次。
2. 存档V（或另一个更早的档）：腰包里有不同的东西并保存（V比W晚保存）。
3. 载入W，用**别的Mod或修改器/控制台**往当前局的`startingPerks`里直接加上id：`deepspace_pawnshop_inheritance.inherited_pouch`（不调用本Mod的任何接口）。
4. 不重新读档，接着做下面任意一件事触发检查：按**F5保存** /睡到第二天醒来/开卷帘门/退出重载该存档。

**预期：**在触发点自动结算继承，日志分别以`Inheritance delivered (before save / waking up / shutter opened / save loaded with perk active): from_snapshot, sourceSlot=<V> ...`出现；背包里多出继承自V的腰包（原腰包保留）。说明本Mod的“口子”对任意能改特征列表的Mod都生效。

**方式C（可选，需要对方Mod主动调用）：**让另一个测试Mod调用下面任意一种：
```csharp
// 直接引用本 DLL：
bool ok = DeepSpacePawnshopInheritance.InheritancePouchApi.GrantPerkAndInherit();
// 或者不引用，查暴露的服务：
var grant = ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance", "grant_perk_and_inherit");
var status = ModHelper.Lookup<Func<string>>("deepspace_pawnshop_inheritance", "describe_status");
bool ok2 = grant != null && grant();
```
**预期：**当前局立刻获得特征并立即结算继承，`ok/ok2 == true`；`status()`返回包含`perkActive=True; inherited=True; ... snapshots=[...]`的诊断字符串；日志以`via another mod (API)`结尾。如果你需要，我可以额外写一个只用于测试的“伴侣Mod”来点这些按钮。

### T8（必测，注意先复制存档）初次载入旧存档自动获得腰包

1. 在载入界面用游戏内的「复制存档」功能复制一个**旧存档**（不要直接拿主力档）。
2. 载入这份副本（它以前从未见过本Mod）。
3. 在背包里找「继承腰包」。

**预期：**多出一只**空**腰包；**没有**继承任何内容（即使快照里别的档有东西）；日志`A fresh inheritance pouch was granted to this save (save loaded).`。
4. 保存并退出，再重新载入该副本。

**预期：**不会再多发一只（仍只有一只），也没有`A fresh ...`日志。

### T9每局只自动发一次（可选）

1. 在测试档里把「继承腰包」里的东西拿出来（如果它是空的更好），然后设法把它处理掉：放进垃圾桶/卖给顾客/销毁（能丢进垃圾桶最稳）。
2. 保存→重新载入。

**预期：**腰包不会自动补发（因为它已经发过一次，`granted=true`）。如果你开了`dev.txt`且F9可用，Spawn栏里的`Inheritance Pouch`按钮仍可手动再生成一只（在当前环境下F9被其他Mod干扰，此项为可选）。

### T10（重点，尚未在实机验证）带词条/状态的物品继承

**目的：**验证`ItemFeature`（物品词条/状态）能被快照并在新档还原。我代码里用游戏自带的ES3序列化整组词条，再重新挂到解码后的物品上，但没机会在游戏里用带词条的物品实测。

1. 准备一件**带有词条/状态且能放进3×3腰包**的物品。例如（任选其一，按你现有Mod和存档里能拿到的）：
   - 有耐久/成色特征（如用过、破损、修过、不同品质等级）的武器/装备/工具；
   - 装了水/液体、有水质/纯度词条的水瓶或其他容器（确认它本身不是"机器/容器"而放得进腰包）；
   - 带弹药、带词条属性、带锁定/特殊标签的可堆叠或不可堆叠物品；
   - 用过的医疗品/带充能/带改装状态的物品。
2. 把它放进「继承腰包」，保存。确认日志中`feature(s)`数字**> 0**：
   `Saved pouch snapshot for slot N: ... item stack(s), K feature(s).`
3. 开新档、选「继承者」特征进入，检查该物品：悬停看词条/成色/水量/数量/估值是否与旧档一致；试用一下（如装水、开火、使用次数、卖价）。

**预期：**物品保留全部词条与状态；日志`Decoded the pouch from save slot N (... K feature(s))`，并且**没有** `Restored X of Y item features`或`Item features of the pouch snapshot could not be restored`之类的警告。
**如果失败：**请提供物品中文名、旧档/新档的tooltip截图，以及日志里`[深空当铺：继承腰包]`全部相关行——这能直接告诉我问题出在序列化、还原还是挂载环节。

### T11其他状态/流程侧测（可选，挑着做）

- **自动存档也触发**：放好东西后不按F5，等自动存档（或睡一觉触发夜间保存），看日志出现`Saved pouch snapshot for slot N: ...`；随后开新档选特征应能继承。
- **空腰包保存** →新档得到空腰包（`pouch with 0 item stack(s)`，功能正常）。
- **装备/摆放状态**：如果腰包可以装备到身上或放在别的背包界面，试一下装备后保存→新档仍是从随身背包里拿到继承腰包（原版装备状态本身不随存档继承，这是预期）。
- **快照损坏回退**（可选）：关闭游戏→把`inheritance_snapshots.dat`内容改成乱码再启动、保存一次→日志应出现`Snapshot file was unreadable; restored the previous version from backup.`，且开新档得到的是上一版备份里的腰包，不崩档；把`.bak.dat`和`.dat`都改乱→视为无历史，开新档得空腰包。
- **与整理类Mod同开**：开着自动入库/智能整理，放置或移动腰包后再保存，核对日志里的`item stack(s)`与实际件数一致。

---

## 3. 测试后怎么反馈

把下面内容发我就行（不用整理得很漂亮）：

1. 做了哪一项（如T1 / T6 / T10）；
2. 实际看到的现象（成功/失败，越具体越好，配截图更好）；
3. `Player.log`中`[深空当铺：继承腰包]`开头的行（从你开始操作到最后一行，文字复制即可；有`[Harmony]`报错也一起）；
4. 如果涉及文件，请说明`ModData\deepspace_pawnshop_inheritance\`里文件的大小/时间，或把`inheritance_snapshots.dat`复制一份给我。

## 4. 测试完想恢复干净

- 删除测试用的存档（载入界面里删除即可）。
- 关闭游戏后删除`ModData\deepspace_pawnshop_inheritance\`文件夹清空所有继承历史（不影响游戏存档本身）。
- 本Mod对你的旧存档的唯一改动是：载入过它的存档会多一只「继承腰包」和一条模组数据；不想要的话读档后把腰包丢进垃圾桶并正常保存即可（ModData里只是两个布尔/整数标记，不影响存档加载）。
- 若要临时关闭本Mod：改装件（原版UI）→选中「深空当铺：继承腰包」→停用→重启游戏。**停用前请先把各存档腰包里的东西取出来**（原因见README的「卸载前」）。

---

## 5. 1.0.1修复后的重测单（当前要做的，按顺序）

> 1.0.1已构建并安装到游戏`Mods\DeepSpacePawnshopInheritance\`；DLL哈希变了，且开发者模式当前是关的，所以**第一次启动时**请到「改装件」（原版UI）里对「深空当铺：继承腰包」点一次「审核并启用/激活」，并建议顺手把「**开发者模式**」打开——之后我如果再改代码重编译，你只需要重启游戏，不再需要重新批准。启动日志应显示`trust=Match`（或`DeveloperMode`）、`Harmony: 7 method(s) patched`。

### 1.0.0测试结论与1.0.1的对应修改

| 你反馈的现象 | 原因 | 1.0.1的修改 |
|---|---|---|
| 新档继承后第一次保存日志报`The pouch of slot 17 could not be snapshotted: Object reference not set...`，且`feature(s)`从2变4 | ①新游戏首次保存时`PlayerStore.savedItemFeatureList`还是null，编码带词条的腰包时报空引用；②解码时物品工厂会依据标签重建词条（梦尘的`chemical_purity`），随后又把快照里的2条挂上去，变成4条 | ①快照编码前确保该列表非null（游戏随后会重置它）；②解码完成后先清掉工厂重建的词条，再挂回快照里的词条；`feature(s)`应保持2 |
| 把普通腰包/背包拖进「继承腰包」被接受（套娃） | 腰包内部网格的通用容器规则被绕过/被OR合并（原版路径、自动整理/性能优化Mod的槽位搜索都可能不经过它） | ①腰包内部网格改用专用规则：**按标签排除储藏类物品**（`BACKPACK_TAG`、`CONTAINER_TAG`、`POUCH_TAG`、`STORABLE_PACKAGE_TAG`、`PRE_CONTAINER_TAG`、`SAFE_TAG`、`backpack`），其他物品（机器/工具/瓶罐等）只要放得下就允许；② 3个Harmony闸门（`MayHaveValidInventorySlot`后置、`TryFindOneValidInventorySlot`后置、`UncheckedAccept`前置）拦截任何绕过；③快照与解码时剔除储藏类节点，老存档里已经套进去的包不会再传给新档 |
| 没找到心智重编程器 | 这个存档/阶段没有该物品，不是Bug | 暂缓；需要的话我可以写一个只用于测试的“伴侣Mod”来模拟“其他Mod给进行中存档补特征/调用API” |
| 改良种子不显示特性；空白钥匙卡破解记录还在但没箱子可测 | **不是继承丢失**：继承后的快照里种子的`PLANT_TRAIT_purifying=21 / dense=1 / hardy=1 / nutrient_poor=8 / unappetizing=24`、`MODIFIED_SEED`与钥匙卡的`HACKED_KEYCARD_CHARGES_STRING`（`LOCK_ID_MED=15;LOCK_ID_SER=14;LOCK_ID_SEC=17;LOCK_ID_ENG=4;LOCK_ID_COMMAND=2`）都完整存在。种子特性行只在`isGeneScannerScanning=true`（基因扫描仪开启）时显示，新开的学徒档没有该状态，所以任何种子都不显示特性 | 无需修改；按下面R2 / R3验证即可 |

### R1（必测）确认1.0.1已加载+新特征名

1. 启动游戏（如提示模组已更改：原版「改装件」→选中「深空当铺：继承腰包」→「审核并启用」，建议顺手把「开发者模式」打开→重启）。
2. 开新档走到「初始特性」页：第2个图标（绿色腰包）悬停。
   **预期**：名称显示「**继承者**」，描述为“你继承了一些东西，这不是来自于大自然的馈赠，而是你自己的努力。”，费用`-2 特性点数`。

### R2（必测）套娃拦截：腰包内部不能放任何储藏类物品

在一个有「继承腰包」的测试档里（新建一个最干净；**不要用之前已经把普通腰包套进去的那个存档继续当继承源**，除非先把里面的普通腰包拖出来）：

1. 打开继承腰包。
2. 依次尝试把下列东西**拖进继承腰包**：普通「腰包」、任意背包/袋子/箱子（如储藏区、锁箱等）、种子包/收纳容器（如果手头有）。
   **预期**：全部被拒绝（拖过去显示红色/弹回原处），腰包内不出现任何带`BACKPACK_TAG` / `CONTAINER_TAG`等标签的物品；不会出现“包套包”。
3. 再拖入**非储藏类**物品：钥匙卡、药膏、种子、梦尘、水瓶、食物等（只要放得下）→应正常放入；如果找到「瓶子打印机」（1.0.1中它带`CONTAINER_TAG`，按规则会被拒绝）——若你希望它放行请告诉我。
4. 确认3×3容量仍生效（先放2×2占位，再放不下的2×2仍被拒绝）。

### R3（必测）词条不再翻倍+种子/钥匙卡数据正确继承

1. 用一个干净的测试档（比如新建一档不选特征）：把带词条的物品放进继承腰包——建议：**1×1「一小瓶“梦尘”」×2**（带化学纯度词条）、**改良的水培芦苇种子**、**空白钥匙卡（已破解）**、药膏等；必要时可像上次一样先载入有基因扫描仪的旧档拿物品。
2. `F5`保存。日志应为`Saved pouch snapshot for slot N: <合法件数> item stack(s), 2 feature(s).`（2条词条，而不是4）。
3. 开新档，特征页选中「**继承者**」进入。日志核对：
   - `Decoded the pouch from save slot N (<件数> item stack(s), 2 feature(s)) via new game with starting perk.`
   - 若出现`Discarded 2 feature(s) that item factories re-created during decode; restoring the snapshot's 2 feature(s) instead.`属正常（说明去重生效）。
   - 之后（首存时）`Saved pouch snapshot for slot M: <件数> item stack(s), 2 feature(s).`——**feature(s)仍是2，没有变成4，也没有空引用警告**。
4. 在新档检查：梦尘的tooltip词条/估值与旧档一致；钥匙卡tooltip仍显示破解记录；种子仍显示[改良种子]（特性行需要基因扫描仪状态，见下）。
5. 种子特性可选验证：在旧档（有基因扫描仪并开启扫描）或把种子带回有扫描仪的档，确认特性行仍有“净化水质/密集/耐旱…”；或者直接看日志里的`feature(s)`数字与R3-3一致即可。

### 后续（R4，需要时再做）：进行中存档的“口子”

你手头没有心智重编程器，所以这块先不卡住。如果你愿意测，我可以马上给你一个**只用于测试的伴侣Mod**（不随正式Mod发布），它做两件事：
- 方式B：往当前局的`startingPerks`里直接加`deepspace_pawnshop_inheritance.inherited_pouch`（模拟“别的Mod给进行中存档补特征”）；
- 方式C：通过`ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance", "grant_perk_and_inherit")`调用本Mod的API。

操作会是：读入一个没有「继承者」特征的旧档→触发伴侣Mod →看背包是否多出继承腰包。等你说要做，我再把伴侣Mod装好并弹通知。

### R4 / R5实测结果（2026-12-27，均通过）

- **R4（其他Mod通过`ModHelper.Lookup`调API）**：探针载入槽19（第100天副本，无「继承者」特征，自带腰包`carrierUid=56935` / 2件），`ARMED[api]: service grant=True; before: perkActive=False; inherited=False; pending=False` → `grant_perk_and_inherit() = True` → `The starting perk was added to the current run.` → `Discarded 2 feature(s) ... restoring the snapshot's 2 feature(s) instead.` → `Decoded the pouch from save slot 20 (5 item stack(s), 2 feature(s)) via another mod (API).` → `Inheritance delivered (another mod (API)): from_snapshot, sourceSlot=20, carrierUid=56935, deliveredUid=59355.`；F5保存`Saved pouch snapshot for slot 19: 2 item stack(s), 0 feature(s).`（原腰包仍是carrier）；重载后`perkActive=True; inherited=True; pending=False`，无新的Decoded/Delivered（不重复发放）。
- **R5（其他Mod直接往`startingPerks`加`deepspace_pawnshop_inheritance.inherited_pouch`，不调API）**：探针`ARMED[direct]: added perk ... directly (no API call)` →槽16按F5时本Mod自动发现并结算：`Decoded the pouch from save slot 19 (2 item stack(s), 0 feature(s)) via before save.` + `Inheritance delivered (before save): from_snapshot, sourceSlot=19, carrierUid=23, deliveredUid=185.`；快照`Saved pouch snapshot for slot 16: 5 item stack(s), 2 feature(s).`（carrier仍是本位原腰包23）。
- 测试用探针模组（`Mods\DSInheritanceProbe\`、`ModData\ds_inheritance_probe\`）已卸掉；源码留在工作区`tools/probe/`仅作记录。

---

## 6. 1.0.3 / 1.0.4复测单（历史版本复测单，按需复验；当前发布版本为 v1.1.0）

> v1.0.4已构建安装到`Mods\DeepSpacePawnshopInheritance\`（`manifest.xml`版本1.0.4），扫描器自检`Refused=False / 能力空 / 118 方法 / 0 发现`。之后已升级到 v1.1.0 并发布创意工坊；本节的N1–N5是1.0.3/1.0.4规则，在v1.1.0中仍适用。

### N1名称与提示框
- 新游戏特征页应显示「**继承者**」+原描述+ `-2 特性点数`。
- 任意存档里悬停「**继承者包**」：白色说明为“一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你。不要小看它哦。”；蓝色为“储物类（背包、储藏区、暗格等）禁止放入此包。”；绿色为“装入物品并保存进度后，以[继承者]的特征开始新游戏。它会带着里面的物品一起过去。”
- Mod列表里本模组显示为「继承者」（固定中英双语名称），Mod列表里能看到设置按钮；发放的物品名称为「继承者包」。

### N2包内规则（方案A）
1. 打开继承者包，尝试拖入：普通腰包、任意背包、储藏区（`storage_bay`等）、锁箱/工具箱？——**预期：腰包/背包/储藏区/锁箱被拒绝**。
   - 注：按方案A只有包类标签+真正储物容器ID（储藏区系列、走私仓系列、暗格、锁箱/柜子）被禁；**工具箱`toolbox`按“工具/机器”放行**（能放进3×3的话）。
2. 尝试拖入：种子包（如营养果种子包）、瓶子打印机、加热板、搅拌机、义体扫描仪、报废机器、普通工具等3×3能放下的东西——**预期：能放下就接受**（不再因为带`CONTAINER_TAG`被拒）。
3. 3×3容量拒绝仍生效；放不下的物品弹回原处。

### N3继承者包本身可以放进别处
1. 把继承者包从主背包拖进**普通腰包**或**背包**的网格里——**预期：接受**（可以放下就放）。
2. 把继承者包拖进**储藏区/走私仓/暗格**——**预期：接受**。
3. 尝试拖进锁箱/储物柜/工具箱/机器等特殊容器——**预期：按原版规则拒绝**（不能放进这些地方）。
4. 把继承者包放进另一个包/储藏区后保存，再新档选「继承者」——**预期：继承的是包里装的东西，包在哪儿不影响结算**。

### N4设置开关「每局自动发 1 个包」（1.0.4 时叫「自动发放继承者包」，1.2.1 改名）
1. 打开本Mod设置：应看到「每局自动发 1 个包」开关（**默认开启**）和「再领一次包」按钮。
2. 复制一份**没有继承者包**的旧档（或新建不带特征的档），把开关**关掉**并点「应用」；确认设置写入`ModData`旁的`ModConfigs/deepspace_pawnshop_inheritance.json`（`auto_grant=false`）。
3. 进入这个没有包的存档——**预期：不会自动发包**（日志没有`A fresh inheritance pouch was granted...`）。
4. 重新打开开关、应用并读档/触发早晨或卷帘门——**预期：恢复自动发一只空包**。
5. 开关关着时新开一局、选「继承者」特征——**预期：正常继承上一个档的包（特征的继承不受开关影响）**。

### N5 「再领一次包」按钮（重点：只能有一只）
1. 在某个带包的存档里（存档内）打开本Mod设置：状态文字应显示“当前存档已有一只继承者包…”。点「再领一次包」——**预期：提示未重复发放，背包里仍然只有一只**；连点多次结果相同。
2. 把这个存档的继承者包丢进垃圾桶并**回收/清空垃圾桶**（确认包里已没有任何继承者包），保存并重新载入；此时自动发放不会补包（本局已发过）。
3. 打开设置：状态文字应显示“当前存档没有继承者包…”。点一次「再领一次包」——**预期：补发一只空的继承者包**，状态文字变为“已补发一只继承者包…”，日志出现`A replacement inheritance pouch was granted (settings button), uniqueId=...`；再点一次——**预期：提示已有一只，不再补发**。
4. 如果补发的是带「继承者」待结算的档，应走正常继承（日志`Reissue request ... resolved through the pending inheritance`）。
5. 在**主菜单**（未进存档）打开本Mod设置：状态显示“进入一个存档后，才能补发…”；点按钮不崩、提示先进入存档。


---

## 7. 1.1.0复测单：时空乱流模式

> 1.1.0已构建安装到`Mods\DeepSpacePawnshopInheritance\`（`manifest.xml`版本1.1.0）；扫描器`Refused=False / 153 方法 / 0 发现`。重启游戏并在「模组」设置里应看到第三项「时空乱流模式」开关（默认关闭），提示文案为“新开局继承者包内的物品也许会丢失。但至少会保留一件。”

### T1默认关闭：正常继承
- 开关保持关闭，在上一个档包里放2件以上不同物品并保存；新开局选「继承者」。
- **预期**：完整继承包和全部内容，不丢东西、不给便签；日志无`Turbulence:`行。

### T2开启乱流：随机减少堆叠+固定种子
1. 打开「时空乱流模式」并点「应用」；确认`ModConfigs\deepspace_pawnshop_inheritance.json`出现`turbulence_mode=true`。
2. 在上一个档包里放可堆叠物品（如5个以上同种物品）和至少2个其他堆叠，保存；新开局选「继承者」。
3. **预期**：继承后包内物品总件数减少（但至少保留1个物品单位）；日志有`Turbulence: lowerRep=..., lossRatio=...%, totalUnits=..., targetLost=..., lostUnits=..., seed=0x..., lost=[...]`及`Turbulence notice note granted (postit)`；背包出现「时空乱流告知单」。
4. **固定种子**：不改上一个档，重新开一局选「继承者」——**预期**丢失结果、日志seed完全一致，不能靠重开新档刷结果。
5. 检查告知单tooltip：标题「时空乱流告知单」，正文“你遭遇了时空乱流，发生了一些意外。时空管理局深表遗憾。”，flavor“可能是敷衍。”。

### T3至少保留1件&不丢时无便签
- 包里只放1个物品单位（例如1件工具，或1个可堆叠物品只剩1个），开乱流模式后新开局继承。
- **预期**：该物品保留，不丢、不给便签；日志`Turbulence: nothing lost (...)`。
- 空包同理：只得到空包，无便签。

### T4阵营综合声望边界
- 公式：保存时存在的所有阵营声望等权平均（原版8个+其他Mod新增阵营）；平均+200时按20%比例向下取整丢失（最多丢20%，至少保留80%的物品单位；例如5件丢1件、3件丢0件）；平均0约丢40%；平均-200约丢60%。
- 若能用旧档把阵营声望调到接近200（或-200）后保存，再新开局验证对应比例；单个阵营变化也会影响平均值，全部阵营的id+声望还参与固定种子（日志`reps=[FACTION_...=...]`包含当时所有阵营）。
- 旧版本保存的历史快照（无`factionReps`列表）回退旧8个固定字段（全缺省=0）：平均0，约40%丢失比例，仍至少留1件；重新保存后记录当时全部阵营声望。
- 注意：声望取“上一个档保存时”的值；新档初始声望不参与。

### T7其他Mod新增阵营声望的兼容
- 如果同时启用了会新增阵营声望的Mod（它把新阵营加入`PlayerStore.storeReputations`）：保存后看日志`Turbulence: reps=[...]`是否包含该Mod的`factionId`；修改该阵营声望再保存，新开局的丢失结果/种子应随之变化。
- 若某Mod的阵营不在`storeReputations`中：它可以在`OnEnable`调用`InheritancePouchApi.RegisterTurbulenceReputationProvider("ID", () => value)`或`ModHelper.Lookup<Action<string, Func<int>>>("deepspace_pawnshop_inheritance", "register_turbulence_reputation_provider")`注册；`OnDisable`注销。保存日志应出现该id，且其值参与平均与种子。

### T5生效范围
- 开关打开时：进行中旧档用心智重编程器/其他Mod / API补特征继承→ **不触发乱流**；点「再领一次包」→只补空包，**不触发乱流**。
- 只有新开局选「继承者」继承上一个档的快照时才触发。

### T6告知单/日志异常排查
- 若没有出现告知单但确实丢了东西：查看日志是否有`Could not give the turbulence notice note`或`Could not place the turbulence notice note`（通常是背包已满）。
- 若乱流计算异常：日志会出现`Turbulence roll failed and was skipped: ...`，继承本身仍按正常流程完成。


### T8已有包时的继承（不追加第二只包）
1. **B档有空包+心智重编程器补「继承者」**（A档包里有几件东西并已保存）：装上特征后，B档不出现第二只包，A档包里的东西出现在B档原来那只空包里（摆放位置、堆叠、词条保留）；背包多一张便签「时空管理局便签」：“请注意查收。 ——by时空管理局”；日志`merged_into_existing`与`Notice note granted (already-has-pack, postit)`。
2. **B档已有非空包**：A档包里的东西依次落到柜台/随身栏，满了则进垃圾箱；仍不多出包，并给同样的便签；日志`spilled_to_store`。
3. **A档没有包/没保存过/包是空的**：B档（无论原来有没有包）不会多出包/东西；给便签「时空管理局便签」：“404！时空错误。无法与上一个时空链接。请不要保存！”；日志`Notice note granted (nothing-happened, postit)`。
4. 保存后开新档C选「继承者」：继承的都是B档原来那只包（carrier不变），不会凭空多出包。

---

## 8. 2026-12-29 晚间实机测试结果记录（含礼盒/兜底新改动）

> 本节记录 19:00–21:15 对本地新增改动（已有包非空时把溢出内容打包成圣诞礼盒、后柜台/外面柜台兜底、四处全满待投放队列、超科技储藏区放行）的实测结果。

### 已实测通过 ✅
- **T1** 乱流默认关闭：正常继承 6 件，无 `Turbulence:` 行。
- **T2** 乱流开启：槽22 6件 → `avgRep=0, lossRatio=40%, targetLost=2, lostUnits=2, seed=0x0BBEFF66E3F24AD8, lost=[salve x1, hydroreed_seed x1]`；告知单文案目检正确。跨重启重新保存槽19 再新开局，两次均为 `seed=0x2A6C9F65EA828A65, loss=[hydroreed_seed x1]`（固定种子通过）。
- **T3** 1 个物品单位：`Turbulence: nothing lost (totalUnits=1, targetLost=0, seed=0xDC9908675E2754EB)`，无告知单。（空包新开局分支未单独测。）
- **T4 部分**：`avgRep=0 → 40%`（6→丢2、4→丢1、1→丢0）；`avgRep=197 → lossRatio=20.3%`（6→丢1），取整与 197 实测通过。
- **T5**（`turbulence_mode=true` 下）：进行中旧档用心智重编仪补特征多次继承，无 `Turbulence:` 行；已有包时点「再领一次包」无 `Turbulence:` 行；无包档点「再领一次包」补发空包（uid=62，快照 0 件）无 `Turbulence:` 行、无告知单。
- **测试收尾**：用户确认“现在就测试收尾了”；以上已通过项作为 v1.2.0 的实测记录，未具备条件的项留待以后。
- **T6** 告知单正常显示；日志无 `Turbulence roll failed` / `Could not give/place the turbulence notice note`。
- **T8 场景1（已有空包合并）**：`merged_into_existing, sourceSlot=19, carrierUid=69435, existingUid=69435, movedItems=2`，便签 uid=93576。
- **T8 场景2（已有非空包溢出）**：
  - 旧散件逻辑曾实测 `spilled_to_store, spilledItems=6`，便签 uid=91171；
  - 新礼盒逻辑：后柜台放得下时 `Packaged N ... placed: back counter`，礼盒+便签落灰色后柜台台面；后柜台满时退到主仓库（`placed: main inventory`）；后柜台+主仓库+垃圾桶全满时礼盒完整落外面柜台（`placed: outside front counter`，uid=91185，便签 uid=91186）；
  - 双击礼盒：`Opened wrapped inheritance gift (uid=...): placed N of N`；保存→重载后 `Restored custom open handler for 1 wrapped inheritance gift box(es)` 且仍能正常打开；
  - 超科技储藏区（`hypertech_bay`）可放入继承者包（修复：允许宿主后代网格）。
- **其他**：多语言不再处理（用户决定）。

### 尚未测试（当前测试条件不具备，先记下）
1. **T4 负边界与取整边界**：平均声望 -200 → 60% 丢失比例未测（需能把全部阵营声望调到接近 -200 的档/手段）；3/5 件取整边界未专门测。
2. **T7 其他 Mod 新增阵营兼容**：需启用会新增阵营声望（进 `PlayerStore.storeReputations`）的 Mod，或注册 `RegisterTurbulenceReputationProvider` 的 Mod；验证 `reps=[...]` 含新阵营且改声望后种子/丢失结果变化。当前环境没有这类 Mod。
3. **T8 场景3（来源无包/没保存/空包）**：预期给 404 便签（`Nothing-happened`，`Notice note granted (nothing-happened, postit)`）；需构造一个“没有包/未保存/空包”的上一个档且避免其他有包快照抢占“最近保存”。
4. **四处全满 → 待投放队列**：需要同时塞满后柜台 + 主仓库 + 垃圾桶 + 外面柜台，触发 `Could not place the wrapped inheritance gift box ... queued N item stack(s) in a deferred gift box`，再腾出空位验证读档/保存前/醒来/卷帘门打开时 `Placed deferred wrapped inheritance gift (uid=..., ...)`。
5. **拆盒单件放不下的 `pending_loose_items` 兜底**：需要礼盒已在外柜台且打开时外面柜台放不下某件物品，之后腾空验证 `Placed deferred inheritance item ...`。
6. **礼盒落到垃圾桶的分支**：后柜台/主仓库满但垃圾桶有空时礼盒进垃圾桶（`placed: trash`）未实际触发。
7. **空包新开局乱流分支**：T3 的空包等价分支未单独测。
8. **设置窗口构建早期 NRE**：`Player.log` 偶发 `Could not build the reissue button: System.NullReferenceException ... PlayerStore..ctor`（其他 Mod 的 TreeNodeRender 补丁导致），按钮之后仍能正常构建/使用；可后续加保护。

---

## 9. 1.2.1实机测试单：轮椅模式（wheelchair_mode）

> 1.2.1 已构建安装到 `Mods\DeepSpacePawnshopInheritance\`（`manifest.xml` 1.2.1、DLL 66560 字节 SHA-256 `47ED03EB…`）；扫描器 `Refused=False / 176 方法 / 0 发现`。启动后「模组」→本Mod设置窗口应看到 3 个开关 + 1 个按钮：第 1 项「**每局自动发 1 个包**」（默认开启；原名「自动发放继承者包」，1.2.1 改名，配置键 `auto_grant` 不变）、第 2 项「时空乱流模式」（默认关闭）、第 3 项「**轮椅模式**」（**默认关闭**，提示为“默认关闭。开启后，新开局不选[继承者]特征，也会继承上一个存档的继承者包和物品。”）、下方「再领一次包」按钮。
>
> **开测前准备**：准备一个“上一个档”S、把要继承的物品（比如 2–3 件不同物品，含一个可堆叠的 5 个以上）放进它的继承者包并 **F5 保存**（确认它是最近保存的档）。建议先把 S 复制一份留底。

### W1 默认关闭：不选特征不继承（回归）
1. 确认「轮椅模式」保持**关闭**、点应用；`ModConfigs\deepspace_pawnshop_inheritance.json` 里没有 `wheelchair_mode=true`（或为 false）。
2. 新开局，特征页**什么都不选**进入。
- **预期**：只得到一只**空**的继承者包（和以前一样），没有从 S 继承任何东西；日志只有 `A fresh inheritance pouch was granted to this save (new game).`，**没有** `Wheelchair mode is on` / `Inheritance delivered (new game with wheelchair mode)` / `Decoded the pouch`。存档模组数据里没有 `wheelchair_run`。

### W2 开启轮椅模式：不选特征也继承（核心）
1. 设置里打开「**轮椅模式**」并点应用；确认 `ModConfigs\deepspace_pawnshop_inheritance.json` 出现 `wheelchair_mode = true`（以及 `auto_grant`、`turbulence_mode` 仍在）。
2. 新开局，特征页**什么都不选**（别选「继承者」），进入新档。
- **预期**：
  - 背包里出现继承者包，里面**正好**是 S 包里的东西（数量、堆叠、3×3 摆放、词条一致）；
  - 日志依次出现：
    ```
    [继承者]: Wheelchair mode is on: this new game was started without the [Inheritor] perk and will still inherit.
    [继承者]: Decoded the pouch from save slot <S> (<N> item stack(s), <K> feature(s)) via new game with wheelchair mode.
    [继承者]: Inheritance delivered (new game with wheelchair mode): from_snapshot, sourceSlot=<S>, carrierUid=<X>, deliveredUid=<X>.
    ```
  - 新档里没有「继承者」特征（角色没有因此多出特征），只在模组数据里有 `wheelchair_run=true`。
  - 悬停包确认名称/提示正常、估值=包内物品价值。
3. 在新档里调整包内容后 **F5 保存**：日志应为 `Saved pouch snapshot for slot <M>: ...`，之后不带特征再开一局（开关仍开）应继承新档里的内容（`sourceSlot=<M>`）——验证轮椅模式局能继续传递。

### W3 轮椅模式局的后续行为（每局只结算一次 + 存档持久化）
1. 在 W2 新档里保存后**退出到主菜单再载入该档**。
- **预期**：不会再多出一只包、没有新的 `Inheritance delivered` / `Decoded`；`describe_status`（或其他Mod读取）里 `wheelchairRun=True; inherited=True; pending=False`。
2. 在这个档里继续玩到第二天醒来/开关卷帘门/再保存几次。
- **预期**：无重复发放；包还在原地。
3. 保存这个档（作为“上一个档”S2），然后**关掉轮椅模式**、新开一局不选特征。
- **预期**：恢复成只发**空**包（`A fresh inheritance pouch was granted to this save (new game).`），**不继承** S2——验证开关关闭即恢复原行为；而 S2 本身（轮椅模式局）不受影响。

### W4 不追溯旧存档
1. 打开「轮椅模式」；载入一个**以前保存过、没有「继承者」特征、也没有 `wheelchair_run` 标记**的旧档副本（最好它自己已经有一只包；不要用主力档）。
- **预期**：行为不变——没有 `Wheelchair mode is on` / `Inheritance delivered (new game with wheelchair mode)`；不会因为它空着就从别的档搬东西进来；也不会多出一只包或 404 便签（如以前会发空包则照常只发空包）。
2. 同一开关下，用「再领一次包」按钮：没有包时仍只补一只**空**包（日志 `A replacement inheritance pouch was granted (settings button)`，不走 pending inheritance）。

### W5 组合：轮椅模式 + 时空乱流模式
1. 两个开关都打开；新开局不选特征。
- **预期**：照常继承 S，且按新开局规则结算乱流——日志出现 `Turbulence: ...`（`seed=0x...`、`lost=[...]`），真的丢了东西会给「时空乱流告知单」；再开一局结果（seed/丢失物品）一致。

### W6 组合：轮椅模式 + 自动发放关闭 / 选特征
1. 关掉「每局自动发 1 个包」（原名「自动发放继承者包」），开着「轮椅模式」，新开局不选特征。
- **预期**：照常继承 S（不受 `auto_grant` 影响）；不会因为自动发放关闭而少东西。
2. 开着「轮椅模式」，新开局**同时选中「继承者」特征**。
- **预期**：走正常有特征的新开局继承，日志是 `Inheritance delivered (new game with starting perk): ...`（不是 wheelchair 版本），不会多出一只包。
3. （可选）上一个档无包/空包时开轮椅模式新开局：按原规则得到空包 + 404 便签（`Inheritance delivered (new game with wheelchair mode): fresh_empty ...`、`Notice note granted (nothing-happened, postit)`）。

### 日志排查关键词
`Wheelchair mode is on`、`new game with wheelchair mode`、`not the starting perk and this run was not started with wheelchair mode`（应只在 W3/W4 这类本不该继承的路径出现）、`wheelchair_run`（存档模组数据键）、`Could not register the mod settings`（设置注册失败）。
