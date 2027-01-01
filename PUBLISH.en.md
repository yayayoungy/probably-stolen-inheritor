# Inheritor (Deep Space Pawnshop: Inheritor's Pack)

Game version: **Probably Stolen 1.0.2.x** (currently 1.0.2.2)  
Mod version: **1.2.1**  
Steam Workshop page: https://steamcommunity.com/sharedfiles/filedetails/?id=3865524584  
Declares no special capabilities; passes the official mod scanner with zero findings.  
This mod was made with AI assistance.

This mod started as a spontaneous project made for myself; I found it fun, so I expanded it and shared it.

---

## 1. What this mod adds

### 1.1 New starting perk: **Inheritor**

- **Type**: positive perk
- **Cost**: **2 perk points**
- **Description**: *"You inherited a few things. This is not a gift from nature — it is your own hard work."*
- **Effect**: pick it when starting a new game, and the new save inherits the **Inheritor's Pack** from **your previous save**, together with everything inside it as of that save (stack counts, durability/condition features, water, chemical purity, ammo, attachments, lock state, seed genetics, keycard hack records, and so on).

### 1.2 New item: **Inheritor's Pack**

- A **special 3×3 fanny pack**. Its sprite, size, equippability and combat accessibility are identical to the vanilla fanny pack (`fanny_pack`), but it is a separate item recognized only as the Inheritor's Pack.
- **The pack itself is worth nothing**: the Inheritor's Pack has a base value of **0**, so you cannot farm money by "get a pack → sell it → get another → sell again"; items inside still count at their own value.
- White description: **"A special fanny pack, just 3×3 cells like a regular one. What to put inside is up to you. Don't underestimate it."**
- Blue line: **"Storage items (backpacks, storage bays, hidden compartments, etc.) cannot be put inside this pack."**
- Green line: **"Put items in and save your progress. A new game started with the [Inheritor] perk inherits the pack with everything inside."**

#### What can and cannot go inside the pack

**Cannot go inside (storage items):**

- Bags: fanny packs, backpacks, satchels, modular pouches, the Inheritor's Pack itself, etc.
- Real storage containers: the storage bay series, smuggler bay series, hidden stash, lock boxes, lockers.

**Can go inside:**

- **Anything else is allowed as long as it physically fits in the 3×3 grid**: seed packets, pre-containers, the bottle printer, hot plates, blenders, toolbox, cybernetic scanner, ruined machines, rat traps, ordinary tools, bottles, food, materials, keycards, ...
- Capacity is a hard limit: the pack only has 3×3 cells; if it does not fit, it does not fit.

#### Where the Inheritor's Pack itself can be stored

- Like the vanilla fanny pack, it can go inside the main grid of **other backpacks / fanny packs**, and inside **storage bays, smuggler bays and the hidden stash**.
- **Where the pack lives does not affect inheritance**: on you, in another bag, or in a storage bay — it is all the same. Inheritance only cares about **what is inside the pack**.

### 1.3 How to use the mod

- Enable the mod and restart the game. Find the **Inheritor's Pack** in any save (granted automatically), put what you want to carry over into it (no storage items; anything else that fits is fine), and **save your progress** (sleeping, autosave, F5 quick save, or the pause-menu save all count). Return to the main menu, **start a new game**, and pick **Inheritor** on the perk page (2 points). Enter the new save: the Inheritor's Pack and everything inside it as of that save appear in your inventory.

You can then repeat the loop: adjust the pack in the new save → save → start another new game with the Inheritor perk → inherit again.

### 1.4 Mod settings

Open this mod's settings window from the game's **Mods** menu. It contains four controls:

1. **Automatically grant 1 pack per run** (toggle, **on by default**; formerly "Automatically grant the Inheritor's Pack", renamed in 1.2.1)
   - On: entering a save that has no Inheritor's Pack and has not inherited yet (an old save, or a new game without the perk) grants one empty Inheritor's Pack automatically.
   - Off: **no save receives an automatic empty pack**. Normal inheritance through the **Inheritor** perk is unaffected.
2. **Get Another Pack** (button)
   - If the current save has **no** Inheritor's Pack (for example you deleted it, or put it in the trash and it was recycled), click once to grant **one** replacement.
   - If the current save **already has one**, it only reports "This save already has an Inheritor's Pack; no extra pack was granted." and does not grant another one.
3. **Spacetime Turbulence Mode (Beta)** (toggle, **off by default**, advanced mode, costs no perk points)
   - Toggle tooltip: **"Items in the Inheritor's Pack in a new game may be lost. At least one will always be kept."**
   - When on: only when a **new game** inherits (with the **Inheritor** perk or via Wheelchair Mode), the number of items in the pack is randomly reduced based on the **average reputation of all factions** at the previous save's time (vanilla factions plus factions added by other mods; every faction gets one equal vote); higher average reputation means less loss: about 20% at +200, 40% at 0, and 60% at -200.
   - No matter what, **at least one item unit is always kept**.
   - If anything is actually lost, you receive the **Spacetime Turbulence Notice**.
   - When off, 100% nothing is lost.
