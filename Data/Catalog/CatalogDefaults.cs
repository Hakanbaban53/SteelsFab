using System;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Catalog
{
    internal static partial class CatalogDefaults
    {
        private static readonly Lazy<MaterialDataSet> Metric = new(() => Create(LoadMetric));
        private static readonly Lazy<MaterialDataSet> Inch = new(() => Create(LoadInch));

        // The store reads this snapshot or returns copies for editing.
        internal static MaterialDataSet ForUnits(bool inch)
        {
            return (inch ? Inch : Metric).Value;
        }

        private static MaterialDataSet Create(Action<MaterialDataSet> load)
        {
            MaterialDataSet catalog = new() { EnforceConstraints = false };
            load(catalog);
            return catalog;
        }
    }
}
