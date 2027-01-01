# 项目总结：继承者（Deep Space Pawnshop: Inheritor's Pack）

> 命名：Mod列表显示名为**「继承者」**（`manifest.xml`的`<Name>继承者 Inheritor</Name>`，固定中英双语），它发放的物品名为**「继承者包」**（Inheritor's Pack）；日志前缀随之变为`[继承者]:`。

> 最后更新：2027-01-01  
> 当前版本：**v1.2.1**（2027-01-01：新增设置项「轮椅模式」、设置项改名「每局自动发 1 个包」；已构建并安装到游戏、扫描器自检通过；**2027-01-01 14:11 已上传更新到 Steam 创意工坊同一公开物品** 3865524584（file_size=759395）；GitHub 已推送 commit `5637750`；**轮椅模式/改名的新功能仍待用户进游戏实机验证**，测试单见 `TESTING.zh-CN.md` 第 9 节）  
> 上一发布版本：v1.2.0（2026-12-29 晚间测试收尾，已发布到 Steam 创意工坊并公开；剩余条件不具备的待测项记在 `TESTING.zh-CN.md` 第 8 节）  
> Steam 创意工坊：[继承者 Inheritor（物品 ID 3865524584）](https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584)（`visibility=0` 公开）  
> 适用游戏：Probably Stolen **1.0.2.x**（当前1.0.2.2）

---

## 1. 项目目标与现状

为Probably Stolen做一个新游戏特征「**继承者**」（Inheritor，2点特征点）：新开一局选中它，就能把上一个存档里的「**继承者包**」（一只3×3的指定小腰包）连同内容带进新档。给进行中的旧存档留了兼容口子（心智重编程器/其他Mod加特征/公开API），并提供了设置开关与手动补发按钮。

**当前状态：**

- Mod源码与构建：`E:\opencode\ps-deepspace-pawnshop\mod\DeepSpacePawnshopInheritance\`
- 已安装到游戏：`C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\`
  - `manifest.xml`版本1.2.1、`DeepSpacePawnshopInheritance.dll`（66560字节，SHA-256 `47ED03EB…`）
  - `Localization/{zh,en}.csv`（各29键）、`Textures/Items/pouch_perk_icon.png`、`preview.png`、`README*.md`
- 官方扫描器自检（`tools\scanharness`，v1.2.1）：`Refused=False`、能力空、`MethodsScanned=176`、`Findings=0 / HardFlags=0 / Pending=0`
- 游戏内日志：`Harmony: 5 method(s) patched`（6个Harmony补丁类，其中两个补丁挂在同一个方法`MayHaveValidInventorySlot`上）——v1.2.1 没有新增补丁类
- **已发布 Steam 创意工坊（公开，当前线上 v1.2.1）**：
  - 物品 ID：`3865524584`；标题：`继承者 Inheritor`；`visibility=0`（公开）
  - 物品页：https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584
  - Steam Web API `ISteamRemoteStorage/GetPublishedFileDetails` 复核（2027-01-01 14:11 更新 v1.2.1 后）：`result=1`；`time_created=2026-12-29 10:12:07`、`time_updated=2027-01-01 14:11:55`（本地时间）；`file_size=759395` 字节；`workshop_log.txt`：`Uploaded new content ( ManifestID 7917839995182686783 ) for item 3865524584`、`Upload finished for workshop item 3865524584 : OK`。说明为 v1.2.1（功能段按用户文案重写，含「★ 更新新增模式：轮椅模式」、英文同步、版本号 v1.2.1），`changenote` 为 v1.2.1 中英说明
  - 发布用本地文件：`E:\opencode\ps-deepspace-pawnshop-release\`（`workshop\workshop.vdf` 已写入 `publishedfileid=3865524584` 与 `visibility=0`；`workshop\DeepSpacePawnshopInheritance\` 与 `DeepSpacePawnshopInheritance\` 均为 1.2.1 内容；`DeepSpacePawnshopInheritance-v1.2.1.zip` 733603 字节）
  - 后续更新同一物品：改 `workshop.vdf` 的 `changenote`（需要时先 bump `manifest.xml` 的 `ModVersion`）后用 `C:\steamcmd\steamcmd.exe +login bluemiyaki +workshop_build_item <workshop.vdf路径> +quit` 上传（steamcmd 已缓存凭据），或双击 `workshop\upload_workshop_public.bat`；**不要把 `publishedfileid` 改回 0**，否则会新建物品。注意 VDF 的 description/changenote 里不能出现英文双引号（`\"` 也不行，会导致 `KeyValues Error` 解析失败，v1.2.1 实测踩过）
