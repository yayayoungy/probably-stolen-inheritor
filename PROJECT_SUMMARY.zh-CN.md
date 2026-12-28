# 项目总结：继承者（Deep Space Pawnshop: Inheritor's Pack）

> 命名：Mod 列表显示名为 **「继承者」**（`manifest.xml` 的 `<Name>`），它发放的物品名为 **「继承者包」**（Inheritor's Pack）；日志前缀随之变为 `[继承者]:`。

> 最后更新：2026-12-28  
> 当前版本：**v1.1.0**（已构建并安装到游戏，实机测试进行中）  
> 适用游戏：Probably Stolen **1.0.2.x**（当前 1.0.2.2）

---

## 1. 项目目标与现状

为 Probably Stolen 做一个新游戏特征「**继承者**」（Inheritor，2 点特征点）：新开一局选中它，就能把上一个存档里的「**继承者包**」（一只 3×3 的指定小腰包）连同内容带进新档。给进行中的旧存档留了兼容口子（心智重编程器 / 其他 Mod 加特征 / 公开 API），并提供了设置开关与手动补发按钮。

**当前状态：**

- Mod 源码与构建：`E:\opencode\ps-deepspace-pawnshop\mod\DeepSpacePawnshopInheritance\`
- 已安装到游戏：`C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\`
  - `manifest.xml` 版本 1.1.0、`DeepSpacePawnshopInheritance.dll`（47104 字节）
  - `Localization/{zh,en}.csv`、`Textures/Items/pouch_perk_icon.png`、`preview.png`、`README*.md`
- 官方扫描器自检（`tools\scanharness`）：`Refused=False`、能力空、`MethodsScanned=153`、`Findings=0 / HardFlags=0 / Pending=0`
- 游戏内日志：`Harmony: 5 method(s) patched`（6 个 Harmony 补丁类，其中两个补丁挂在同一个方法 `MayHaveValidInventorySlot` 上）
- **尚未发布创意工坊**（后续需要 steamcmd 登录/发布流程）
- 测试存档（槽 11、16–21 等）和 `ModData\deepspace_pawnshop_inheritance\` 测试快照仍在，由用户决定何时清理

---

## 2. 当前功能与规则（v1.1.0）

### 物品「继承者包」
- 独立物品 ID：`deepspace_pawnshop_inheritance.pouch`；工厂复制原版 `fanny_pack`（3×3、可装备、`isCombatBackpack`、`BACKPACK_TAG`/`CONTAINER_TAG`/`IMPORTANT_TAG`/`backpack`/`equippable`、自身标签 `DS_INHERITANCE_POUCH_TAG`，网格带运行时标签 `DS_INHERITANCE_POUCH_GRID_TAG`）。
- 文案：名称「继承者包 / Inheritor's Pack」，白色说明“一只特别的腰包，和普通腰包一样只有3×3格。放什么东西取决于你。不要小看它哦。”；蓝色“储物类（背包、储藏区、暗格等）禁止放入此包。”；绿色“装入物品并保存进度后，以[继承者]的特征开始新游戏。它会带着里面的物品一起过去。”
- **包本身价格 0**：`PouchFactory.ZeroPouchValue` 将 `unitValue`/`unitBaseValue`/`lateUnitValue`/`backupUnitValue` 置 0，防止“再领一次包 → 卖掉”刷钱；`OnGameLoadedLate`/`OnGameSaving`/`TryDecodeSnapshot` 会归一化旧档和旧快照里的包价格（旧版本是 50）。包内物品仍按自身价值计算。

### 包内规则（1.0.3 方案 A）
- 只禁止储物类：
  - 按标签：`BACKPACK_TAG`、`backpack`、`POUCH_TAG`（所有腰包/背包/挎包/模块挂包/继承者包自己）
  - 按物品 ID：储藏区系列（`makeshift_storage_bay`、`storage_bay`、`storage_bay_large`、`storage_bay_gun`、`storage_bay_chem`、`machine_bay`、`machine_bay_ext`、`hypertech_bay`）、走私仓/暗格（`smuggler_bay`、`smuggler_bay_mod`、`smuggler_bay_mini`、`dumping_ground_stash`）、锁箱/柜子（`sec_box`、`eng_box`、`med_box`、`evidence_box`、`service_box`、`lou_locker`）
- 其他全部按原版尺寸：种子包、预置容器、瓶子打印机、加热板、搅拌机、工具箱、义体扫描仪、报废机器、捕鼠夹、工具、瓶罐、食物、钥匙卡等，只要放得进 3×3 就允许（不再一刀切排除 `CONTAINER_TAG`）。
- 多层执行：包网格专用 `mayInventoryAddItemFunc`（`PouchAcceptsItem`）+ `MayHaveValidInventorySlot` 后置闸门 + `UncheckedAccept` 前置闸门（读档解码 `SaveManager.IsDecoding` 期间放行）+ 快照/解码剔除储藏类节点（`FilterStorageLikeNodes`）。

### 包本身可存放的位置（1.0.3）
- 可放进其他背包/腰包主网格（`BACKPACK_TAG`/`backpack`）和储藏区/走私仓/暗格（`StorageBayIds`）。
- 锁箱、储物柜、冰箱、工具箱、机器、枪械槽等仍按原版规则拒绝背包。
- `MayHaveValidInventorySlot` 前置补丁 `PouchMayBeStoredInBagPatch` 只对继承者包、且只对上述合法“家”的网格主网格放行；并重复做原版安全检查（insert lock、不在自己内部、已拥有、容器已拥有）。

### 特征「继承者」与继承
- 特征 ID `deepspace_pawnshop_inheritance.inherited_pouch`，正面，2 点，`mindEditable=true`。
- 补丁：`GetEditablePerks` 后置（让心智重编程器列出）、`Apply` 后置（装上立即结算）。
- 门控：没有特征不继承；结算点 `OnNewGameStarted`、`OnGameLoadedLate`、`OnWakingUpEarly`、`OnShutterOpenedEarly`、`OnGameSaving` 保存前兜底、心智重编程器 Apply、公开 API。
- 快照：每次保存通过 `SaveManager.EncodeNodes(pouch)` + `ItemFeature` 列表，ES3→Base64 写入 `ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`（上一版 `.bak.dat`）；按槽记录最近保存时间。新游戏取所有槽最近保存者；进行中存档补特征取除当前槽外最近保存者。
- 解码：`SaveManager.DecodeNodes` → 逐项执行读档后置加载步骤 → 重分配 `uniqueId` → 清除工厂重建词条 → 重映射并挂回快照词条 → `MoveItemToInventory`；快照/解码都会 `FilterStorageLikeNodes`。
- 「上一个档」没有包或无快照：给一只全新的空继承者包（`fresh_empty`）；解码失败也回退空包并 warning。
- 同一局继承只结算一次（`inherited` 标记）；已有自己包的存量存档补特征时**不再发第二只包**：原包为空则把上一个档包内容原样搬入（保留 3×3 摆放/词条）；原包非空则把内容依次放到柜台（`MoveItemToFrontCounter`）→ 随身栏（`MoveItemToInventory`）→ 满则垃圾箱（`MoveItemToTrash`），并给原生便签“我们发现你已经有一个包了。 ——by 时空管理局”；上一个档无包/未保存/空包时给原生便签“似乎什么都没有发生。”，不追加包（原包仍为 carrier）。

### 设置（1.0.4，`ModSettings.cs`）
- `ModConfig.For(ModId).Define("auto_grant", true, "继承者包", …)`：开关「自动发放继承者包 / Automatically grant the Inheritor's Pack」，**默认开启**。
  - 关闭后 `EnsureAutoGrant` 直接返回，任何存档不再自动发空包；`DeliverInheritance`（特征正常继承）不受影响；按钮也不受影响。
  - 重新打开不会立刻发，等下一次触发（读档/新档/新一天醒来/卷帘门打开）。如果该局 `granted=true`（以前发过后来丢了），开关重开也不会再发，只能点「再领一次包」。
- 按钮「再领一次包 / Get Another Pack」：`ModConfigWindow.Open` 后置补丁 `ModConfigWindowOpenPatch` 只给本 Mod 设置窗口注入一行按钮 + 状态文字（`ModSettings.AddReissueControl`，用 `CustomUIBuilder` 构造并插到滚动区与底部按钮之间）。
  - `InheritanceManager.ReissuePouch`：查全店（`EmporiumEntry.GetAllItems()` 含垃圾箱待回收区等 + `hirelingInv` + `HiddenStashHelper.GetParkedItems()`）是否已有包；有 → `AlreadyPresent`，只提示“当前存档已有一只继承者包，未重复发放。”
  - 没有包时：若特征激活且 `!HasInherited()` → 先走 `DeliverInheritance("reissue button", false)`（继承上一个档内容，上一个档没包则空包）；否则生成一只新的空包，写 `carrier_uid`、`granted=true`、`inherited=true`（防止之后特征/API 再多出一只）。
  - 没进存档 → `NoRunLoaded`；物品栏满放置失败 → `Failed`；并发保护 `busy`。
  - 已从日志确认：垃圾箱回收后保存快照为 `no pouch in this save`；新的一天没有自动发；设置按钮补发 `uniqueId=69435`；保存为 `0 item stack(s), 0 feature(s)`；之后用户复测再点只收到“已有一只包”的提醒。
- 1.1.0 新开关「时空乱流模式」（`turbulence_mode`，默认 false）：仅 `newGame=true` 的 `DeliverInheritance` 且开关开启时触发；保存时自动采集 `PlayerStore.storeReputations` 全部阵营（含其他 Mod 新增）+ 已注册 provider；全部阵营等权平均线性映射 [-200,200]→[60%,20%] 丢失比例（平均 +200=20%，0=40%，-200=60%，向下取整）；固定种子（不含 savedAt，v3 格式）包含全部阵营 `factionId+声望` 按 id 排序；包内直接堆叠加权等概率逐件减 1，至少留 1 个单位；真实丢失后生成原生 `postit` 便签「时空乱流告知单」。旧快照缺 `factionReps` 回退旧 8 个固定字段（缺省 0）、缺 `runID/runNumber` 按空/0 处理。兼容口子：`InheritancePouchApi.RegisterTurbulenceReputationProvider(string, Func<int>)` / `UnregisterTurbulenceReputationProvider`，Expose 键 `register_turbulence_reputation_provider` / `unregister_turbulence_reputation_provider`。
- 1.1.0 本地化共 27 个键（1.1.0 新增 `config_turbulence_label`、`config_turbulence_tooltip`、`turbulence_note_name`、`turbulence_note_desc`、`turbulence_note_flavor`、`inherit_note_title`、`inherit_note_has_pack`、`inherit_note_has_pack_sign`、`inherit_note_nothing`）。

### 给其他 Mod 的接口（`InheritancePouchApi.cs`）
- 公开 API：`IsPerkActive`、`HasInherited`、`HasPendingInheritance`、`GrantPerk`、`DeliverInheritance`、`GrantPerkAndInherit`、`DescribeStatus`。
- `ModHelper.Expose` 键：`is_perk_active`、`has_inherited`、`has_pending_inheritance`、`grant_perk`、`deliver_inheritance`、`grant_perk_and_inherit`、`describe_status`。
- 不调 API 直接往 `PlayerStore.Instance.startingPerks` 加 `deepspace_pawnshop_inheritance.inherited_pouch` 也会在保存前/醒来/开门/读档时被自动发现。

---

## 3. 版本历史

- **1.0.0**：首个可用版本；特征 2 点、旧档/新档自动发空包、3×3 容量拒绝、保存快照、新档选特征继承（含词条）、无特征不继承、心智重编程器、API；实机通过。
- **1.0.1**：修首次保存 `savedItemFeatureList` 空引用；修解码词条翻倍（先清重建词条再挂权威词条）；修套娃（专用 accept + 网格闸门 + 快照过滤）；特征更名「继承者」+ 新描述；实机通过 R1–R5。
- **1.0.2**：性能减负——网格闸门 3→2、增加 `DS_INHERITANCE_POUCH_GRID_TAG` 快速返回、移除 `TryFindOneValidInventorySlot` 补丁；行为不变。
- **1.0.3**：物品/Mod 更名「继承者包」；包内规则改为方案 A（只禁包类 + 真正储物容器 ID，其余按尺寸）；包本身可放进其他背包/储藏区/暗格（新增 `PouchMayBeStoredInBagPatch`）；提示框文案更新。
- **1.0.4**：新增 `ModConfig` 开关「自动发放继承者包」（默认开）与设置窗口按钮「再领一次包」（`ModSettings.cs` + `ModConfigWindowOpenPatch`，单包查重）；新增 `UnityEngine.TextRenderingModule` 引用（`TextAnchor`）。
- **1.1.0**：新增「时空乱流模式」开关（默认关）、`Turbulence.cs`（固定种子/全阵营等权平均声望比例/堆叠减量/至少留 1 件）、`SlotSnapshot` 新字段 `runID`/`runNumber`、动态 `factionReps` 列表（含 Mod 阵营）及旧 8 个固定字段兼容回退、原生 `postit` 告知单（标题「时空乱流告知单」，正文“你遭遇了时空乱流，发生了一些意外。时空管理局深表遗憾。”，flavor“可能是敷衍。”）；英文标题 Spacetime Turbulence Notice / 正文 ... Probably perfunctory.。

---

## 4. 文件地图

工作区 `E:\opencode\ps-deepspace-pawnshop\`：

```
├─ README.md                         工作区/开发说明（含结构、构建命令、历史状态）
├─ TESTING.zh-CN.md                  实机测试清单（第 6 节 N1–N5、第 7 节 T1–T6 为 1.1.0 待测项）
├─ PUBLISH.zh-CN.md                  发布用完整说明 + FAQ Q1–Q51（中文，可直接贴创意工坊）
├─ PUBLISH.en.md                     发布用完整说明 + FAQ Q1–Q51（英文）
├─ TRANSLATING.zh-CN.md              CSV 本地化/翻译说明（中文，PUBLISH 里只留链接指引）
├─ TRANSLATING.en.md                 CSV 本地化/翻译说明（英文，PUBLISH 里只留链接指引）
├─ PROJECT_SUMMARY.zh-CN.md          本文件（项目总结与后续提醒）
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

