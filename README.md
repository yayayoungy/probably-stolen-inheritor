# 继承者（Deep Space Pawnshop: Inheritor's Pack）

Probably Stolen 1.0.2.x的Mod：模组名为「**继承者**」（列表里固定显示中英双语名称），它发放的物品是「**继承者包**」。用一个**2点特征点**的新游戏特征「继承者」，把上一个档里一只指定的3×3小包「继承者包」（连同里面的东西）带进新档。包内只禁储物类（背包、储藏区、暗格等），其他东西按原版尺寸能放就放；包本身可以放进别的背包或储藏区。

- **Steam 创意工坊（已发布，公开）**：[继承者 Inheritor · 物品 ID 3865524584](https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584)（`visibility=0`）
- **GitHub 仓库**：https://github.com/yayayoungy/probably-stolen-inheritor
- 玩家向说明：[`mod/DeepSpacePawnshopInheritance/package/README.zh-CN.md`](mod/DeepSpacePawnshopInheritance/package/README.zh-CN.md)（英文版`README.md`）
- **模组说明+常见问题**：[`PUBLISH.zh-CN.md`](PUBLISH.zh-CN.md) / [`PUBLISH.en.md`](PUBLISH.en.md)
- **CSV本地化/翻译说明（独立文档）**：[`TRANSLATING.zh-CN.md`](TRANSLATING.zh-CN.md) / [`TRANSLATING.en.md`](TRANSLATING.en.md)
- **项目总结（含多语言现状说明，已决定不再补语言）**：[`PROJECT_SUMMARY.zh-CN.md`](PROJECT_SUMMARY.zh-CN.md)
- **实机测试清单**：[`TESTING.zh-CN.md`](TESTING.zh-CN.md)

## 工作区结构

```
ps-deepspace-pawnshop/
├─ TESTING.zh-CN.md                       实机测试清单
├─ mod/DeepSpacePawnshopInheritance/      Mod 工程
│  ├─ DeepSpacePawnshopInheritance.csproj netstandard2.1，引用游戏 Managed 目录的程序集
│  ├─ src/
│  │  ├─ ModEntry.cs                      IMod 生命周期：注册特征/物品/钩子/调试按钮
│  │  ├─ InheritanceManager.cs            发放、保存快照、结算继承、解码、门控（没有特征不继承）
│  │  ├─ SnapshotStore.cs                 按存档槽保存腰包快照（ES3→Base64，写在 ModData 目录）
│  │  ├─ PouchFactory.cs                  继承者包物品工厂（复制原版 fanny_pack 的 3×3 背包）
│  │  ├─ ModSettings.cs                   Mod 设置：每局自动发 1 个包、时空乱流、轮椅模式开关 +「再领一次包」按钮
│  │  ├─ Turbulence.cs                    时空乱流模式：固定种子、全阵营等权平均声望比例、堆叠减量
│  │  ├─ InheritancePouchApi.cs           给其他 Mod 的公开 API + ModHelper.Expose 服务
│  │  └─ Patches.cs                       6 个 Harmony 补丁（心智重编程器 2、包内闸门 2、包可放进背包/储藏区 1、设置窗口按钮 1）
│  ├─ package/                            要拷进游戏 Mods 目录的内容
│  │  ├─ manifest.xml
│  │  ├─ Localization/{zh,en}.csv
│  │  ├─ Textures/Items/pouch_perk_icon.png
│  │  ├─ preview.png
│  │  └─ README*.md
│  ├─ art/make_art.ps1                    生成特征图标与 preview.png
│  ├─ install.ps1                         构建 Release 并安装到游戏 Mods 目录
│  └─ bin/Release/netstandard2.1/DeepSpacePawnshopInheritance.dll
├─ tools/
│  ├─ dotnet/                             本机没有 .NET SDK，这里装了 .NET 8 SDK（E:\opencode\tools\dotnet）
│  ├─ scanharness/                        调用游戏自带 ModScanner 扫描构建产物（应输出 Refused=False, 0 发现）
│  ├─ ui/                                 测试用的截图/鼠键脚本（DPI-aware）
│  └─ scanharness、featuretest 等
├─ ref/                                   反编译的游戏源码（src=Assembly-CSharp, src-firstpass=ES3）、官方 Modding 仓库
└─ backup/localLow_before_test/           测试前的 LocalLow 完整备份（含原存档与信任记录）
```