- 测试存档（槽11、16–21等）和`ModData\deepspace_pawnshop_inheritance\`测试快照仍在，由用户决定何时清理
- 本地 GitHub 仓库 `https://github.com/yayayoungy/probably-stolen-inheritor` 已公开；v1.2.1 已提交并推送（`5637750` v1.2.1: 新增轮椅模式开关；设置项改名「每局自动发 1 个包」；同次推送也带上了之前本地领先的 `aa61ed6`、`0d1cfa6` 两个提交）

---

## 2. 当前功能与规则（v1.2.1）

### 物品「继承者包」
- 独立物品ID：`deepspace_pawnshop_inheritance.pouch`；工厂复制原版`fanny_pack`（3×3、可装备、`isCombatBackpack`、`BACKPACK_TAG`/`CONTAINER_TAG`/`IMPORTANT_TAG`/`backpack`/`equippable`、自身标签`DS_INHERITANCE_POUCH_TAG`，网格带运行时标签`DS_INHERITANCE_POUCH_GRID_TAG`）。
- 文案：名称「继承者包/ Inheritor's Pack」，白色说明“一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你。不要小看它哦。”；蓝色“储物类（背包、储藏区、暗格等）禁止放入此包。”；绿色“装入物品并保存进度后，以[继承者]的特征开始新游戏。它会带着里面的物品一起过去。”
- **包本身价格0**：`PouchFactory.ZeroPouchValue`将`unitValue`/`unitBaseValue`/`lateUnitValue`/`backupUnitValue`置0，防止“再领一次包→卖掉”刷钱；`OnGameLoadedLate`/`OnGameSaving`/`TryDecodeSnapshot`会归一化旧档和旧快照里的包价格（旧版本是50）。包内物品仍按自身价值计算。

### 包内规则（1.0.3方案A）
- 只禁止储物类：
  - 按标签：`BACKPACK_TAG`、`backpack`、`POUCH_TAG`（所有腰包/背包/挎包/模块挂包/继承者包自己）
  - 按物品ID：储藏区系列（`makeshift_storage_bay`、`storage_bay`、`storage_bay_large`、`storage_bay_gun`、`storage_bay_chem`、`machine_bay`、`machine_bay_ext`、`hypertech_bay`）、走私仓/暗格（`smuggler_bay`、`smuggler_bay_mod`、`smuggler_bay_mini`、`dumping_ground_stash`）、锁箱/柜子（`sec_box`、`eng_box`、`med_box`、`evidence_box`、`service_box`、`lou_locker`）
- 其他全部按原版尺寸：种子包、预置容器、瓶子打印机、加热板、搅拌机、工具箱、义体扫描仪、报废机器、捕鼠夹、工具、瓶罐、食物、钥匙卡等，只要放得进3×3就允许（不再一刀切排除`CONTAINER_TAG`）。
- 多层执行：包网格专用`mayInventoryAddItemFunc`（`PouchAcceptsItem`）+ `MayHaveValidInventorySlot`后置闸门+ `UncheckedAccept`前置闸门（读档解码`SaveManager.IsDecoding`期间放行）+快照/解码剔除储藏类节点（`FilterStorageLikeNodes`）。

### 包本身可存放的位置（1.0.3）
- 可放进其他背包/腰包主网格（`BACKPACK_TAG`/`backpack`）和储藏区/走私仓/暗格（`StorageBayIds`）。
- 锁箱、储物柜、冰箱、工具箱、机器、枪械槽等仍按原版规则拒绝背包。
- `MayHaveValidInventorySlot`前置补丁`PouchMayBeStoredInBagPatch`只对继承者包、且只对上述合法“家”的网格主网格放行；并重复做原版安全检查（insert lock、不在自己内部、已拥有、容器已拥有）。

