using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>One item stack packed inside a wrapped inheritance gift box.</summary>
    internal sealed class WrappedGiftEntry
    {
        public string saveStateJson;
        public string featuresBase64;
        public int featureCount;
    }
}

namespace DeepSpacePawnshopInheritance
{
    /// <summary>Outcome of a manual "Get Another Pack" (再领一次包) request (settings button).</summary>
    internal enum ReissueResult
    {
        Granted,
        AlreadyPresent,
        NoRunLoaded,
        Busy,
        Failed
    }

    /// <summary>
    /// All runtime logic of the mod: granting the pouch, carrying it across saves and delivering the
    /// inheritance when the starting perk is active.
    /// </summary>
    internal static class InheritanceManager
    {
        public const string ModId = "deepspace_pawnshop_inheritance";
        public const string PerkId = ModId + ".inherited_pouch";
        public const string PouchItemId = ModId + ".pouch";
        public const string PouchTag = "DS_INHERITANCE_POUCH_TAG";
        public const string PouchGridTag = "DS_INHERITANCE_POUCH_GRID_TAG";
        public const string WrappedGiftTag = "DS_INHERITANCE_WRAPPED_GIFT_TAG";
        public const string WrappedGiftPayloadTag = "DS_INHERITANCE_WRAPPED_GIFT_PAYLOAD_STRING";

        // Keys in the per-run mod data (PlayerStore.modData, saved inside the slot).
        internal const string KeyGranted = "granted";                 // a pouch was already handed out in this run
        internal const string KeyInherited = "inherited";             // the inheritance was already resolved in this run
        internal const string KeyCarrierUid = "carrier_uid";          // uniqueId of the pouch that is carried forward
        internal const string KeyInheritedFromSlot = "inherited_from_slot";
        internal const string KeyWheelchairRun = "wheelchair_run";    // this run was started with wheelchair mode on (inherits without the perk)
        private const string KeyPendingGifts = "pending_wrapped_gifts"; // queued intact gift payloads when every store inventory is full
        private const string KeyPendingLooseItems = "pending_loose_items"; // queued loose item entries when every store inventory is full

        private const int PouchWidth = 3;
        private const int PouchHeight = 3;

        private static ModLog log;
        private static bool busy;

        public static ModLog Log { get { return log; } }

        public static void Init(ModLog modLog)
        {
            log = modLog;
        }

        // ------------------------------------------------------------------------------------------
        // Run state helpers
        // ------------------------------------------------------------------------------------------

        public static bool IsRunReady()
        {
            return PlayerStore.Instance != null
                && EmporiumEntry.Instance != null
                && EmporiumEntry.Instance.invElement != null;
        }

        public static bool IsPerkActive()
        {
            return ModHelper.IsStartingPerkActive(PerkId);
        }

        /// <summary>
        /// True when this run was started as a new game while the "wheelchair mode" setting was on and the
        /// [Inheritor] perk was not picked. The flag is stored in the run's mod data, so reloading the save
        /// (or a retry after a failed delivery) keeps the run eligible for the inheritance.
        /// </summary>
        public static bool IsWheelchairRun()
        {
            return ModHelper.GetModDataBool(ModId, KeyWheelchairRun, false);
        }

        /// <summary>
        /// True when this run may resolve the inheritance: the [Inheritor] starting perk is active, or the
        /// run was started under wheelchair mode. Existing saves without the perk are never affected by
        /// turning wheelchair mode on later (the flag is only written when a new game starts).
        /// </summary>
        public static bool IsInheritanceAllowed()
        {
            return IsPerkActive() || IsWheelchairRun();
        }

        public static bool HasInherited()
        {
            return ModHelper.GetModDataBool(ModId, KeyInherited, false);
        }

        public static bool HasPendingInheritance()
        {
            return IsRunReady() && IsInheritanceAllowed() && !HasInherited();
        }

        private static bool HasGranted()
        {
            return ModHelper.GetModDataBool(ModId, KeyGranted, false);
        }

        private static int GetCarrierUid()
        {
            return ModHelper.GetModDataInt(ModId, KeyCarrierUid, 0);
        }

        private static void SetCarrierUid(int uid)
        {
            ModHelper.SetModDataInt(ModId, KeyCarrierUid, uid);
        }

        private static void SetFlag(string key, bool value)
        {
            ModHelper.SetModDataBool(ModId, key, value);
        }

        // ------------------------------------------------------------------------------------------
        // Pouch lookup
        // ------------------------------------------------------------------------------------------

        public static bool IsOurPouch(GameItem item)
        {
            return item != null && (item.identifier == PouchItemId || item.IsTag(PouchTag));
        }

        // ------------------------------------------------------------------------------------------
        // Storage-like (backpack / container) items: never allowed inside the inheritance pouch
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Rule for what the Inheritor's Pack refuses (option A, 1.0.3): only bags and real storage
        /// containers are kept out, everything else is decided purely by whether it physically fits in the
        /// 3x3 grid (seed packets, pre-containers, bottles, food, tools, ordinary machines such as the
        /// bottle printer, toolbox, ... are all allowed when they fit).
        ///  - bag-type tags: BACKPACK_TAG, lowercase "backpack", POUCH_TAG (fanny packs, backpacks, satchels,
        ///    modular pouches, the Inheritor's Pack itself);
        ///  - real storage containers by item id: storage bays, smuggler bays, lock boxes / lockers, the
        ///    dumping ground stash. They carry CONTAINER_TAG in vanilla, but so do harmless machines and
        ///    tools, so they are matched by id instead of by that shared tag.
        /// </summary>
        private static readonly string[] BagTags =
        {
            "BACKPACK_TAG", "backpack", "POUCH_TAG"
        };

        private static readonly HashSet<string> StorageContainerIds = new HashSet<string>
        {
            // storage bays
            "makeshift_storage_bay", "storage_bay", "storage_bay_large", "storage_bay_gun", "storage_bay_chem",
            "machine_bay", "machine_bay_ext", "hypertech_bay",
            // smuggler bays / stash
            "smuggler_bay", "smuggler_bay_mod", "smuggler_bay_mini", "dumping_ground_stash",
            // lock boxes / lockers
            "sec_box", "eng_box", "med_box", "evidence_box", "service_box", "lou_locker"
        };

        /// <summary>Real storage containers (storage bays, smuggler bays, stash) the pack itself may live in.</summary>
        private static readonly HashSet<string> StorageBayIds = new HashSet<string>
        {
            "makeshift_storage_bay", "storage_bay", "storage_bay_large", "storage_bay_gun", "storage_bay_chem",
            "machine_bay", "machine_bay_ext", "hypertech_bay",
            "smuggler_bay", "smuggler_bay_mod", "smuggler_bay_mini", "dumping_ground_stash"
        };

        public static bool IsStorageLike(GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            for (int i = 0; i < BagTags.Length; i++)
            {
                if (item.IsTag(BagTags[i]))
                {
                    return true;
                }
            }
            return item.identifier != null && StorageContainerIds.Contains(item.identifier);
        }

        /// <summary>Snapshot-side variant of <see cref="IsStorageLike"/> for an encoded item node.</summary>
        public static bool IsStorageLikeNode(SaveItemNode node)
        {
            if (node == null)
            {
                return false;
            }
            TagSystem state = node.itemState;
            if (state != null)
            {
                for (int i = 0; i < BagTags.Length; i++)
                {
                    if (state.IsTag(BagTags[i]))
                    {
                        return true;
                    }
                }
            }
            return node.identifier != null && StorageContainerIds.Contains(node.identifier);
        }

        /// <summary>
        /// True when the Inheritor's Pack may be placed into <paramref name="inventory"/>: the main grid
        /// of another bag / backpack / fanny pack (BACKPACK_TAG) or of a storage bay / smuggler bay.
        /// The pack behaves like a vanilla fanny pack here - it can be stored elsewhere, and where it
        /// lives does not matter for the inheritance (only its contents do). Special-purpose containers
        /// (lock boxes, fridges, toolboxes, machines, gun slots, ...) are not homes and fall back to the
        /// vanilla rules, which refuse backpacks.
        /// </summary>
        public static bool IsAllowedPouchHome(GameInventory inventory, GameItem pouch)
        {
            if (inventory == null || pouch == null)
            {
                return false;
            }
            GameItem owner = inventory.GetParentItem();
            if (owner == null || IsOurPouch(owner) || owner.contentWindow == null)
            {
                return false;
            }
            // Storage bays with expansion tabs (for example hypertech_bay) keep their grids inside a
            // machinery panel/tab wrapper, so accepting any grid that descends from the allowed owner
            // is required in addition to the direct contentWindow.child case.
            if (!GraphUtils.FindParentEquals(inventory, owner))
            {
                return false;
            }
            if (owner.IsTag("BACKPACK_TAG") || owner.IsTag("backpack"))
            {
                return true;
            }
            return owner.identifier != null && StorageBayIds.Contains(owner.identifier);
        }