> **GitHub仓库说明**：公开仓库不包含`ref/`（反编译的游戏源码）、`backup/`（本地存档备份）、`tools/ui/`（截图/鼠键脚本产物）、`probably-stolen-modding.zip`以及任何`bin/`、`obj/`编译产物；这些已写入`.gitignore`并在本地保留，不随Git上传。

发布/上传目录在工作区外：`E:\opencode\ps-deepspace-pawnshop-release\`
- `DeepSpacePawnshopInheritance-v1.2.0.zip`：发布包（731397 字节）
- `DeepSpacePawnshopInheritance\`：发布包解压目录
- `workshop\`：`workshop.vdf`（`publishedfileid=3865524584`、`visibility=0`、标题/中英说明/changenote）、`upload_workshop.ps1`、`upload_workshop_public.bat` / `upload_workshop_hidden.bat`、`上传说明.txt`、以及上传内容`workshop\DeepSpacePawnshopInheritance\`

后续更新创意工坊同一条目：改代码/版本/说明 → 更新游戏 Mods 目录与 release 里的内容 → `install.ps1` + 扫描器自检 → 改`workshop.vdf`的`changenote` → 执行`upload_workshop_public.bat`或`C:\steamcmd\steamcmd.exe +login <Steam账号> +workshop_build_item "E:\opencode\ps-deepspace-pawnshop-release\workshop\workshop.vdf" +quit`。**不要把`publishedfileid`改回0**（会新建物品）。

## 重新构建/安装

```powershell
# 构建 + 安装到 C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Mods\DeepSpacePawnshopInheritance
powershell -NoProfile -ExecutionPolicy Bypass -File .\mod\DeepSpacePawnshopInheritance\install.ps1

# 用游戏真实扫描器自检（无需启动游戏）
E:\opencode\tools\dotnet\dotnet.exe .\tools\scanharness\bin\Release\net8.0\scanharness.dll `
    .\mod\DeepSpacePawnshopInheritance\bin\Release\netstandard2.1\DeepSpacePawnshopInheritance.dll
```