### 特征「继承者」与继承
- 特征ID `deepspace_pawnshop_inheritance.inherited_pouch`，正面，2点，`mindEditable=true`。
- 补丁：`GetEditablePerks`后置（让心智重编程器列出）、`Apply`后置（装上立即结算）。
- 门控：没有特征不继承；结算点`OnNewGameStarted`、`OnGameLoadedLate`、`OnWakingUpEarly`、`OnShutterOpenedEarly`、`OnGameSaving`保存前兜底、心智重编程器Apply、公开API。**1.2.1 起**统一走`IsInheritanceAllowed()` = `IsPerkActive() || IsWheelchairRun()`：开启「轮椅模式」后新开局即使没选特征，也会在开档时写入模组数据`wheelchair_run=true`并照常走上述继承（仅新开局；旧存档没有该标记、不受影响）。`IsPerkActive()`本身仍只代表特征是否激活（公开API语义不变）。
- 快照：每次保存通过`SaveManager.EncodeNodes(pouch)` + `ItemFeature`列表，ES3→Base64写入`ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`（上一版`.bak.dat`）；按槽记录最近保存时间。新游戏取所有槽最近保存者；进行中存档补特征取除当前槽外最近保存者。
- 解码：`SaveManager.DecodeNodes` →逐项执行读档后置加载步骤→重分配`uniqueId` →清除工厂重建词条→重映射并挂回快照词条→ `MoveItemToInventory`；快照/解码都会`FilterStorageLikeNodes`。
- 「上一个档」没有包或无快照：给一只全新的空继承者包（`fresh_empty`）；解码失败也回退空包并warning。
- 同一局继承只结算一次（`inherited`标记）；已有自己包的存量存档补特征时**不再发第二只包**：原包为空则把上一个档包内容原样搬入（保留3×3摆放/词条）；原包非空则把内容打包进原版圣诞礼盒（`gift`，自定义双击打开逻辑，内容以快照形式存于 ModData `wrapped_gift_<uid>`，读档时 `OnGameLoadedLate` 依 `DS_INHERITANCE_WRAPPED_GIFT_TAG` 重挂回调），礼盒与便签优先放到后柜台台面（`MoveItemToBackCounter`）；后柜台放不下时礼盒按 主仓库（`MoveItemToInventory`，24×10）→ 垃圾箱（`MoveItemToTrash`）→ 外面柜台（`MoveItemToFrontCounter`）整体放下，双击后原物品掉到礼盒所在台面，单件放不下按 主仓库→垃圾箱→外面柜台 兜底；四处全满时礼盒/单件进 ModData 待投放队列（`pending_wrapped_gifts` / `pending_loose_items`），在读档/保存前/醒来/卷帘门打开时自动补放，不丢弃。外面柜台本身是固定18×4格（谈判界面的翻页是临时页，不能长期存放）。并给原生便签“请注意查收。 ——by时空管理局”；上一个档无包/未保存/空包时给原生便签“404！时空错误。无法与上一个时空链接。请不要保存！”，不追加包（原包仍为carrier）。
- 1.2.0：继承者包可放进超科技储藏区（`hypertech_bay`）等带标签页的储藏区（`IsAllowedPouchHome` 改为允许宿主任意后代网格）；溢出兜底顺序改为 主仓库→垃圾箱→外面柜台；礼盒落点与待投放队列见上。

### 设置（1.0.4，`ModSettings.cs`）
- `ModConfig.For(ModId).Define("auto_grant", true, "继承者包", …)`：开关「每局自动发 1 个包/ Automatically grant 1 pack per run」（原名「自动发放继承者包/ Automatically grant the Inheritor's Pack」，1.2.1 改名；配置键仍为`auto_grant`），**默认开启**。
  - 关闭后`EnsureAutoGrant`直接返回，任何存档不再自动发空包；`DeliverInheritance`（特征正常继承）不受影响；按钮也不受影响。
  - 重新打开不会立刻发，等下一次触发（读档/新档/新一天醒来/卷帘门打开）。如果该局`granted=true`（以前发过后来丢了），开关重开也不会再发，只能点「再领一次包」。
