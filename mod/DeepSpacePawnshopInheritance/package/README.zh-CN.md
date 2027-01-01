# 继承者（Deep Space Pawnshop: Inheritor's Pack）

> 模组列表显示名：**继承者**（固定中英双语名称）；发放的物品：**继承者包**（Inheritor's Pack）。

适用于**Probably Stolen 1.0.2.x**（当前游戏版本1.0.2.2）。不声明任何能力，扫描器零发现。当前版本**1.2.1**。

## 这个Mod做什么

- 新增一只**指定的**小腰包物品「**继承者包**」：外观、大小和属性都沿用原版最小的存储器——普通腰包（`fanny_pack`）（**3×3格**、可装备、战斗中可用），但使用独立物品ID `deepspace_pawnshop_inheritance.pouch`。一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你，不要小看它。
- **任意存档都能拿到它**：新开一局、或载入任意旧存档时，如果这一局还没有拿到过、也还没有继承过，且设置里的「每局自动发 1 个包」是开启的（**默认开启**），会自动把一只空的继承者包放进你的随身背包（每局只发一次；删掉、卖掉或被回收后不会自动补发）。
- **它和普通腰包一样可以放进别的地方**：继承者包可以放进其他背包/腰包（`BACKPACK_TAG`）或储藏区/走私仓/暗格（`storage_bay`系列、`smuggler_bay`系列、`dumping_ground_stash`）。它在哪儿不影响继承——继承只在乎它里头有什么。锁箱、储物柜、冰箱、工具箱、机器、枪械槽等特殊容器仍按原版规则拒绝背包。
- **包里只禁止储物类（背包、储藏区、暗格等）**：
  - 按标签排除包类：`BACKPACK_TAG`、`backpack`、`POUCH_TAG`（腰包、背包、挎包、模块挂包、继承者包自己）；
  - 按物品ID排除真正的储物容器：储藏区系列（`makeshift_storage_bay`、`storage_bay`、`storage_bay_large`、`storage_bay_gun`、`storage_bay_chem`、`machine_bay`、`machine_bay_ext`、`hypertech_bay`）、走私仓/暗格（`smuggler_bay`、`smuggler_bay_mod`、`smuggler_bay_mini`、`dumping_ground_stash`）、锁箱/柜子（`sec_box`、`eng_box`、`med_box`、`evidence_box`、`service_box`、`lou_locker`）。
  - **其他东西只要尺寸能放进3×3就都能放**：种子包、预置容器（营养果种子包等）、瓶子打印机、加热板、搅拌机、工具箱、义体扫描仪、报废机器、捕鼠夹、工具、瓶罐、食物、钥匙卡……都按原版尺寸规则说话（`CONTAINER_TAG`不再一刀切排除）。
- **新游戏特征「继承者」**：正面特征，**消耗2点特征点**。描述：*“你继承了一些东西，这不是来自于大自然的馈赠，而是你自己的努力。”*
- **容量是硬限制**：包本身只有3×3格，能装多少完全由游戏原本的网格规则决定，装不下就是装不下。
- **包本身价格是0**：防止“领包→卖掉→再领→再卖”反复刷钱；包内物品仍按自身价值计算（旧档/旧快照里的包在读档/解码时会自动把价格归零）。
- **提示框文字**：
  - 蓝色：`储物类（背包、储藏区、暗格等）禁止放入此包。`
  - 绿色：`装入物品并保存进度后，以[继承者]的特征开始新游戏。它会带着里面的物品一起过去。`
  - 白色：`一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你。不要小看它哦。`

## Mod设置

在游戏「模组」界面的本Mod设置窗口里有四项：

1. **每局自动发 1 个包**（开关，**默认开启**；原名「自动发放继承者包」，1.2.1 改名）：
   - 开启：打开没有继承者包且尚未继承过的存档（旧档，或没选特征的新档）时，自动发一只空的继承者包。
   - 关闭：进入**任何存档**都不会再自动发包。通过「继承者」特征进行的正常继承不受影响。