4. **★ New in this update: Wheelchair Mode** (toggle, **off by default**, new in 1.2.1)
   - Toggle tooltip: **"Default: off. When on, a new game inherits the Inheritor's Pack and its contents from the previous save even if the [Inheritor] perk is not picked."**
   - When on: the **next new game** inherits even without picking the **Inheritor** perk — it runs the full inheritance flow and brings over the Inheritor's Pack and everything inside it from the most recently saved save (the empty-pack / note rules when the previous save has no pack or an empty pack are unchanged; if Spacetime Turbulence Mode is also on, it applies to this new-game inheritance as usual).
   - Only affects **new games**: when the run starts it gets a `wheelchair_run` flag in its save, and from then on behaves like a perk-active run for inheritance and carrying the pack forward. **Existing saves are not retroactively affected** (loading an old save with the toggle on does not suddenly inherit).
   - The toggle **does not turn itself off**: while it stays on, every new game started without the perk inherits. Turn it off in the settings when you no longer want it.

### 1.5 Which save is "the previous save"?

- The most recently saved slot among all save slots.
- Every time the game saves, the mod records the current save's Inheritor's Pack and its legal contents **per save slot** in:
  `ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat` (the previous version is kept automatically as `.bak.dat`).
- **When starting a new game**: "the previous save" is the **most recently saved** slot among all slots.
- **When adding the perk to an ongoing save**: "the previous save" is the most recently saved slot **other than the current one** (a save never inherits from itself).
- If the previous save has no pack (for example the pack was deleted and the save was saved afterwards), the new save / pending inheritance receives a **fresh empty pack**. So if you want a complete inheritance, remember to check the save first, then start a new game.

### 1.6 Language

This mod includes Chinese and English in-game text, and follows the game language: a Chinese game shows Chinese, an English game shows English, and other languages **show English** because no translation is included yet. The mod list name is a fixed bilingual name (Chinese and English) and does not change with the game language; the description on the publishing page is static text and does not switch with the game language.

---

## 2. Frequently Asked Questions (FAQ)

### Q1: After installing the mod, what happens when I load an old save or start a new game?

- When loading a save that has **no Inheritor's Pack and has not inherited yet**, if **Automatically grant 1 pack per run** is on, one **empty Inheritor's Pack** is placed in your inventory.
- Starting a new game **without the Inheritor perk**: you receive one empty Inheritor's Pack and inherit nothing from the previous save.
- Starting a new game **with the Inheritor perk**: you receive the previous save's Inheritor's Pack and its contents; if the previous save has no pack, you receive a fresh empty pack.
- Automatic granting happens **only once per save** (the game remembers that this run already received one).

### Q2: I deleted my Inheritor's Pack and saved. Will the mod grant another one when I load this save again?

**No.** Automatic granting only happens once per save; it is already recorded in the save. Deleting, selling or recycling the pack will not make the automatic grant fire again.

### Q3: I accidentally put my Inheritor's Pack in the trash and it was recycled. How do I get another one?

Open this mod's settings and click **Get Another Pack**.

- A replacement is granted only when the current save truly has no Inheritor's Pack anywhere.
- If the pack is still sitting in the trash bin **and has not been recycled yet**, the save still counts as having a pack, so the button will not grant another one. Once the trash is recycled and the pack is gone, clicking the button grants one.

### Q4: Can I click "Get Another Pack" repeatedly? Will it hand out one pack per click and flood me with packs?

**No.** Every click first checks the whole store for an Inheritor's Pack — on you, inside other bags, in storage bays, in the trash waiting to be recycled, in the hidden stash, and so on.

- No pack → grants **one**;
- A pack already exists → only reports "This save already has an Inheritor's Pack; no extra pack was granted.";
- Clicking repeatedly still leaves you with only one pack.

The replacement becomes this run's pack going forward, and the game treats this run as already inherited so a later perk or another mod's inheritance cannot add a second pack.

### Q5: What does the "Automatically grant 1 pack per run" toggle do? Is it on by default?

**It is on by default.** It controls only one thing: automatically granting an empty pack when there is no inheritance.

- On: the first time an old save or a new game without the [Inheritor] perk is entered, one empty pack is granted automatically; once per save.
- Off: **no save** receives an automatic empty pack.
- Turning it off **does not affect** normal inheritance through the **Inheritor** perk, nor the **Get Another Pack** button. The button still works while the toggle is off.
- After this mod is enabled, starting a new game with the **Inheritor** perk only adds the inheritance of the old save's pack — it does not affect any game story progress or other mods; it simply lets the player inherit the pack and its contents.

### Q6: I turned off the mod's auto pack granting and entered a save with no pack; later I turned the switch back on — will a pack be granted immediately? How is it decided?