- 按钮「再领一次包/ Get Another Pack」：`ModConfigWindow.Open`后置补丁`ModConfigWindowOpenPatch`只给本Mod设置窗口注入一行按钮+状态文字（`ModSettings.AddReissueControl`，用`CustomUIBuilder`构造并插到滚动区与底部按钮之间）。
  - `InheritanceManager.ReissuePouch`：查全店（`EmporiumEntry.GetAllItems()`含垃圾箱待回收区等+ `hirelingInv` + `HiddenStashHelper.GetParkedItems()`）是否已有包；有→ `AlreadyPresent`，只提示“当前存档已有一只继承者包，未重复发放。”
  - 没有包时：若特征激活且`!HasInherited()` →先走`DeliverInheritance("reissue button", false)`（继承上一个档内容，上一个档没包则空包）；否则生成一只新的空包，写`carrier_uid`、`granted=true`、`inherited=true`（防止之后特征/API再多出一只）。
  - 没进存档→ `NoRunLoaded`；物品栏满放置失败→ `Failed`；并发保护`busy`。
  - 已从日志确认：垃圾箱回收后保存快照为`no pouch in this save`；新的一天没有自动发；设置按钮补发`uniqueId=69435`；保存为`0 item stack(s), 0 feature(s)`；之后用户复测再点只收到“已有一只包”的提醒。
- 1.1.0新开关「时空乱流模式」（`turbulence_mode`，默认false）：仅`newGame=true`的`DeliverInheritance`且开关开启时触发；保存时自动采集`PlayerStore.storeReputations`全部阵营（含其他Mod新增）+已注册provider；全部阵营等权平均线性映射[-200,200]→[60%,20%]丢失比例（平均+200=20%，0=40%，-200=60%，向下取整）；固定种子（不含savedAt，v3格式）包含全部阵营`factionId+声望`按id排序；包内直接堆叠加权等概率逐件减1，至少留1个单位；真实丢失后生成原生`postit`便签「时空乱流告知单」。旧快照缺`factionReps`回退旧8个固定字段（缺省0）、缺`runID/runNumber`按空/0处理。兼容口子：`InheritancePouchApi.RegisterTurbulenceReputationProvider(string, Func<int>)` / `UnregisterTurbulenceReputationProvider`，Expose键`register_turbulence_reputation_provider` / `unregister_turbulence_reputation_provider`。
- 1.1.0本地化共27个键（1.1.0新增`config_turbulence_label`、`config_turbulence_tooltip`、`turbulence_note_name`、`turbulence_note_desc`、`turbulence_note_flavor`、`inherit_note_title`、`inherit_note_has_pack`、`inherit_note_has_pack_sign`、`inherit_note_nothing`）。
- 1.2.1新开关「轮椅模式」（`wheelchair_mode`，默认false）：只在`OnNewGameStarted`、没选「继承者」特征且开关开启时触发——把`wheelchair_run=true`写进这一局的模组数据，然后按原有`DeliverInheritance("new game with wheelchair mode", true)`走完整新开局继承（从最近保存的槽继承包与内容、无包/空包规则、404便签、同时开乱流模式也照常结算、`auto_grant`关着也不受影响）。之后`HasPendingInheritance`/`OnGameLoadedLate`/`OnPeriodicCheck`/`OnGameSaving`/`ReissuePouch`/`EnsureInheritance`/`DeliverInheritance`硬闸门都改用`IsInheritanceAllowed()`，所以该局读档/保存/重试与有特征时一致。开关**不会自动关闭**（开着就一直对之后的不选特征新开局生效）；开启后读已有旧档不追溯继承（它们没有`wheelchair_run`标记）；轮椅模式局之后就算再选特征/用重编程器补特征也只结算一次。日志：`Wheelchair mode is on: this new game was started without the [Inheritor] perk and will still inherit.`、`Inheritance delivered (new game with wheelchair mode): ...`；`DescribeStatus()`末尾多出`wheelchairMode=`、`wheelchairRun=`。
- 1.2.1本地化共29个键（新增`config_wheelchair_label`、`config_wheelchair_tooltip`）。

### 给其他Mod的接口（`InheritancePouchApi.cs`）
- 公开API：`IsPerkActive`、`HasInherited`、`HasPendingInheritance`、`GrantPerk`、`DeliverInheritance`、`GrantPerkAndInherit`、`DescribeStatus`。
- `ModHelper.Expose`键：`is_perk_active`、`has_inherited`、`has_pending_inheritance`、`grant_perk`、`deliver_inheritance`、`grant_perk_and_inherit`、`describe_status`。
- 不调API直接往`PlayerStore.Instance.startingPerks`加`deepspace_pawnshop_inheritance.inherited_pouch`也会在保存前/醒来/开门/读档时被自动发现。