2. **「再领一次包」按钮**：
   - 当前存档里**没有**继承者包时（例如你把它删了，或丢进垃圾箱并被回收了），点一下补发**一只**；如果这一局有尚未结算的「继承者」继承，会先走正常继承流程（带着上一个档包里的东西），否则补发一只空的继承者包。
   - 当前存档里**已经有一只**继承者包时（无论在你身上、别的背包里、储藏区里、垃圾箱待回收区，还是暗格里），按钮不会重复发放，只提示已有一只。连续狂按也只会有一只。
   - 手动补发与自动发放开关无关，开关关着也能用。补发后的包会成为这一局继续传递的那只，并标记继承已结算，避免之后又通过特征/其他Mod多出一只。
   - 没进存档时按钮只会提示先进入存档。
3. **时空乱流模式（Beta）**（开关，**默认关闭**，进阶模式，不消耗特征点）：
   - 提示：新开局继承者包内的物品也许会丢失。但至少会保留一件。
   - 只在**新开局**选「继承者」继承上一个档的包时触发；按上一个档保存时所有阵营声望的等权平均决定丢失比例（含原版与其他Mod新增阵营；平均+200约20%，0约40%，-200约60%，线性；目标件数向下取整），物品以堆叠为单位等概率减量，至少保留1个物品单位。
   - 兼容口子：保存时自动采集`PlayerStore.storeReputations`中所有阵营（含其他Mod新增）；自定义声望可用`InheritancePouchApi.RegisterTurbulenceReputationProvider(id, Func<int>)`注册（无需注册已在storeReputations里的阵营）。
   - 真的丢了东西会额外给一张原生便签（postit）「时空乱流告知单」：标题为该名称，正文为“你遭遇了时空乱流，发生了一些意外。时空管理局深表遗憾。”，flavor为“可能是敷衍。”。
   - 种子固定：由上一个档快照的runID / runNumber /槽号/包uniqueId /包内直接堆叠/保存时全部阵营的`factionId+声望`（按factionId排序固定顺序，含其他Mod阵营）哈希得到，不含保存时间；旧快照缺`factionReps`时回退旧8个原版字段（缺省0）。
4. **轮椅模式**（开关，**默认关闭**，1.2.1）：
   - 提示：默认关闭。开启后，新开局不选[继承者]特征，也会继承上一个存档的继承者包和物品。
   - 开启后**下一局新开局**（不选「继承者」特征也行）会照常走完整继承流程：从最近保存的那个存档继承继承者包与全部内容（有上一个档包为空/无包时照样给空包、404便签等原有规则）；乱流模式若同时开着也会照常按新开局结算。
   - 只在**新开局**时生效：开启的那一刻会在这一局开档时往存档的模组数据里写标记`wheelchair_run`，之后这一局和带「继承者」特征的局一样继续传递继承；**已经存在的旧存档不会被追溯**（开着轮椅模式去读老档不会突然继承）。
   - 开关不会自动关闭：只要开着，之后每次新开局（没选特征）都会继承；不需要时请自己在设置里关掉。

## 正常用法

1. 启用Mod并重启游戏。在**任意一个存档**里找到「继承者包」（自动发放，或在设置里点「再领一次包」；F9调试菜单的Spawn栏也有一个`Inheritance Pouch`调试按钮）。
2. 往包里放你想带走的东西（不能放储物类；种子包、机器、工具等只要放得下都能放）。
3. **保存进度**（睡觉、自动存档、F5快速存档、暂停菜单保存都算）。
4. 回到主菜单，**新开一局**，在特征页选中「**继承者**」（2点）。
5. 进入新档——那只继承者包会连同保存时的全部内容一起出现在你的随身背包里（堆叠数量、成色/耐久等词条、水质/纯度、弹药、改装配件、锁定状态、种子基因特性、钥匙卡破解记录等都在）。

之后可以继续循环：在新档里调整包内容→保存→再开新档选「继承者」→继续继承。

## 被删掉/被回收了怎么办？

- **删掉了，但还没保存就退出/读档**：回到上次保存的状态，包还在。
- **删掉了并保存了，再进这个档**：不会自动再发（自动发放每局只发一次）。
- **想再要一只**：打开模组设置，点「再领一次包」。只会在当前存档确实没有包时补发一只，不会按一次给一只。
- **不想再被自动发包**：在模组设置里关掉「每局自动发 1 个包」。