游戏内相关路径：
- 日志：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`（UTF-8）及 `GameLog_*.txt`
- 快照：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`（及 `.bak.dat`）
- 设置：`C:\Users\terry\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModConfigs\deepspace_pawnshop_inheritance.json`（只有改过设置后才生成；当前尚未生成，即默认开启）

---

## 5. 构建 / 扫描 / 测试状态

```powershell
# 构建 + 安装（游戏关闭时执行）
$env:DOTNET_ROOT='E:\opencode\tools\dotnet'
powershell -NoProfile -ExecutionPolicy Bypass -File 'E:\opencode\ps-deepspace-pawnshop\mod\DeepSpacePawnshopInheritance\install.ps1'

# 扫描器自检（无需启动游戏）
E:\opencode\tools\dotnet\dotnet.exe E:\opencode\ps-deepspace-pawnshop\tools\scanharness\bin\Release\net8.0\scanharness.dll `
    'C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance\DeepSpacePawnshopInheritance.dll'

# 干完关闭残留构建服务
E:\opencode\tools\dotnet\dotnet.exe build-server shutdown
```

**1.0.4 已确认的实机行为（用户操作，助手读日志）：**
- 垃圾箱回收后，夜间保存日志 `Saved snapshot for slot 19: no pouch in this save.`
- 新的一天没有自动补发（无 `A fresh inheritance pouch...` / `Inheritance delivered...`）
- 打开设置窗口后点「再领一次包」：`A replacement inheritance pouch was granted (settings button), uniqueId=69435.`
- 随后保存：`Saved pouch snapshot for slot 19: 0 item stack(s), 0 feature(s).`
- 再次点击按钮：界面提示当前存档已有一只继承者包，未重复发放（用户反馈）
- 更早一次同按钮查重：`Reissue requested (settings button) but this save already has a pouch (uid 56935); no extra pouch was granted.`

**待测/待核对（见 `TESTING.zh-CN.md` 第 6 节 N1–N5）：**
- N1 名称与三色提示文案完整目检
- N2 方案 A 包内放行/拦截（种子包、瓶子打印机、工具箱等能放；储物容器被拒）
- N3 包本身放进其他背包/储藏区/暗格成功，特殊容器拒绝
- N4 开关关闭后进无包档不自动发包；重开后的触发时机
- N5 主菜单（未进存档）点按钮不崩、提示先进入存档；带待结算特征时按钮走继承

**已知性能/兼容结论：**
- 之前 24 FPS 主因是 `hex` 录屏占 GPU + 高负载游戏/后台，不是 Mod 独自造成；1.0.2 已把网格闸门减到最轻。
- Pa 优化包面板提示本 Mod「整项回退 3 项、部分回退 6 项 / 影响多项优化」：因为我们的两个库存热路径补丁（`MayHaveValidInventorySlot`、`UncheckedAccept`）与 Pa 9 项优化依赖相同方法，Pa 自动退回原版避免冲突；不是报错、功能正常，9 项名称与解释见 `PUBLISH.zh-CN.md` Q13 / `PUBLISH.en.md` Q13。
- 卸载前必须把继承者包清空，否则读档包变“未知”占位且内容丢失。

---

## 6. 多语言适配未完成清单（以后继续加语言/发布前先看这里）

**当前语言资源：**
- `package/Localization/zh.csv`（27 条）
- `package/Localization/en.csv`（27 条）
- 游戏当前日志 `locale=zh`，所以中文正常；其他语言经 `ModHelper.GetLocalized` 回退到 `en.csv`。

**还没有做完/需要处理的部分：**

1. **只有中文和英文两份 CSV**；日/德/俄/法/西/波/葡/意/韩等语言尚无文件，全部显示英文（1.1.0 新增的时空乱流开关与告知单文字也仅中/英，其余语言回退英文）。游戏代码里出现过的 locale code 有 `en`、`fr`、`de`、`ptBR`、`it`、`es`、`ru`、`pl`、`ja`、`ko`、`zh`、`zh-Hans`；加语言时文件名必须对应 `LocalizationSettings.SelectedLocale.Identifier.Code`（可参考其他创意工坊 Mod 同时放 `zh.csv` 与 `zh-Hans.csv` 的做法）。
2. **27 个本地化键**（新增语言需保持全套）：
   `perk_name`、`perk_desc`、`item_pouch_name`、`item_pouch_desc`、`tooltip_pouch_rule`、`tooltip_pouch_how`、`config_auto_grant_label`、`config_auto_grant_tooltip`、`config_turbulence_label`、`config_turbulence_tooltip`、`settings_button_reissue`、`settings_button_reissue_tip`、`settings_status_no_run`、`settings_status_has_pouch`、`settings_status_no_pouch`、`settings_reissue_granted`、`settings_reissue_already`、`settings_reissue_no_run`、`settings_reissue_busy`、`settings_reissue_failed`、`turbulence_note_name`、`turbulence_note_desc`、`turbulence_note_flavor`、`inherit_note_title`、`inherit_note_has_pack`、`inherit_note_has_pack_sign`、`inherit_note_nothing`。
3. **硬编码中文，未跟随游戏语言：**
   - `manifest.xml` 的 `<Name>继承者</Name>`（Mod 列表显示名固定中文；`<Description>` 是静态中英混合文本）
   - `ModSettings.cs` 里设置分组标题 `"继承者包"`（`ModConfigWindow` 直接把 section 字符串当标题显示，当前无法通过本地化回调切换）
   - `ModSettings.Loc(...)` 里的中文兜底文本（正常有 CSV 时不会用到，但缺键/加载失败时会显示中文；建议改成英文或按语言提供）
   - 日志前缀 `[继承者]:` 与部分日志正文是中文/英文混合（仅供排查，不影响玩家 UI）
4. **切换语言/跨语言继承的显示需要实机确认**：物品名在 `PouchFactory.CreateFreshPouch()` 创建时通过 `ModHelper.GetLocalized` 写入 `item.name`，并随存档/快照保存；如果玩家在中文档创建包后切到英文，或中文档快照继承到英文环境，物品名是否会保持旧语言需实测（特征名/提示/设置是显示时实时取本地化的，不受影响）。
5. **发布文档只有中/英两份**：`PUBLISH.zh-CN.md`、`PUBLISH.en.md`；再加语言需补充对应翻译版本。创意工坊页面文本是静态的，不会随玩家游戏语言自动切换。翻译说明已单独成文：`TRANSLATING.zh-CN.md` / `TRANSLATING.en.md`（文件名=Locale Code、CSV 格式（第一个逗号分隔、`#` 注释、双引号、`\n`）、23 个键的用途表、缺键回退英文，以及固定不随 CSV 变化的文本（manifest 名、设置分组标题、代码兜底））；PUBLISH 里只保留一句指引和链接，发布时可替换为网页链接。
6. 新语言需检查游戏内字体/排版：长英文/德文/俄文在 3×3 物品 tooltip、设置窗口按钮（固定 220 宽）、状态标签中的换行与截断，以及 CJK 字体是否由游戏自带字体覆盖；必要时调整按钮宽度或文案长度。

> **提醒自己（以后继续做多语言或发布时）：先核对上面 1–6 项，别默认“已经有中英文就够了”。**

---

## 7. 其他后续可做事项

- 发布创意工坊：需要 steamcmd 登录；发布前清理测试存档（槽 11、16–21 等）与 `ModData\deepspace_pawnshop_inheritance\` 历史（或保留给测试）；工坊文案直接使用 `PUBLISH.zh-CN.md` / `PUBLISH.en.md`。
- 若想减少 Pa 优化冲突：只有改动 `UncheckedAccept` 前置闸门（例如移除它，或把逻辑并入其他层）才能消掉部分冲突，但会降低对自动整理类 Mod 绕过准入的兜底，不建议在功能稳定后改。
- 任何新改动仍按流程：只 `install.ps1` + 扫描器自检，不自己启动游戏；用 `tools/notify.ps1` 通知用户手动实机验证，再读 `Player.log` 核对。
- 本机硬件与防炸机注意事项见全局 `C:\Users\terry\.config\opencode\AGENTS.md`。