---

## 3. 版本历史

- **1.0.0**：首个可用版本；特征2点、旧档/新档自动发空包、3×3容量拒绝、保存快照、新档选特征继承（含词条）、无特征不继承、心智重编程器、API；实机通过。
- **1.0.1**：修首次保存`savedItemFeatureList`空引用；修解码词条翻倍（先清重建词条再挂权威词条）；修套娃（专用accept +网格闸门+快照过滤）；特征更名「继承者」+新描述；实机通过R1–R5。
- **1.0.2**：性能减负——网格闸门3→2、增加`DS_INHERITANCE_POUCH_GRID_TAG`快速返回、移除`TryFindOneValidInventorySlot`补丁；行为不变。
- **1.0.3**：物品/Mod更名「继承者包」；包内规则改为方案A（只禁包类+真正储物容器ID，其余按尺寸）；包本身可放进其他背包/储藏区/暗格（新增`PouchMayBeStoredInBagPatch`）；提示框文案更新。
- **1.0.4**：新增`ModConfig`开关「自动发放继承者包」（默认开；1.2.1 改名「每局自动发 1 个包」）与设置窗口按钮「再领一次包」（`ModSettings.cs` + `ModConfigWindowOpenPatch`，单包查重）；新增`UnityEngine.TextRenderingModule`引用（`TextAnchor`）。
- **1.1.0**：新增「时空乱流模式」开关（默认关）、`Turbulence.cs`（固定种子/全阵营等权平均声望比例/堆叠减量/至少留1件）、`SlotSnapshot`新字段`runID`/`runNumber`、动态`factionReps`列表（含Mod阵营）及旧8个固定字段兼容回退、原生`postit`告知单（标题「时空乱流告知单」，正文“你遭遇了时空乱流，发生了一些意外。时空管理局深表遗憾。”，flavor“可能是敷衍。”）；英文标题Spacetime Turbulence Notice /正文... Probably perfunctory.。**2026-12-29 已发布到 Steam 创意工坊（物品 ID 3865524584，公开）。**
- **1.2.0**：已有非空包溢出改为圣诞礼盒（自定义双击打开，内容存 ModData，读档重挂回调）；礼盒与便签落点 后柜台→主仓库→垃圾桶→外面柜台；四处全满进待投放队列稍后自动补放；溢出兜底顺序改 主仓库→垃圾桶→外面柜台；继承者包可放进超科技储藏区等带标签页储藏区。**2026-12-29 21:26 已更新到 Steam 创意工坊同一物品（file_size=757375，visibility=0）。**
- **1.2.1（2027-01-01，已构建安装、已上传创意工坊同一物品并推送 GitHub；新功能待实机验证）**：新增「轮椅模式」设置开关（默认关，`wheelchair_mode`）：开启后下一局新开局不选「继承者」特征也能走继承流程；仅对新开局生效（新开局写`wheelchair_run`标记，旧存档不追溯）；开关不自动关闭。`ModSettings.cs`新增`KeyWheelchairMode`/`WheelchairModeEnabled`；`InheritanceManager.cs`新增`KeyWheelchairRun`、`IsWheelchairRun()`、`IsInheritanceAllowed()`并替换各处继承判定；新增`config_wheelchair_label`/`config_wheelchair_tooltip`（CSV共29键）；`manifest.xml`版本1.2.1并补了一句轮椅模式说明；扫描器176方法/ 0发现。同日把原「自动发放继承者包」开关显示名改为「每局自动发 1 个包」（`config_auto_grant_label` 中/英与代码兜底同步改，英文 Automatically grant 1 pack per run；配置键`auto_grant`、行为均不变）。

---

## 4. 文件地图