        /// <summary>
        /// True when <paramref name="item"/> is a storage-like item being inserted into the content
        /// inventory of an inheritance pouch. The pouch's own grid carries <see cref="PouchGridTag"/>
        /// (set by PouchFactory), so for every other inventory this is a single tag lookup - the Harmony
        /// gates call this very often, so the fast path matters.
        /// </summary>
        public static bool IsForbiddenPouchContent(GameInventory inventory, GameItem item)
        {
            if (inventory == null || item == null)
            {
                return false;
            }
            if (!inventory.IsTag(PouchGridTag))
            {
                return false;
            }
            return IsStorageLike(item);
        }

        /// <summary>
        /// Removes storage-like item nodes (and everything nested inside them) from an encoded item tree
        /// produced by <see cref="SaveManager.EncodeNodes"/>. The first node (the pouch itself) is always
        /// kept. Used both when snapshotting and before decoding an older snapshot, so a bag-in-bag state
        /// can never be carried into a new save.
        /// </summary>
        public static List<SaveItemNode> FilterStorageLikeNodes(List<SaveItemNode> nodes, ModLog logger, string context)
        {
            if (nodes == null || nodes.Count <= 1)
            {
                return nodes;
            }
            Dictionary<long, SaveItemNode> byUuid = new Dictionary<long, SaveItemNode>();
            for (int i = 0; i < nodes.Count; i++)
            {
                SaveItemNode node = nodes[i];
                if (node != null && !byUuid.ContainsKey(node.uuid))
                {
                    byUuid.Add(node.uuid, node);
                }
            }
            SaveItemNode root = nodes[0];
            if (root == null)
            {
                return nodes;
            }

            HashSet<long> kept = new HashSet<long>();
            Queue<SaveItemNode> queue = new Queue<SaveItemNode>();
            kept.Add(root.uuid);
            queue.Enqueue(root);
            int droppedItems = 0;

            while (queue.Count > 0)
            {
                SaveItemNode node = queue.Dequeue();
                List<long> oldChildren = node.childItems ?? new List<long>();
                List<int> oldInventoryNodes = node.childItemInventoryNode ?? new List<int>();
                List<long> newChildren = new List<long>();
                List<int> newInventoryNodes = new List<int>();
                for (int i = 0; i < oldChildren.Count; i++)
                {
                    SaveItemNode child;
                    if (!byUuid.TryGetValue(oldChildren[i], out child) || child == null)
                    {
                        continue;
                    }
                    if (IsStorageLikeNode(child))
                    {
                        droppedItems++;
                        if (logger != null)
                        {
                            logger.Log("Storage-like item '" + child.identifier + "' inside the inheritance pouch was ignored ("
                                + context + "); it is not carried over.");
                        }
                        continue;
                    }
                    if (kept.Add(child.uuid))
                    {
                        newChildren.Add(oldChildren[i]);
                        newInventoryNodes.Add(i < oldInventoryNodes.Count ? oldInventoryNodes[i] : 0);
                        queue.Enqueue(child);
                    }
                }
                node.childItems = newChildren;
                node.childItemInventoryNode = newInventoryNodes;
            }

            if (droppedItems == 0)
            {
                return nodes;
            }

            List<SaveItemNode> result = new List<SaveItemNode>(kept.Count);
            for (int i = 0; i < nodes.Count; i++)
            {
                SaveItemNode node = nodes[i];
                if (node != null && kept.Contains(node.uuid))
                {
                    result.Add(node);
                }
            }
            return result;
        }

        /// <summary>Every item currently belonging to the store (all player inventories plus hireling inventories).</summary>
        public static List<GameItem> GetStoreItems()
        {
            List<GameItem> result = new List<GameItem>();
            EmporiumEntry entry = EmporiumEntry.Instance;
            if (entry == null)
            {
                return result;
            }
            List<GameItem> all = entry.GetAllItems();
            if (all != null)
            {
                result.AddRange(all);
            }
            if (entry.hirelingInv != null)
            {
                GraphUtils.CollectAllChildrenType(entry.hirelingInv, result);
            }
            // Items parked in the hidden stash (dumping_ground_stash) are not part of GetAllItems();
            // count them too so a pack stored there is never mistaken for a lost pack.
            try
            {
                List<GameItem> parked = HiddenStashHelper.GetParkedItems();
                if (parked != null)
                {
                    result.AddRange(parked);
                }
            }
            catch
            {
                // Hidden stash helper is optional for pack lookup; ignore if unavailable in this state.
            }
            return result;
        }

        public static GameItem FindPouchByUid(int uid)
        {
            if (uid == 0)
            {
                return null;
            }
            foreach (GameItem item in GetStoreItems())
            {
                if (IsOurPouch(item) && item.uniqueId == uid)
                {
                    return item;
                }
            }
            return null;
        }