**It is not granted at the instant you click Apply.** The mod does not run the grant when the setting is saved; the toggle only permits the next automatic check to grant. The actual grant happens on the next trigger: **loading a save, starting a new game, waking up on a new day, or opening the shutter**.

> Note: if a save has the Inheritor perk and has not inherited yet, inheritance still completes normally on load, waking up on a new day, opening the shutter or before saving, even while the toggle is off. The toggle only controls automatic empty-pack grants, not perk inheritance.

### Q7: I have the Inheritor perk, but the pack is gone now. Can I inherit the previous save's pack again? What if the previous save has no pack / was never saved / the pack was deleted?

1. **Inheritance was already resolved** (you received the pack and items before, and the pack was deleted/recycled later): it will **not** copy the previous save's pack again; clicking **Get Another Pack** only grants one fresh empty pack. This prevents farming the previous save's items by deleting the pack and re-inheriting.
2. **Inheritance has not happened yet** (this run has not received anything from the previous save): normal inheritance runs and brings over the pack and contents from "the previous save".
   - Previous save **has a pack** → that pack and its contents are inherited;
   - Previous save **has no pack** (or no pack was ever saved, or its pack is empty) → you get a **fresh empty Inheritor's Pack** and a Spacetime Administration Note saying "404! Spacetime Error. Unable to connect to the previous spacetime. Please do not save!"
   - If the previous save's pack data is damaged or cannot be read, the game does not crash; it only grants a fresh empty pack, writes a note in the log, and gives the same "404! Spacetime Error. Unable to connect to the previous spacetime. Please do not save!" note.

### Q8: My ongoing save did not pick the "Inheritor" perk. How can it inherit a pack from another save?

**No perk, no inheritance.** Put the Inheritor's Pack with your items in the save you want to inherit from and save it, then add the perk to the save without the [Inheritor] perk to inherit the pack from the other save. There are three ways to add the perk:

1. **Mind Reprogrammer**: **Inheritor** appears in its list (costs 2 charges; usable when not on cooldown); applying it resolves inheritance immediately. For charges/cooldown, see Q32.
2. **Another mod adds the perk directly**: if another mod can add perks, you can try it. The inheritance is resolved automatically before the next save, on waking up each day, when the shutter opens, or on load.
3. **Public API** (see "For mod authors" at the end).

### Q9: Can the Inheritor's Pack be placed in other backpacks or storage bays? Does where it lives affect inheritance?

- It can be placed in the main grid of **other backpacks / fanny packs**, and in **storage bays, smuggler bays and the hidden stash**.
- Lock boxes, lockers, fridges, toolboxes, machines, gun slots and other special containers still refuse backpacks under vanilla rules, so it cannot go there.
- **Where it lives does not affect inheritance**: even if the pack is inside another backpack or a storage bay when you save, a new game with the **Inheritor** perk inherits what is **inside the pack**; inheritance resolution only looks at the pack's contents, not where the pack is stored.

### Q10: What exactly cannot go inside the pack? Are seed packets, pre-containers, machines, the bottle printer and the toolbox allowed?

**Only "storage items" are refused**:

- Bags: fanny packs, backpacks, satchels, modular pouches, the Inheritor's Pack itself;
- Real storage containers: the storage bay series, smuggler bay series, hidden stash, lock boxes, lockers.
- In other words, nesting packs inside packs is not allowed.

**Everything else is decided purely by size**:

- Seed packets and pre-containers (larger ones naturally exceed 3×3 and will not fit);
- Bottle printer, hot plates, blenders, toolbox, cybernetic scanner, ruined machines, rat traps;
- Ordinary tools, bottles, food, materials, keycards, ...

If it fits in the 3×3 grid, it is allowed.

### Q11: Does inheriting consume the previous save's pack and its contents?

No. Inheritance only **copies** the pack and contents as of the previous save into the new save / resolved save; the previous save itself is not modified. The pack and its contents remain untouched.

### Q12: After inheriting into a new save, why do some things look "missing"?

- Features, durability/condition, water, chemical purity, ammo, attachments, lock state, seed genetics and keycard hack records are all saved and restored with the pack contents. If something looks inconsistent, it is usually a vanilla display condition.
- For example, the trait lines of a "modified seed" are only shown while a gene scanner is actively scanning. If the new save has no scanner or scanning is not turned on, the numbers are not shown; this does not mean the trait tags are lost.
- Blank keycard hack records behave similarly: they have no extra display restriction and are shown according to the vanilla state.

### Q13: If I start a new game without the "Inheritor" perk, can it inherit from the previous save? What do I get?

**It cannot inherit contents.** If **Automatically grant 1 pack per run** is on, the new save only receives one **empty Inheritor's Pack** with nothing from the previous save; automatic granting is still once per run.

### Q14: What is inside the automatically granted Inheritor's Pack? Is it empty?