## 「上一个档」是哪一局？

Mod会在**每次保存**时，把当前存档里属于本局的继承者包连同合法内容快照下来，按**存档槽**存放在：

```
%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat
```

（游戏自带Easy Save序列化后再Base64的文本，上一版留作`inheritance_snapshots.bak.dat`；只通过`ModHelper`的模组文件辅助方法读写，不需要`files`能力。）

- 开新档时，「上一个档」=所有存档槽里**最近一次保存**的那个槽。
- 在已有存档里补特征时，「上一个档」= **除当前槽以外**最近一次保存的槽（不会把自己继承给自己）。
- 如果上一个档里没有继承者包（比如被删掉后保存了），新档拿到的是一只空的继承者包。
- 快照只包含合法内容：储物类物品（背包/腰包/真正的储物容器）以及放在它们里面的东西会被跳过，不会传给新档（所以即使旧版快照里套了包，也不会带进新档）。

## 进行中的存档&与其他Mod的兼容接口

**没有特征就没有继承。**进行中的旧存档即使有继承者包，只要这一局没有「继承者」特征，就**不会**从上一个档继承任何东西。要让它继承，必须通过其他方式把特征加进这一局：

1. **心智重编程器（原版物品）**：本Mod给特征设置了`mindEditable = true`，并修补了`MindReprogrammerHelper.GetEditablePerks`（原版只列原版特征），所以列表里会出现「继承者」（消耗2格充能）。装上它的瞬间，Harmony后置补丁会立即结算继承。
2. **任何直接往`PlayerStore.Instance.startingPerks`里加`deepspace_pawnshop_inheritance.inherited_pouch`的Mod**：会在下一次保存前、每天早上醒来、卷帘门打开、以及任何一次读档时自动发现并结算继承，不需要对方知道本Mod。
3. **主动调用公开API**（引用本DLL时）：

```csharp
using DeepSpacePawnshopInheritance;

InheritancePouchApi.IsPerkActive();          // 这一局有没有「继承者」特征
InheritancePouchApi.HasInherited();          // 是否已经结算过继承
InheritancePouchApi.HasPendingInheritance(); // 有特征且尚未结算
InheritancePouchApi.GrantPerk();             // 给这一局加上特征（随存档保存）
InheritancePouchApi.DeliverInheritance();    // 特征已激活时立即结算；这次调用放入了包返回 true
InheritancePouchApi.GrantPerkAndInherit();   // 加特征并立即结算
InheritancePouchApi.DescribeStatus();        // 诊断字符串
```

不硬引用DLL时，用`ModHelper.Lookup<Func<bool>>`取本Mod暴露的服务（模组ID `deepspace_pawnshop_inheritance`）：`is_perk_active`、`has_inherited`、`has_pending_inheritance`、`grant_perk`、`deliver_inheritance`、`grant_perk_and_inherit`（以及`describe_status`为`Func<string>`）。

说明：如果补特征时这一局**已经有自己的继承者包**，不会再生成第二只包——原包为空时把上一个档包里的东西原样搬进这只空包；原包不为空时把上一个档包里的东西打包进一个圣诞礼盒，礼盒和“请注意查收。 ——by时空管理局”便签优先放到后柜台里的台面上；后柜台放不下时，完整的礼盒按 主仓库（24×10）→ 垃圾箱 → 外面柜台（卷帘门外）的顺序放下。双击礼盒后盒子消失，里面的原物品掉在礼盒所在台面上；某件物品放不下时按 主仓库 → 垃圾箱 → 外面柜台 的顺序兜底。外面柜台只是固定 18×4 格（交易界面的翻页是临时页，不能长期存放）；若所有这些位置全满，礼盒/物品会暂存在 Mod 的 ModData 队列里，不会丢弃，之后自动重试补放。上一个档没有包/没保存/包为空时只补特征并给“404！时空错误。无法与上一个时空链接。请不要保存！”便签；同一局里继承只结算一次。用「再领一次包」手动补发的包会把继承标记为已结算，因此之后不会再多出一只。