工作区`E:\opencode\ps-deepspace-pawnshop\`：

```
├─ README.md                         工作区/开发说明（含结构、构建命令、历史状态）
├─ TESTING.zh-CN.md                  实机测试清单（第 6 节 N1–N5、第 7 节 T1–T8、第 8 节 2026-12-29 晚间实测结果与待测记录）
├─ PUBLISH.zh-CN.md                  发布用完整说明 + FAQ Q1–Q52（中文，可直接贴创意工坊）
├─ PUBLISH.en.md                     发布用完整说明 + FAQ Q1–Q52（英文）
├─ TRANSLATING.zh-CN.md              CSV 本地化/翻译说明（中文，PUBLISH 里只留链接指引）
├─ TRANSLATING.en.md                 CSV 本地化/翻译说明（英文，PUBLISH 里只留链接指引）
├─ PROJECT_SUMMARY.zh-CN.md          本文件（项目总结）
├─ mod/DeepSpacePawnshopInheritance/
│  ├─ DeepSpacePawnshopInheritance.csproj   netstandard2.1，引用游戏 Managed 程序集
│  ├─ install.ps1                    构建 Release 并安装到游戏 Mods 目录
│  ├─ src/
│  │  ├─ ModEntry.cs                 IMod 生命周期、注册特征/物品/钩子/调试按钮
│  │  ├─ InheritanceManager.cs       继承、快照、解码、补发 ReissuePouch、规则过滤
│  │  ├─ ModSettings.cs              设置项（自动发放/时空乱流开关）+ 设置窗口「再领一次包」按钮/状态
│  │  ├─ Turbulence.cs               时空乱流：固定种子、全阵营等权平均声望比例、堆叠减量（解码前改节点）
│  │  ├─ SnapshotStore.cs            按槽快照、ES3+Base64 .dat 读写、备份
│  │  ├─ PouchFactory.cs             继承者包工厂、包内 accept 规则、网格标签
│  │  ├─ Patches.cs                  6 个 Harmony 补丁类
│  │  └─ InheritancePouchApi.cs      公开 API + Expose
│  ├─ package/                       要拷进游戏 Mods 目录的内容（manifest、Localization、Textures、preview、README）
│  ├─ art/make_art.ps1               生成图标与 preview.png
│  └─ bin/Release/netstandard2.1/DeepSpacePawnshopInheritance.dll
├─ tools/
│  ├─ dotnet/                        本机 .NET 8 SDK（E:\opencode\tools\dotnet\dotnet.exe）
│  ├─ scanharness/                   调用游戏真实 ModScanner 检查构建产物
│  ├─ notify.ps1                     Windows toast 通知脚本
│  ├─ ui/                            测试截图/鼠键脚本
│  └─ probe/                         历史测试探针源码（已卸载）
├─ ref/                              反编译的 Assembly-CSharp 1.0.2.2（src）、ES3（src-firstpass）、官方 Modding 仓库
└─ backup/localLow_before_test/      测试前 LocalLow 备份（215 MB）
```

发布目录`E:\opencode\ps-deepspace-pawnshop-release\`（与工作区平级，不进Git）：

```
ps-deepspace-pawnshop-release/
├─ DeepSpacePawnshopInheritance-v1.2.0.zip   发布包（731397 字节；含 DLL、manifest、CSV、图标、preview、README*）
├─ DeepSpacePawnshopInheritance/             发布包解压目录（与 package/ 内容一致）
└─ workshop/
   ├─ workshop.vdf                           publishedfileid=3865524584、visibility=0、appid=4348910、标题/中英说明/changenote
   ├─ upload_workshop.ps1                    调用 C:\steamcmd\steamcmd.exe 上传（-Public 可把 visibility 改成 0）
   ├─ upload_workshop_hidden.bat             上传（当前 visibility）
   ├─ upload_workshop_public.bat             改为公开并上传（先改 visibility=0）
   ├─ 上传到创意工坊.bat / 改为公开并上传.bat  同上中文名入口
   ├─ 上传说明.txt                            上传步骤说明
   └─ DeepSpacePawnshopInheritance/          实际上传内容（manifest、DLL、Localization、Textures、preview.png）
```

游戏内相关路径：
- 日志：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`（UTF-8）及`GameLog_*.txt`
- 快照：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`（及`.bak.dat`）
- 设置：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModConfigs\deepspace_pawnshop_inheritance.json`（只有改过设置后才生成；当前尚未生成，即默认开启）

---

## 5. 构建/扫描/测试状态

```powershell
# 构建 + 安装（游戏关闭时执行）
$env:DOTNET_ROOT='E:\opencode\tools\dotnet'
powershell -NoProfile -ExecutionPolicy Bypass -File 'E:\opencode\ps-deepspace-pawnshop\mod\DeepSpacePawnshopInheritance\install.ps1'

# 扫描器自检（无需启动游戏）
E:\opencode\tools\dotnet\dotnet.exe E:\opencode\ps-deepspace-pawnshop\tools\scanharness\bin\Release\net8.0\scanharness.dll `
    'C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\DeepSpacePawnshopInheritance.dll'

