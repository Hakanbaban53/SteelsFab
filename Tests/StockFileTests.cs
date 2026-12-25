using System;
using System.IO;
using System.Xml.Linq;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class StockFileTests
    {
        /// <summary>The fixture was written before the stock file had shapes of its own.</summary>
        [Fact]
        public void EarlierStockFileReopensAndSavesUnchanged()
        {
            string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "stock-sheets.xml");
            StockFile stored = SerializationHelper.XmlDeserialize<StockFile>(fixture)!;
            StockManager manager = new();
            foreach (StockFileSheet sheet in stored.StockSheetInfos)
            {
                manager.AddStockSheet(sheet.ToSheet());
            }

            Assert.Equal(2, manager.StockSheetInfos.Count);
            _ = Assert.IsType<StockUsedSheetInfo>(manager.StockSheetInfos[1]);
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string saved = Path.Combine(directory.FullName, "stock.xml");
                Assert.True(SerializationHelper.XmlSerialize(StockFile.From(manager.StockSheetInfos), saved));

                Assert.Equal(XDocument.Load(fixture).ToString(), XDocument.Load(saved).ToString());
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