        public static GameItem FindAnyPouch()
        {
            foreach (GameItem item in GetStoreItems())
            {
                if (IsOurPouch(item))
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>The pouch that represents this save (the one whose contents are carried forward).</summary>
        public static GameItem FindCarrierPouch()
        {
            GameItem pouch = FindPouchByUid(GetCarrierUid());
            if (pouch != null)
            {
                return pouch;
            }
            return null;
        }

        /// <summary>Makes sure the carrier uid points at an existing pouch, adopting the first pouch found.</summary>
        private static GameItem EnsureCarrierRecorded()
        {
            GameItem carrier = FindCarrierPouch();
            if (carrier != null)
            {
                return carrier;
            }
            GameItem any = FindAnyPouch();
            if (any != null)
            {
                SetCarrierUid(any.uniqueId);
                return any;
            }
            return null;
        }

        // ------------------------------------------------------------------------------------------
        // Hook handlers
        // ------------------------------------------------------------------------------------------

        /// <summary>New game started (base items and scenario kit are already placed).</summary>
        public static void OnNewGameStarted(string scenarioId)
        {
            try
            {
                NormalizePouchValues();
                bool perkActive = IsPerkActive();
                if (!perkActive && ModSettings.WheelchairModeEnabled)
                {
                    // Wheelchair mode: this brand new run inherits even though the [Inheritor] perk was not
                    // picked. Mark the run so the retry/reload paths treat it like a perk-active run; older
                    // saves that lack the flag are not touched by the toggle.
                    SetFlag(KeyWheelchairRun, true);
                    log.Log("Wheelchair mode is on: this new game was started without the [Inheritor] perk and will still inherit.");
                }
                if (perkActive || IsWheelchairRun())
                {
                    // Primary path: the starting perk is active on a brand new save, or wheelchair mode
                    // unlocked the inheritance for this new run.
                    DeliverInheritance(perkActive ? "new game with starting perk" : "new game with wheelchair mode", true);
                }
                else
                {
                    EnsureAutoGrant("new game");
                }
            }
            catch (Exception ex)
            {
                log.Error("OnNewGameStarted failed: " + ex);
            }
        }

        /// <summary>An existing save finished loading (inventories are decoded at this point).</summary>
        public static void OnGameLoadedLate()
        {
            try
            {
                // Older saves stored the pack with value 50; zero it on load so it cannot be sold
                // for money and then requested again.
                NormalizePouchValues();
                EnsureWrappedGiftHandlers();
                RetryPendingDeliveries("save loaded");
                if (IsInheritanceAllowed() && !HasInherited())
                {
                    // The perk is on this run (picked at new game or added later by other means), or the
                    // run was started under wheelchair mode, and the inheritance has not been delivered
                    // yet: deliver it now if needed.
                    DeliverInheritance("save loaded with perk active", false);
                }
                else
                {
                    EnsureAutoGrant("save loaded");
                }
            }
            catch (Exception ex)
            {
                log.Error("OnGameLoadedLate failed: " + ex);
            }
        }

        /// <summary>Cheap periodic check so a perk added mid-run by another mod takes effect without a reload.</summary>
        public static void OnPeriodicCheck(string reason)
        {
            try
            {
                if (IsInheritanceAllowed() && !HasInherited())
                {
                    DeliverInheritance(reason, false);
                }
                else if (!HasGranted())
                {
                    EnsureAutoGrant(reason);
                }
                RetryPendingDeliveries(reason);
            }
            catch (Exception ex)
            {
                log.Error("Periodic check '" + reason + "' failed: " + ex);
            }
        }

        /// <summary>The game is about to write the current slot.</summary>
        public static void OnGameSaving()
        {
            try
            {
                if (!IsRunReady())
                {
                    return;
                }

                NormalizePouchValues();
                RetryPendingDeliveries("before save");

                // Catch-all: if the perk became active since the last check (added by another mod or by
                // hand), or this run was started under wheelchair mode, resolve the inheritance now so it
                // is part of this very save.
                if (IsInheritanceAllowed() && !HasInherited())
                {
                    DeliverInheritance("before save", false);
                }

                CaptureSnapshotForCurrentSlot();
            }
            catch (Exception ex)
            {
                log.Error("OnGameSaving failed: " + ex);
            }
        }

        /// <summary>Keeps every live Inheritor's Pack at 0 credits (old saves may still store 50).</summary>
        private static void NormalizePouchValues()
        {
            try
            {
                foreach (GameItem item in GetStoreItems())
                {
                    if (IsOurPouch(item))
                    {
                        PouchFactory.ZeroPouchValue(item);
                    }
                }
            }
            catch (Exception ex)
            {
                if (log != null)
                {
                    log.Warning("Could not normalize pouch values: " + ex.Message);
                }
            }
        }

        public static void OnCreateTooltipLate(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || !IsOurPouch(item))
            {
                return;
            }
            builder.AddLine(ModHelper.GetLocalized(ModId, "tooltip_pouch_rule"), true, RenderHandler.ColorPalette.LightBlue);
            builder.AddLine(ModHelper.GetLocalized(ModId, "tooltip_pouch_how"), true, RenderHandler.ColorPalette.LightGreen);
        }

        // ------------------------------------------------------------------------------------------
        // Granting a fresh pouch (no inheritance involved)
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Gives the player one empty pouch if this run has never received one. Never re-grants a pouch
        /// that was already handed out (even if the player later sells or destroys it).
        /// </summary>
        public static void EnsureAutoGrant(string reason)
        {
            // Mod setting "每局自动发 1 个包" (auto_grant): when the player turns it off, no save ever receives an
            // automatic pack (old saves, new games without the perk, periodic checks). The explicit
            // "再领一次包" button and inheritance through the [Inheritor] perk are not affected.
            if (!ModSettings.AutoGrantEnabled)
            {
                return;
            }
            if (!IsRunReady() || busy)
            {
                return;
            }

            GameItem existing = EnsureCarrierRecorded();
            if (existing != null)
            {
                if (!HasGranted())
                {
                    SetFlag(KeyGranted, true);
                }
                return;
            }

            if (HasGranted())
            {
                // This run already got its pouch; the player lost it, do not spawn extras.
                return;
            }

            busy = true;
            try
            {
                GameItem pouch = PouchFactory.SpawnFreshPouch();
                if (!PlacePouch(pouch))
                {
                    log.Error("Could not place the new inheritance pouch anywhere in the store (" + reason + ").");
                    return;
                }
                SetCarrierUid(pouch.uniqueId);
                SetFlag(KeyGranted, true);
                log.Log("A fresh inheritance pouch was granted to this save (" + reason + ").");
            }
            finally
            {
                busy = false;
            }
        }

        // ------------------------------------------------------------------------------------------
        // Manual reissue ("再领一次包" button in the mod settings)
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Manual "Get Another Pack" (再领一次包) request from the mod settings window. Guarantees at most ONE pack in
        /// the current save: if any pack already exists anywhere in the store (inventories, bags,
        /// storage bays, trash before it is emptied, hidden stash, hirelings) nothing is spawned.
        ///
        /// When there is no pack:
        ///  - if the [Inheritor] inheritance is pending (perk active, not resolved yet) the normal
        ///    inheritance path runs, so the pack arrives with the inherited contents;
        ///  - otherwise a fresh empty pack is granted and both "granted" and "inherited" are marked so
        ///    no automatic grant or later inheritance delivery can add a second pack.
        /// Works regardless of the auto-grant toggle.
        /// </summary>
        public static ReissueResult ReissuePouch(string reason)
        {
            if (busy)
            {
                return ReissueResult.Busy;
            }
            if (!IsRunReady())
            {
                return ReissueResult.NoRunLoaded;
            }

            try
            {
                GameItem existing = EnsureCarrierRecorded();
                if (existing != null)
                {
                    if (!HasGranted())
                    {
                        SetFlag(KeyGranted, true);
                    }
                    log.Log("Reissue requested (" + reason + ") but this save already has a pouch (uid " + existing.uniqueId
                        + "); no extra pouch was granted.");
                    return ReissueResult.AlreadyPresent;
                }

                if (IsInheritanceAllowed() && !HasInherited())
                {
                    DeliverInheritance("reissue button", false);
                    GameItem delivered = FindAnyPouch();
                    if (delivered != null)
                    {
                        if (!HasGranted())
                        {
                            SetFlag(KeyGranted, true);
                        }
                        log.Log("Reissue request (" + reason + ") resolved through the pending inheritance; uid " + delivered.uniqueId + ".");
                        return ReissueResult.Granted;
                    }
                    // Delivery failed (for example every inventory was full): fall through to a fresh
                    // pack so a second attempt can still succeed once there is room.
                }

                busy = true;
                try
                {
                    // Re-check under the busy flag: another path may have placed a pack in the meantime.
                    existing = EnsureCarrierRecorded();
                    if (existing != null)
                    {
                        if (!HasGranted())
                        {
                            SetFlag(KeyGranted, true);
                        }
                        return ReissueResult.AlreadyPresent;
                    }

                    GameItem pouch = PouchFactory.SpawnFreshPouch();
                    if (!PlacePouch(pouch))
                    {
                        log.Error("Could not place the reissued inheritance pouch anywhere in the store (" + reason + ").");
                        return ReissueResult.Failed;
                    }
                    SetCarrierUid(pouch.uniqueId);
                    SetFlag(KeyGranted, true);
                    // Mark the inheritance resolved as well: this pack is now THE pack of this save, so
                    // an automatic or API-driven inheritance later on will not add a second one.
                    SetFlag(KeyInherited, true);
                    log.Log("A replacement inheritance pouch was granted (" + reason + "), uniqueId=" + pouch.uniqueId + ".");
                    return ReissueResult.Granted;
                }
                finally
                {
                    busy = false;
                }
            }
            catch (Exception ex)
            {
                log.Error("ReissuePouch failed: " + ex);
                return ReissueResult.Failed;
            }
        }

        // ------------------------------------------------------------------------------------------
        // Inheritance
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Resolves the pending inheritance if (and only if) the inheritance is unlocked on the current
        /// run (starting perk active, or started under wheelchair mode) and it has not been resolved yet.
        /// This is the single gate for every inheritance path.
        /// </summary>
        public static bool EnsureInheritance(string reason, bool newGame)
        {
            if (!IsRunReady() || !IsInheritanceAllowed() || HasInherited())
            {
                return false;
            }
            return DeliverInheritance(reason, newGame);
        }

        /// <summary>
        /// Delivers the pouch from the most recently saved OTHER slot. Caller must have checked readiness.
        /// Returns true when a pouch was added to the store by this call.
        /// </summary>
        public static bool DeliverInheritance(string reason, bool newGame)
        {
            if (busy)
            {
                return false;
            }
            if (!IsRunReady())
            {
                log.Warning("Inheritance requested (" + reason + ") but no run is loaded.");
                return false;
            }
            if (!IsInheritanceAllowed())
            {
                // Hard gate: without the starting perk (and without being started under wheelchair mode)
                // nothing can be inherited.
                log.Log("Inheritance requested (" + reason + ") but the starting perk is not active and this run was not started with wheelchair mode; ignored.");
                return false;
            }
            if (HasInherited())
            {
                return false;
            }

            busy = true;
            try
            {
                int currentSlot = newGame ? -1 : PlayerStore.Instance.saveSlotId;
                GameItem existingPouch = EnsureCarrierRecorded();
                bool alreadyHasPouch = existingPouch != null;

                SlotSnapshot source = SnapshotStore.FindLatestExcept(currentSlot);
                GameItem delivered = null;
                string outcome = null;
                TurbulenceOutcome turbulence = null;
                // Advanced mode: only a NEW GAME inheritance from a snapshot is affected.
                bool applyTurbulence = newGame && !alreadyHasPouch && ModSettings.TurbulenceModeEnabled;

                if (source == null)
                {
                    log.Log("No previous save snapshot found; the inherited pouch will be empty (" + reason + ").");
                }
                else if (!source.hasPouch)
                {
                    log.Log("Previous save slot " + source.slotId + " had no pouch; the inherited pouch will be empty (" + reason + ").");
                }
                else
                {
                    string error;
                    if (TryDecodeSnapshot(source, applyTurbulence, out delivered, out error, out turbulence))
                    {
                        outcome = "from_snapshot";
                        log.Log("Decoded the pouch from save slot " + source.slotId + " (" + source.itemCount + " item stack(s), "
                            + source.featureCount + " feature(s)) via " + reason + ".");
                    }
                    else
                    {
                        log.Warning("Could not decode the pouch snapshot from save slot " + source.slotId + " (" + error
                            + "); falling back to an empty pouch.");
                    }
                }

                // If this save already owns a pouch, never add a second one:
                //  - existing pouch empty  -> move the inherited contents into that empty pouch (same 3x3 layout);
                //  - existing pouch filled -> spill the inherited contents to the front counter, then carried
                //    inventory, then trash (normal game placement rules);
                //  - either way give the "you already have a pack" notice.
                if (delivered != null && alreadyHasPouch)
                {
                    GameInventory existingInv = GetPackInventory(existingPouch);
                    List<GameItem> incoming = CopyDirectItems(GetPackInventory(delivered));
                    if (existingInv == null)
                    {
                        // Defensive fallback: old pouch has no usable grid; keep legacy extra-pack behaviour.
                        log.Warning("Existing pouch grid was unavailable (" + reason + "); falling back to delivering an extra pouch.");
                    }
                    else if (incoming.Count == 0)
                    {
                        MarkInherited(source);
                        log.Log("Inheritance resolved (" + reason + "): source slot "
                            + (source != null ? source.slotId.ToString() : "none")
                            + " had nothing to move; existing pouch uid=" + existingPouch.uniqueId + " kept as carrier.");
                        GiveNothingHappenedNote();
                        return false;
                    }
                    else if (existingInv.childItems == null || existingInv.childItems.Count == 0)
                    {
                        int moved = MergeIntoEmptyPack(delivered, existingInv);
                        MarkInherited(source);
                        log.Log("Inheritance delivered (" + reason + "): merged_into_existing, sourceSlot="
                            + (source != null ? source.slotId.ToString() : "none")
                            + ", carrierUid=" + GetCarrierUid() + ", existingUid=" + existingPouch.uniqueId
                            + ", movedItems=" + moved + ".");
                        GiveAlreadyHasPackNote();
                        return moved > 0;
                    }
                    else
                    {
                        int spilled = SpillPackItems(delivered);
                        MarkInherited(source);
                        log.Log("Inheritance delivered (" + reason + "): spilled_to_store, sourceSlot="
                            + (source != null ? source.slotId.ToString() : "none")
                            + ", carrierUid=" + GetCarrierUid() + ", existingUid=" + existingPouch.uniqueId
                            + ", spilledItems=" + spilled + ".");
                        GiveAlreadyHasPackNote();
                        return spilled > 0;
                    }
                }

                bool nothingInherited = delivered == null;
                if (delivered == null)
                {
                    if (alreadyHasPouch)
                    {
                        // Nothing new to add and this save already owns a pouch: just mark the inheritance resolved.
                        MarkInherited(source);
                        log.Log("Inheritance resolved (" + reason + "): this save already has its pouch and there is no pouch to inherit from another save.");
                        GiveNothingHappenedNote();
                        return false;
                    }

                    delivered = PouchFactory.SpawnFreshPouch();
                    outcome = "fresh_empty";
                }
                else if (CopyDirectItems(GetPackInventory(delivered)).Count == 0)
                {
                    nothingInherited = true;
                }

                if (!PlacePouch(delivered))
                {
                    log.Error("The inherited pouch could not be placed anywhere in the store (" + reason + "); will retry later.");
                    return false;
                }

                // No previous pouch existed, so this pouch becomes the carrier for future saves.
                if (!alreadyHasPouch)
                {
                    SetCarrierUid(delivered.uniqueId);
                }
                MarkInherited(source);

                log.Log("Inheritance delivered (" + reason + "): " + outcome
                    + ", sourceSlot=" + (source != null ? source.slotId.ToString() : "none")
                    + ", carrierUid=" + GetCarrierUid() + ", deliveredUid=" + delivered.uniqueId
                    + (turbulence != null && turbulence.LostUnits > 0 ? ", turbulenceLost=" + turbulence.LostUnits : "") + ".");

                if (applyTurbulence && turbulence != null && turbulence.LostUnits > 0)
                {
                    GiveTurbulenceNote();
                }
                else if (nothingInherited)
                {
                    GiveNothingHappenedNote();
                }
                return true;
            }
            finally
            {
                busy = false;
            }
        }

        private static void MarkInherited(SlotSnapshot source)
        {
            SetFlag(KeyGranted, true);
            SetFlag(KeyInherited, true);
            if (source != null)
            {
                ModHelper.SetModDataInt(ModId, KeyInheritedFromSlot, source.slotId);
            }
        }

        private static GameInventory GetPackInventory(GameItem pouch)
        {
            if (pouch == null || pouch.contentWindow == null)
            {
                return null;
            }
            return pouch.contentWindow.child as GameInventory;
        }

        private static List<GameItem> CopyDirectItems(GameInventory inventory)
        {
            List<GameItem> items = new List<GameItem>();
            if (inventory != null && inventory.childItems != null)
            {
                for (int i = 0; i < inventory.childItems.Count; i++)
                {
                    GameItem item = inventory.childItems[i];
                    if (item != null)
                    {
                        items.Add(item);
                    }
                }
            }
            return items;
        }

        /// <summary>Moves every direct item from the decoded pouch grid into an existing empty 3x3 pouch grid, preserving layout.</summary>
        private static int MergeIntoEmptyPack(GameItem decodedPouch, GameInventory targetInventory)
        {
            GameInventory sourceInventory = GetPackInventory(decodedPouch);
            List<GameItem> items = CopyDirectItems(sourceInventory);
            int moved = 0;
            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                sourceInventory.Expel(item);
                if (item.parentInventory != null)
                {
                    log.Warning("Could not detach item '" + item.identifier + "' from the decoded pouch while merging.");
                    continue;
                }
                if (targetInventory.UncheckedAccept(item))
                {
                    moved++;
                }
                else
                {
                    log.Warning("Could not merge item '" + item.identifier + "' into the existing pouch; spilling it to the store instead.");
                    if (SpillLooseItem(item))
                    {
                        moved++;
                    }
                }
            }
            return moved;
        }