Yes, it is empty (0 items). Automatic granting only gives an empty pack for you to fill; only when a new game picks the **Inheritor** perk and runs inheritance does the pack arrive with its contents.

### Q16: I have many saves. Which save's pack does a new game inherit?

It inherits the pack from the **most recently saved slot among all slots**, regardless of slot number or character progress. If several saves have packs and you want to choose one, save the desired save right before starting the new game so it becomes the most recent slot. When adding the perk to an ongoing save, the mod uses the most recently saved slot **other than the current one**.

### Q17: I changed the pack contents but quit without saving. Which version does the new game inherit?

It inherits the **last successfully saved** version. Unsaved changes never enter the snapshot, so neither loading nor a new game sees them. Once the pack is ready, remember to press F5 or save normally.

### Q18: Which actions record the pack's contents?

Every action that triggers a game save records them: sleeping / overnight save, autosave, F5 quick save, the pause-menu save button, etc. On save, the mod stores this run's Inheritor's Pack and its contents under that save slot.

### Q19: Can I inherit multiple times in the same save? If I remove the "Inheritor" perk and add it again, will it copy the previous save's pack again?

**No.** Inheritance only happens once per run, and the game remembers that this run has already inherited. Removing and re-adding the perk, reinstalling the mod or reloading repeatedly will not trigger inheritance again or copy the previous save's items again. If you lose the pack after inheritance is resolved — whether you discard it, sell it, or otherwise get rid of it — **Get Another Pack** only grants one empty pack.

### Q20: I deleted/recycled the pack, but I took the items out and stored them elsewhere. Will a new game inherit those items?

**No.** Inheritance only recognizes items that were **inside the Inheritor's Pack at the time of saving**. If the pack was deleted/recycled and the save was saved again, that slot's snapshot records "no pouch"; items you took out and kept on your character, in backpacks or in storage bays are ordinary save items and do not travel to a new game.

### Q21: I put the Inheritor's Pack in the trash and saved before it was recycled. Will it be inherited?

As long as the trash has not been recycled, the pack is still in the trash waiting area and still counts as this run's Inheritor's Pack: a save at that time records it and its contents, so a new game with the **Inheritor** perk can inherit it. Once the trash is recycled and you save again, the snapshot has no pack and a new game only gets an empty pack.
- Note: while the pack is still in the trash, **Get Another Pack** also considers the save as already having a pack and will not grant another one.

### Q22: Can the Inheritor's Pack be stolen or repossessed for debt? What if I sell it myself?

Like vanilla backpacks, it has protection flags that prevent random theft and repossession for debt. However, the pack itself has a value of **0**. You can still sell, drop or recycle it yourself; once you get rid of it, it is not granted automatically again — use **Get Another Pack** if you want one.

### Q23: Can the Inheritor's Pack be equipped? Can I open it in combat?

Yes. Its attributes follow the vanilla fanny pack: equippable, usable in combat, 3×3 cells; it works whether equipped or carried in a bag.

### Q24: Will my ordinary fanny pack or backpack automatically become an Inheritor's Pack? Why was my old fanny pack not inherited?

No. Only the dedicated **Inheritor's Pack** created by this mod is recorded and inherited; no other packs or storage items take part.

### Q25: After inheriting into a new save, can I continue passing the pack to another new save?

Yes, you can keep looping: adjust the contents of the Inheritor's Pack in a save → save → start another new game with **Inheritor** → inherit the most recently saved pack and contents.

### Q26: Is the placement of items inside the 3×3 grid preserved?

Yes. After inheritance in the new game, the layout matches the saved state.

### Q27: Are features/durability/water/seed traits/keycard hack records inside the pack preserved? Will the values be doubled?

They are preserved and do not double. The values of the items inside the Inheritor's Pack are restored from the previous save. See Q12.

### Q28: If I saved the pack inside another backpack/storage bay, where does the Inheritor's Pack appear in the new game?

It appears in the **new game's main inventory** (the mod places it back into your carried inventory). The outer backpack, storage bay or placement is not inherited, and nothing else inside those outer containers comes along — only the Inheritor's Pack itself and its contents.

### Q29: Can I put a cat, pet or other animal into the Inheritor's Pack and bring it to a new game?

Any ordinary animal item that does not count as a storage item and fits in the 3×3 grid can go inside and be inherited with the pack. For example, the "Cat Keeper" cat is 2x2 in size, so it can be put inside. Notes: items that depend on another mod require that mod to be enabled in the new game; also consider whether the new game can quickly obtain the supporting supplies, such as cat treats; if something looks wrong in the new game, send us the logs.

### Q30: Is this mod compatible with other mods? Could auto-sorting mods stuff storage items into the Inheritor's Pack?

It is designed to be compatible. Auto-sorting mods will sort items inside the pack, but they will not put storage items into the Inheritor's Pack — they cannot fit anyway, since the pack has its restrictions.

