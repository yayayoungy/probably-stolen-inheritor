# Inheritor (Deep Space Pawnshop: Inheritor's Pack)

> Mod list display name: **Inheritor** (fixed bilingual name, Chinese and English); the item it grants: **Inheritor's Pack**.

For **Probably Stolen 1.0.2.x** (built and tested against 1.0.2.2). Declares no capabilities; the mod scanner reports zero findings. Current version **1.2.1**.

## What it does

- Adds a **designated** pouch item, the *Inheritor's Pack*: same sprite, size and attributes as the vanilla fanny pack (`fanny_pack`), the smallest container in the game (**3×3 cells**, equippable, combat-accessible), under its own item id `deepspace_pawnshop_inheritance.pouch`.
- **Every save can get it**: when a new game starts, or when any save loads, the player receives one empty Inheritor's Pack if the run has never received one and has not inherited yet, while the **"Automatically grant 1 pack per run"** setting is on (**default: on**; formerly "Automatically grant the Inheritor's Pack"). Once per run; if you delete, sell or recycle it, it is not re-granted automatically.
- **The pack itself can be stored elsewhere like a vanilla fanny pack**: it may be placed inside other bags/backpacks (`BACKPACK_TAG`) or storage/smuggler bays and the dumping-ground stash (`storage_bay` series, `smuggler_bay` series, `dumping_ground_stash`). Where the pack lives does not matter for inheritance - only what is inside it does. Lock boxes, lockers, fridges, toolboxes, machines and gun slots keep the vanilla rule that refuses backpacks.
- **Inside the pack only storage items are refused (backpacks, storage bays, hidden compartments, etc.)**:
  - by tag: `BACKPACK_TAG`, `backpack`, `POUCH_TAG` (fanny packs, backpacks, satchels, modular pouches, the Inheritor's Pack itself);
  - by item id, real storage containers: storage bays (`makeshift_storage_bay`, `storage_bay`, `storage_bay_large`, `storage_bay_gun`, `storage_bay_chem`, `machine_bay`, `machine_bay_ext`, `hypertech_bay`), smuggler bays / stash (`smuggler_bay`, `smuggler_bay_mod`, `smuggler_bay_mini`, `dumping_ground_stash`), lock boxes / lockers (`sec_box`, `eng_box`, `med_box`, `evidence_box`, `service_box`, `lou_locker`).
  - **Anything else that physically fits in the 3×3 grid is allowed**: seed packets, pre-containers, the bottle printer, hot plates, blenders, toolbox, cybernetic scanner, ruined machines, rat traps, tools, bottles, food, keycards, ... `CONTAINER_TAG` is no longer refused as a whole.
- **Starting perk "Inheritor"**: positive, **costs 2 perk points**. Description: *"You inherited a few things. This is not a gift from nature — it is your own hard work."*
- **Capacity is a hard limit**: the pack is 3×3; the vanilla grid rules decide what fits.
- **The pack itself is worth 0 credits**: this prevents farming money by "get a pack → sell it → get another → sell again"; items inside keep their own value (older saves/snapshots are normalized to 0 on load/decode).
- **Tooltip text**:
  - Blue: `Storage items (backpacks, storage bays, hidden compartments, etc.) cannot be put inside this pack.`
  - Green: `Put items in and save your progress. A new game started with the [Inheritor] perk inherits the pack with everything inside.`
  - White: `A special fanny pack, just 3×3 cells like a regular one. What to put inside is up to you. Don't underestimate it.`

## Mod settings

The mod's settings window in the game's Mods menu contains four controls:

1. **Automatically grant 1 pack per run** (toggle, **default: on**; formerly "Automatically grant the Inheritor's Pack", renamed in 1.2.1):
   - On: opening a save that has no pack yet and has not inherited (an old save, or a new game without the perk) grants one empty pack automatically.
   - Off: no save ever receives an automatic pack. Normal inheritance through the **[Inheritor]** perk keeps working.
2. **Get Another Pack** button:
   - If the current save has **no** pack (for example you deleted it, or put it in the trash and it was recycled), one click grants **one** replacement. If the [Inheritor] inheritance is still pending, the normal inheritance runs first (bringing the previous save's contents); otherwise you receive one fresh empty pack.
   - If the current save **already has** a pack (on you, in another bag, in a storage bay, in the trash waiting to be recycled, or in the hidden stash), the button refuses and only reports that a pack already exists. Repeated clicks never add more packs.
   - The button works regardless of the auto-grant toggle. The replacement becomes the run's carrier and marks the inheritance resolved so a later perk/API inheritance cannot add a second pack.
3. **Spacetime Turbulence Mode (Beta)** (toggle, **off by default**, advanced mode, costs no perk points):
   - Tooltip: Items in the Inheritor's Pack in a new game may be lost. At least one will always be kept.
   - Only a **new game** with the Inheritor perk inheriting a previous save's pack is affected. The loss ratio comes from the equal-weight average of all faction reputations at the previous save's time (vanilla + factions added by other mods; average +200 = about 20%, 0 = about 40%, -200 = about 60%, linear; target lost units rounded down). Stacks lose units one at a time with equal probability, and at least one item unit always remains.
   - Compatibility hook: every save automatically captures all factions in `PlayerStore.storeReputations` (including mod-added ones); custom reputation sources can call `InheritancePouchApi.RegisterTurbulenceReputationProvider(id, Func<int>)` (no registration needed if the faction is already in storeReputations).
   - If anything is actually lost, one native sticky note (`postit`) is granted: **Spacetime Turbulence Notice**, with the text "You encountered spacetime turbulence and some accidents happened. The Spacetime Administration expresses its deep regret." and flavor "Probably perfunctory."
   - Fixed seed: hashed from the previous snapshot's runID / runNumber / slotId / pouch uniqueId / direct pack stacks / every faction's `factionId+reputation` sorted by factionId (including modded factions), excluding the save timestamp. Old snapshots without `factionReps` fall back to the legacy 8 vanilla fields (missing = 0).
4. **Wheelchair Mode** (toggle, **off by default**, 1.2.1):
   - Tooltip: Default: off. When on, a new game inherits the Inheritor's Pack and its contents from the previous save even if the [Inheritor] perk is not picked.
   - With it on, the **next new game** (even without picking the Inheritor perk) runs the normal inheritance: the pack and everything inside come from the most recently saved save (no pack / empty pack / 404 note rules unchanged); if Spacetime Turbulence Mode is also on it applies to this new-game inheritance as usual.
   - Only affects **new games**: when a new game starts with the toggle on and the perk absent, the run's mod data gets a `wheelchair_run` flag and from then on behaves like a perk-active run for inheritance. Existing saves are **not** retroactively affected (loading an old save with the toggle on does not suddenly inherit).
   - The toggle does not turn itself off: while it stays on, every new game started without the perk inherits; turn it off in the settings when you no longer want it.

## How to use it

1. Enable the mod and restart the game. In **any save**, find the Inheritor's Pack (granted automatically, via **Get Another Pack** in the settings, or the F9 debug `Inheritance Pouch` spawn button).
2. Put what you want to carry over into it (no storage items; seed packets, machines, tools, etc. are allowed if they fit).
3. **Save** (sleep, autosave, F5 quick save or the pause-menu save all count).
4. Return to the main menu, **start a new game**, pick **Inheritor** on the perks step (2 points).
5. Enter the new save: the pack and everything inside it are placed in your inventory (stacks, condition/durability features, water, chemical purity, ammo, attachments, lock state, seed genetics, keycard hack records, ...).

## Which save is "the previous save"?

Every time the game saves, the mod snapshots this run's carrier pack (and its legal contents only) per save slot into:

```
%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat
```

(Easy Save serialization encoded as Base64, written through `ModHelper`'s ModData file helpers; the previous version is kept as `inheritance_snapshots.bak.dat`.)

- On a new game, "the previous save" is the **most recently saved** slot.
- On an ongoing save, it is the most recently saved slot **other than the current one**.
- If that slot had no pack, the inherited pack is empty.
- Storage items (and anything inside them) are filtered out of snapshots and at delivery, so a bag-in-bag state from older builds is never carried into a new save.

## Ongoing saves & integration with other mods

**No perk, no inheritance.** An ongoing save without the Inheritor perk never inherits anything. To let it inherit, the perk has to be added to that run by other means:

1. **Mind Reprogrammer (vanilla item)**: the perk has `mindEditable = true`, and a Harmony postfix makes `MindReprogrammerHelper.GetEditablePerks` list it. The moment the Mind Reprogrammer adds the perk, another postfix on `MindReprogrammerHelper.Apply` resolves the inheritance.
2. **Any mod that simply adds `deepspace_pawnshop_inheritance.inherited_pouch` to `PlayerStore.Instance.startingPerks`**: the inheritance is resolved automatically before the next save, on waking up, when the shutter opens, or on any load.
3. **Calling the public API** (`DeepSpacePawnshopInheritance.InheritancePouchApi`): `IsPerkActive`, `HasInherited`, `HasPendingInheritance`, `GrantPerk`, `DeliverInheritance`, `GrantPerkAndInherit`, `DescribeStatus`. Without a hard reference, look up the exposed `Func<bool>` delegates with `ModHelper.Lookup<Func<bool>>("deepspace_pawnshop_inheritance", key)` using keys `is_perk_active`, `has_inherited`, `has_pending_inheritance`, `grant_perk`, `deliver_inheritance`, `grant_perk_and_inherit` (and `describe_status` as `Func<string>`).

If the run already owns its own pack when the perk is added, no second pack is created: if the existing pack is empty, the previous save's pack contents are moved unchanged into it; if it is not empty, the contents are packed into a Christmas gift box, with the note "Please check and receive it. — by the Spacetime Administration" placed beside it on the back counter desk first (the grey surface above the main inventory grid). If the back counter desk is full, the intact gift box itself is placed in the order main inventory (24×10) → trash → outside front counter (behind the roller shutter). Double-clicking the gift box removes the box and drops the original inherited items onto the surface where the box sits; if that surface is full for an item, that item falls back in the order main inventory → trash → outside front counter. The outside front counter is only a fixed 18×4 grid (the trade UI's pages are temporary and cannot be used for storage); if all of those places are full, the gift box/item is kept in the mod's ModData queue and retried automatically later instead of being discarded. With nothing to inherit (no pack / no saved pack / empty pack), only the perk is added and a note "404! Spacetime Error. Unable to connect to the previous spacetime. Please do not save!" is given. Inheritance resolves only once per run; a pack granted through **Get Another Pack** marks the inheritance resolved so no second pack can be added later.

**Important notes about the Mind Reprogrammer:**

- Removing the **Inheritor** perk with "Remove" does **not** reset the inheritance already resolved in this run, and does **not** take away or delete the Inheritor's Pack you already received; adding the perk again will not trigger inheritance again (it resolves only once per run).
- To test "add the perk to an ongoing save → inherit immediately", use a copy of an old save that has **no Inheritor perk and has not inherited yet**, and make sure the Mind Reprogrammer has at least **2 charges** and is not on cooldown. When charges are insufficient or it is cooling down, the Add/Remove buttons for 2-cost perks are greyed out.

## Install / uninstall / save safety

- **Install**: drop the folder (`manifest.xml`, `DeepSpacePawnshopInheritance.dll`, `Localization/`, `Textures/`, `preview.png`) into `Probably Stolen\Mods\`, start the game, select it in the Mods menu and **Activate**, then restart.
- **Before uninstalling**: empty the pack or take its contents out. Without the mod, the game does not know item id `deepspace_pawnshop_inheritance.pouch`; the pack becomes an "unknown" placeholder and its contents are not restored on load. Items already copied into a new save are ordinary items and are unaffected; the perk id stays in the save but has no effect.
- The mod only touches its own ModData files through `ModHelper`; it never touches save slot files. Harmony patches: 6 patch classes (2 Mind Reprogrammer, 2 pack-content gates, 1 pack-in-bag/storage gate, 1 settings window button).
- **Spacetime turbulence (1.1.0)**: `Turbulence.cs` edits the encoded snapshot nodes before `SaveManager.DecodeNodes` (reducing stack counts and pruning emptied stacks). `SlotSnapshot` gained `runID` / `runNumber`, a dynamic `factionReps` list (`factionId` + `reputation`, captured at save time from `PlayerStore.storeReputations` plus registered providers, sorted by factionId) and the legacy 8 fixed fields as fallback. The loss ratio uses the equal-weight average of all captured faction reps (+200=20%, 0=40%, -200=60%, rounded down, at least 1 unit kept); the seed (v3 prefix) includes every faction id+reputation. Only `DeliverInheritance(..., newGame: true)` applies turbulence; after the pack is placed, real losses spawn the native `postit` notice.
- **Wrapped inheritance gift (1.2.0)**: when the run already has a non-empty pack, overflow items are encoded (state + features) and packed into a native `gift` item; the payload is kept in mod data (`wrapped_gift_<uid>`) and the double-click handler is reattached on load via the `DS_INHERITANCE_WRAPPED_GIFT_TAG` tag. Placement order: back counter → main inventory → trash → outside front counter; if all four are full the gift payload stays queued (`pending_wrapped_gifts`, loose items `pending_loose_items`) and is retried on load/before save/wake/shutter open. Tabbed storage bays (e.g. `hypertech_bay`) accept the pack because the home check now allows any descendant grid of an allowed owner.
- **Wheelchair Mode (1.2.1)**: `ModConfig` defines `wheelchair_mode` (default false). In `OnNewGameStarted`, when the toggle is on and the perk was not picked, the run's mod data gets `wheelchair_run` and the normal `DeliverInheritance("new game with wheelchair mode", true)` runs. The inheritance gate is now `IsInheritanceAllowed()` (`IsPerkActive() || IsWheelchairRun()`), used by `HasPendingInheritance`, `OnGameLoadedLate`, `OnPeriodicCheck`, `OnGameSaving`, `ReissuePouch`, `EnsureInheritance` and the hard gate in `DeliverInheritance`; `IsPerkActive()` itself still means "the perk is picked" (public API unchanged). Old saves lack the `wheelchair_run` flag, so the toggle never affects them.

## Verified in game

- **1.0.0 / 1.0.1** (game 1.0.2.2 + 47 workshop mods): perk name/description/2 points, capacity refusal, save/inherit with contents and features, no feature doubling, no inheritance without perk, ongoing saves gaining the perk via Mind Reprogrammer / another mod / API.
- **1.0.2**: performance trim only (grid gates 3 → 2, runtime grid tag fast path).
- **1.0.3 / 1.0.4**: built and passed the mod scanner (`Refused=False`, no capabilities, 0 findings); rules, button and toggle were tested in game by the user (see `TESTING.zh-CN.md`, section 6).
- **1.1.0**: adds Spacetime Turbulence Mode (default off), snapshot metadata with old-snapshot fallback, and the native sticky note notice; scanner reports 153 methods / 0 findings; core items verified in game (see `TESTING.zh-CN.md`, section 8).
- **1.2.0**: non-empty existing-pack overflow is now packed into a Christmas gift box (back counter → main inventory → trash → outside front counter; double-click drops the original items onto the surface; if all four are full it is queued and placed automatically later); loose-item fallback order is main inventory → trash → outside front counter; the Inheritor's Pack can be stored in hypertech bays; scanner reports 171 methods / 0 findings; main paths verified in game, a few items whose conditions are unavailable are listed at the end of `TESTING.zh-CN.md` section 8.
- **1.2.1**: adds the Wheelchair Mode toggle (default off): the next new game inherits without picking the Inheritor perk (new game writes the `wheelchair_run` flag; new games only, existing saves untouched); renames the former "Automatically grant the Inheritor's Pack" toggle to **"Automatically grant 1 pack per run"** (config key `auto_grant` unchanged); two new localization keys `config_wheelchair_label`, `config_wheelchair_tooltip` (29 keys total); scanner reports 176 methods / 0 findings; **pending in-game verification** (see `TESTING.zh-CN.md` section 9).