**关于心智重编程器的重要提醒：**

- 用「移除」摘掉「继承者」特征，**不会**重置这一局已经结算过的继承，也**不会**收走或删除你已经拿到的继承者包；重新装上也不会再次触发继承（每局只结算一次）。
- 想测试“进行中存档补特征→立刻继承”，请用**没有「继承者」特征、也还没有继承过**的旧档副本，并确认心智重编程器有至少**2格充能**且不在冷却中。充能不足或冷却时，费用2的特征的「添加/移除」按钮会变灰不可点。

## 实现要点（1.0.2性能减负+ 1.0.3规则/改名+ 1.0.4设置与补发+ 1.1.0时空乱流）

- **包内规则（1.0.3）**：内部网格的`mayInventoryAddItemFunc`换成专用规则（只接受已拥有且非储物类物品），再加`MayHaveValidInventorySlot`后置+ `UncheckedAccept`前置两个极轻Harmony闸门（腰包网格带运行时标签`DS_INHERITANCE_POUCH_GRID_TAG`快速返回）；读档解码期间放行。快照/解码时同样剔除储物类节点。
- **包本身可放进别处（1.0.3）**：`MayHaveValidInventorySlot`前置只针对继承者包、且只对“其他背包/腰包主网格、储藏区/走私仓/暗格”返回允许，其余容器继续走原版规则。
- **设置与补发（1.0.4）**：`ModConfig`定义`auto_grant`（默认true）；后置修补`ModConfigWindow.Open`，只给本Mod的设置窗口追加「再领一次包」按钮与状态文字。补发逻辑在`InheritanceManager.ReissuePouch`，补发前会在整个商店（含随身/雇佣兵/垃圾箱待回收区/暗格）查找是否已有继承者包，有就拒绝。
- **已有包时的继承（1.1.0 / 1.2.0）**：`DeliverInheritance`在`alreadyHasPouch`时不再追加第二只包：`GetPackInventory`判断原包是否为空，空则`MergeIntoEmptyPack`用`Expel` + `UncheckedAccept`原样搬入（保留3×3摆放）；非空则`SpillPackItems`把溢出内容打包进圣诞礼盒（`gift`，内容以编码快照存在ModData `wrapped_gift_<uid>`，双击自定义回调拆出原物品）。礼盒和便签优先放后柜台台面（`MoveItemToBackCounter`），放不下按 主仓库（`MoveItemToInventory`，24×10）→ 垃圾箱（`MoveItemToTrash`）→ 外面柜台（`MoveItemToFrontCounter`）整个放下；四处全满时礼盒/单件物品进入 `pending_wrapped_gifts` / `pending_loose_items` 待投放队列，在读档/保存前/醒来/开门时自动重试补放。读档时`OnGameLoadedLate`为带 `DS_INHERITANCE_WRAPPED_GIFT_TAG` 的礼盒重挂双击回调。无东西可继承时给“404！时空错误。无法与上一个时空链接。请不要保存！”便签，已有包时给“请注意查收。 ——by时空管理局”便签（均为原生`postit`）。
- **其他（1.2.0）**：继承者包可放进超科技储藏区（`hypertech_bay`）等带标签页的储藏区（放行检查改为允许宿主任意后代网格，原版会拒绝`BACKPACK_TAG`）；溢出兜底顺序改为 主仓库 → 垃圾箱 → 外面柜台。
- **轮椅模式（1.2.1）**：`ModConfig`定义`wheelchair_mode`（默认false）；`OnNewGameStarted`在没选特征但开关开启时把`wheelchair_run`写进这一局的模组数据，再走原有的`DeliverInheritance("new game with wheelchair mode", true)`。继承判定由`IsInheritanceAllowed()`统一给出（`IsPerkActive() || IsWheelchairRun()`），替换了`HasPendingInheritance`、读档`OnGameLoadedLate`、周期检查`OnPeriodicCheck`、保存前`OnGameSaving`、`ReissuePouch`、`EnsureInheritance`与`DeliverInheritance`硬闸门里的特征判断；`IsPerkActive()`本身仍只表示是否选了特征（公开API不变）。旧存档没有`wheelchair_run`标记，所以不受开关影响。
- **时空乱流（1.1.0）**：`Turbulence.cs`在`SaveManager.DecodeNodes`之前修改快照节点堆叠数量并剔除减到0的堆叠节点；`SlotSnapshot`新增`runID` / `runNumber`、`factionReps`动态列表（`factionId` + `reputation`，保存时采集`PlayerStore.storeReputations`全部阵营+已注册provider，按factionId排序）和旧的8个固定字段作兼容回退；丢失比例由全部阵营声望的等权平均计算（+200=20%、0=40%、-200=60%，向下取整，至少留1件）；种子包含全部阵营id+声望（v3前缀）。仅`newGame=true`的`DeliverInheritance`生效；成功放包后若真的丢了东西，`ModHelper.SpawnItem("postit")`生成告知单。
- **首次保存空引用修复/词条不重复**：编码前确保`PlayerStore.savedItemFeatureList`存在；解码后先清掉工厂重建的词条再挂回快照里的权威词条列表。
- **不改存档槽文件**：只通过`ModHelper`的模组数据与文件辅助方法读写自己的数据；快照损坏时自动回退备份。