### Q31: Why can a "container/backpack" added by another mod be placed inside the Inheritor's Pack?

This mod decides whether something is a storage item in two ways: it is marked as a backpack/fanny-pack type item, or it is one of the vanilla real storage containers. A container added by another mod that matches neither is treated as an ordinary item and only checked by size; if it is marked as a backpack, it is still refused.

### Q32: In the Mind Reprogrammer, "Inheritor" shows [Active] and its Remove button is greyed out. Why?

- **[Active]**: this means the current run already has the **Inheritor** perk (picked at new game, added via Mind Reprogrammer, added by another mod/API, or left over in an older test save).
- **Greyed-out Remove button**: usually it is not this mod forbidding removal; the Mind Reprogrammer simply **lacks enough charges** (removing Inheritor costs 2 charges) or is on cooldown. Compare the buttons: 2-cost perks are grey, while 1-cost perks (such as Short Sleeper) are still bright — that means insufficient charge.
- Also: removing **Inheritor** does **not** reset inheritance already resolved and does **not** take away the pack you already have; adding it again will not trigger inheritance again (resolved only once per run).

### Q33: What is the relationship between "Inheritor" in the mod list and the item "Inheritor's Pack"?

**Inheritor** is the name of **this mod in the Mods list** and also the name of the starting perk; the **Inheritor's Pack** is the **item** granted by this mod. The names are similar, but one is the mod/perk and the other is a specific item.

### Q34: If I turn off "Automatically grant 1 pack per run", will my existing pack be taken away or stop working?

No. The toggle only controls whether future empty packs are granted automatically; your existing Inheritor's Pack, its contents, inheritance and the **Get Another Pack** button all keep working as usual.

### Q35: If "Automatically grant 1 pack per run" is off, can a new game with the "Inheritor" perk still inherit from the previous save?

Yes. The toggle only controls automatic empty-pack grants, not normal inheritance through the **Inheritor** perk; a new game with **Inheritor** selected still inherits the previous save's pack and contents as usual.

### Q36: Do I need to start a new game to use this mod? Can old saves / ongoing saves use it?

Old saves and ongoing saves both work, with different results:

- Old / ongoing save **without** the **Inheritor** perk: if automatic granting is on, it gets one empty Inheritor's Pack but does not inherit contents from the previous save; you can add the **Inheritor** perk via the Mind Reprogrammer / another mod / the API to inherit — once per run, and removing/re-adding the perk will not trigger it again (see Q8, Q19).
- New game: without the perk you only get an empty pack; with **Inheritor** selected you inherit the previous save's pack and contents.

### Q37: I got a pack in save A, filled it, then started a new game with the Inheritor perk as save B; after entering B I deleted save B. If I start another new game C with the Inheritor perk, will it still inherit the pack from save A?

**Yes — usually what you inherit is still a copy of save A's pack.** Deleting save B does not delete the snapshot B already left behind; new save C always uses the snapshot of "the most recently saved slot": if B never saved, it is still A; if B did save, C inherits the state from B's last save, which is usually a copy of A.
- Note: if the pack had already been deleted or recycled when B saved, B's snapshot records "no pack", and C will only receive a fresh empty pack.

### Q38: Does this mod hurt performance or cause stuttering?

- Zero overhead while the game is closed.
- While running, it only does work related to the Inheritor's Pack; for grids that are not the Inheritor's Pack grid, the extra inventory check does one very light test and stops, so the cost is tiny.
- If the game feels stuttery, check the mods listed earlier by Pa's panel first, and check other background programs. This mod's automatic avoidance does not cause errors or functional problems.
- This mod does not keep scanning the whole store in the background; it only checks and records things when you click the button, save, load, and so on.

### Q39: My save has been played for 300+ days and the save file is very large. Will this mod affect it?

No. The snapshot file does **not** grow with play time, and it does not copy the whole save:

- Each save slot keeps only the **latest** record; every save replaces that slot's old record, so history does not pile up;
- At most **32 save slots** are kept;
- It records only the Inheritor's Pack itself and the items inside its 3×3 grid — not all store items, storage or story data;
- The record file is about **244 KB** (with the backup, under 0.5 MB total), and even with many full slots it stays within a few MB;
- The pack is only looked up and written at the moment of saving, so there is no ongoing resource use; no special cleanup is needed.

### Q40: What is "Spacetime Turbulence Mode (Beta)" in the mod settings?

It is the **advanced mode toggle** of this mod, **off by default**. When it is on, it only triggers Spacetime Turbulence when starting a **new game** with the **Inheritor** perk — a hard mode where items in the Inheritor's Pack are randomly lost. For the exact loss rules, see Q41. It is currently in Beta; its rules and numbers may change in future updates.

### Q41: How exactly does Spacetime Turbulence Mode reduce the items in the pack?

