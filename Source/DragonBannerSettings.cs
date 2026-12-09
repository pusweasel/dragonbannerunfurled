using System;
using System.Globalization;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerSettings : AttributeGlobalSettings<DragonBannerSettings>
    {
        private int _tier2Threshold = 6;
        private int _tier3Threshold = 11;

        public override string Id => "DragonBannerUnfurled_v1";
        public override string DisplayName => "Dragon Banner Unfurled";
        public override string FolderName => "DragonBannerUnfurled";
        public override string FormatType => "json2";

        private static readonly string[] ShortcutKeys =
        {
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
            "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12"
        };

        private static readonly string[] ShortcutModifiers =
        {
            "None", "Ctrl", "Alt", "Shift", "Ctrl+Alt", "Ctrl+Shift", "Alt+Shift", "Ctrl+Alt+Shift"
        };

        [SettingPropertyDropdown("Shortcut key", Order = 0, RequireRestart = false,
            HintText = "Key used to open the tassel selection screen.")]
        [SettingPropertyGroup("Shortcut", GroupOrder = 4)]
        public Dropdown<string> ShortcutKey { get; set; } = new Dropdown<string>(ShortcutKeys, 1);

        [SettingPropertyDropdown("Shortcut modifier", Order = 1, RequireRestart = false,
            HintText = "Modifier used with the shortcut key.")]
        [SettingPropertyGroup("Shortcut", GroupOrder = 4)]
        public Dropdown<string> ShortcutModifier { get; set; } = new Dropdown<string>(ShortcutModifiers, 1);

        [SettingPropertyText("Tassel purchase price", Order = 0, RequireRestart = false,
            HintText = "Base price in denars. Skill and relation discounts are applied to this amount.")]
        [SettingPropertyGroup("Tassel Purchases", GroupOrder = 0)]
        public string BasePrice { get; set; } = "10000";

        [SettingPropertyBool("Use trade skill discount", Order = 1, RequireRestart = false,
            HintText = "Reduces price by 0.2% per Trade skill level.")]
        [SettingPropertyGroup("Tassel Purchases", GroupOrder = 0)]
        public bool UseTradeDiscount { get; set; }

        [SettingPropertyBool("Use charm skill discount", Order = 2, RequireRestart = false,
            HintText = "Reduces price by 0.2% per Charm skill level.")]
        [SettingPropertyGroup("Tassel Purchases", GroupOrder = 0)]
        public bool UseCharmDiscount { get; set; }

        [SettingPropertyBool("Use relation discount", Order = 3, RequireRestart = false,
            HintText = "Positive relation reduces price by 0.5% per point; negative relation increases it by the same rate.")]
        [SettingPropertyGroup("Tassel Purchases", GroupOrder = 0)]
        public bool UseRelationDiscount { get; set; }

        [SettingPropertyInteger("Vassal clans for Tier 2", 1, 100, Order = 0, RequireRestart = false,
            HintText = "The count excludes your ruling clan and includes only clans meeting the minimum clan tier.")]
        [SettingPropertyGroup("Banner Strength", GroupOrder = 1)]
        public int Tier2Threshold
        {
            get => _tier2Threshold;
            set => _tier2Threshold = Math.Max(1, Math.Min(value, _tier3Threshold));
        }

        [SettingPropertyInteger("Vassal clans for Tier 3", 1, 100, Order = 1, RequireRestart = false,
            HintText = "Tier 3 threshold is kept at or above the Tier 2 threshold.")]
        [SettingPropertyGroup("Banner Strength", GroupOrder = 1)]
        public int Tier3Threshold
        {
            get => _tier3Threshold;
            set => _tier3Threshold = Math.Max(_tier2Threshold, value);
        }

        [SettingPropertyInteger("Minimum clan tier to count", 0, 6, Order = 2, RequireRestart = false,
            HintText = "Vassal clans below this clan tier do not count toward banner strength.")]
        [SettingPropertyGroup("Banner Strength", GroupOrder = 1)]
        public int MinimumClanTier { get; set; } = 0;

        [SettingPropertyBool("Use automatic banner tier", Order = 0, RequireRestart = false,
            HintText = "When enabled, vassal clan counts determine the banner tier.")]
        [SettingPropertyGroup("Tier Override", GroupOrder = 2)]
        public bool UseAutomaticTier { get; set; } = true;

        [SettingPropertyInteger("Override tier", 1, 3, Order = 1, RequireRestart = false,
            HintText = "Used when automatic banner tier is disabled.")]
        [SettingPropertyGroup("Tier Override", GroupOrder = 2)]
        public int OverrideTier { get; set; } = 3;

        [SettingPropertyButton("Give me all tassels", Content = "Give me all tassels", Order = 0, RequireRestart = false,
            HintText = "Sets every Dragon Banner Unfurled tassel ownership flag to true.")]
        [SettingPropertyGroup("Cheats", GroupOrder = 3)]
        public Action GiveAllTassels { get; set; } = () => DragonBannerBehavior.Instance?.GrantAllTassels();

        public int GetBasePrice()
        {
            int parsed;
            if (!int.TryParse(BasePrice, NumberStyles.Integer | NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture, out parsed))
                return 10000;

            return Math.Max(0, parsed);
        }
    }
}
