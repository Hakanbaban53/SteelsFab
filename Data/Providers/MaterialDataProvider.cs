using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data.Providers
{
    /// <summary>Manages the working material catalog and saves edits for the active measurement unit.</summary>
    public static class MaterialDataProvider
    {
        private static MaterialDataSet? data;
        private static bool useInch;
        private static readonly object catalogLock = new();
        private static readonly string userCatalogDirectory = ApplicationPaths.MaterialDirectory;
        private static readonly ConditionalWeakTable<MaterialDataSet, MaterialCatalogStore> catalogOwners = [];

        private static MaterialCatalogStore? metric;
        private static MaterialCatalogStore? inch;

        /// <summary>Gets the material catalog being edited by the application.</summary>
        public static MaterialDataSet MaterialDataSet
        {
            get
            {
                lock (catalogLock)
                {
                    if (data == null)
                    {
                        MaterialCatalogStore store = Store(useInch);
                        MaterialDataSet catalog = store.Read();
                        MachineMasterDataProvider.Attach(catalog);
                        catalogOwners.Add(catalog, store);
                        data = catalog;
                    }
                    return data;
                }
            }
        }

        private static MaterialCatalogStore Store(bool isInch)
        {
            return isInch
            ? inch ??= new MaterialCatalogStore(true, Path.Combine(userCatalogDirectory, "Inch.json"))
            : metric ??= new MaterialCatalogStore(false, Path.Combine(userCatalogDirectory, "Metric.json"));
        }

        internal static double ReadMaterialDensity(bool isInch, int id)
        {
            MaterialCatalogStore catalog;
            lock (catalogLock)
            {
                if (isInch == useInch)
                {
                    return MaterialDataSet.MaterialMaster.FindByMaterialId(id)?.Field<double?>("MaterialDensity") ?? 0;
                }
                catalog = Store(isInch);
            }
            return catalog.ReadDensity(id);
        }

        internal static int Save(DataTable table)
        {
            DataRow[] changed = [.. table.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Unchanged)];
            _ = StoreFor(table.DataSet).Save(changed);
            return changed.Length;
        }

        /// <summary>Gets the shipped formula values for the given thickness, if available.</summary>
        public static IReadOnlyDictionary<string, double>? ReadPackagedLeadSettings(DataRow row, long thicknessId)
        {
            ArgumentNullException.ThrowIfNull(row);

            using MaterialDataSet catalog = StoreFor(row.Table.DataSet).ReadPackagedCatalog();
            DataTable table = catalog.Tables[row.Table.TableName]
                ?? throw new ArgumentException("Expected an application lead settings row.", nameof(row));
            DataRow? defaults = table.Rows.Cast<DataRow>()
                .FirstOrDefault(candidate => candidate.Field<long?>("MaterialThicknessId") == thicknessId);
            return defaults?.Field<bool?>("IsCalculatedUsingFormulas") == true
                ? defaults.Table.Columns.Cast<DataColumn>().Where(column => column.DataType == typeof(double))
                    .ToDictionary(column => column.ColumnName, column => defaults.Field<double?>(column) ?? 0)
                : null;
        }

        /// <summary>Saves a single formula value and initializes the remaining values when needed.</summary>
        public static void SaveLeadSetting(DataRow row, long thicknessId, string column, double value,
            IReadOnlyDictionary<string, double> defaults)
        {
            ArgumentNullException.ThrowIfNull(row);
            ArgumentNullException.ThrowIfNull(defaults);

            MaterialCatalogStore store = StoreFor(row.Table.DataSet);
            using DataTable draft = CreateLeadDraft(row, thicknessId);
            DataRow edit = draft.Rows[0];
            if (edit.Field<bool?>("IsCalculatedUsingFormulas") != true)
            {
                foreach (KeyValuePair<string, double> field in defaults)
                {
                    edit[field.Key] = field.Value;
                }
            }
            edit["IsCalculatedUsingFormulas"] = true;
            edit[column] = value;
            _ = store.Save([edit]);
            PublishLeadDraft(row, edit);
        }

        /// <summary>Saves the standard and alternative formula values together for one thickness.</summary>
        public static void SaveCalculatedLeadValues(MaterialDataSet.MaterialLeadSettingsRow standard,
            MaterialDataSet.MaterialAlternativeLeadSettingsRow alternative, long thicknessId,
            IReadOnlyDictionary<string, double> standardValues, IReadOnlyDictionary<string, double> alternativeValues)
        {
            ArgumentNullException.ThrowIfNull(standard);
            ArgumentNullException.ThrowIfNull(alternative);
            ArgumentNullException.ThrowIfNull(standardValues);
            ArgumentNullException.ThrowIfNull(alternativeValues);

            MaterialCatalogStore store = StoreFor(standard.Table.DataSet);
            if (!ReferenceEquals(store, StoreFor(alternative.Table.DataSet)))
            {
                throw new InvalidOperationException("Lead settings must belong to the same material catalog.");
            }
            using DataTable standardDraft = CreateLeadDraft(standard, thicknessId);
            using DataTable alternativeDraft = CreateLeadDraft(alternative, thicknessId);
            DataRow[] edits = [standardDraft.Rows[0], alternativeDraft.Rows[0]];
            foreach (KeyValuePair<string, double> field in standardValues)
            {
                edits[0][field.Key] = field.Value;
            }

            foreach (KeyValuePair<string, double> field in alternativeValues)
            {
                edits[1][field.Key] = field.Value;
            }

            foreach (DataRow edit in edits)
            {
                edit["IsCalculatedUsingFormulas"] = true;
            }

            _ = store.Save(edits);
            PublishLeadDraft(standard, edits[0]);
            PublishLeadDraft(alternative, edits[1]);
        }

        private static DataTable CreateLeadDraft(DataRow row, long thicknessId)
        {
            if (row is not MaterialDataSet.MaterialLeadSettingsRow and not MaterialDataSet.MaterialAlternativeLeadSettingsRow)
            {
                throw new ArgumentException("Expected an application lead settings row.", nameof(row));
            }
            DataTable draft = row.Table.Clone();
            if (row.RowState == DataRowState.Detached)
            {
                _ = draft.Rows.Add(row.ItemArray);
            }
            else
            {
                draft.ImportRow(row);
            }

            draft.Rows[0]["MaterialThicknessId"] = thicknessId;
            return draft;
        }

        private static void PublishLeadDraft(DataRow row, DataRow edit)
        {
            bool isNew = row.RowState == DataRowState.Detached;
            row.ItemArray = edit.ItemArray;
            if (isNew)
            {
                row.Table.Rows.Add(row);
            }
            row.AcceptChanges();
        }

        /// <summary>Saves pending changes and returns the selected thickness's permanent identifier.</summary>
        public static long SaveChanges(long selectedThicknessId)
        {
            MaterialDataSet catalog = MaterialDataSet;
            IReadOnlyDictionary<(string Table, long TemporaryId), long> updatedIds = StoreFor(catalog).Save(catalog.Tables.Cast<DataTable>().SelectMany(t => t.Rows.Cast<DataRow>()));
            return updatedIds.TryGetValue(("MaterialThickness", selectedThicknessId), out long savedId)
                ? savedId : selectedThicknessId;
        }

        private static MaterialCatalogStore StoreFor(DataSet? dataSet)
        {
            return dataSet is MaterialDataSet catalog && catalogOwners.TryGetValue(catalog, out MaterialCatalogStore? store)
                ? store
                : throw new InvalidOperationException("The material rows do not belong to an application catalog.");
        }

        /// <summary>Clears cached catalogs and providers so the next access reloads the current profile.</summary>
        public static void FlushDataSet()
        {
            lock (catalogLock)
            {
                data = null;
                metric = null;
                inch = null;
                MaterialMasterDataProvider.Flush();
                MaterialTypeDataProvider.Flush();
                MaterialThicknessDataProvider.Flush();
                MaterialLeadSettingsDataProvider.Flush();
                MaterialAlternativeLeadSettingsDataProvider.Flush();
            }
        }

        /// <summary>Reloads the catalog on the next access, discarding unsaved edits.</summary>
        public static void ResetDataSet()
        {
            FlushDataSet();
        }

        /// <summary>Selects the catalog for inch measurements.</summary>
        public static void SetDbForInch()
        {
            SelectUnit(true);
        }

        /// <summary>Selects the catalog for millimeter measurements.</summary>
        public static void SetDbForMm()
        {
            SelectUnit(false);
        }

        private static void SelectUnit(bool inch)
        {
            lock (catalogLock)
            {
                if (useInch != inch)
                {
                    useInch = inch;
                    FlushDataSet();
                }
            }
        }
    }
}
