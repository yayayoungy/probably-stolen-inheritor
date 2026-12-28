using System;

namespace DeepSpacePawnshopInheritance
{
    public class ModEntry : IMod
    {
        private const int PerkCost = 2;

        private ModLog log;
        private bool subscribed;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            InheritanceManager.Init(log);
            ModSettings.Init();
        }

        public void OnEnable()
        {
            if (subscribed)
            {
                return;
            }
            subscribed = true;

            // Starting perk for new games: costs 2 points. mindEditable lets the Mind Reprogrammer (and
            // other mods that read the flag) add it to an ongoing save as well.
            ModHelper.AddStartingPerk(
                InheritanceManager.ModId,
                InheritanceManager.PerkId,
                cost: PerkCost,
                type: StartingPerk.StartingPerkType.POSITIVE,
                name: () => ModHelper.GetLocalized(InheritanceManager.ModId, "perk_name"),
                description: () => ModHelper.GetLocalized(InheritanceManager.ModId, "perk_desc"),
                iconKey: InheritanceManager.ModId + ":pouch_perk_icon",
                mindEditable: true);

            ModHook.OnModItemDirectoryInit += PouchFactory.Register;
            ModHook.OnNewGameStarted += InheritanceManager.OnNewGameStarted;
            ModHook.OnGameLoadedLate += InheritanceManager.OnGameLoadedLate;
            ModHook.OnGameSaving += InheritanceManager.OnGameSaving;
            ModHook.OnWakingUpEarly += OnWakingUpEarly;
            ModHook.OnShutterOpenedEarly += OnShutterOpenedEarly;
            ModHook.OnCreateTooltipLate += InheritanceManager.OnCreateTooltipLate;

            ModHelper.AddDebugFunction(
                InheritanceManager.ModId,
                ModHelper.DEBUG_CATEGORY_SPAWN,
                "Inheritance Pouch",
                InheritanceManager.DebugSpawnPouch);

            InheritancePouchApi.RegisterExposedServices();
            log.Log("Enabled: starting perk '" + InheritanceManager.PerkId + "' registered (cost " + PerkCost + ").");
        }

        public void OnDisable()
        {
            if (!subscribed)
            {
                return;
            }
            subscribed = false;

            ModHook.OnModItemDirectoryInit -= PouchFactory.Register;
            ModHook.OnNewGameStarted -= InheritanceManager.OnNewGameStarted;
            ModHook.OnGameLoadedLate -= InheritanceManager.OnGameLoadedLate;
            ModHook.OnGameSaving -= InheritanceManager.OnGameSaving;
            ModHook.OnWakingUpEarly -= OnWakingUpEarly;
            ModHook.OnShutterOpenedEarly -= OnShutterOpenedEarly;
            ModHook.OnCreateTooltipLate -= InheritanceManager.OnCreateTooltipLate;

            ModHelper.RemoveDebugFunctions(InheritanceManager.ModId);
            ModHelper.RemoveStartingPerks(InheritanceManager.ModId);
            log.Log("Disabled.");
        }

        private static void OnWakingUpEarly()
        {
            InheritanceManager.OnPeriodicCheck("waking up");
        }

        private static void OnShutterOpenedEarly()
        {
            InheritanceManager.OnPeriodicCheck("shutter opened");
        }
    }
}