## 安装/卸载/存档安全

- **安装**：把本文件夹（`manifest.xml`、`DeepSpacePawnshopInheritance.dll`、`Localization/`、`Textures/`、`preview.png`）放进`Probably Stolen\Mods\`，启动游戏，在「模组」菜单里选中并「审核并启用/ Activate」，然后重启游戏。
- **卸载前**：先确认继承者包是空的（或把里面的东西拿出来）。卸载后游戏不认识`deepspace_pawnshop_inheritance.pouch`，读档时包会变成「未知」占位物品，且里面的东西不会被恢复。已复制到新档里的普通物品不受影响；存档里的特征ID会保留但无效果。
- **Harmony补丁**：共6个补丁类（2个心智重编程器、2个包内闸门、1个包可放进背包/储藏区、1个设置窗口追加按钮）。

## 实测记录

- **1.0.0 / 1.0.1**：游戏1.0.2.2 + 47个创意工坊Mod，特征显示、「继承者」改名与描述、2点消耗、容量拒绝、保存/继承、词条不翻倍、无特征不继承、进行中存档用心智重编程器/其他Mod / API补特征后继承等全部通过（详见工作区`TESTING.zh-CN.md`）。
- **1.0.2**：仅性能减负（网格闸门3 → 2、网格标签快速返回），行为不变。
- **1.0.3 / 1.0.4**：已构建、扫描器自检`Refused=False / 能力空 / 0 发现`；规则、按钮、开关与补给流程已按用户实测记录在`TESTING.zh-CN.md`第6节。
- **1.1.0**：新增「时空乱流模式」（默认关闭）、旧快照兼容的全阵营声望/稳定种子字段、原生便签「时空乱流告知单」；扫描器153方法/ 0发现；核心项已实机验证（见`TESTING.zh-CN.md`第8节）。
- **1.2.0**：已有非空包溢出改为打包进圣诞礼盒（放后柜台→主仓库→垃圾箱→外面柜台；双击打开掉回台面；四处全满进待投放队列稍后补放）；溢出兜底顺序改为主仓库→垃圾箱→外面柜台；继承者包可放进超科技储藏区；扫描器171方法/ 0发现；主要路径已实机验证，少数条件不具备的项见`TESTING.zh-CN.md`第8节末尾。
- **1.2.1**：新增「轮椅模式」开关（默认关闭）：开启后下一局新开局不选「继承者」特征也能走继承流程（新开局写入`wheelchair_run`标记，仅对新开局生效，旧存档不受追溯）；设置里原「自动发放继承者包」开关改名为「**每局自动发 1 个包**」（配置键`auto_grant`不变，英文 Automatically grant 1 pack per run）；新增本地化键`config_wheelchair_label`、`config_wheelchair_tooltip`（共29键）；扫描器176方法/ 0发现；**待实机验证**（`TESTING.zh-CN.md`第9节）。
