# 继承者：给翻译者的CSV本地化说明

> 本文是`PUBLISH.zh-CN.md`的配套说明文档（GitHub：https://github.com/yayayoungy/probably-stolen-inheritor/blob/main/TRANSLATING.zh-CN.md）。

本Mod的游戏内文字走游戏官方给Mod准备的CSV本地化机制，文件在`Localization/`目录下：

- `zh.csv`：简体中文（当前游戏中文语言代码是`zh`）
- `en.csv`：英文（也是所有没有单独翻译的语言的默认回退）

要添加某种语言，复制一份`en.csv`（或`zh.csv`），改名为对应语言代码（例如`ja.csv`、`de.csv`、`ru.csv`、`fr.csv`、`es.csv`、`pl.csv`、`it.csv`、`ptBR.csv`、`ko.csv`等），放在同一个`Localization/`文件夹里即可。文件名（不含`.csv`）必须和游戏里该语言的Locale Code完全一致（注意大小写，例如`ptBR`）；不确定时可以进游戏看日志里的`locale=...`，或参考其他Mod的`Localization/`文件命名。如果游戏提供`zh-Hans`之类的变体代码，也可以同时放一份使用相同内容的对应文件。

**CSV写法：**

- UTF-8编码；每行`键,文本`，用**第一个英文逗号**分隔键和文本，所以文本里后面的逗号、中文标点、`×`等都不用转义；
- 以`#`开头的行是注释，空行会被忽略；
- 文本首尾空白会被去掉；如果整段文本用英文双引号包起来，最外层的双引号会被去掉（文本里有英文逗号时建议这样包）；文本里的双引号写成`""`；
- 需要换行时写`\n`（反斜杠加n），游戏会把它转换成真正的换行；
- 每个键都要有一行；某种语言缺某个键时会自动回退显示英文（`en.csv`）；如果`en.csv`也缺这个键，就会直接显示键名本身（不建议）；
- **不要翻译键名**（逗号前面的部分），只翻译逗号后面的文本。

**需要翻译的29个键：**

| 键名 | 用途 |
|---|---|
| `perk_name` | 特征名（继承者） |
| `perk_desc` | 特征描述 |
| `item_pouch_name` | 物品名（继承者包） |
| `item_pouch_desc` | 物品白色说明 |
| `tooltip_pouch_rule` | 物品提示框蓝色那行 |
| `tooltip_pouch_how` | 物品提示框绿色那行 |
| `config_auto_grant_label` | 设置开关「每局自动发 1 个包」的标签（原名「自动发放继承者包」） |
| `config_auto_grant_tooltip` | 「每局自动发 1 个包」的提示文字 |
| `config_turbulence_label` | 设置开关「时空乱流模式」的标签 |
| `config_turbulence_tooltip` | 「时空乱流模式」的提示文字 |
| `config_wheelchair_label` | 设置开关「轮椅模式」的标签 |
| `config_wheelchair_tooltip` | 「轮椅模式」的提示文字 |
| `settings_button_reissue` | 设置窗口按钮「再领一次包」 |
| `settings_button_reissue_tip` | 「再领一次包」按钮的悬停提示 |
| `settings_status_no_run` | 设置窗口状态文字：还没进入存档 |
| `settings_status_has_pouch` | 设置窗口状态文字：当前存档已有一只包 |
| `settings_status_no_pouch` | 设置窗口状态文字：当前存档没有包 |
| `settings_reissue_granted` | 点按钮后提示：已补发一只包 |
| `settings_reissue_already` | 点按钮后提示：已有一只，未重复发放 |
| `settings_reissue_no_run` | 点按钮后提示：还没进入存档 |
| `settings_reissue_busy` | 点按钮后提示：正在处理，请稍后再试 |
| `settings_reissue_failed` | 点按钮后提示：补发失败 |
| `turbulence_note_name` | 时空乱流告知单的标题 |
| `turbulence_note_desc` | 时空乱流告知单的正文 |
| `turbulence_note_flavor` | 时空乱流告知单底部的灰色斜体小字（“可能是敷衍。”） |
| `inherit_note_title` | 时空管理局便签/告知单的标题（已有包或什么都没发生时的便签） |
| `inherit_note_has_pack` | 已有包便签正文：“请注意查收。” |
| `inherit_note_has_pack_sign` | 已有包便签落款：“——by时空管理局” |
| `inherit_note_nothing` | 什么都没发生便签正文：“404！时空错误。无法与上一个时空链接。请不要保存！” |

**注意：**

- `manifest.xml`里的Mod显示名（固定中英双语）、设置窗口的分组标题「继承者包」、以及代码里极少数兜底文案是固定文本，**不会**跟着CSV改变；翻译CSV只会改变上面这29个键对应的游戏内文字。
- 翻译后自测：把新CSV放进`Mods\DeepSpacePawnshopInheritance\Localization\`，切换对应游戏语言并重启，依次检查新游戏特征页、继承者包提示框、Mod设置窗口（含开关/按钮/状态文字）、时空乱流告知单是否正常显示，没有缺字、截断或按钮文字溢出。
- 想提交翻译或反馈漏翻/错位，把CSV文件和对应游戏语言代码一起发来即可。
