using System;
using UnityEngine;

namespace DeepSpacePawnshopInheritance
{
    /// <summary>
    /// Mod settings (shown in the game's mod configuration window):
    ///  - one toggle, "auto grant" (default on; shown as "每局自动发 1 个包"): whether saves without the
    ///    inheritance get an empty
    ///    Inheritor's Pack automatically;
    ///  - one toggle, "spacetime turbulence mode" (default off): when on, the inherited pack's item
    ///    stacks in a NEW GAME are randomly reduced based on the equal-weight average of all 8 faction
    ///    reputations captured at the previous save (at least one item unit always remains);
    ///  - one toggle, "wheelchair mode" (default off): when on, the next NEW GAME inherits the previous
    ///    save's pack even if the [Inheritor] starting perk was not picked (the new run is marked with
    ///    the "wheelchair_run" mod data flag so the rest of the inheritance pipeline treats it like a
    ///    perk-active run);
    ///  - one action button, "Get Another Pack" (再领一次包): manually grants ONE replacement pack when
    ///    the current save has none (for example after it was deleted or recycled), and never adds a
    ///    second pack when one already exists.
    /// </summary>
    internal static class ModSettings
    {
        public const string KeyAutoGrant = "auto_grant";
        public const string KeyTurbulenceMode = "turbulence_mode";
        public const string KeyWheelchairMode = "wheelchair_mode";
        public const string ReissueButtonId = "ds_inheritance_reissue";
        public const string ReissueStatusId = "ds_inheritance_reissue_status";

        private static ConfigEntry<bool> autoGrantEntry;
        private static ConfigEntry<bool> turbulenceEntry;
        private static ConfigEntry<bool> wheelchairEntry;
        private static bool initialized;

        public static void Init()
        {
            if (initialized)
            {
                return;
            }
            initialized = true;
            try
            {
                ModConfig config = ModConfig.For(InheritanceManager.ModId);
                autoGrantEntry = config.Define(
                    KeyAutoGrant,
                    true,
                    "继承者包",
                    delegate { return Loc("config_auto_grant_label", "每局自动发 1 个包"); },
                    delegate { return Loc("config_auto_grant_tooltip", "默认开启。关闭后，进入任何存档都不会再自动发放继承者包。"); });
                turbulenceEntry = config.Define(
                    KeyTurbulenceMode,
                    false,
                    "继承者包",
                    delegate { return Loc("config_turbulence_label", "时空乱流模式"); },
                    delegate { return Loc("config_turbulence_tooltip", "新开局继承者包内的物品也许会丢失。但至少会保留一件。"); });
                wheelchairEntry = config.Define(
                    KeyWheelchairMode,
                    false,
                    "继承者包",
                    delegate { return Loc("config_wheelchair_label", "轮椅模式"); },
                    delegate { return Loc("config_wheelchair_tooltip", "默认关闭。开启后，新开局不选[继承者]特征，也会继承上一个存档的继承者包和物品。"); });
            }
            catch (Exception ex)
            {
                if (InheritanceManager.Log != null)
                {
                    InheritanceManager.Log.Error("Could not register the mod settings: " + ex);
                }
            }
        }

        /// <summary>True while the automatic one-time pouch grant for saves without inheritance is allowed.</summary>
        public static bool AutoGrantEnabled
        {
            get { return autoGrantEntry == null || autoGrantEntry.Value; }
        }

        /// <summary>True when the advanced "spacetime turbulence" mode is enabled in the mod settings (default off).</summary>
        public static bool TurbulenceModeEnabled
        {
            get { return turbulenceEntry != null && turbulenceEntry.Value; }
        }

        /// <summary>
        /// True when "wheelchair mode" is enabled in the mod settings (default off): the next new game
        /// inherits the previous save's pack even without picking the [Inheritor] starting perk.
        /// </summary>
        public static bool WheelchairModeEnabled
        {
            get { return wheelchairEntry != null && wheelchairEntry.Value; }
        }