> 装好新构建后：如果「改装件」里本Mod的开发者模式是关的，游戏会要求「审核并启用」一次（或在详情里打开「开发者模式」让同文件夹的后续重编译自动受信任）。当前已安装到游戏 `Mods\DeepSpacePawnshopInheritance\` 的是 v1.2.1（manifest 1.2.1、DLL 66560 字节，SHA-256 `47ED03EB…`；**尚未实机验证、尚未上传创意工坊**，线上仍是 v1.2.0）；扫描器 `Refused=False / 176 方法 / 0 发现`。

## 关键设计速记

- **指定继承者包**：独立物品ID `deepspace_pawnshop_inheritance.pouch`，工厂复制原版`fanny_pack`（3×3、可装备、`BACKPACK_TAG`/`CONTAINER_TAG`/`IMPORTANT_TAG`）；通过`MayHaveValidInventorySlot`前置只对继承者包放行“其他背包/腰包主网格、储藏区/走私仓/暗格”，所以包本身可以放进别处。
- **包内规则（1.0.3，方案A）**：只按标签禁包类（`BACKPACK_TAG` / `backpack` / `POUCH_TAG`）并按ID禁真正的储物容器（储藏区、走私仓/暗格、锁箱/柜子）；种子包、预置容器、机器（含瓶子打印机）、工具箱等只要尺寸能放进3×3都放行。快照/解码使用同一套判断过滤。
- **任意存档拿到（1.0.4设置）**：模组设置里「每局自动发 1 个包」（原名「自动发放继承者包」，1.2.1 改名）默认开启，每局第一次开局或读档时自动发一只空的，`granted`记在模组数据里，丢了不会自动补发；关掉开关后任何存档都不再自动发包（「继承者」特征的正常继承不受影响）。设置里的「再领一次包」按钮只会在当前存档确实没有包时补发一只（整个商店含垃圾箱待回收区/暗格/雇佣兵都查重），补发后标记`granted`+`inherited`防止之后再出一只。
- **保存时快照**：`OnGameSaving`里用`SaveManager.EncodeNodes(pouch)`把本局carrier腰包整棵子树编码为`SaveState` JSON，外加物品的`ItemFeature`列表（`ES3.Serialize` → Base64）；两者再由`ES3.Serialize`序列化、Base64后写入`ModData/deepspace_pawnshop_inheritance/inheritance_snapshots.dat`（上一版自动备份为`.bak.dat`）。
- **上一个档**：按槽记录，取`savedAtUnixSeconds`最大的其他槽；新游戏时所有槽都可选，进行中存档排除当前槽。
- **门控（口子）**：只有`StartingPerk.IsPerkActive("deepspace_pawnshop_inheritance.inherited_pouch")`为真（或 1.2.1「轮椅模式」新开局写入的`wheelchair_run`标记为真）才结算继承；统一判定`IsInheritanceAllowed()`；结算点：`OnNewGameStarted`、`OnGameLoadedLate`、`OnWakingUpEarly`、`OnShutterOpenedEarly`、`OnGameSaving`（保存前兜底）、心智重编程器`Apply`后置补丁、公开API。特征`mindEditable=true`，并后置修补`MindReprogrammerHelper.GetEditablePerks`让原版心智重编程器列出它。
- **解码**：`SaveManager.DecodeNodes` →逐项执行游戏读档时的后置加载步骤→重分配`uniqueId` →反序列化`ItemFeature`并把`parentItemUniqueId`重映射挂回物品→ `ModHelper.MoveItemToInventory`。
- **能力为空**：没有`System.IO`、没有带路径/双字符串的ES3调用（`ES3.Serialize/Deserialize`是纯内存调用，字符串参数个数为0，不在扫描器的files规则里）；官方扫描器实测`Refused=False / Capabilities 空 / Findings 0`。

## 当前状态（2027-01-01 14:11，v1.2.1 已发布到 Steam 创意工坊（公开，同一物品 3865524584），并已推送 GitHub `5637750`；轮椅模式新功能待用户实机验证）

- **v1.2.1新增**：设置里新增第 4 项「**轮椅模式**」开关（`wheelchair_mode`，默认关闭）。开启后**下一局新开局**即使不选「继承者」特征也会照常走继承流程：`OnNewGameStarted`在没选特征且开关开启时把`wheelchair_run=true`写进这一局的模组数据，再按原有新开局继承`DeliverInheritance("new game with wheelchair mode", true)`；继承判定统一改为`IsInheritanceAllowed()` = `IsPerkActive() || IsWheelchairRun()`（`IsPerkActive()`仍只表示特征）。只对新开局生效，开启后读旧档不追溯继承；开关不自动关闭（开着就一直生效，需要时手动关）。CSV 新增`config_wheelchair_label`/`config_wheelchair_tooltip`（共29键）；`manifest.xml` 1.2.1；扫描器`176方法 / 0发现`。
- **v1.2.1改名/文案**：设置里原「自动发放继承者包」开关显示名改为「**每局自动发 1 个包**」（`config_auto_grant_label` 中英与代码兜底同步改，英文 `Automatically grant 1 pack per run`，配置键 `auto_grant` 与行为不变）；轮椅模式提示措辞定为“默认关闭。开启后，新开局不选[继承者]特征，也会继承上一个存档的继承者包和物品。”；创意工坊说明 v1.2.1（功能段按用户文案重写 +「★ 更新新增模式：轮椅模式」+英文同步），`changenote` v1.2.1。
- **发布状态**：Steam API 复核 `result=1`、`visibility=0`、`file_size=759395`、`time_updated=2027-01-01 14:11:55`（ManifestID 7917839995182686783）。发布目录 `E:\opencode\ps-deepspace-pawnshop-release\`：`DeepSpacePawnshopInheritance-v1.2.1.zip`（733603 字节）、`DeepSpacePawnshopInheritance\` 与 `workshop\DeepSpacePawnshopInheritance\` 已同步为 1.2.1（DLL 66560 字节 `47ED03EB…`）。GitHub `main` 已推送 `5637750`。**待实机测试**：见`TESTING.zh-CN.md`第9节 W1–W6。

## 发布状态（2026-12-29 21:26，v1.2.0 已更新到 Steam 创意工坊（公开））

- **已发布 Steam 创意工坊**：物品 ID `3865524584`，标题「继承者 Inheritor」，`visibility=0`（公开），物品页 https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584 。2026-12-29 21:26 复核：Steam Web API 返回`result=1`、`file_size=757375`字节、`time_updated=2026-12-29 21:26:36`，说明已更新到 v1.2.0（含圣诞礼盒/超科技储藏区条目）。发布文件在`E:\opencode\ps-deepspace-pawnshop-release\`（`workshop\workshop.vdf`已写入`publishedfileid=3865524584`、`visibility=0`；`DeepSpacePawnshopInheritance-v1.2.0.zip` 731397 字节）。
- **v1.2.0新增**：已有非空继承者包时，溢出的继承物品打包进**圣诞礼盒**（`gift`，内容以编码快照存 ModData `wrapped_gift_<uid>`，读档后自动重挂双击回调），礼盒与便签优先放**后柜台台面**，放不下按 **主仓库 → 垃圾桶 → 外面柜台** 整体放下；双击礼盒盒子消失、原物品掉到礼盒所在台面；四处全满时礼盒/单件进待投放队列（`pending_wrapped_gifts` / `pending_loose_items`），读档/保存前/醒来/卷帘门打开时自动补放，不丢弃。溢出兜底顺序改为 主仓库→垃圾桶→外面柜台。继承者包可放进**超科技储藏区**（`hypertech_bay`）等带标签页的储藏区。扫描器 `171方法 / 0发现`。
- **v1.1.0新增**：继承者包自身价格改为**0**（防止反复「再领一次包→卖掉」刷钱；旧档/旧快照读档解码时也会归零；包内物品仍按自身价值计算）。Mod设置新增「时空乱流模式」开关（默认关闭，不消耗特征点）。仅在新开局选「继承者」继承时触发：按上一个档保存时的所有阵营声望（含其他Mod新增阵营）等权平均线性决定丢失比例（平均+200约20%，0约40%，-200约60%，向下取整），固定种子（含全部阵营id+声望、不含保存时间），包内直接堆叠等概率逐件减量，至少保留1个物品单位；真的丢东西会额外给原生便签「时空乱流告知单」（正文按用户指定，flavor「可能是敷衍。」）。快照新增`runID`/`runNumber`/`lowerLevelRep`字段，旧快照默认按0声望处理。扫描器153方法/ 0发现。

- **v1.0.3 / v1.0.4变更**：
  1. 物品/Mod更名「继承者包」（英文Inheritor's Pack），提示框蓝/绿/白三行按用户给定文案更新；
  2. 包内改为方案A：只禁包类标签+真正储物容器ID，其余（种子包、预容器、机器、工具箱等）按尺寸放行；
  3. 包本身可放进其他背包/腰包或储藏区/走私仓/暗格（新补丁`PouchMayBeStoredInBagPatch`）；
  4. 新增`ModConfig`开关「自动发放继承者包」（默认开，关闭后不自动发包；1.2.1 改名「每局自动发 1 个包」）；
  5. 新增设置窗口按钮「再领一次包」（`ModSettings.AddReissueControl`，由`ModConfigWindow.Open`后置注入），保证当前存档最多补发一只。
- **v1.0.4构建自检**：安装到游戏`Mods\DeepSpacePawnshopInheritance\`；扫描器`Refused=False / 能力空 / 118 方法 / 0 发现`；6个Harmony补丁类。
- **实机测试收尾（2026-12-29 晚间）**：已通过 T1、T2（固定种子+告知单文案）、T3 单件、T4 的 0/197 边界、T5 三条路径、T6、T8 场景1/2、超科技储藏区放包、礼盒落点与读档后打开；尚未测试项（当前条件不具备）记在 `TESTING.zh-CN.md` 第 8 节末尾：T4 -200/取整边界、T7 其他Mod阵营/provider、T8 场景3 404、四处全满待投放队列、`pending_loose_items`、礼盒落垃圾桶、空包新开局乱流、设置窗口早期偶发NRE。

### 历史状态（v1.0.1，2026-12-27）

- **v1.0.0用户实机测试通过的项**：特征列表（2点）、新档自动发放空腰包、3×3容量拒绝、F5保存快照、新档选特征继承（5件物品+摆放位置+词条数据）、无特征不继承、`sourceSlot`按最近保存选择、带已选特征存档的载入结算、旧档首次载入自动发腰包。
- **v1.0.1修复**（由用户测试反馈驱动）：
  1. 新游戏首次保存时`savedItemFeatureList == null`导致的快照空引用；
  2. 解码时物品工厂重建词条+快照词条重复挂载（`feature(s)` 2→4）；
  3. 继承腰包内部允许放入普通腰包/容器（套娃）：专用accept规则（仅按标签排除储藏类）+ 3个`GameGridInventory` Harmony闸门+快照/解码剔除储藏类节点；
  4. 特征更名为「**继承者**」，描述改为“你继承了一些东西，这不是来自于大自然的馈赠，而是你自己的努力。”；英文`Inheritor`。
- **v1.0.1构建**：安装到游戏`Mods\DeepSpacePawnshopInheritance\`；扫描器`Refused=False / 能力空 / 103 方法 / 0 发现`；7个Harmony补丁类（2个心智重编程器+ 3个腰包网格闸门+之前2个）。
- **v1.0.1用户实机复测全部通过**：
  - R1特征页显示「继承者」+新描述+ `-2 特性点数`；
  - R2旧档里普通腰包/背包/储藏区/箱子等无法再放入继承腰包（3×3容量拒绝仍生效）；
  - R3槽16保存→新档选「继承者」：`Decoded ... (5 item stack(s), 2 feature(s))`、`Discarded 2 feature(s) ... restoring the snapshot's 2 feature(s)`、首存`Saved pouch snapshot for slot 20: 5 item stack(s), 2 feature(s)`（无空引用、词条保持2条且两瓶梦尘各1条）；
  - R4测试探针模组用`ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance","grant_perk_and_inherit")`给进行中的槽19补特征：立刻额外获得一只继承腰包（来自最近保存的槽20，5件/2词条），原腰包/carrier不变，重载不重复发放；
  - R5测试探针只往`PlayerStore.startingPerks`直接加`deepspace_pawnshop_inheritance.inherited_pouch`（不调API）：槽16按F5时本Mod自动结算（`via before save`, `sourceSlot=19`, `carrierUid=23`, `deliveredUid=185`），快照仍记录本局原腰包（5件/2词条）。
  - 测试用探针模组（`tools/probe`，不随正式Mod发布）与它的`ModData\ds_inheritance_probe\`已从游戏目录卸载/移除。
- 用户反馈中“改良种子不显示特性”经查**不是继承丢失**：继承后的快照里`PLANT_TRAIT_*`标签与`MODIFIED_SEED`完整；特性行只在`isGeneScannerScanning=true`时显示（新档无基因扫描仪状态）。“空白钥匙卡破解记录”在快照中同样完整（`HACKED_KEYCARD_CHARGES_STRING`）。
- 测试期间产生的存档（槽11、16–20）由用户测试留下，未自动删除；`ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat`记录了这些槽的快照（含旧版1.0.0留下的槽17：6件/4词条，新版本不会再把它里的套娃包传给新档）。如需干净起点：在载入界面删除不需要的测试档，并删除`ModData\deepspace_pawnshop_inheritance\`文件夹。