- **First, check reputation**: every faction present at the previous save counts — vanilla factions plus factions added by other mods. Each faction gets one vote, and the average reputation is used. Higher average means less loss: about 20% at average +200, about 40% at 0, and about 60% at -200. One more mod faction means one more vote with the same weight as the others; if any faction's reputation changes, the average changes too.
- **Then work out how many units to lose**: multiply the pack's total item units by the loss ratio, and drop any fraction (never round up), so the loss never exceeds that ratio. For example, at average 200 the maximum loss is 20%: 5 units lose 1 and keep 4; 20% of 3 units is 0.6, which drops to 0, so nothing is lost. Either way, at least 1 unit is always kept.
- **Then pick what to lose**: for each unit to lose, pick one of the item stacks still in the pack at random (every stack has the same chance, regardless of value or size), and reduce that stack's count by 1; if it reaches 0, the whole stack is removed. Repeat until the target is reached or only 1 unit remains.
- Only the stacks sitting directly in the pack's own grid are affected; items stored inside another item are not lost separately. Surviving items keep their features and state.

### Q42: I turned on Spacetime Turbulence Mode, but inheritance lost nothing and gave no notice. Why?

It could be one of these cases:

- The pack is empty, or it contains only 1 item unit in total (at least 1 is always kept, so nothing can be lost);
- The calculation comes out below 1 unit, so the fraction is dropped and the target is 0 (common for a small pack with high reputation; for example, at average 200, 20% of 3 units is 0.6, which drops to 0; with 5 units, 1 is lost and 4 remain, exactly 80%);
- This is not a new-game inheritance (adding the perk to an ongoing save, pending inheritance on load, and **Get Another Pack** never trigger turbulence).

If nothing is actually lost, no **Spacetime Turbulence Notice** is given; that is normal.

### Q43: What is the "Spacetime Turbulence Notice"? What does it say?

It is an ordinary sticky note that already exists in the game, granted only when something is actually lost. Its title is **Spacetime Turbulence Notice**, and it reads:

> You encountered spacetime turbulence and some accidents happened. The Spacetime Administration expresses its deep regret. Probably perfunctory.

### Q44: How does the random loss in Spacetime Turbulence happen? Will re-rolling a new game or re-saving the previous save change the result?

The result is decided by a set of fixed details from the previous save: the save slot, the run itself, what stacks are in the pack, and all faction reputations at that time. Once saved, these details do not change, so:

- The same previous save gives the same lost items no matter how many new games you start;
- Loading that save and saving again without changing anything keeps the result the same;
- Only continuing to play that save so the pack contents or faction reputations actually change, then saving, can change the result;
- The log keeps a short note of what was lost this time, so it is easy to check later.

### Q45: Snapshots left by older mod versions did not record faction reputations. What happens if I turn on Spacetime Turbulence Mode after upgrading?

In a new game all faction reputations are 0; this is about the old snapshots left in the snapshot file by older mod versions before the upgrade, which did not record the reputations at that time. For such an old snapshot, all faction reputations are treated as **0**: the average is 0, the loss ratio is about 40%, and at least 1 unit is still kept. The other data already in the old snapshot is still used to decide the random result, so it remains fixed, with no error and no crash. Load that old save with the new version and save once; the new snapshot will record the real reputation of every faction present at that time (including modded factions), and the real values are used from then on.

### Q46: With Spacetime Turbulence Mode on, will automatic empty packs, inheritance from an ongoing save, or "Get Another Pack" lose items?

No. Turbulence mode **only applies when a new game with the Inheritor perk inherits the previous save's pack**:

- Automatically granted empty packs are empty anyway and are unaffected;
- Inheritance in an ongoing save after adding the perk via the Mind Reprogrammer / another mod / the API brings everything over normally, with no loss;
- **Get Another Pack** grants a fresh empty pack and is unaffected by turbulence.

### Q47: Will faction reputations added by other mods count toward Spacetime Turbulence?

Yes — a compatibility path is already in place:

- **Counted automatically**: as long as another mod adds its new faction to the game's own faction reputation list, this mod automatically records every faction that exists at each save (vanilla plus mod-added factions). They all take part in the average that decides how much is lost, and in the fixed randomness that decides what is lost. One more faction means one more equal vote; a change in any faction's reputation affects the result.
- **Custom interface**: if a mod keeps its reputation outside the game's own faction list, it can call the registration hook this mod provides and hand its reputation over. At save time this mod asks it for the current value (clamped to -200..200); if the same faction ID is registered, the value from the hook wins. See "For mod authors" at the end for code and an example.
- **Old saves / uninstalling**: if an old save has no faction reputations recorded, all 8 vanilla factions are treated as 0 (average 0, about 40% lost, at least 1 kept); if a mod is uninstalled later, the faction data already recorded in old saves stays and still works. New saves only record factions that exist at save time.

### Q48: Pa's optimization pack says "This mod's patches triggered automatic avoidance: 3 whole rollbacks, 6 partial rollbacks / impacts multiple optimizations". What does that mean? Is something wrong with this mod?