# 干完关闭残留构建服务
E:\opencode\tools\dotnet\dotnet.exe build-server shutdown

# 后续更新创意工坊（同一物品；先确认 workshop.vdf 的 publishedfileid=3865524584、visibility=0、changenote 已更新）
C:\steamcmd\steamcmd.exe +login <Steam账号> +workshop_build_item 'E:\opencode\ps-deepspace-pawnshop-release\workshop\workshop.vdf' +quit

# 发布结果复核（Steam Web API）
Invoke-RestMethod -Method Post -Uri 'https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/' -Body @{ itemcount = 1; 'publishedfileids[0]' = '3865524584' }
```

**发布状态（2026-12-29 21:26 更新 v1.2.0 后复核通过）：**
- Steam 创意工坊物品 ID `3865524584`，标题「继承者 Inheritor」，`visibility=0`（公开），`result=1`，`file_size=757375` 字节，创建 `2026-12-29 10:12:07`、更新 `2026-12-29 21:26:36`（本地时间），说明已含 v1.2.0 与圣诞礼盒/超科技储藏区条目。
- 物品页可公开访问：https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584
- 本地发布文件位于`E:\opencode\ps-deepspace-pawnshop-release\`；上传内容（`workshop\DeepSpacePawnshopInheritance\`）与`package/`/DLL 一致（DLL 65024 字节，SHA-256 `3A4B1FB6…`），`preview.png` 均为 686158 字节；上传文件夹不含 README（README 只在发布包、游戏目录与`package/`里）。
- 备注：v1.2.0 首次上传因说明字节数超过 Steam 限制报 `Invalid Parameter`，精简说明后重传成功（Change Notes：`v1.2.0: existing-pack overflow now packed into a Christmas gift box ...; hypertech bay storage fix ...`）。

**1.0.4已确认的实机行为（用户操作，助手读日志）：**
- 垃圾箱回收后，夜间保存日志`Saved snapshot for slot 19: no pouch in this save.`
- 新的一天没有自动补发（无`A fresh inheritance pouch...` / `Inheritance delivered...`）
- 打开设置窗口后点「再领一次包」：`A replacement inheritance pouch was granted (settings button), uniqueId=69435.`
- 随后保存：`Saved pouch snapshot for slot 19: 0 item stack(s), 0 feature(s).`
- 再次点击按钮：界面提示当前存档已有一只继承者包，未重复发放（用户反馈）
- 更早一次同按钮查重：`Reissue requested (settings button) but this save already has a pouch (uid 56935); no extra pouch was granted.`

**实机测试状态（2026-12-29 晚间测试收尾，详见`TESTING.zh-CN.md`第8节）：**
- 已通过：T1、T2（含固定种子复跑与告知单文案）、T3（1件）、T4（avg 0与197边界）、T5 三条路径（乱流开启下进行中补特征/已有包再领/无包再领均无 `Turbulence:`）、T6、T8 场景1合并与场景2溢出（旧散件+新圣诞礼盒，后柜台/主仓库/外面柜台落点、读档后重挂打开回调）、超科技储藏区放包。
- 尚未测试（当前条件不具备，先记录）：T4 平均 -200→60% 与取整边界；T7 其他Mod新增阵营/provider；T8 场景3来源无包/空包 404 便签；四处全满进待投放队列及腾空后自动补放；拆盒单件 `pending_loose_items` 兜底；礼盒落垃圾桶分支；空包新开局乱流分支；设置窗口早期偶发 NRE 保护。

**已知性能/兼容结论：**
- 之前24 FPS主因是`hex`录屏占GPU +高负载游戏/后台，不是Mod独自造成；1.0.2已把网格闸门减到最轻。
- Pa优化包面板提示本Mod「整项回退3项、部分回退6项/影响多项优化」：因为我们的两个库存热路径补丁（`MayHaveValidInventorySlot`、`UncheckedAccept`）与Pa 9项优化依赖相同方法，Pa自动退回原版避免冲突；不是报错、功能正常，9项名称与解释见`PUBLISH.zh-CN.md` Q48 / `PUBLISH.en.md` Q48。
- 卸载前必须把继承者包清空，否则读档包变“未知”占位且内容丢失。

---

## 6. 多语言现状（用户已决定不再处理）

> **2026-12-29 用户决定：多语言的事儿可以不用管了。** 以下仅记录现状备查，不再是待办或发布阻塞项；只保留中/英两份，其他语言回退英文，不主动补充其他语言。

**当前语言资源：**
- `package/Localization/zh.csv`（29条；1.2.1 起新增`config_wheelchair_label`、`config_wheelchair_tooltip`）
- `package/Localization/en.csv`（29条）
- 游戏当前日志`locale=zh`，所以中文正常；其他语言经`ModHelper.GetLocalized`回退到`en.csv`。

**现状与已知限制（仅备查，不处理）：**

1. **只有中文和英文两份CSV**；日/德/俄/法/西/波/葡/意/韩等语言尚无文件，全部显示英文（1.1.0新增的时空乱流开关与告知单文字也仅中/英，其余语言回退英文）。游戏代码里出现过的locale code有`en`、`fr`、`de`、`ptBR`、`it`、`es`、`ru`、`pl`、`ja`、`ko`、`zh`、`zh-Hans`；加语言时文件名必须对应`LocalizationSettings.SelectedLocale.Identifier.Code`（可参考其他创意工坊Mod同时放`zh.csv`与`zh-Hans.csv`的做法）。
2. **29个本地化键**（新增语言需保持全套）：
   `perk_name`、`perk_desc`、`item_pouch_name`、`item_pouch_desc`、`tooltip_pouch_rule`、`tooltip_pouch_how`、`config_auto_grant_label`、`config_auto_grant_tooltip`、`config_turbulence_label`、`config_turbulence_tooltip`、`config_wheelchair_label`、`config_wheelchair_tooltip`、`settings_button_reissue`、`settings_button_reissue_tip`、`settings_status_no_run`、`settings_status_has_pouch`、`settings_status_no_pouch`、`settings_reissue_granted`、`settings_reissue_already`、`settings_reissue_no_run`、`settings_reissue_busy`、`settings_reissue_failed`、`turbulence_note_name`、`turbulence_note_desc`、`turbulence_note_flavor`、`inherit_note_title`、`inherit_note_has_pack`、`inherit_note_has_pack_sign`、`inherit_note_nothing`。
3. **硬编码中文，未跟随游戏语言：**
   - `manifest.xml`的`<Name>继承者 Inheritor</Name>`（Mod列表显示名固定中英双语，不随游戏语言切换；`<Description>`是静态中英混合文本）
   - `ModSettings.cs`里设置分组标题`"继承者包"`（`ModConfigWindow`直接把section字符串当标题显示，当前无法通过本地化回调切换）
   - `ModSettings.Loc(...)`里的中文兜底文本（正常有CSV时不会用到，但缺键/加载失败时会显示中文；建议改成英文或按语言提供）
   - 日志前缀`[继承者]:`与部分日志正文是中文/英文混合（仅供排查，不影响玩家UI）
4. **切换语言/跨语言继承的显示需要实机确认**：物品名在`PouchFactory.CreateFreshPouch()`创建时通过`ModHelper.GetLocalized`写入`item.name`，并随存档/快照保存；如果玩家在中文档创建包后切到英文，或中文档快照继承到英文环境，物品名是否会保持旧语言需实测（特征名/提示/设置是显示时实时取本地化的，不受影响）。
5. **发布文档只有中/英两份**：`PUBLISH.zh-CN.md`、`PUBLISH.en.md`；再加语言需补充对应翻译版本。创意工坊页面文本是静态的，不会随玩家游戏语言自动切换。翻译说明已单独成文：`TRANSLATING.zh-CN.md` / `TRANSLATING.en.md`（文件名=Locale Code、CSV格式（第一个逗号分隔、`#`注释、双引号、`\n`）、27个键的用途表、缺键回退英文，以及固定不随CSV变化的文本（manifest名、设置分组标题、代码兜底））；PUBLISH里只保留一句指引和链接，发布时可替换为网页链接。
6. 新语言需检查游戏内字体/排版：长英文/德文/俄文在3×3物品tooltip、设置窗口按钮（固定220宽）、状态标签中的换行与截断，以及CJK字体是否由游戏自带字体覆盖；必要时调整按钮宽度或文案长度。
