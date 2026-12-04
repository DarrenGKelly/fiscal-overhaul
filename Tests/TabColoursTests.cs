using System.IO;
using System;
using System.Linq;
using FiscalOverhaul.Logic;
using Xunit;

namespace FiscalOverhaul.Tests
{
    /// <summary>The Economy tab colours' palette, defaults and UI payload (Options > Tab colours).</summary>
    public class TabColoursTests
    {
        [Fact]
        public void Payload_IsEmptyWhileOff()
            => Assert.Equal(string.Empty, TabColours.Payload(false, "blue", "purple", "lightgreen", "red", "yellow", "darkgreen"));

        [Fact]
        public void Payload_ListsTheKeysByVanillaTabId_BudgetLoanTaxationServicesProductionRecreation()
            => Assert.Equal("blue,purple,lightgreen,red,yellow,darkgreen", TabColours.Payload(true, "blue", "purple", "lightgreen", "red", "yellow", "darkgreen"));

        [Fact]
        public void Payload_ReplacesAnUnknownKeyWithTheTabsDefault()
            => Assert.Equal("blue,purple,lightgreen,red,yellow,darkgreen", TabColours.Payload(true, "magenta", null, "lightgreen", "red", "", "darkgreen"));

        [Fact]
        public void Defaults_AreTheUsersColours_AndInThePalette()
        {
            Assert.Equal(new[] { "blue", "lightgreen", "red", "yellow", "darkgreen", "purple" },
                new[] { TabColours.BudgetDefault, TabColours.TaxationDefault, TabColours.ServicesDefault, TabColours.ProductionDefault, TabColours.RecreationDefault, TabColours.LoansDefault });
            Assert.All(new[] { TabColours.BudgetDefault, TabColours.TaxationDefault, TabColours.ServicesDefault, TabColours.ProductionDefault, TabColours.RecreationDefault, TabColours.LoansDefault },
                k => Assert.True(TabColours.IsKnown(k)));
            Assert.False(TabColours.IsKnown("magenta"));
            Assert.Equal(TabColours.Palette.Length, TabColours.Palette.Distinct().Count());
        }

        [Fact]
        public void EveryColour_HasANameInEnglish()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "l10n", "en-US.json"))) dir = dir.Parent;
            Assert.NotNull(dir);
            var entries = LocaleFile.Parse(File.ReadAllText(Path.Combine(dir.FullName, "l10n", "en-US.json")));
            Assert.All(TabColours.NameKeys(), k => Assert.True(entries.ContainsKey(k), k));
            Assert.All(TabColours.NameKeys(), k => Assert.True(LocaleFile.IsUiKey(k), k));
        }
    }
}