It is not an error and does not affect functionality. Pa's optimization pack noticed that this mod's changes and its optimizations touch the same game logic, so to keep the two from fighting, it temporarily switches its affected optimizations back to vanilla behavior.

This mod actually only changes 5 pieces of game logic (6 patches):

- lets the Inheritor's Pack go into other backpacks/storage bays, and keeps storage items out of the Inheritor's Pack;
- the final anti-nesting gate when an item actually enters a grid;
- Mind Reprogrammer compatibility;
- adds the **Get Another Pack** (再领一次包) button to the settings window.

The first two are shared logic that items pass through when entering or leaving grids, and many of Pa's optimizations hook into them, so the 9 automatically avoided items are:

- 连续试放时跳过已占格位 — skip occupied cells during repeated placement attempts
- 委托归约单播直调与多播缓存 — delegate-reduce single/multicast fast path
- 成组拖拽索引与同格预览复用 — group drag indexing and same-cell preview reuse
- 起拖父窗溯源与候选剪枝 — drag-start parent window tracing and candidate pruning
- 鱼缸定时模拟索引与喂食扫描 — fish tank tick simulation index and feeding scan
- 读档时在关闭窗口内直接创建图钉 — create pins directly inside closed windows while loading
- 拖拽高亮同格防抖 — drag highlight same-cell debounce
- 畜牧过夜拥挤缓存与位图移动 — husbandry overnight overcrowding cache and bitmap moves
- 漏斗窗口出口索引与批量吞吐 — hopper window outlet index and batch throughput

"Whole rollback" means that Pa optimization is entirely reverted to vanilla; "partial rollback" means only the small sub-path overlapping this mod is reverted while the rest keeps working. **This mod does not modify fish tanks, husbandry, hoppers or pins**; they are only affected indirectly because they pass through the same two shared inventory methods.

Pa's own panel also says: this is only an automatic fallback to vanilla so mod functionality is not broken, it does not cause errors, and there is no need to uninstall if the game is not stuttering. What is reverted are a few Pa accelerations, not game features.

### Q49: What should I do before uninstalling the mod?

**Take everything out of the Inheritor's Pack and make sure it is empty.**

