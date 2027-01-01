# Inheritor: CSV localization guide for translators

> This is a companion document to `PUBLISH.en.md` (GitHub: https://github.com/yayayoungy/probably-stolen-inheritor/blob/main/TRANSLATING.en.md).

This mod's in-game text uses the game's official CSV localization mechanism for mods. The files live in the `Localization/` folder:

- `zh.csv`: Simplified Chinese (the game's current Chinese locale code is `zh`)
- `en.csv`: English (also the default fallback for any language without its own file)

To add a language, copy `en.csv` (or `zh.csv`), rename it to the matching locale code (for example `ja.csv`, `de.csv`, `ru.csv`, `fr.csv`, `es.csv`, `pl.csv`, `it.csv`, `ptBR.csv`, `ko.csv`, ...), and put it in the same `Localization/` folder. The file name (without `.csv`) must exactly match the game's Locale Code for that language (mind case, e.g. `ptBR`). If unsure, check `locale=...` in the game log or see how other mods name files in their `Localization/` folders. If the game uses variant codes such as `zh-Hans`, you can also ship a copy with the same content under that name.

**CSV format:**

- UTF-8 encoding; each line is `key,text`, split at the **first ASCII comma**, so commas, Chinese punctuation, `×` etc. later in the text need no escaping;
- lines starting with `#` are comments; blank lines are ignored;
- leading/trailing whitespace in the text is trimmed; if the whole text is wrapped in ASCII double quotes, the outer quotes are removed (recommended when the text contains ASCII commas); write a double quote inside the text as `""`;
- write `\n` (backslash + n) for a line break; the game converts it to a real newline;
- every key should have a line; if a language is missing a key it falls back to English (`en.csv`); if `en.csv` is missing it too, the key name itself is shown (not recommended);
- **do not translate the key names** (the part before the comma), only the text after it.

**The 29 keys to translate:**

| Key | Purpose |
|---|---|
| `perk_name` | Perk name (Inheritor) |
| `perk_desc` | Perk description |
| `item_pouch_name` | Item name (Inheritor's Pack) |
| `item_pouch_desc` | Item white description |
| `tooltip_pouch_rule` | Blue tooltip line on the pack |
| `tooltip_pouch_how` | Green tooltip line on the pack |
| `config_auto_grant_label` | Label of the "Automatically grant 1 pack per run" toggle (formerly "Automatically grant the Inheritor's Pack") |
| `config_auto_grant_tooltip` | Tooltip of the "Automatically grant 1 pack per run" toggle |
| `config_turbulence_label` | Label of the "Spacetime Turbulence Mode" toggle |
| `config_turbulence_tooltip` | Tooltip of "Spacetime Turbulence Mode" |
| `config_wheelchair_label` | Label of the "Wheelchair Mode" toggle |
| `config_wheelchair_tooltip` | Tooltip of "Wheelchair Mode" |
| `settings_button_reissue` | Settings button "Get Another Pack" |
| `settings_button_reissue_tip` | Hover tooltip of "Get Another Pack" |
| `settings_status_no_run` | Settings status: no save loaded yet |
| `settings_status_has_pouch` | Settings status: this save already has a pack |
| `settings_status_no_pouch` | Settings status: this save has no pack |
| `settings_reissue_granted` | Message after click: a replacement was granted |
| `settings_reissue_already` | Message after click: one already exists, nothing granted |
| `settings_reissue_no_run` | Message after click: no save loaded |
| `settings_reissue_busy` | Message after click: busy, try again |
| `settings_reissue_failed` | Message after click: failed to grant |
| `turbulence_note_name` | Title of the Spacetime Turbulence Notice |
| `turbulence_note_desc` | Body text of the Spacetime Turbulence Notice |
| `turbulence_note_flavor` | Gray italic flavor line at the bottom of the notice ("Probably perfunctory.") |
| `inherit_note_title` | Title of the Spacetime Administration Note (already-has-pack / nothing-happened notes) |
| `inherit_note_has_pack` | Already-has-pack note text: "Please check and receive it." |
| `inherit_note_has_pack_sign` | Already-has-pack note signature: "— by the Spacetime Administration" |
| `inherit_note_nothing` | Nothing-happened note text: "404! Spacetime Error. Unable to connect to the previous spacetime. Please do not save!" |

**Notes:**

- The mod display name in `manifest.xml` (fixed bilingual Chinese/English text), the settings section header "继承者包", and a few code fallback strings are fixed text and **do not** change with CSV files; translating the CSV changes only the in-game text for the 29 keys above.
- To test a translation: put the new CSV in `Mods\DeepSpacePawnshopInheritance\Localization\`, switch the game to that language and restart, then check the new-game perk page, the Inheritor's Pack tooltip, the mod settings window (toggles/button/status texts) and the Spacetime Turbulence Notice for missing glyphs, truncation or overflowing button text.
- To submit a translation or report missing/misplaced text, send the CSV together with the matching game locale code.
