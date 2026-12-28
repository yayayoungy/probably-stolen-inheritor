using System;

namespace DSInheritanceProbe
{
    /// <summary>
    /// TEST-ONLY companion mod. It plays the role of "another mod" that grants the Inheritor perk to an
    /// ongoing save, in two ways, selected by the content of its own ModData file ds_inheritance_probe/arm.txt:
    ///
    ///   api    - does not know the target mod's types; looks up the exposed service
    ///            ModHelper.Lookup&lt;Func&lt;bool&gt;&gt;("deepspace_pawnshop_inheritance", "grant_perk_and_inherit")
    ///            and calls it right after a save finished loading.
    ///   direct - only adds the perk id "deepspace_pawnshop_inheritance.inherited_pouch" to
    ///            PlayerStore.Instance.startingPerks (exactly what "another mod that can add starting perks"
    ///            would do); the target mod has to notice this by itself on the next save/wake/shutter/load.
    ///
    /// Delete arm.txt to disarm the probe.
    /// </summary>
    public class ProbeMod : IMod
    {
        private const string ModId = "ds_inheritance_probe";
        private const string TargetModId = "deepspace_pawnshop_inheritance";
        private const string PerkId = "deepspace_pawnshop_inheritance.inherited_pouch";
        private const string ArmFile = "arm.txt";

        private ModLog log;
        private bool subscribed;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            if (subscribed)
            {
                return;
            }
            subscribed = true;
            ModHook.OnGameLoadedLate += OnGameLoadedLate;
            log.Log("Probe enabled. Arm with ModData/ds_inheritance_probe/arm.txt containing 'api' or 'direct'.");
        }

        public void OnDisable()
        {
            if (!subscribed)
            {
                return;
            }
            subscribed = false;
            ModHook.OnGameLoadedLate -= OnGameLoadedLate;
        }

        private void OnGameLoadedLate()
        {
            try
            {
                if (!ModHelper.ModDataFileExists(ModId, ArmFile))
                {
                    return;
                }
                string mode = (ModHelper.ReadModDataFileText(ModId, ArmFile) ?? "").Trim().ToLowerInvariant();
                if (mode.Length == 0)
                {
                    mode = "api";
                }

                if (mode == "api")
                {
                    Func<bool> grant = ModHelper.Lookup<Func<bool>>(TargetModId, "grant_perk_and_inherit");
                    Func<string> status = ModHelper.Lookup<Func<string>>(TargetModId, "describe_status");
                    log.Log("ARMED[api]: service grant=" + (grant != null) + "; before: " + (status != null ? Safe(status) : "<no status service>"));
                    if (grant == null)
                    {
                        log.Warning("ARMED[api]: Lookup returned null (target mod not running or service missing).");
                        return;
                    }
                    bool result = grant();
                    log.Log("ARMED[api]: grant_perk_and_inherit() = " + result + "; after: " + (status != null ? Safe(status) : "<no status service>"));
                }
                else if (mode == "direct")
                {
                    if (ModHelper.IsStartingPerkActive(PerkId))
                    {
                        log.Log("ARMED[direct]: the run already has perk '" + PerkId + "'; nothing added.");
                        return;
                    }
                    StartingPerk definition = StartingPerkList.GetModPerk(PerkId);
                    if (definition == null)
                    {
                        log.Warning("ARMED[direct]: target perk definition is not registered (is the target mod enabled?).");
                        return;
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
                    if (PlayerStore.Instance == null || PlayerStore.Instance.startingPerks == null)
                    {
                        log.Warning("ARMED[direct]: PlayerStore not ready.");
                        return;
                    }
                    PlayerStore.Instance.startingPerks.Add(copy);
                    log.Log("ARMED[direct]: added perk '" + PerkId + "' to PlayerStore.startingPerks directly (no API call). "
                        + "The target mod should resolve the inheritance itself on the next save / wake / shutter / load.");
                }
                else
                {
                    log.Warning("ARMED: unknown arm.txt content '" + mode + "' (use 'api' or 'direct').");
                }
            }
            catch (Exception ex)
            {
                log.Error("OnGameLoadedLate failed: " + ex);
            }
        }

        private static string Safe(Func<string> f)
        {
            try
            {
                return f();
            }
            catch (Exception ex)
            {
                return "<threw " + ex.Message + ">";
            }
        }
    }
}