        /// <summary>
        /// Appends the "Get Another Pack" (再领一次包) button row to our mod configuration window. Called from the
        /// ModConfigWindow.Open postfix; other mods' configuration windows are left untouched.
        /// </summary>
        public static void AddReissueControl(CustomUIWindow window)
        {
            try
            {
                if (window == null || window.ContentRoot == null)
                {
                    return;
                }
                CustomUIManager manager = CustomUIManager.Instance;
                if (manager == null)
                {
                    return;
                }
                RectTransform content = window.ContentRoot;
                CustomUIBuilder builder = new CustomUIBuilder(manager, window, content);
                builder.BeginColumn(4f, TextAnchor.MiddleCenter);
                RectTransform block = builder.CurrentContainer;

                builder.BeginRow(8f, TextAnchor.MiddleCenter);
                builder.AddFlexibleSpace();
                builder.AddButton(Loc("settings_button_reissue", "再领一次包"), delegate { OnReissueClicked(window); }, ReissueButtonId);
                builder.Last.SetFixedWidth(220f);
                builder.Last.SetTooltip(Loc("settings_button_reissue_tip",
                    "当前存档里没有继承者包时点一下补发一只；已有继承者包时不会重复发放。"));
                builder.AddFlexibleSpace();
                builder.End();

                builder.AddLabel(DescribeCurrentState(), ReissueStatusId);
                builder.End();

                // Layout of the vanilla config window: [scroll with entries][separator][reset/apply][restart note].
                // Put our action block between the scroll area and the footer so it reads as part of the settings.
                int index = content.childCount - 1;
                for (int i = 0; i < content.childCount; i++)
                {
                    if (content.GetChild(i) == block)
                    {
                        index = i;
                        break;
                    }
                }
                block.SetSiblingIndex(index > 1 ? 1 : index);
                CustomUIBuilder.RebuildLayout(content);
                CustomUIBuilder.RebuildLayout(block);
            }
            catch (Exception ex)
            {
                if (InheritanceManager.Log != null)
                {
                    InheritanceManager.Log.Error("Could not build the reissue button: " + ex);
                }
            }
        }

        private static void OnReissueClicked(CustomUIWindow window)
        {
            string message;
            try
            {
                ReissueResult result = InheritanceManager.ReissuePouch("settings button");
                switch (result)
                {
                    case ReissueResult.Granted:
                        message = Loc("settings_reissue_granted", "已补发一只继承者包。保存进度后生效。");
                        break;
                    case ReissueResult.AlreadyPresent:
                        message = Loc("settings_reissue_already", "当前存档已有一只继承者包，未重复发放。");
                        break;
                    case ReissueResult.NoRunLoaded:
                        message = Loc("settings_reissue_no_run", "还没有进入存档，无法补发继承者包。");
                        break;
                    case ReissueResult.Busy:
                        message = Loc("settings_reissue_busy", "正在处理，请稍后再试。");
                        break;
                    default:
                        message = Loc("settings_reissue_failed", "补发失败：物品栏可能已满。腾出空间后再试。");
                        break;
                }
            }
            catch (Exception ex)
            {
                if (InheritanceManager.Log != null)
                {
                    InheritanceManager.Log.Error("The reissue button failed: " + ex);
                }
                message = Loc("settings_reissue_failed", "补发失败：物品栏可能已满。腾出空间后再试。");
            }

            try
            {
                if (window != null && window.IsAlive)
                {
                    CustomUIElement label = window.Get(ReissueStatusId);
                    if (label != null)
                    {
                        label.SetText(message);
                    }
                }
            }
            catch (Exception ex)
            {
                if (InheritanceManager.Log != null)
                {
                    InheritanceManager.Log.Warning("Could not update the reissue status label: " + ex.Message);
                }
            }
        }

        private static string DescribeCurrentState()
        {
            if (!InheritanceManager.IsRunReady())
            {
                return Loc("settings_status_no_run", "进入一个存档后，才能补发继承者包。");
            }
            if (InheritanceManager.FindAnyPouch() != null)
            {
                return Loc("settings_status_has_pouch", "当前存档已有一只继承者包（每个存档只保留一只）。");
            }
            return Loc("settings_status_no_pouch", "当前存档没有继承者包。点「再领一次包」补发一只。");
        }

        private static string Loc(string key, string fallback)
        {
            try
            {
                string text = ModHelper.GetLocalized(InheritanceManager.ModId, key);
                if (!string.IsNullOrEmpty(text) && text != key)
                {
                    return text;
                }
            }
            catch
            {
                // Localization is optional; fall back to the built-in text.
            }
            return fallback;
        }
    }
}
