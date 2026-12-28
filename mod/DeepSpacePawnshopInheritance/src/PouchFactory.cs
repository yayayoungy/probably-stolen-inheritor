namespace DeepSpacePawnshopInheritance
{
    /// <summary>
    /// Builds the designated pouch. It is a faithful copy of the vanilla fanny pack (smallest container in
    /// the game: 3x3 cells, combat-accessible backpack, equippable) under its own item id, so only this
    /// specific pouch is ever carried across saves.
    /// </summary>
    internal static class PouchFactory
    {
        private const int Width = 3;
        private const int Height = 3;

        public static void Register(ModItemDirectory dir)
        {
            if (dir == null)
            {
                return;
            }
            dir.Add(InheritanceManager.PouchItemId, CreateFreshPouch);
            InheritanceManager.Log.Log("Registered item '" + InheritanceManager.PouchItemId + "'.");
        }

        /// <summary>
        /// Creates a ready-to-use empty inheritance pouch: goes through the directory so the item gets its
        /// identifier, the owned tag and a fresh unique id, exactly like ModHelper.SpawnItem does.
        /// </summary>
        public static GameItem SpawnFreshPouch()
        {
            return ModHelper.SpawnItem(InheritanceManager.PouchItemId);
        }

        /// <summary>Item factory registered in the mod item directory (raw, unowned item).</summary>
        public static GameItem CreateFreshPouch()
        {
            // Same construction as ContainerItemDirectory.FannyPack().
            (PixelWindow window, GameInventory inventory) = DirectoryUtils.CreateInventoryWindow(Width, Height);

            GameItem item = ItemDirectory.CreateEmptyItem(InheritanceManager.PouchItemId);
            item.EnableTag("backpack");
            item.EnableTag("equippable");
            item.EnableTag(InheritanceManager.PouchTag);
            item.SetContentWindow(window).SetSpriteAndShape("Items/items_backpack2", "fanny_pack");
            item.isCombatBackpack = true;
            ZeroPouchValue(item);
            AudioHelper.InitBackpack(item);
            item.name = ModHelper.GetLocalized(InheritanceManager.ModId, "item_pouch_name");
            item.shortDescription = ModHelper.GetLocalized(InheritanceManager.ModId, "item_pouch_desc");

            // Sets BACKPACK_TAG, CONTAINER_TAG and IMPORTANT_TAG: like every backpack in the game the pouch
            // is refused by all storage containers and cannot be stolen at random or repossessed.
            ContainerHelper.InitBackpackItem(inventory, item);

            // Runtime marker on the pouch's own 3x3 grid. The Harmony gates use it as an O(1) fast path
            // so that checking any other inventory in the game costs a single tag lookup.
            inventory.EnableTag(InheritanceManager.PouchGridTag);

            // The pouch's own 3x3 grid: owned items only, and never storage-like items (backpacks, pouches,
            // containers - see InheritanceManager.StorageLikeTags). Any other item - ordinary machines,
            // tools, bottles, food, etc. - is accepted as long as it physically fits in the 3x3 grid.
            // This replaces the generic container rule installed above (which also refused machines and was
            // OR-combined, so other delegates could bypass its deny).
            inventory.mayInventoryAddItemFunc = PouchAcceptsItem;
            return item;
        }

        /// <summary>
        /// The Inheritor's Pack itself is worth 0 credits so an empty pack cannot be sold for money
        /// and then requested again with "Get Another Pack" in an endless loop. Items inside the pack
        /// keep their own value; only the pack itself is zeroed.
        /// </summary>
        public static void ZeroPouchValue(GameItem item)
        {
            if (item == null)
            {
                return;
            }
            item.unitValue = 0L;
            item.unitBaseValue = 0L;
            item.lateUnitValue = 0L;
            item.backupUnitValue = 0L;
        }

        private static bool PouchAcceptsItem(GameItem added, GameInventory inventory)
        {
            if (added == null || inventory == null)
            {
                return false;
            }
            if (!GeneralHelper.IsItemOwned(added))
            {
                return false;
            }
            GameItem parentItem = inventory.GetParentItem();
            if (parentItem != null && !GeneralHelper.IsItemOwned(parentItem))
            {
                return false;
            }
            return !InheritanceManager.IsStorageLike(added);
        }
    }
}