        /// <summary>
        /// Spills every direct item from the decoded pouch into the store. The items are first detached and
        /// packed into a Christmas gift box placed on the inner counter desk (back counter, A); double-clicking
        /// the gift opens it and drops the original items onto that grid. Overflow falls back to the main
        /// inventory (24x10), then the trash, then the outside front counter.
        /// </summary>
        private static int SpillPackItems(GameItem decodedPouch)
        {
            GameInventory sourceInventory = GetPackInventory(decodedPouch);
            List<GameItem> items = CopyDirectItems(sourceInventory);
            List<GameItem> loose = new List<GameItem>();
            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                sourceInventory.Expel(item);
                if (item.parentInventory != null)
                {
                    log.Warning("Could not detach item '" + item.identifier + "' from the decoded pouch while spilling.");
                    continue;
                }
                loose.Add(item);
            }
            if (loose.Count == 0)
            {
                return 0;
            }
            int wrapped;
            if (TryWrapLooseItemsInGift(loose, out wrapped))
            {
                return wrapped;
            }
            int placed = 0;
            for (int i = 0; i < loose.Count; i++)
            {
                if (SpillLooseItem(loose[i]))
                {
                    placed++;
                }
            }
            return placed;
        }

        /// <summary>
        /// Encodes the detached loose items into a native Christmas gift box item (with a custom open handler
        /// that restores the exact original items) and places the box in the main inventory (A). On success the
        /// original loose GameItems are destroyed; on failure they are left intact for the caller's fallback.
        /// </summary>
        private static bool TryWrapLooseItemsInGift(List<GameItem> loose, out int wrappedCount)
        {
            wrappedCount = 0;
            GameItem gift = null;
            try
            {
                // Payload is a simple line-based text (base64 state JSON | features base64 | feature count)
                // stored in the mod data keyed by the gift's uniqueId. (A long custom string tag would be
                // routed through SaveSlim's string table and was not reliable across saves.)
                StringBuilder payloadText = new StringBuilder();
                for (int i = 0; i < loose.Count; i++)
                {
                    string stateJson;
                    string featuresBase64;
                    int featureCount;
                    EncodeLooseItemForGift(loose[i], out stateJson, out featuresBase64, out featureCount);
                    string stateBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(stateJson));
                    payloadText.Append(stateBase64).Append('|')
                        .Append(featuresBase64 ?? "").Append('|')
                        .Append(featureCount).Append('\n');
                }
                string payloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(payloadText.ToString()));

