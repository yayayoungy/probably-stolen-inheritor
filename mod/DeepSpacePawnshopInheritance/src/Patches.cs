using System.Collections.Generic;
using HarmonyLib;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>
    /// The vanilla Mind Reprogrammer only lists vanilla mind-editable perks (it iterates
    /// StartingPerkList.AllPerkDefinitions(), which leaves out mod perks). Append ours so an ongoing save
    /// can also gain the perk in-game, then inherit the pouch.
    /// </summary>
    [HarmonyPatch(typeof(MindReprogrammerHelper), nameof(MindReprogrammerHelper.GetEditablePerks))]
    internal static class MindReprogrammerEditablePerksPatch
    {
        private static void Postfix(List<StartingPerk> __result)
        {
            if (__result == null)
            {
                return;
            }
            StartingPerk definition = StartingPerkList.GetModPerk(InheritanceManager.PerkId);
            if (definition == null || !definition.mindEditable)
            {
                return;
            }
            for (int i = 0; i < __result.Count; i++)
            {
                if (__result[i] != null && __result[i].id == definition.id)
                {
                    return;
                }
            }
            __result.Add(definition);
        }
    }

    /// <summary>
    /// The Inheritor's Pack itself behaves like a vanilla fanny pack and may be stored inside other bags
    /// (any BACKPACK_TAG item: fanny packs, backpacks, ...) or inside a storage bay / smuggler bay. Vanilla
    /// container rules refuse every BACKPACK_TAG item, so for this one item - and only when the target grid
    /// is the main grid of such a home - we answer "yes" ourselves. The essential safety checks of the
    /// original method are repeated here (insert lock, never inside itself, owned item, owned container).
    /// Locks, fridges, toolboxes, machines, gun slots and the pack's own grid still use the vanilla rules.
    /// </summary>
    [HarmonyPatch(typeof(GameGridInventory), nameof(GameGridInventory.MayHaveValidInventorySlot))]
    internal static class PouchMayBeStoredInBagPatch
    {
        private static bool Prefix(GameGridInventory __instance, GameItem item, ref bool __result)
        {
            if (item == null || __instance == null || !InheritanceManager.IsOurPouch(item))
            {
                return true;
            }
            if (!InheritanceManager.IsAllowedPouchHome(__instance, item))
            {
                return true;
            }
            if (__instance.IsInsertLocked() || !GeneralHelper.IsItemOwned(item) || GraphUtils.FindParentEquals(__instance, item))
            {
                return true;
            }
            __result = true;
            return false;
        }
    }

    /// <summary>
    /// Belt-and-braces enforcement of the pouch's "no bags / storage containers inside" rule, kept as cheap as possible:
    ///  - MayHaveValidInventorySlot postfix: only when a slot search said "yes" does it ask whether the
    ///    inventory is an inheritance pouch grid (one tag lookup via InheritanceManager.IsForbiddenPouchContent);
    ///    for every other inventory that is a single dictionary lookup.
    ///  - UncheckedAccept prefix: the single funnel through which items actually enter a GameGridInventory
    ///    (items.Add only happens there), so no vanilla path, auto-sorter or performance patch can insert a
    ///    backpack / pouch / container into the pouch grid even if it bypassed the admission check above.
    /// Deliberately no patch on TryFindOneValidInventorySlot: that method is the hottest slot-search path
    /// (other mods patch it too for speed) and the UncheckedAccept gate already makes a bypass harmless.
    /// During save decoding (SaveManager.IsDecoding) both gates step aside so existing saves load unchanged.
    /// </summary>
    [HarmonyPatch(typeof(GameGridInventory), nameof(GameGridInventory.MayHaveValidInventorySlot))]
    internal static class PouchInventoryMayAcceptPatch
    {
        private static void Postfix(GameGridInventory __instance, GameItem item, ref bool __result)
        {
            if (__result && !SaveManager.IsDecoding && InheritanceManager.IsForbiddenPouchContent(__instance, item))
            {
                __result = false;
            }
        }
    }

    [HarmonyPatch(typeof(GameGridInventory), nameof(GameGridInventory.UncheckedAccept))]
    internal static class PouchInventoryAcceptPatch
    {
        private static bool Prefix(GameGridInventory __instance, GameItem item)
        {
            return SaveManager.IsDecoding || !InheritanceManager.IsForbiddenPouchContent(__instance, item);
        }
    }

    /// <summary>
    /// The vanilla mod configuration window only renders config entries (toggles, sliders, inputs...).
    /// For our own mod window append the "Get Another Pack" (再领一次包) action block so the player can request one
    /// replacement pouch without touching the auto-grant toggle. Other mods' windows are untouched.
    /// </summary>
    [HarmonyPatch(typeof(ModConfigWindow), nameof(ModConfigWindow.Open))]
    internal static class ModConfigWindowOpenPatch
    {
        private static void Postfix(LoadedMod mod, CustomUIWindow __result)
        {
            if (__result == null || mod == null || mod.Manifest == null || mod.Manifest.ID != InheritanceManager.ModId)
            {
                return;
            }
            ModSettings.AddReissueControl(__result);
        }
    }

    /// <summary>As soon as the Mind Reprogrammer adds our perk to the run, resolve the inheritance.</summary>
    [HarmonyPatch(typeof(MindReprogrammerHelper), nameof(MindReprogrammerHelper.Apply))]
    internal static class MindReprogrammerApplyPatch
    {
        private static void Postfix(StartingPerk definition)
        {
            if (definition == null || definition.id != InheritanceManager.PerkId)
            {
                return;
            }
            if (!InheritanceManager.IsRunReady() || !InheritanceManager.IsPerkActive())
            {
                return;
            }
            InheritanceManager.EnsureInheritance("mind reprogrammer", false);
        }
    }
}