- Without the mod the game does not recognize the Inheritor's Pack item id; on load the pack becomes an "unknown" placeholder and **its contents are not restored**.
- Ordinary items already copied into a new save are unaffected; the perk id remains in the save but has no effect.
- To completely clear the inheritance history after uninstalling, delete the `ModData\deepspace_pawnshop_inheritance\` folder (the game saves themselves are not affected).

### Q50: Where is the config file? How do I restore defaults?

- `ModConfigs\deepspace_pawnshop_inheritance.json` is only created after you change a setting.
- **Automatically grant 1 pack per run** is on by default; clicking **Reset** and then **Apply** in the settings window also restores defaults.
- The inheritance record file lives in `ModData\deepspace_pawnshop_inheritance\inheritance_snapshots.dat` (with a `.bak.dat` backup).

### Q51: Where are the logs?

`%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`  
This mod is listed as **Inheritor**; its log lines start with `[继承者]:`; the item it grants is the **Inheritor's Pack**.

### Q52: If I already have a non-empty Inheritor's Pack during inheritance, where does the overflow go when space runs out?

**Fallback order: back counter desk → main inventory (24×10) → trash → outside front counter (behind the roller shutter).**

- When the run already has a non-empty Inheritor's Pack, the inherited items from the overflow are packed into a Christmas gift box; the gift box and the "Please check and receive it. — by the Spacetime Administration" note are placed on the **back counter desk** first (the grey counter surface above the main inventory grid).
- If the back counter desk cannot fit, the **gift box itself (with all its contents)** is placed whole in the order **main inventory (24×10) → trash → outside front counter**, so a full back counter or main inventory never splits the gift box apart; even a gift box placed on the outside front counter stays intact and can be double-clicked to open.
- Double-clicking the gift box removes the box and drops the original inherited items (keeping their state) onto the counter surface where the box was; if that surface cannot fit an item, that item falls back in the order **main inventory → trash → outside front counter**.
- The outside front counter itself is a fixed 18×4 grid; the game's "pages" only exist in the customer negotiation/stock-ahead UI as temporary pages that are cleared when the customer changes or you leave, so they cannot be used as long-term storage.
- If the back counter, main inventory, trash and outside front counter are **all full**, the gift box (or an individual loose item/note) is never discarded: it is kept in this mod's ModData queue instead. It is retried automatically on load, before saving, when waking up for a new day, and when the shutter opens; as soon as space exists it is placed at the first available spot in the order back counter → main inventory → trash → outside front counter. The log records `queued ... deferred gift box` / `Placed deferred wrapped inheritance gift`.

### Q53: What is "Wheelchair Mode" in the mod settings?

It is an **assist-mode toggle** added in 1.2.1, **off by default**. When it is on, the next **new game** inherits the previous save's Inheritor's Pack and everything inside it even if the **Inheritor** perk was not picked — exactly like a new game with the perk (it inherits from the most recently saved slot with all contents/features; if Spacetime Turbulence Mode is also on, it is resolved as a new-game inheritance as usual).

- **New games only**: turning the toggle on and loading an existing save changes nothing for that save. Only **new games** started afterwards get the "wheelchair run" flag (`wheelchair_run` in the save's mod data) and carry the pack forward like a perk run.
- **It does not turn itself off**: while the toggle stays on, every new game started without the perk inherits. If you only want it for one run, turn it off afterwards.
- **Independent of the auto-grant toggle**: the inheritance still works with "Automatically grant 1 pack per run" turned off.
- The log shows `Wheelchair mode is on: this new game was started without the [Inheritor] perk and will still inherit.` and `Inheritance delivered (new game with wheelchair mode): from_snapshot, sourceSlot=...`.
- If you also pick the **Inheritor** perk in a new game with Wheelchair Mode on, it is handled as a normal new-game inheritance; no extra pack is added.

### Q54: How is "the next run" counted in Wheelchair Mode? What happens if I load an old save after turning it on?

- The toggle is only read the moment a **new game starts**: if it is on at that moment and the **Inheritor** perk was not picked, the run is flagged with `wheelchair_run` and immediately inherits the previous save's pack.
- After that, loading, saving or waking up next morning in that run keeps working like a perk run (inheritance resolves only once; no second pack is ever spawned).
- **Loading an existing save** after turning the toggle on: those saves have no `wheelchair_run` flag, so their behavior is completely unchanged (no retroactive inheritance; empty packs are still granted as before).
- Turning the toggle off: runs that already inherited under Wheelchair Mode are unaffected (their flag is stored in the save); **new games** started afterwards go back to "no perk, no inheritance, empty pack only".

---

## 3. For mod authors: integration API

Other mods can reference `DeepSpacePawnshopInheritance.InheritancePouchApi`, or look up the services exposed by this mod (ID `deepspace_pawnshop_inheritance`) with `ModHelper.Lookup`:

| Key | Type | Meaning |
|---|---|---|
| `is_perk_active` | `Func<bool>` | Whether the current run has the Inheritor perk |
| `has_inherited` | `Func<bool>` | Whether inheritance has been resolved in the current run |
| `has_pending_inheritance` | `Func<bool>` | Perk active (or a wheelchair-mode run) and inheritance still pending |
| `grant_perk` | `Func<bool>` | Add the perk to the current run |
| `deliver_inheritance` | `Func<bool>` | Resolve the inheritance immediately |
| `grant_perk_and_inherit` | `Func<bool>` | Add the perk and resolve the inheritance immediately |
| `describe_status` | `Func<string>` | Diagnostic summary |
| `register_turbulence_reputation_provider` | `Action<string, Func<int>>` | Register/replace a custom faction reputation provider for turbulence |
| `unregister_turbulence_reputation_provider` | `Action<string>` | Unregister a custom faction reputation provider |

Alternatively, a mod can skip the API and simply add `deepspace_pawnshop_inheritance.inherited_pouch` to `PlayerStore.Instance.startingPerks`: this mod detects it automatically before the next save, on waking up each morning, when the shutter opens, or on load, and resolves the inheritance.

**Turbulence faction reputation provider example:**

```csharp
using DeepSpacePawnshopInheritance;

void OnEnable()
{
    // Called whenever a snapshot is saved; return the current reputation in -200..200
    InheritancePouchApi.RegisterTurbulenceReputationProvider("MY_MOD_FACTION", () => MyFactionReputation);
}

void OnDisable()
{
    InheritancePouchApi.UnregisterTurbulenceReputationProvider("MY_MOD_FACTION");
}
```

Without a hard DLL reference: `ModHelper.Lookup<Action<string, Func<int>>>("deepspace_pawnshop_inheritance", "register_turbulence_reputation_provider")?.Invoke("MY_MOD_FACTION", () => MyFactionReputation);`. If the faction is already added to `PlayerStore.storeReputations`, no API call is needed — it is captured automatically.

### For translators: adding other languages (CSV localization)

This mod supports adding other languages through CSV files. The full guide (file naming rules, CSV format, the 29 keys and their purpose, notes and testing steps) is kept as a separate document: [`TRANSLATING.en.md`](TRANSLATING.en.md) (GitHub: https://github.com/yayayoungy/probably-stolen-inheritor/blob/main/TRANSLATING.en.md).

---

The mod's source code and in-game testing information are publicly available on GitHub: https://github.com/yayayoungy/probably-stolen-inheritor

*Thank you for using the Inheritor mod. If you run into any problems, feel free to leave a comment on the Steam Workshop page or open an issue on GitHub.*