                // Create through the directory so the gift gets the real identifier "gift" (needed so
                // the game can decode it again after saving/reloading).
                gift = DirectoryMaster.Item("gift");
                if (gift == null)
                {
                    log.Warning("Could not create a Christmas gift box for the spilled items.");
                    return false;
                }
                ModHelper.SetItemOwnerShip(gift, true);
                gift.EnableTag(WrappedGiftTag);
                ModHelper.SetModData(ModId, WrappedGiftKey(gift.uniqueId), payloadBase64);
                AttachWrappedGiftHandler(gift);

                // Placement fallback chain for the intact gift box:
                // inner counter desk (back counter) -> main inventory -> trash -> outside front counter.
                string placement;
                if (!TryPlaceGiftInOrder(gift, out placement))
                {
                    // Nothing is destroyed when every store surface is full: queue the intact gift payload in
                    // mod data and place it automatically as soon as space frees up.
                    AppendPending(KeyPendingGifts, payloadBase64);
                    ModHelper.RemoveModData(ModId, WrappedGiftKey(gift.uniqueId));
                    try
                    {
                        gift.Destroy();
                    }
                    catch
                    {
                        // Best effort only.
                    }
                    gift = null;
                    for (int i = 0; i < loose.Count; i++)
                    {
                        try
                        {
                            loose[i].Destroy();
                        }
                        catch
                        {
                            // Original item is only a temporary decode instance once packed into the gift.
                        }
                    }
                    wrappedCount = loose.Count;
                    log.Log("Could not place the wrapped inheritance gift box (back counter, main inventory, trash and outside front counter all full); queued "
                        + loose.Count + " item stack(s) in a deferred gift box and will place it as soon as space is available.");
                    return true;
                }

