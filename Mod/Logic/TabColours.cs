using System;
using System.Linq;

namespace FiscalOverhaul.Logic
{
    /// <summary>
    /// The Economy panel's tab colours (Options > Tab colours): a fixed palette the dropdowns offer, each tab's default,
    /// and the payload the UI reads (<c>tabColors</c>: one palette key per vanilla tab id, comma-separated; empty while
    /// the colours are off). The UI draws each key with static styles (<c>UI/src/economy/tab-colors.ts</c>), so the
    /// keys here and there must match.
    /// </summary>
    public static class TabColours
    {
        /// <summary>The palette, in the dropdowns' order. Keys are saved in the settings file: keep them.</summary>
        public static readonly string[] Palette =
        {
            "blue", "lightgreen", "red", "yellow", "purple", "darkgreen",
            "orange", "teal", "pink", "cyan", "brown", "grey",
        };

        /// <summary>Options > Economy tabs > Colour the Economy tabs, on by default.</summary>
        public const bool EnabledDefault = true;

        // Each tab's default (the user's choice).
        public const string BudgetDefault = "blue";
        public const string TaxationDefault = "lightgreen";
        public const string ServicesDefault = "red";
        public const string ProductionDefault = "yellow";
        public const string RecreationDefault = "darkgreen";
        public const string LoansDefault = "purple";

        public static bool IsKnown(string key) => key != null && Array.IndexOf(Palette, key) >= 0;

        /// <summary>The key, or the fallback for an unknown one (a hand-edited or older settings file).</summary>
        public static string OrDefault(string key, string fallback) => IsKnown(key) ? key : fallback;

        /// <summary>
        /// The UI payload: empty while off, else the keys by vanilla tab id (0 Budget, 1 Loan, 2 Taxation, 3 Services,
        /// 4 Production, 5 Recreation), unknown keys replaced by the tab's default.
        /// </summary>
        public static string Payload(bool on, string budget, string loans, string taxation, string services, string production, string recreation)
        {
            if (!on) return string.Empty;
            return string.Join(",", new[]
            {
                OrDefault(budget, BudgetDefault),
                OrDefault(loans, LoansDefault),
                OrDefault(taxation, TaxationDefault),
                OrDefault(services, ServicesDefault),
                OrDefault(production, ProductionDefault),
                OrDefault(recreation, RecreationDefault),
            });
        }

        /// <summary>The locale key of a palette colour's name (a UI key, so the game takes it as it is).</summary>
        public static string NameKey(string key) => LocaleFile.UiPrefix + "TabColour." + key;

        /// <summary>Every palette colour's name key, for the locale-file test.</summary>
        public static string[] NameKeys() => Palette.Select(NameKey).ToArray();
    }
}
