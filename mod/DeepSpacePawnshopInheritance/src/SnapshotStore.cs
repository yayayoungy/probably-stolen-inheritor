using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>One faction's reputation as captured at save time (vanilla or added by another mod).</summary>
    [Serializable]
    public class FactionReputationEntry
    {
        [ES3Serializable] public string factionId;
        [ES3Serializable] public int reputation;
    }

    /// <summary>One save slot's pouch snapshot.</summary>
    [Serializable]
    public class SlotSnapshot
    {
        [ES3Serializable] public int slotId;
        [ES3Serializable] public double savedAtUnixSeconds;
        [ES3Serializable] public string savedAtUtc;
        [ES3Serializable] public bool hasPouch;
        [ES3Serializable] public int pouchUniqueId;
        [ES3Serializable] public int itemCount;
        [ES3Serializable] public int featureCount;
        [ES3Serializable] public string pouchJson;
        [ES3Serializable] public string featuresBase64;

        // Metadata captured at save time. Used by the fixed-seed spacetime turbulence mode and by
        // the all-factions average reputation based loss ratio. Older snapshots do not have these
        // fields; ES3 leaves them at their defaults (0 / null), which is treated as neutral (rep 0).
        [ES3Serializable] public string runID;
        [ES3Serializable] public int runNumber;
        [ES3Serializable] public int lowerLevelRep;
        [ES3Serializable] public int upperLevelRep;
        [ES3Serializable] public int securityRep;
        [ES3Serializable] public int blackMarketRep;
        [ES3Serializable] public int revolutionRep;
        [ES3Serializable] public int touristRep;
        [ES3Serializable] public int churchRep;
        [ES3Serializable] public int cartelRep;

        // Dynamic list of ALL faction reputations at save time, including factions added by other mods
        // (captured from PlayerStore.storeReputations plus optional providers registered through the
        // mod API). Sorted by factionId. Older snapshots lack this list and fall back to the legacy
        // fields above.
        [ES3Serializable] public List<FactionReputationEntry> factionReps;
    }

    [Serializable]
    public class SnapshotStoreData
    {
        [ES3Serializable] public int version = 1;
        [ES3Serializable] public List<SlotSnapshot> slots = new List<SlotSnapshot>();
    }

    /// <summary>
    /// Global (not per-run) storage of each save slot's pouch, kept in the mod's ModData folder.
    /// "The previous save" is the most recently recorded slot other than the current one.
    ///
    /// The file is the game's own Easy Save binary serialization (via ES3.Serialize, memory only) encoded as
    /// Base64 text, so it is written/read exclusively through ModHelper's ModData file helpers.
    /// </summary>
    internal static class SnapshotStore
    {
        private const string FileName = "inheritance_snapshots.dat";
        private const string BackupFileName = "inheritance_snapshots.bak.dat";
        private const int MaxSlots = 32;

        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static ModLog Log { get { return InheritanceManager.Log; } }

        public static SnapshotStoreData Load()
        {
            SnapshotStoreData data = TryRead(FileName);
            if (data == null)
            {
                data = TryRead(BackupFileName);
                if (data != null && Log != null)
                {
                    Log.Warning("Snapshot file was unreadable; restored the previous version from backup.");
                }
            }
            if (data == null)
            {
                data = new SnapshotStoreData();
            }
            if (data.slots == null)
            {
                data.slots = new List<SlotSnapshot>();
            }
            data.slots.RemoveAll(s => s == null);
            return data;
        }

        private static SnapshotStoreData TryRead(string fileName)
        {
            try
            {
                string text = ModHelper.ReadModDataFileText(InheritanceManager.ModId, fileName);
                if (string.IsNullOrEmpty(text))
                {
                    return null;
                }
                byte[] bytes = Convert.FromBase64String(text.Trim());
                if (bytes.Length == 0)
                {
                    return null;
                }
                return ES3.Deserialize<SnapshotStoreData>(bytes);
            }
            catch (Exception ex)
            {
                if (Log != null)
                {
                    Log.Warning("Could not read snapshot file '" + fileName + "': " + ex.Message);
                }
                return null;
            }
        }

        private static void Save(SnapshotStoreData data)
        {
            byte[] bytes = ES3.Serialize(data);
            if (bytes == null || bytes.Length == 0)
            {
                throw new InvalidOperationException("ES3.Serialize returned no data");
            }
            string text = Convert.ToBase64String(bytes);
            try
            {
                // Keep the previous version as a backup so a corrupt write cannot lose every snapshot.
                string previous = ModHelper.ReadModDataFileText(InheritanceManager.ModId, FileName);
                if (!string.IsNullOrEmpty(previous))
                {
                    ModHelper.WriteModDataFileText(InheritanceManager.ModId, BackupFileName, previous);
                }
            }
            catch
            {
                // The backup is best-effort only.
            }
            ModHelper.WriteModDataFileText(InheritanceManager.ModId, FileName, text);
        }

        /// <summary>Records (or clears) the pouch snapshot for one slot.</summary>
        public static void Record(int slotId, GameItem pouch, ModLog log)
        {
            SnapshotStoreData data = Load();
            data.slots.RemoveAll(s => s != null && s.slotId == slotId);

            DateTime now = DateTime.UtcNow;
            List<FactionReputationEntry> factionReps = Turbulence.CaptureFactionReputations();
            SlotSnapshot snapshot = new SlotSnapshot
            {
                slotId = slotId,
                savedAtUnixSeconds = (now - Epoch).TotalSeconds,
                savedAtUtc = now.ToString("o", CultureInfo.InvariantCulture),
                runID = PlayerStore.Instance != null ? (PlayerStore.Instance.runID ?? "") : "",
                runNumber = PlayerStore.Instance != null ? PlayerStore.Instance.runNumber : 0,
                factionReps = factionReps,
                lowerLevelRep = LegacyRepValue(factionReps, StoreReputation.FACTION_LOWER_LEVEL),
                upperLevelRep = LegacyRepValue(factionReps, StoreReputation.FACTION_UPPER_LEVEL),
                securityRep = LegacyRepValue(factionReps, StoreReputation.FACTION_SECURITY),
                blackMarketRep = LegacyRepValue(factionReps, StoreReputation.FACTION_BLACK_MARKET),
                revolutionRep = LegacyRepValue(factionReps, StoreReputation.FACTION_REVOLUTION),
                touristRep = LegacyRepValue(factionReps, StoreReputation.FACTION_TOURIST),
                churchRep = LegacyRepValue(factionReps, StoreReputation.FACTION_CHURCH),
                cartelRep = LegacyRepValue(factionReps, StoreReputation.FACTION_CARTEL)
            };

            if (pouch != null)
            {
                try
                {
                    // PlayerStore.SaveGame fires OnGameSaving *before* it assigns a fresh savedItemFeatureList,
                    // so on the very first save of a new run that list can still be null. SaveManager.EncodeNodes
                    // appends the encoded items' features to it; make sure it exists so items with features do not
                    // throw a NullReferenceException. (The game replaces the list right after this hook returns.)
                    if (PlayerStore.Instance != null && PlayerStore.Instance.savedItemFeatureList == null)
                    {
                        PlayerStore.Instance.savedItemFeatureList = new List<ItemFeature>();
                    }

                    List<SaveItemNode> nodes = SaveManager.EncodeNodes(pouch);
                    if (nodes == null || nodes.Count == 0)
                    {
                        throw new InvalidOperationException("SaveManager.EncodeNodes returned no nodes");
                    }

                    // Never carry storage-like items (backpacks, pouches, containers, ...) or anything nested
                    // inside them; only the pouch's legal contents are snapshotted.
                    nodes = InheritanceManager.FilterStorageLikeNodes(nodes, log, "snapshot");
                    HashSet<int> keptUniqueIds = new HashSet<int>();
                    for (int i = 0; i < nodes.Count; i++)
                    {
                        if (nodes[i] != null)
                        {
                            keptUniqueIds.Add(nodes[i].uniqueId);
                        }
                    }

                    List<ItemFeature> features = CollectFeatures(pouch, keptUniqueIds, out int featureCount);
                    string featuresBase64 = null;
                    if (featureCount > 0)
                    {
                        try
                        {
                            byte[] bytes = ES3.Serialize(features);
                            if (bytes != null && bytes.Length > 0)
                            {
                                featuresBase64 = Convert.ToBase64String(bytes);
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Warning("Item features of the pouch could not be serialized (" + ex.Message
                                + "); the pouch will be inherited without them.");
                        }
                    }

                    string pouchJson = JsonUtility.ToJson(new SaveState { saveItems = nodes });
                    if (string.IsNullOrEmpty(pouchJson) || pouchJson.IndexOf("\"saveItems\"", StringComparison.Ordinal) < 0)
                    {
                        throw new InvalidOperationException("JsonUtility produced an empty inventory snapshot");
                    }

                    snapshot.hasPouch = true;
                    snapshot.pouchUniqueId = pouch.uniqueId;
                    snapshot.itemCount = Math.Max(0, nodes.Count - 1);
                    snapshot.featureCount = featureCount;
                    snapshot.pouchJson = pouchJson;
                    snapshot.featuresBase64 = featuresBase64;
                }
                catch (Exception ex)
                {
                    log.Warning("The pouch of slot " + slotId + " could not be snapshotted: " + ex.Message);
                    snapshot.hasPouch = false;
                    snapshot.pouchJson = null;
                    snapshot.featuresBase64 = null;
                    snapshot.itemCount = 0;
                    snapshot.featureCount = 0;
                }
            }

            data.slots.Add(snapshot);
            data.slots = data.slots
                .OrderByDescending(s => s.savedAtUnixSeconds)
                .ThenByDescending(s => s.slotId)
                .Take(MaxSlots)
                .ToList();

            try
            {
                Save(data);
            }
            catch (Exception ex)
            {
                log.Error("Could not write the snapshot file: " + ex.Message);
                return;
            }

            if (snapshot.hasPouch)
            {
                log.Log("Saved pouch snapshot for slot " + slotId + ": " + snapshot.itemCount + " item stack(s), "
                    + snapshot.featureCount + " feature(s).");
            }
            else
            {
                log.Log("Saved snapshot for slot " + slotId + ": no pouch in this save.");
            }
        }

        private static int LegacyRepValue(List<FactionReputationEntry> reps, string factionId)
        {
            if (reps != null)
            {
                for (int i = 0; i < reps.Count; i++)
                {
                    FactionReputationEntry entry = reps[i];
                    if (entry != null && entry.factionId == factionId)
                    {
                        return entry.reputation;
                    }
                }
            }
            return 0;
        }

        /// <summary>The most recently recorded snapshot whose slot is not <paramref name="excludeSlot"/>.</summary>
        public static SlotSnapshot FindLatestExcept(int excludeSlot)
        {
            SnapshotStoreData data = Load();
            SlotSnapshot best = null;
            foreach (SlotSnapshot snapshot in data.slots)
            {
                if (snapshot == null || snapshot.slotId == excludeSlot)
                {
                    continue;
                }
                if (best == null
                    || snapshot.savedAtUnixSeconds > best.savedAtUnixSeconds
                    || (snapshot.savedAtUnixSeconds == best.savedAtUnixSeconds && snapshot.slotId > best.slotId))
                {
                    best = snapshot;
                }
            }
            return best;
        }

        public static string DescribeSlots()
        {
            SnapshotStoreData data = Load();
            return string.Join(", ", data.slots.Select(s =>
                "#" + s.slotId + ":" + (s.hasPouch ? s.itemCount + " items/" + s.featureCount + " features" : "no pouch")
                + "@" + (string.IsNullOrEmpty(s.savedAtUtc) ? s.savedAtUnixSeconds.ToString("0.###", CultureInfo.InvariantCulture) : s.savedAtUtc)));
        }

        private static List<ItemFeature> CollectFeatures(GameItem pouch, HashSet<int> keptUniqueIds, out int count)
        {
            List<ItemFeature> features = new List<ItemFeature>();
            List<GameItem> items = new List<GameItem> { pouch };
            items.AddRange(GraphUtils.FindAllChildrenType<GameItem>(pouch));
            foreach (GameItem item in items)
            {
                if (item == null || item.itemFeatures == null)
                {
                    continue;
                }
                if (keptUniqueIds != null && keptUniqueIds.Count > 0 && !keptUniqueIds.Contains(item.uniqueId))
                {
                    // Item was filtered out of the snapshot (e.g. inside a nested bag): skip its features too.
                    continue;
                }
                foreach (ItemFeature feature in item.itemFeatures)
                {
                    if (feature != null)
                    {
                        features.Add(feature);
                    }
                }
            }
            count = features.Count;
            return features;
        }
    }
}