                for (int i = 0; i < loose.Count; i++)
                {
                    try
                    {
                        loose[i].Destroy();
                    }
                    catch
                    {
                        // Original item is only a temporary decode instance once packed into the gift.
                    }
                }
                wrappedCount = loose.Count;
                log.Log("Packaged " + loose.Count + " spilled item stack(s) into a Christmas gift box (uid=" + gift.uniqueId
                    + ", placed: " + placement + "); double-click it to open.");
                return true;
            }
            catch (Exception ex)
            {
                log.Warning("Wrapping spilled items into a Christmas gift box failed (" + ex.Message + "); falling back to the normal spill.");
                if (gift != null && gift.parentInventory == null)
                {
                    ModHelper.RemoveModData(ModId, WrappedGiftKey(gift.uniqueId));
                    try
                    {
                        gift.Destroy();
                    }
                    catch
                    {
                        // Best effort only.
                    }
                }
                return false;
            }
        }

        /// <summary>Encodes one detached loose item and its features into snapshot form for the gift payload.</summary>
        private static void EncodeLooseItemForGift(GameItem item, out string stateJson, out string featuresBase64, out int featureCount)
        {
            List<ItemFeature> features = new List<ItemFeature>();
            List<GameItem> graph = new List<GameItem> { item };
            graph.AddRange(GraphUtils.FindAllChildrenType<GameItem>(item));
            for (int i = 0; i < graph.Count; i++)
            {
                GameItem node = graph[i];
                if (node == null || node.itemFeatures == null)
                {
                    continue;
                }
                for (int j = 0; j < node.itemFeatures.Count; j++)
                {
                    if (node.itemFeatures[j] != null)
                    {
                        features.Add(node.itemFeatures[j]);
                    }
                }
            }
            featureCount = features.Count;
            featuresBase64 = null;
            if (featureCount > 0)
            {
                byte[] bytes = ES3.Serialize(features);
                if (bytes != null && bytes.Length > 0)
                {
                    featuresBase64 = Convert.ToBase64String(bytes);
                }
            }

            // SaveManager.EncodeNodes appends the item's features to PlayerStore.savedItemFeatureList;
            // keep that list untouched because this runs outside the game's save routine.
            List<ItemFeature> savedFeatureList = null;
            int previousFeatureCount = 0;
            bool touchedFeatureList = false;
            try
            {
                if (PlayerStore.Instance != null)
                {
                    savedFeatureList = PlayerStore.Instance.savedItemFeatureList;
                    if (savedFeatureList == null)
                    {
                        savedFeatureList = new List<ItemFeature>();
                        PlayerStore.Instance.savedItemFeatureList = savedFeatureList;
                    }
                    previousFeatureCount = savedFeatureList.Count;
                    touchedFeatureList = true;
                }
                List<SaveItemNode> nodes = SaveManager.EncodeNodes(item);
                if (nodes == null || nodes.Count == 0)
                {
                    throw new InvalidOperationException("SaveManager.EncodeNodes returned no nodes");
                }
                stateJson = JsonUtility.ToJson(new SaveState { saveItems = nodes });
                if (string.IsNullOrEmpty(stateJson) || stateJson.IndexOf("\"saveItems\"", StringComparison.Ordinal) < 0)
                {
                    throw new InvalidOperationException("JsonUtility produced an empty wrapped item snapshot");
                }
            }
            finally
            {
                if (touchedFeatureList && savedFeatureList != null && savedFeatureList.Count > previousFeatureCount)
                {
                    savedFeatureList.RemoveRange(previousFeatureCount, savedFeatureList.Count - previousFeatureCount);
                }
            }
        }

        private static string WrappedGiftKey(int giftUniqueId)
        {
            return "wrapped_gift_" + giftUniqueId;
        }

        /// <summary>Reattaches our custom open handler to a wrapped inheritance gift box (callbacks are not saved).</summary>
        private static void AttachWrappedGiftHandler(GameItem gift)
        {
            if (gift == null)
            {
                return;
            }
            gift.onActivateSlotItemFunc = delegate(GameItem self, GameInventory inventory, SlotMarker slot)
            {
                OpenWrappedGift(self, inventory);
            };
        }

        /// <summary>Finds wrapped inheritance gift boxes loaded from a save and restores their custom open handler.</summary>
        private static void EnsureWrappedGiftHandlers()
        {
            try
            {
                List<GameItem> items = GetStoreItems();
                int found = 0;
                for (int i = 0; i < items.Count; i++)
                {
                    GameItem item = items[i];
                    if (item == null || !item.IsTag(WrappedGiftTag))
                    {
                        continue;
                    }
                    AttachWrappedGiftHandler(item);
                    found++;
                }
                if (found > 0)
                {
                    log.Log("Restored custom open handler for " + found + " wrapped inheritance gift box(es).");
                }
            }
            catch (Exception ex)
            {
                log.Warning("Could not restore wrapped inheritance gift handlers: " + ex.Message);
            }
        }

        /// <summary>Double-click handler for a wrapped inheritance gift box: removes the box and drops the original items on its grid.</summary>
        private static void OpenWrappedGift(GameItem gift, GameInventory parentInventory)
        {
            if (gift == null)
            {
                return;
            }
            GameInventory target = gift.parentInventory ?? parentInventory;
            int giftUid = gift.uniqueId;
            string payloadKey = WrappedGiftKey(giftUid);
            List<GameItem> restored = new List<GameItem>();
            try
            {
                string payloadBase64 = ModHelper.GetModData(ModId, payloadKey);
                if (string.IsNullOrEmpty(payloadBase64))
                {
                    log.Warning("Wrapped inheritance gift (uid=" + giftUid + ") has no stored payload; leaving it closed.");
                    return;
                }
                string payloadText = Encoding.UTF8.GetString(Convert.FromBase64String(payloadBase64));
                string[] lines = payloadText.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }
                    string[] parts = line.Split('|');
                    if (parts.Length < 3)
                    {
                        continue;
                    }
                    try
                    {
                        WrappedGiftEntry entry = new WrappedGiftEntry
                        {
                            saveStateJson = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0])),
                            featuresBase64 = parts[1].Length > 0 ? parts[1] : null,
                            featureCount = 0
                        };
                        int.TryParse(parts[2], out entry.featureCount);
                        GameItem item;
                        if (TryDecodeWrappedGiftEntry(entry, out item) && item != null)
                        {
                            restored.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warning("Could not decode a wrapped inheritance gift item: " + ex.Message);
                    }
                }
                if (restored.Count == 0)
                {
                    log.Warning("Wrapped inheritance gift (uid=" + giftUid + ") contained no decodable items; leaving it closed.");
                    return;
                }

                ModHelper.RemoveModData(ModId, payloadKey);
                try
                {
                    gift.Destroy();
                }
                catch (Exception ex)
                {
                    log.Warning("Could not remove the opened inheritance gift box: " + ex.Message);
                }

                int placed = 0;
                for (int i = 0; i < restored.Count; i++)
                {
                    GameItem item = restored[i];
                    bool ok = false;
                    try
                    {
                        ModHelper.SetItemOwnerShip(item, true);
                        if (target != null)
                        {
                            GraphUtils.TryAcceptAll(target, item);
                            if (item.parentInventory != null)
                            {
                                ok = true;
                            }
                        }
                        if (!ok)
                        {
                            ok = SpillLooseItem(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warning("Could not place a wrapped inheritance gift item '" + item.identifier + "': " + ex.Message);
                    }
                    if (ok)
                    {
                        placed++;
                    }
                }
                log.Log("Opened wrapped inheritance gift (uid=" + giftUid + "): placed " + placed + " of " + restored.Count
                    + " item stack(s).");
            }
            catch (Exception ex)
            {
                log.Error("Opening the wrapped inheritance gift failed: " + ex);
            }
        }

        /// <summary>Decodes one wrapped gift entry back into a fresh live item with its load steps and features.</summary>
        private static bool TryDecodeWrappedGiftEntry(WrappedGiftEntry entry, out GameItem root)
        {
            root = null;
            if (entry == null || string.IsNullOrEmpty(entry.saveStateJson))
            {
                return false;
            }
            SaveState state = JsonUtility.FromJson<SaveState>(entry.saveStateJson);
            if (state == null || state.saveItems == null || state.saveItems.Count == 0)
            {
                return false;
            }
            state.saveItems = FilterStorageLikeNodes(state.saveItems, log, "wrapped gift");
            GameItem decoded = SaveManager.DecodeNodes(state.saveItems);
            if (decoded == null)
            {
                return false;
            }
            List<GameItem> items = new List<GameItem> { decoded };
            items.AddRange(GraphUtils.FindAllChildrenType<GameItem>(decoded));
            for (int i = 0; i < items.Count; i++)
            {
                ApplyLoadSteps(items[i]);
            }
            Dictionary<int, int> uidMap = new Dictionary<int, int>();
            Dictionary<int, GameItem> itemsByNewUid = new Dictionary<int, GameItem>();
            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                int oldUid = item.uniqueId;
                int newUid = PlayerStore.Instance.GetUniqueID();
                item.uniqueId = newUid;
                if (!uidMap.ContainsKey(oldUid))
                {
                    uidMap[oldUid] = newUid;
                }
                if (!itemsByNewUid.ContainsKey(newUid))
                {
                    itemsByNewUid[newUid] = item;
                }
            }
            bool hasRestorableFeatures = !string.IsNullOrEmpty(entry.featuresBase64);
            if (hasRestorableFeatures || entry.featureCount == 0)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].itemFeatures != null && items[i].itemFeatures.Count > 0)
                    {
                        items[i].itemFeatures.Clear();
                    }
                }
            }
            if (hasRestorableFeatures)
            {
                List<ItemFeature> features = DecodeFeatures(entry.featuresBase64);
                if (features != null)
                {
                    for (int i = 0; i < features.Count; i++)
                    {
                        ItemFeature feature = features[i];
                        if (feature == null)
                        {
                            continue;
                        }
                        int newOwnerUid;
                        GameItem owner;
                        if (uidMap.TryGetValue(feature.parentItemUniqueId, out newOwnerUid)
                            && itemsByNewUid.TryGetValue(newOwnerUid, out owner))
                        {
                            feature.parentItemUniqueId = newOwnerUid;
                            if (owner.itemFeatures == null)
                            {
                                owner.itemFeatures = new List<ItemFeature>();
                            }
                            owner.itemFeatures.Add(feature);
                        }
                    }
                }
            }
            root = decoded;
            return true;
        }

        /// <summary>Tries the four persistent stores in fallback order: back counter, main inventory, trash, outside front counter.</summary>
        private static bool TryPlaceGiftInOrder(GameItem gift, out string placement)
        {
            placement = "back counter";
            if (gift == null)
            {
                return false;
            }
            ModHelper.MoveItemToBackCounter(gift);
            if (gift.parentInventory == null)
            {
                placement = "main inventory";
                ModHelper.MoveItemToInventory(gift);
            }
            if (gift.parentInventory == null)
            {
                placement = "trash";
                ModHelper.MoveItemToTrash(gift);
            }
            if (gift.parentInventory == null)
            {
                placement = "outside front counter";
                ModHelper.MoveItemToFrontCounter(gift);
            }
            return gift.parentInventory != null;
        }

        /// <summary>Tries to place a loose item in the main inventory (24x10), trash, then outside front counter.</summary>
        private static bool TryPlaceLooseItemNow(GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            if (item.parentInventory != null)
            {
                return true;
            }
            try
            {
                ModHelper.MoveItemToInventory(item);
            }
            catch (Exception ex)
            {
                log.Warning("MoveItemToInventory failed for '" + item.identifier + "': " + ex.Message);
            }
            if (item.parentInventory != null)
            {
                return true;
            }
            try
            {
                ModHelper.MoveItemToTrash(item);
            }
            catch (Exception ex)
            {
                log.Warning("MoveItemToTrash failed for '" + item.identifier + "': " + ex.Message);
            }
            if (item.parentInventory != null)
            {
                return true;
            }
            try
            {
                ModHelper.MoveItemToFrontCounter(item);
            }
            catch (Exception ex)
            {
                log.Warning("MoveItemToFrontCounter failed for '" + item.identifier + "': " + ex.Message);
            }
            return item.parentInventory != null;
        }

        /// <summary>
        /// Places a loose item in the store, or queues it in mod data (never drops it) if every persistent
        /// store surface is full. Queued items are retried automatically later.
        /// </summary>
        private static bool SpillLooseItem(GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            if (item.parentInventory != null)
            {
                return true;
            }
            if (TryPlaceLooseItemNow(item))
            {
                return true;
            }
            if (QueuePendingLooseItem(item))
            {
                return true;
            }
            log.Warning("Could not place item '" + item.identifier + "' in the main inventory, in the trash or on the outside front counter; item stays unplaced.");
            try
            {
                GraphUtils.DestroyIfUnplaced(item, "inheritance spill");
            }
            catch
            {
                // Best effort only.
            }
            return item.parentInventory != null;
        }

        private static void AppendPending(string key, string entry)
        {
            string existing = ModHelper.GetModData(ModId, key) ?? "";
            ModHelper.SetModData(ModId, key, existing.Length > 0 ? existing + ";" + entry : entry);
        }

        private static bool QueuePendingLooseItem(GameItem item)
        {
            try
            {
                string stateJson;
                string featuresBase64;
                int featureCount;
                EncodeLooseItemForGift(item, out stateJson, out featuresBase64, out featureCount);
                string line = Convert.ToBase64String(Encoding.UTF8.GetBytes(stateJson)) + "|"
                    + (featuresBase64 ?? "") + "|" + featureCount;
                AppendPending(KeyPendingLooseItems, line);
                log.Log("Could not place item '" + item.identifier
                    + "' anywhere in the store; queued it in a deferred list and will place it as soon as space is available.");
                try
                {
                    item.Destroy();
                }
                catch
                {
                    // Best effort only.
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Warning("Could not queue unplaced item '" + (item != null ? item.identifier : "?") + "': " + ex.Message);
                return false;
            }
        }

        private static void RetryPendingDeliveries(string reason)
        {
            RetryPendingGifts(reason);
            RetryPendingLooseItems(reason);
        }

        private static void RetryPendingGifts(string reason)
        {
            try
            {
                string data = ModHelper.GetModData(ModId, KeyPendingGifts);
                if (string.IsNullOrEmpty(data))
                {
                    return;
                }
                string[] payloads = data.Split(';');
                List<string> remaining = new List<string>();
                for (int i = 0; i < payloads.Length; i++)
                {
                    string payload = payloads[i].Trim();
                    if (payload.Length == 0)
                    {
                        continue;
                    }
                    GameItem gift = null;
                    try
                    {
                        gift = DirectoryMaster.Item("gift");
                        if (gift == null)
                        {
                            remaining.Add(payload);
                            continue;
                        }
                        ModHelper.SetItemOwnerShip(gift, true);
                        gift.EnableTag(WrappedGiftTag);
                        ModHelper.SetModData(ModId, WrappedGiftKey(gift.uniqueId), payload);
                        AttachWrappedGiftHandler(gift);
                        string placement;
                        if (TryPlaceGiftInOrder(gift, out placement))
                        {
                            log.Log("Placed deferred wrapped inheritance gift (uid=" + gift.uniqueId + ", " + placement + ") [" + reason + "].");
                        }
                        else
                        {
                            ModHelper.RemoveModData(ModId, WrappedGiftKey(gift.uniqueId));
                            try
                            {
                                gift.Destroy();
                            }
                            catch
                            {
                                // Best effort only.
                            }
                            remaining.Add(payload);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warning("Retrying a deferred inheritance gift failed: " + ex.Message);
                        remaining.Add(payload);
                        if (gift != null && gift.parentInventory == null)
                        {
                            try
                            {
                                gift.Destroy();
                            }
                            catch
                            {
                                // Best effort only.
                            }
                        }
                    }
                }
                if (remaining.Count == 0)
                {
                    ModHelper.RemoveModData(ModId, KeyPendingGifts);
                }
                else
                {
                    ModHelper.SetModData(ModId, KeyPendingGifts, string.Join(";", remaining.ToArray()));
                }
            }
            catch (Exception ex)
            {
                log.Warning("Could not retry deferred wrapped gifts: " + ex.Message);
            }
        }

        private static void RetryPendingLooseItems(string reason)
        {
            try
            {
                string data = ModHelper.GetModData(ModId, KeyPendingLooseItems);
                if (string.IsNullOrEmpty(data))
                {
                    return;
                }
                string[] lines = data.Split(';');
                List<string> remaining = new List<string>();
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }
                    string[] parts = line.Split('|');
                    if (parts.Length < 3)
                    {
                        continue;
                    }
                    try
                    {
                        WrappedGiftEntry entry = new WrappedGiftEntry
                        {
                            saveStateJson = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0])),
                            featuresBase64 = parts[1].Length > 0 ? parts[1] : null,
                            featureCount = 0
                        };
                        int.TryParse(parts[2], out entry.featureCount);
                        GameItem item;
                        if (!TryDecodeWrappedGiftEntry(entry, out item) || item == null)
                        {
                            log.Warning("Could not decode a deferred inheritance item; dropping the broken entry.");
                            continue;
                        }
                        ModHelper.SetItemOwnerShip(item, true);
                        if (TryPlaceLooseItemNow(item))
                        {
                            log.Log("Placed deferred inheritance item '" + item.identifier + "' (" + reason + ").");
                        }
                        else
                        {
                            try
                            {
                                item.Destroy();
                            }
                            catch
                            {
                                // Best effort only.
                            }
                            remaining.Add(line);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warning("Retrying a deferred inheritance item failed: " + ex.Message);
                        remaining.Add(line);
                    }
                }
                if (remaining.Count == 0)
                {
                    ModHelper.RemoveModData(ModId, KeyPendingLooseItems);
                }
                else
                {
                    ModHelper.SetModData(ModId, KeyPendingLooseItems, string.Join(";", remaining.ToArray()));
                }
            }
            catch (Exception ex)
            {
                log.Warning("Could not retry deferred inheritance items: " + ex.Message);
            }
        }

        private static bool PlacePouch(GameItem pouch)
        {
            if (pouch == null)
            {
                return false;
            }
            ModHelper.MoveItemToInventory(pouch);
            return pouch.parentInventory != null;
        }

        /// <summary>Gives the native sticky note (postit) that tells the player what the turbulence took.</summary>
        private static void GiveTurbulenceNote()
        {
            GiveInheritanceNote("turbulence_note_name", "turbulence_note_desc", "turbulence_note_flavor", "turbulence");
        }

        private static void GiveAlreadyHasPackNote()
        {
            GiveInheritanceNote("inherit_note_title", "inherit_note_has_pack", "inherit_note_has_pack_sign", "already-has-pack", true);
        }

        private static void GiveNothingHappenedNote()
        {
            GiveInheritanceNote("inherit_note_title", "inherit_note_nothing", null, "nothing-happened");
        }

        /// <summary>Spawns a native postit note with localized title/description/optional flavor and places it in the store.</summary>
        private static void GiveInheritanceNote(string titleKey, string descKey, string flavorKey, string context, bool preferBackCounter = false)
        {
            try
            {
                GameItem note = ModHelper.SpawnItem("postit");
                if (note == null)
                {
                    log.Warning("Could not spawn the notice note for '" + context + "' (postit).");
                    return;
                }
                note.name = ModHelper.GetLocalized(ModId, titleKey);
                note.shortDescription = ModHelper.GetLocalized(ModId, descKey);
                note.flavorText = string.IsNullOrEmpty(flavorKey) ? "" : ModHelper.GetLocalized(ModId, flavorKey);
                bool placed = false;
                if (preferBackCounter)
                {
                    try
                    {
                        ModHelper.MoveItemToBackCounter(note);
                    }
                    catch (Exception ex)
                    {
                        log.Warning("MoveItemToBackCounter failed for the notice note: " + ex.Message);
                    }
                    placed = note.parentInventory != null;
                }
                if (!placed && !PlacePouch(note) && !SpillLooseItem(note))
                {
                    log.Warning("Could not place the notice note for '" + context + "' anywhere in the store.");
                    return;
                }
                log.Log("Notice note granted (" + context + ", postit), uniqueId=" + note.uniqueId + ".");
            }
            catch (Exception ex)
            {
                log.Warning("Could not give the notice note for '" + context + "': " + ex.Message);
            }
        }

        /// <summary>Adds the starting perk definition to the current run if it is missing.</summary>
        public static bool GrantPerk()
        {
            if (!IsRunReady() || PlayerStore.Instance.startingPerks == null)
            {
                return false;
            }
            if (IsPerkActive())
            {
                return true;
            }
            StartingPerk definition = StartingPerkList.GetModPerk(PerkId);
            if (definition == null)
            {
                log.Error("The starting perk definition is not registered.");
                return false;
            }
            StartingPerk copy = new StartingPerk
            {
                id = definition.id,
                cost = definition.cost,
                maxSlot = definition.maxSlot,
                type = definition.type,
                mindEditable = definition.mindEditable,
                source = definition.source,
                iconKey = definition.iconKey,
                nameProvider = definition.nameProvider,
                descriptionProvider = definition.descriptionProvider
            };
            if (definition.incompatiblePerks != null)
            {
                copy.incompatiblePerks.AddRange(definition.incompatiblePerks);
            }
            PlayerStore.Instance.startingPerks.Add(copy);
            log.Log("The starting perk was added to the current run.");
            return true;
        }

        // ------------------------------------------------------------------------------------------
        // Snapshot capture / decode
        // ------------------------------------------------------------------------------------------

        private static void CaptureSnapshotForCurrentSlot()
        {
            int slot = PlayerStore.Instance.saveSlotId;
            if (slot < 0)
            {
                log.Warning("Save without a slot id; pouch snapshot skipped.");
                return;
            }

            GameItem pouch = EnsureCarrierRecorded();
            SnapshotStore.Record(slot, pouch, log);
        }

        private static List<ItemFeature> DecodeFeatures(string base64)
        {
            if (string.IsNullOrEmpty(base64))
            {
                return null;
            }
            byte[] bytes = Convert.FromBase64String(base64);
            return ES3.Deserialize<List<ItemFeature>>(bytes);
        }

        /// <summary>
        /// Turns a stored snapshot back into a live pouch (with contents, load steps and item features).
        /// </summary>
        public static bool TryDecodeSnapshot(SlotSnapshot snapshot, bool applyTurbulence, out GameItem pouch, out string error,
            out TurbulenceOutcome turbulence)
        {
            pouch = null;
            error = null;
            turbulence = null;
            try
            {
                if (snapshot == null || string.IsNullOrEmpty(snapshot.pouchJson))
                {
                    error = "empty snapshot";
                    return false;
                }
                SaveState state = JsonUtility.FromJson<SaveState>(snapshot.pouchJson);
                if (state == null || state.saveItems == null || state.saveItems.Count == 0)
                {
                    error = "snapshot contains no item nodes";
                    return false;
                }

                // Snapshots written by older builds could contain a nested bag inside the pouch; never
                // deliver storage-like items (nor their contents) into a new save.
                state.saveItems = FilterStorageLikeNodes(state.saveItems, log, "delivery");

                // Spacetime turbulence (advanced mode, new game only): reduce stack counts on the
                // encoded nodes before decoding. A failure here must never block inheritance itself.
                if (applyTurbulence)
                {
                    try
                    {
                        turbulence = Turbulence.ApplyToPackNodes(state.saveItems, snapshot, log);
                    }
                    catch (Exception ex)
                    {
                        turbulence = null;
                        log.Warning("Turbulence roll failed and was skipped: " + ex.Message);
                    }
                }

                GameItem root = SaveManager.DecodeNodes(state.saveItems);
                if (root == null)
                {
                    error = "SaveManager.DecodeNodes returned null";
                    return false;
                }
                if (!IsOurPouch(root))
                {
                    error = "snapshot root is '" + root.identifier + "', not the inheritance pouch";
                    return false;
                }
                // Snapshots taken by older versions may store the pack with value 50; always restore it as 0.
                PouchFactory.ZeroPouchValue(root);

                List<GameItem> items = new List<GameItem> { root };
                items.AddRange(GraphUtils.FindAllChildrenType<GameItem>(root));

                // Same per-item post-load steps the game runs after decoding a saved inventory
                // (PlayerStore.DecodeSaveItem). Each step is guarded so one odd item cannot break the rest.
                foreach (GameItem item in items)
                {
                    ApplyLoadSteps(item);
                }

                // Fresh unique ids for the new run, and remap the features that point at them.
                Dictionary<int, int> uidMap = new Dictionary<int, int>();
                Dictionary<int, GameItem> itemsByNewUid = new Dictionary<int, GameItem>();
                foreach (GameItem item in items)
                {
                    int oldUid = item.uniqueId;
                    int newUid = PlayerStore.Instance.GetUniqueID();
                    item.uniqueId = newUid;
                    if (!uidMap.ContainsKey(oldUid))
                    {
                        uidMap[oldUid] = newUid;
                    }
                    if (!itemsByNewUid.ContainsKey(newUid))
                    {
                        itemsByNewUid[newUid] = item;
                    }
                }

                // Some item factories / load steps re-create features from tags while decoding (for example
                // PlantTraitList.LoadTasteFeature adds a 'plant_taste' feature, chemistry products get a
                // 'chemical_purity' feature and so on). The snapshot's own feature list is the authoritative
                // state of the saved items, so drop the re-created copies before attaching the saved ones;
                // otherwise the items would end up with duplicated features.
                bool hasRestorableFeatures = !string.IsNullOrEmpty(snapshot.featuresBase64);
                if (hasRestorableFeatures || snapshot.featureCount == 0)
                {
                    int cleared = 0;
                    foreach (GameItem item in items)
                    {
                        if (item.itemFeatures != null && item.itemFeatures.Count > 0)
                        {
                            cleared += item.itemFeatures.Count;
                            item.itemFeatures.Clear();
                        }
                    }
                    if (cleared > 0)
                    {
                        log.Log("Discarded " + cleared + " feature(s) that item factories re-created during decode; restoring the snapshot's "
                            + snapshot.featureCount + " feature(s) instead.");
                    }
                }

                if (hasRestorableFeatures)
                {
                    try
                    {
                        List<ItemFeature> features = DecodeFeatures(snapshot.featuresBase64);
                        if (features != null)
                        {
                            int attached = 0;
                            foreach (ItemFeature feature in features)
                            {
                                if (feature == null)
                                {
                                    continue;
                                }
                                int newOwnerUid;
                                GameItem owner;
                                if (uidMap.TryGetValue(feature.parentItemUniqueId, out newOwnerUid)
                                    && itemsByNewUid.TryGetValue(newOwnerUid, out owner))
                                {
                                    feature.parentItemUniqueId = newOwnerUid;
                                    if (owner.itemFeatures == null)
                                    {
                                        owner.itemFeatures = new List<ItemFeature>();
                                    }
                                    owner.itemFeatures.Add(feature);
                                    attached++;
                                }
                            }
                            if (attached != features.Count)
                            {
                                log.Warning("Restored " + attached + " of " + features.Count + " item features from the pouch snapshot.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warning("Item features of the pouch snapshot could not be restored: " + ex.Message);
                    }
                }

                pouch = root;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetType().Name + ": " + ex.Message;
                log.Warning("Decoding the pouch snapshot failed: " + ex);
                pouch = null;
                return false;
            }
        }

        private static void ApplyLoadSteps(GameItem item)
        {
            Guarded(item, "module bay upgrade", delegate { MachineHelper.LoadUpgrade(item); });
            Guarded(item, "water container sprite", delegate { SpriteHelper.UpdateWaterContainerSprite(item); });
            Guarded(item, "lock item", delegate { GeneralHelper.LoadLockItem(item); });
            Guarded(item, "edible produce", delegate { PlantTraitList.LoadEdibleProduce(item); });
            Guarded(item, "taste feature", delegate { PlantTraitList.LoadTasteFeature(item); });
            Guarded(item, "non-owned tool tag", delegate { GeneralHelper.LoadNonOwnedToolTag(item); });
            Guarded(item, "important story item tag", delegate { GeneralHelper.LoadImportantStoryItemTag(item); });
            Guarded(item, "hazardous waste tag", delegate { GeneralHelper.LoadHazardousWasteTag(item); });
            Guarded(item, "scav token tag", delegate { ScavHelper.LoadScavTokenTag(item); });
            Guarded(item, "locked container", delegate { LockHelper.LoadLockedContainer(item); });
            Guarded(item, "broken machine", delegate { MachineBrokenHelper.LoadBrokenMachine(item); });
            Guarded(item, "machine load", delegate { MachineHelper.OnLoad(item); });
            Guarded(item, "turbo boost eligible tag", delegate { MachineTurboBoosterAdv.LoadTurboBoostEligibleTag(item); });
            Guarded(item, "current converter load", delegate { CurrentConverterHelper.OnLoad(item); });
            if (item.onLoaded != null)
            {
                Guarded(item, "onLoaded", delegate { item.onLoaded(item); });
            }
        }

        private static void Guarded(GameItem item, string step, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                log.Warning("Pouch load step '" + step + "' failed for '" + (item != null ? item.identifier : "?") + "': " + ex.Message);
            }
        }

        // ------------------------------------------------------------------------------------------
        // Debug (F9 menu) helpers
        // ------------------------------------------------------------------------------------------

        public static void DebugSpawnPouch()
        {
            try
            {
                if (!IsRunReady())
                {
                    log.Warning("A run must be loaded to spawn the inheritance pouch.");
                    return;
                }
                GameItem pouch = PouchFactory.SpawnFreshPouch();
                if (!PlacePouch(pouch))
                {
                    log.Error("Could not place the spawned inheritance pouch: every store inventory is full.");
                    return;
                }
                log.Log("Spawned an inheritance pouch (debug). uniqueId=" + pouch.uniqueId + ".");
            }
            catch (Exception ex)
            {
                log.Error("DebugSpawnPouch failed: " + ex);
            }
        }

        public static string DescribeStatus()
        {
            if (!IsRunReady())
            {
                return "runLoaded=false";
            }
            GameItem carrier = FindCarrierPouch();
            return "runLoaded=true; slot=" + PlayerStore.Instance.saveSlotId
                + "; perkActive=" + IsPerkActive()
                + "; inherited=" + HasInherited()
                + "; granted=" + HasGranted()
                + "; pending=" + HasPendingInheritance()
                + "; carrierUid=" + GetCarrierUid()
                + "; carrierPresent=" + (carrier != null)
                + "; carrierItems=" + (carrier != null && carrier.contentWindow != null && carrier.contentWindow.child != null
                    ? CountChildItems(carrier) : 0)
                + "; wheelchairMode=" + ModSettings.WheelchairModeEnabled
                + "; wheelchairRun=" + IsWheelchairRun()
                + "; snapshots=[" + SnapshotStore.DescribeSlots() + "]";
        }

        private static int CountChildItems(GameItem pouch)
        {
            int count = 0;
            foreach (GameItem unused in GraphUtils.FindAllChildrenType<GameItem>(pouch))
            {
                count++;
            }
            return count;
        }
    }
}
