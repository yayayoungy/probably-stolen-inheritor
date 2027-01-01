using System;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>
    /// Public integration surface for other mods.
    ///
    /// Gate: an ongoing save can only inherit the pouch while the starting perk
    /// <see cref="PerkId"/> is active on its <c>PlayerStore.startingPerks</c> - or the run was started
    /// as a new game with the mod setting "wheelchair mode" (轮椅模式) turned on (the run then carries
    /// a <c>wheelchair_run</c> mod data flag and behaves like a perk-active run for inheritance).
    /// Another mod can either
    ///   (a) add that perk id to the save's starting perk list - the inheritance is then delivered
    ///       automatically (immediately after the Mind Reprogrammer applies it, or at the latest on the
    ///       next save / morning / reload), or
    ///   (b) call <see cref="GrantPerk"/> / <see cref="GrantPerkAndInherit"/> / <see cref="DeliverInheritance"/>.
    ///
    /// Without referencing this assembly, the same operations are available as exposed delegates:
    /// <code>
    /// var pending = ModHelper.Lookup&lt;Func&lt;bool&gt;&gt;("deepspace_pawnshop_inheritance", "has_pending_inheritance");
    /// var grant   = ModHelper.Lookup&lt;Func&lt;bool&gt;&gt;("deepspace_pawnshop_inheritance", "grant_perk_and_inherit");
    /// if (pending != null &amp;&amp; pending()) grant?.Invoke();
    /// </code>
    /// </summary>
    public static class InheritancePouchApi
    {
        public const string ModId = InheritanceManager.ModId;
        public const string PerkId = InheritanceManager.PerkId;
        public const string PouchItemId = InheritanceManager.PouchItemId;

        /// <summary>True while a run is loaded and its starting perk list contains <see cref="PerkId"/>.</summary>
        public static bool IsPerkActive()
        {
            return InheritanceManager.IsRunReady() && InheritanceManager.IsPerkActive();
        }

        /// <summary>True if the inheritance has already been resolved in the current run.</summary>
        public static bool HasInherited()
        {
            return InheritanceManager.IsRunReady() && InheritanceManager.HasInherited();
        }

        /// <summary>True if a run is loaded, the inheritance is unlocked (perk active or a wheelchair-mode run) and it has not been resolved yet.</summary>
        public static bool HasPendingInheritance()
        {
            return InheritanceManager.HasPendingInheritance();
        }

        /// <summary>
        /// Adds the starting perk to the current run if it is missing. Returns true when the perk is active
        /// on the run afterwards. The game saves the perk with the run like any other starting perk.
        /// </summary>
        public static bool GrantPerk()
        {
            return InheritanceManager.GrantPerk();
        }

        /// <summary>
        /// Delivers the pending inheritance now: adds the most recent OTHER save's pouch (or an empty
        /// pouch when there is nothing to inherit) to the store. Requires the perk to be active.
        /// Returns true if a pouch was added by this call.
        /// </summary>
        public static bool DeliverInheritance()
        {
            return InheritanceManager.EnsureInheritance("another mod (API)", false);
        }

        /// <summary>
        /// Convenience for "make this ongoing save inherit": grants the perk if missing and resolves the
        /// pending inheritance. Returns true when the perk is active and nothing is pending afterwards.
        /// </summary>
        public static bool GrantPerkAndInherit()
        {
            if (!InheritanceManager.GrantPerk())
            {
                return false;
            }
            if (!InheritanceManager.HasInherited())
            {
                InheritanceManager.EnsureInheritance("another mod (API)", false);
            }
            return InheritanceManager.IsPerkActive() && InheritanceManager.HasInherited();
        }

        /// <summary>Human readable diagnostic summary (for logs or debug windows of other mods).</summary>
        public static string DescribeStatus()
        {
            return InheritanceManager.DescribeStatus();
        }

        /// <summary>
        /// Spacetime turbulence integration: registers (or replaces) a custom faction reputation
        /// provider for <paramref name="factionId"/>. At save time the provider is called and its
        /// value (clamped to -200..200) is stored in the snapshot together with every faction in
        /// PlayerStore.storeReputations, participates in the equal-weight average used for the loss
        /// ratio and in the fixed seed. Factions added by other mods to PlayerStore.storeReputations
        /// are picked up automatically; this hook is for mods whose reputation is not stored there.
        /// Pass null as the provider to unregister the id.
        /// </summary>
        public static void RegisterTurbulenceReputationProvider(string factionId, Func<int> provider)
        {
            Turbulence.RegisterReputationProvider(factionId, provider);
        }

        /// <summary>Removes a previously registered turbulence reputation provider.</summary>
        public static void UnregisterTurbulenceReputationProvider(string factionId)
        {
            Turbulence.UnregisterReputationProvider(factionId);
        }

        /// <summary>Registers the service delegates under this mod's id (called once from OnEnable).</summary>
        internal static void RegisterExposedServices()
        {
            ModHelper.Expose(ModId, "is_perk_active", (Func<bool>)IsPerkActive);
            ModHelper.Expose(ModId, "has_inherited", (Func<bool>)HasInherited);
            ModHelper.Expose(ModId, "has_pending_inheritance", (Func<bool>)HasPendingInheritance);
            ModHelper.Expose(ModId, "grant_perk", (Func<bool>)GrantPerk);
            ModHelper.Expose(ModId, "deliver_inheritance", (Func<bool>)DeliverInheritance);
            ModHelper.Expose(ModId, "grant_perk_and_inherit", (Func<bool>)GrantPerkAndInherit);
            ModHelper.Expose(ModId, "describe_status", (Func<string>)DescribeStatus);
            ModHelper.Expose(ModId, "register_turbulence_reputation_provider", (Action<string, Func<int>>)RegisterTurbulenceReputationProvider);
            ModHelper.Expose(ModId, "unregister_turbulence_reputation_provider", (Action<string>)UnregisterTurbulenceReputationProvider);
        }
    }
}
