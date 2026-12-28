using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>Result of evaluating the spacetime turbulence mode on a decoded snapshot.</summary>
    internal sealed class TurbulenceOutcome
    {
        public bool Evaluated;
        public List<FactionReputationEntry> FactionReps;
        public double AverageRep;
        public double LossRatio;
        public int TotalUnits;
        public int TargetLost;
        public int LostUnits;
        public ulong Seed;
        public string LostBreakdown;
    }

    /// <summary>
    /// Advanced "Spacetime Turbulence Mode" (mod setting, default off).
    ///
    /// Only applies when a NEW GAME inherits a pack from a previous save snapshot while the mode is on:
    ///  - faction reputations are captured at save time from PlayerStore.storeReputations (every
    ///    faction present, including factions added by other mods) plus optional providers registered
    ///    through InheritancePouchApi; all captured factions have equal weight;
    ///  - loss ratio uses the equal-weight average of all captured faction reputations:
    ///    clamp(avg, -200, 200) -> 20% loss at +200, 40% at 0, 60% at -200 (linear);
    ///  - fixed seed built from stable snapshot data (runID / runNumber / slotId / pouchUniqueId /
    ///    every captured factionId+reputation in stable sorted order / direct pack item stacks) and
    ///    NOT from the save timestamp;
    ///  - items lose stack counts one unit at a time: each step picks uniformly among the remaining
    ///    stacks (equal weight per stack, independent of value/size), removes empty stacks, and never
    ///    reduces the pack below one item unit; the target lost units are rounded DOWN so the loss
    ///    never exceeds the ratio (at avg +200 at most 20% is lost, keeping at least 80%); stacks
    ///    that survive keep their features.
    /// </summary>
    internal static class Turbulence
    {
        public const double MinLossRatio = 0.20;
        public const double MaxLossRatio = 0.60;

        private static readonly object ProviderLock = new object();
        private static readonly Dictionary<string, Func<int>> ReputationProviders =
            new Dictionary<string, Func<int>>(StringComparer.Ordinal);

        private sealed class Entry
        {
            public long Uuid;
            public SaveItemNode Node;
            public int Lost;
        }

        // ------------------------------------------------------------------------------------------
        // Cross-mod extension: other mods can register custom faction reputation providers
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Registers (or replaces) a reputation provider for a faction id. The provider is called at
        /// save time; its value joins the equal-weight average and the fixed seed together with all
        /// PlayerStore.storeReputations entries (including factions added by other mods). Passing a
        /// null provider unregisters the id.
        /// </summary>
        public static void RegisterReputationProvider(string factionId, Func<int> provider)
        {
            if (string.IsNullOrEmpty(factionId))
            {
                return;
            }
            lock (ProviderLock)
            {
                if (provider == null)
                {
                    ReputationProviders.Remove(factionId);
                }
                else
                {
                    ReputationProviders[factionId] = provider;
                }
            }
        }

        public static void UnregisterReputationProvider(string factionId)
        {
            if (string.IsNullOrEmpty(factionId))
            {
                return;
            }
            lock (ProviderLock)
            {
                ReputationProviders.Remove(factionId);
            }
        }

        private static Dictionary<string, Func<int>> SnapshotProviders()
        {
            lock (ProviderLock)
            {
                return new Dictionary<string, Func<int>>(ReputationProviders, StringComparer.Ordinal);
            }
        }

        private static int ClampRep(int value)
        {
            return Math.Max(-200, Math.Min(200, value));
        }

        private static List<FactionReputationEntry> SortedEntries(Dictionary<string, int> map)
        {
            List<string> ids = new List<string>(map.Keys);
            ids.Sort(StringComparer.Ordinal);
            List<FactionReputationEntry> entries = new List<FactionReputationEntry>(ids.Count);
            for (int i = 0; i < ids.Count; i++)
            {
                entries.Add(new FactionReputationEntry { factionId = ids[i], reputation = ClampRep(map[ids[i]]) });
            }
            return entries;
        }

        /// <summary>
        /// Captures every faction reputation at save time: all entries in the game's
        /// PlayerStore.storeReputations (vanilla and factions added by other mods; duplicate ids keep
        /// the first non-null value) plus custom providers registered through the mod API (a provider
        /// overrides the store value for the same id). Result is sorted by factionId for determinism.
        /// </summary>
        public static List<FactionReputationEntry> CaptureFactionReputations()
        {
            Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.Ordinal);
            try
            {
                PlayerStore store = PlayerStore.Instance;
                List<StoreReputation> reps = store != null ? store.storeReputations : null;
                if (reps != null)
                {
                    for (int i = 0; i < reps.Count; i++)
                    {
                        StoreReputation rep = reps[i];
                        if (rep == null || string.IsNullOrEmpty(rep.factionId) || map.ContainsKey(rep.factionId))
                        {
                            continue;
                        }
                        try
                        {
                            map[rep.factionId] = ClampRep(rep.GetReputation());
                        }
                        catch
                        {
                            // Ignore one broken store reputation; the rest still contribute.
                        }
                    }
                }
            }
            catch
            {
                // PlayerStore/storeReputations unavailable; fall through to providers below.
            }

            Dictionary<string, Func<int>> providers = SnapshotProviders();
            foreach (KeyValuePair<string, Func<int>> pair in providers)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Value == null)
                {
                    continue;
                }
                try
                {
                    map[pair.Key] = ClampRep(pair.Value());
                }
                catch
                {
                    // A throwing provider is skipped; the store value (if any) remains.
                }
            }
            return SortedEntries(map);
        }

        /// <summary>
        /// Resolves the faction reputations stored in a snapshot. New snapshots carry the dynamic
        /// factionReps list; older snapshots without it fall back to the legacy fixed fields (missing
        /// fields = 0 for all 8 vanilla factions). Result is sorted by factionId.
        /// </summary>
        public static List<FactionReputationEntry> ResolveFactionReputations(SlotSnapshot snapshot)
        {
            Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.Ordinal);
            if (snapshot == null)
            {
                return new List<FactionReputationEntry>();
            }
            List<FactionReputationEntry> stored = snapshot.factionReps;
            if (stored != null && stored.Count > 0)
            {
                for (int i = 0; i < stored.Count; i++)
                {
                    FactionReputationEntry entry = stored[i];
                    if (entry == null || string.IsNullOrEmpty(entry.factionId) || map.ContainsKey(entry.factionId))
                    {
                        continue;
                    }
                    map[entry.factionId] = ClampRep(entry.reputation);
                }
            }
            else
            {
                // Legacy snapshots (before dynamic faction list): fall back to the 8 fixed fields.
                map[StoreReputation.FACTION_LOWER_LEVEL] = ClampRep(snapshot.lowerLevelRep);
                map[StoreReputation.FACTION_UPPER_LEVEL] = ClampRep(snapshot.upperLevelRep);
                map[StoreReputation.FACTION_SECURITY] = ClampRep(snapshot.securityRep);
                map[StoreReputation.FACTION_BLACK_MARKET] = ClampRep(snapshot.blackMarketRep);
                map[StoreReputation.FACTION_REVOLUTION] = ClampRep(snapshot.revolutionRep);
                map[StoreReputation.FACTION_TOURIST] = ClampRep(snapshot.touristRep);
                map[StoreReputation.FACTION_CHURCH] = ClampRep(snapshot.churchRep);
                map[StoreReputation.FACTION_CARTEL] = ClampRep(snapshot.cartelRep);
            }
            return SortedEntries(map);
        }

        public static double AverageReputation(List<FactionReputationEntry> reps)
        {
            if (reps == null || reps.Count == 0)
            {
                return 0.0;
            }
            int count = 0;
            double sum = 0.0;
            for (int i = 0; i < reps.Count; i++)
            {
                FactionReputationEntry entry = reps[i];
                if (entry == null || string.IsNullOrEmpty(entry.factionId))
                {
                    continue;
                }
                sum += ClampRep(entry.reputation);
                count++;
            }
            return count > 0 ? sum / count : 0.0;
        }

        public static double ComputeLossRatio(double averageRep)
        {
            double avg = Math.Max(-200.0, Math.Min(200.0, averageRep));
            // Higher average reputation -> less loss: +200 = 20%, 0 = 40%, -200 = 60%.
            return MinLossRatio + (200.0 - avg) / 400.0 * (MaxLossRatio - MinLossRatio);
        }

        public static int ComputeTargetLost(int totalUnits, double lossRatio)
        {
            if (totalUnits <= 1)
            {
                return 0;
            }
            // Round DOWN so the loss never exceeds the stated ratio (e.g. at avg +200 at most 20% is
            // lost, keeping at least 80% of the item units). The tiny epsilon avoids float
            // representation errors on exact multiples such as 5 * 0.20.
            int lost = (int)Math.Floor(totalUnits * lossRatio + 1e-9);
            if (lost < 0)
            {
                lost = 0;
            }
            int maximum = totalUnits - 1; // always keep at least one item unit
            if (lost > maximum)
            {
                lost = maximum;
            }
            return lost;
        }

        private static string RepsLog(List<FactionReputationEntry> reps)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("reps=[");
            if (reps != null)
            {
                for (int i = 0; i < reps.Count; i++)
                {
                    FactionReputationEntry entry = reps[i];
                    if (entry == null || string.IsNullOrEmpty(entry.factionId))
                    {
                        continue;
                    }
                    if (sb.Length > 6)
                    {
                        sb.Append(',');
                    }
                    sb.Append(entry.factionId).Append('=').Append(entry.reputation);
                }
            }
            sb.Append(']');
            return sb.ToString();
        }

        /// <summary>Stable deterministic 64-bit FNV-1a hash of snapshot identity, all captured factions and pack items.</summary>
        public static ulong ComputeSeed(SlotSnapshot snapshot, List<SaveItemNode> nodes, List<FactionReputationEntry> reps)
        {
            StringBuilder sb = new StringBuilder(384);
            sb.Append("ds-turbulence-v3|");
            sb.Append(snapshot != null ? snapshot.slotId : 0).Append('|');
            sb.Append(snapshot != null ? snapshot.pouchUniqueId : 0).Append('|');
            sb.Append(snapshot != null && snapshot.runID != null ? snapshot.runID : "").Append('|');
            sb.Append(snapshot != null ? snapshot.runNumber : 0).Append('|');
            if (reps != null)
            {
                for (int i = 0; i < reps.Count; i++)
                {
                    FactionReputationEntry entry = reps[i];
                    if (entry == null || string.IsNullOrEmpty(entry.factionId))
                    {
                        continue;
                    }
                    sb.Append(entry.factionId).Append('=').Append(ClampRep(entry.reputation)).Append(';');
                }
            }
            sb.Append('|');
            if (nodes != null && nodes.Count > 0 && nodes[0] != null)
            {
                SaveItemNode root = nodes[0];
                Dictionary<long, SaveItemNode> byUuid = new Dictionary<long, SaveItemNode>();
                for (int i = 0; i < nodes.Count; i++)
                {
                    SaveItemNode n = nodes[i];
                    if (n != null && !byUuid.ContainsKey(n.uuid))
                    {
                        byUuid.Add(n.uuid, n);
                    }
                }
                sb.Append(root.uniqueId).Append('|');
                if (root.childItems != null)
                {
                    for (int i = 0; i < root.childItems.Count; i++)
                    {
                        SaveItemNode child;
                        if (!byUuid.TryGetValue(root.childItems[i], out child) || child == null)
                        {
                            continue;
                        }
                        sb.Append(child.uniqueId).Append(':')
                          .Append(child.identifier ?? "").Append(':')
                          .Append(child.unitCount).Append(';');
                    }
                }
            }
            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            ulong hash = 14695981039346656037UL;
            for (int i = 0; i < bytes.Length; i++)
            {
                hash ^= bytes[i];
                hash *= 1099511628211UL;
            }
            return hash;
        }

        /// <summary>
        /// Applies the turbulence loss to the encoded pack nodes in place, before SaveManager.DecodeNodes.
        /// Only the pouch's direct child item stacks are affected; nested item contents are untouched.
        /// </summary>
        public static TurbulenceOutcome ApplyToPackNodes(List<SaveItemNode> nodes, SlotSnapshot snapshot, ModLog log)
        {
            TurbulenceOutcome outcome = new TurbulenceOutcome();
            outcome.Evaluated = true;
            outcome.FactionReps = ResolveFactionReputations(snapshot);
            outcome.AverageRep = AverageReputation(outcome.FactionReps);
            outcome.LossRatio = ComputeLossRatio(outcome.AverageRep);
            if (nodes == null || nodes.Count == 0 || nodes[0] == null)
            {
                return outcome;
            }

            SaveItemNode root = nodes[0];
            outcome.Seed = ComputeSeed(snapshot, nodes, outcome.FactionReps);

            Dictionary<long, SaveItemNode> byUuid = new Dictionary<long, SaveItemNode>();
            for (int i = 0; i < nodes.Count; i++)
            {
                SaveItemNode n = nodes[i];
                if (n != null && !byUuid.ContainsKey(n.uuid))
                {
                    byUuid.Add(n.uuid, n);
                }
            }

            List<Entry> entries = new List<Entry>();
            HashSet<long> seen = new HashSet<long>();
            if (root.childItems != null)
            {
                for (int i = 0; i < root.childItems.Count; i++)
                {
                    long uuid = root.childItems[i];
                    SaveItemNode node;
                    if (!seen.Add(uuid) || !byUuid.TryGetValue(uuid, out node) || node == null)
                    {
                        continue;
                    }
                    if (node.unitCount < 1)
                    {
                        node.unitCount = 1;
                    }
                    entries.Add(new Entry { Uuid = uuid, Node = node });
                    outcome.TotalUnits += node.unitCount;
                }
            }

            outcome.TargetLost = ComputeTargetLost(outcome.TotalUnits, outcome.LossRatio);
            if (outcome.TargetLost <= 0 || entries.Count == 0)
            {
                if (log != null)
                {
                    log.Log("Turbulence: nothing lost (" + RepsLog(outcome.FactionReps)
                        + ", avgRep=" + outcome.AverageRep.ToString("0.##", CultureInfo.InvariantCulture)
                        + ", lossRatio=" + (outcome.LossRatio * 100.0).ToString("0.##", CultureInfo.InvariantCulture)
                        + "%, totalUnits=" + outcome.TotalUnits + ", targetLost=0, seed=0x"
                        + outcome.Seed.ToString("X16", CultureInfo.InvariantCulture) + ").");
                }
                return outcome;
            }

            System.Random rng = new System.Random((int)(outcome.Seed & 0x7FFFFFFFUL));
            List<Entry> active = new List<Entry>(entries);
            int lost = 0;
            int remainingUnits = outcome.TotalUnits;
            while (lost < outcome.TargetLost && active.Count > 0 && remainingUnits > 1)
            {
                int index = rng.Next(active.Count);
                Entry entry = active[index];
                entry.Node.unitCount--;
                entry.Lost++;
                lost++;
                remainingUnits--;
                if (entry.Node.unitCount <= 0)
                {
                    entry.Node.unitCount = 0;
                    active.RemoveAt(index);
                }
            }
            outcome.LostUnits = lost;

            // Remove emptied stacks from the pouch root's child lists.
            HashSet<long> removedUuids = new HashSet<long>();
            StringBuilder breakdown = new StringBuilder();
            for (int i = 0; i < entries.Count; i++)
            {
                Entry e = entries[i];
                if (e.Node.unitCount <= 0)
                {
                    removedUuids.Add(e.Uuid);
                }
                if (e.Lost > 0)
                {
                    if (breakdown.Length > 0)
                    {
                        breakdown.Append(", ");
                    }
                    breakdown.Append(e.Node.identifier).Append(" x").Append(e.Lost);
                }
            }
            outcome.LostBreakdown = breakdown.ToString();

            if (removedUuids.Count > 0)
            {
                List<long> newChildren = new List<long>();
                List<int> newInventoryNodes = new List<int>();
                List<long> oldChildren = root.childItems ?? new List<long>();
                List<int> oldInventoryNodes = root.childItemInventoryNode ?? new List<int>();
                for (int i = 0; i < oldChildren.Count; i++)
                {
                    long uuid = oldChildren[i];
                    if (removedUuids.Contains(uuid))
                    {
                        continue;
                    }
                    newChildren.Add(uuid);
                    newInventoryNodes.Add(i < oldInventoryNodes.Count ? oldInventoryNodes[i] : 0);
                }
                root.childItems = newChildren;
                root.childItemInventoryNode = newInventoryNodes;
            }

            // Drop nodes that are no longer reachable from the pouch root (empty stacks and anything
            // that was nested inside them).
            if (removedUuids.Count > 0)
            {
                HashSet<long> reachable = new HashSet<long>();
                Queue<SaveItemNode> queue = new Queue<SaveItemNode>();
                reachable.Add(root.uuid);
                queue.Enqueue(root);
                while (queue.Count > 0)
                {
                    SaveItemNode current = queue.Dequeue();
                    if (current.childItems == null)
                    {
                        continue;
                    }
                    for (int i = 0; i < current.childItems.Count; i++)
                    {
                        SaveItemNode child;
                        if (byUuid.TryGetValue(current.childItems[i], out child) && child != null && reachable.Add(child.uuid))
                        {
                            queue.Enqueue(child);
                        }
                    }
                }
                List<SaveItemNode> kept = new List<SaveItemNode>(reachable.Count);
                for (int i = 0; i < nodes.Count; i++)
                {
                    SaveItemNode n = nodes[i];
                    if (n != null && reachable.Contains(n.uuid))
                    {
                        kept.Add(n);
                    }
                }
                nodes.Clear();
                nodes.AddRange(kept);
            }

            if (log != null)
            {
                log.Log("Turbulence: " + RepsLog(outcome.FactionReps)
                    + ", avgRep=" + outcome.AverageRep.ToString("0.##", CultureInfo.InvariantCulture)
                    + ", lossRatio=" + (outcome.LossRatio * 100.0).ToString("0.##", CultureInfo.InvariantCulture)
                    + "%, totalUnits=" + outcome.TotalUnits + ", targetLost=" + outcome.TargetLost
                    + ", lostUnits=" + outcome.LostUnits
                    + ", seed=0x" + outcome.Seed.ToString("X16", CultureInfo.InvariantCulture)
                    + (outcome.LostBreakdown.Length > 0 ? ", lost=[" + outcome.LostBreakdown + "]" : "") + ".");
            }
            return outcome;
        }
    }
}
