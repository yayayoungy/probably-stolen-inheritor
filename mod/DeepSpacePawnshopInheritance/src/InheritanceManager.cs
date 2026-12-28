using System;
using System.Collections.Generic;
using UnityEngine;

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

        // Keys in the per-run mod data (PlayerStore.modData, saved inside the slot).
        internal const string KeyGranted = "granted";                 // a pouch was already handed out in this run
        internal const string KeyInherited = "inherited";             // the inheritance was already resolved in this run
        internal const string KeyCarrierUid = "carrier_uid";          // uniqueId of the pouch that is carried forward
        internal const string KeyInheritedFromSlot = "inherited_from_slot";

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

        public static bool HasInherited()
        {
            return ModHelper.GetModDataBool(ModId, KeyInherited, false);
        }

        public static bool HasPendingInheritance()
        {
            return IsRunReady() && IsPerkActive() && !HasInherited();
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
            if (owner == null || IsOurPouch(owner))
            {
                return false;
            }
            if (owner.contentWindow == null || !ReferenceEquals(owner.contentWindow.child, inventory))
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
                if (IsPerkActive())
                {
                    // Primary path: the starting perk is active on a brand new save.
                    DeliverInheritance("new game with starting perk", true);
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
                if (IsPerkActive() && !HasInherited())
                {
                    // The perk is on this run (picked at new game or added later by other means) but the
                    // inheritance has not been delivered yet: deliver it now if needed.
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
                if (IsPerkActive() && !HasInherited())
                {
                    DeliverInheritance(reason, false);
                }
                else if (!HasGranted())
                {
                    EnsureAutoGrant(reason);
                }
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

                // Catch-all: if the perk became active since the last check (added by another mod or by
                // hand), resolve the inheritance now so it is part of this very save.
                if (IsPerkActive() && !HasInherited())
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
            // Mod setting "自动发放继承者包": when the player turns it off, no save ever receives an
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

                if (IsPerkActive() && !HasInherited())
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
        /// Resolves the pending inheritance if (and only if) the starting perk is active on the current
        /// run and it has not been resolved yet. This is the single gate for every inheritance path.
        /// </summary>
        public static bool EnsureInheritance(string reason, bool newGame)
        {
            if (!IsRunReady() || !IsPerkActive() || HasInherited())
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
            if (!IsPerkActive())
            {
                // Hard gate: without the starting perk an ongoing save cannot inherit anything.
                log.Log("Inheritance requested (" + reason + ") but the starting perk is not active; ignored.");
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

        /// <summary>Spills every direct item from the decoded pouch to the store: front counter, then carried inventory, then trash.</summary>
        private static int SpillPackItems(GameItem decodedPouch)
        {
            GameInventory sourceInventory = GetPackInventory(decodedPouch);
            List<GameItem> items = CopyDirectItems(sourceInventory);
            int placed = 0;
            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                sourceInventory.Expel(item);
                if (item.parentInventory != null)
                {
                    log.Warning("Could not detach item '" + item.identifier + "' from the decoded pouch while spilling.");
                    continue;
                }
                if (SpillLooseItem(item))
                {
                    placed++;
                }
            }
            return placed;
        }

        /// <summary>Places a loose item on the front counter, then in carried inventory, then in the trash.</summary>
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
            try
            {
                ModHelper.MoveItemToFrontCounter(item);
            }
            catch (Exception ex)
            {
                log.Warning("MoveItemToFrontCounter failed for '" + item.identifier + "': " + ex.Message);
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
            log.Warning("Could not place item '" + item.identifier + "' on the front counter, in inventory or in the trash; item stays unplaced.");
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
            GiveInheritanceNote("inherit_note_title", "inherit_note_has_pack", "inherit_note_has_pack_sign", "already-has-pack");
        }

        private static void GiveNothingHappenedNote()
        {
            GiveInheritanceNote("inherit_note_title", "inherit_note_nothing", null, "nothing-happened");
        }

        /// <summary>Spawns a native postit note with localized title/description/optional flavor and places it in the store.</summary>
        private static void GiveInheritanceNote(string titleKey, string descKey, string flavorKey, string context)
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
                if (!PlacePouch(note) && !SpillLooseItem(note))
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
