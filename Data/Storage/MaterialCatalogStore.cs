using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using SteelsFab.Data.Catalog;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Storage
{
    /// <summary>Combines a shipped catalog with the user's explicit changes.</summary>
    public sealed partial class MaterialCatalogStore
    {
        private const long FirstUserId = 1_000_000;
        private const int DocumentVersion = 1;
        private readonly MaterialDataSet defaults;
        private readonly string userPath;

        /// <summary>Opens a store using the packaged catalog for the specified measurement unit.</summary>
        public MaterialCatalogStore(bool inch, string userPath)
        {
            defaults = CatalogDefaults.ForUnits(inch);
            this.userPath = userPath;
        }

        /// <summary>Opens a store using a snapshot of the supplied catalog.</summary>
        public MaterialCatalogStore(MaterialDataSet defaults, string userPath)
        {
            ArgumentNullException.ThrowIfNull(defaults);
            this.defaults = (MaterialDataSet)defaults.Copy();
            this.defaults.AcceptChanges();
            this.userPath = userPath;
        }

        /// <summary>Reads an editable catalog containing the packaged rows and the saved changes.</summary>
        public MaterialDataSet Read()
        {
            ChangeDocument changes = ReadChanges();
            MaterialDataSet catalog = ReadPackagedCatalog();
            try
            {
                return Apply(catalog, changes);
            }
            catch
            {
                catalog.Dispose();
                throw;
            }
        }

        internal MaterialDataSet ReadPackagedCatalog()
        {
            return (MaterialDataSet)defaults.Copy();
        }

        internal double ReadDensity(long id)
        {
            ChangeDocument changes = ReadChanges();
            if (changes.Tables.TryGetValue("MaterialMaster", out Dictionary<long, RowChange>? materials) &&
                materials.TryGetValue(id, out RowChange? material))
            {
                if (material.Deleted)
                {
                    return 0;
                }

                if (material.Fields.TryGetValue("MaterialDensity", out JsonElement density))
                {
                    return density.ValueKind == JsonValueKind.Null ? 0 : density.GetDouble();
                }
            }

            MaterialDataSet.MaterialMasterRow? row = defaults.MaterialMaster.FindByMaterialId(id);
            return row?.Field<double?>(defaults.MaterialMaster.MaterialDensityColumn) ?? 0;
        }

        /// <summary>Saves changed rows and returns the permanent identifiers assigned to new rows.</summary>
        public IReadOnlyDictionary<(string Table, long TemporaryId), long> Save(IEnumerable<DataRow> rows)
        {
            ArgumentNullException.ThrowIfNull(rows);

            DataRow[] changed = [.. rows.Where(row => row.RowState == DataRowState.Added ||
                row.RowState == DataRowState.Deleted ||
                (row.RowState == DataRowState.Modified && row.Table.Columns.Cast<DataColumn>()
                    .Any(column => !Equals(row[column], row[column, DataRowVersion.Original]))))];
            Dictionary<(string Table, long TemporaryId), long> assigned = [];
            if (changed.Length == 0)
            {
                return assigned;
            }

            AtomicUserFile.Update(userPath, () =>
            {
                ChangeDocument document = ReadChanges();
                foreach (DataRow source in changed.Where(r => r.RowState == DataRowState.Added))
                {
                    string table = source.Table.TableName;
                    long temporaryId = (long)source[source.Table.PrimaryKey[0]];
                    long lastDefault = LastId(PackagedTable(table));
                    long last = document.LastIds.TryGetValue(table, out long reserved)
                        ? Math.Max(lastDefault, reserved) : lastDefault;
                    long id = checked(Math.Max(FirstUserId, last + 1));
                    document.LastIds[table] = id;
                    assigned.Add((table, temporaryId), id);
                }

                List<(DataRow Row, object[]? Values)> saved = [];
                foreach (DataRow source in changed)
                {
                    string name = source.Table.TableName;
                    DataColumn key = source.Table.PrimaryKey[0];
                    bool inserted = source.RowState == DataRowState.Added;
                    long id = inserted ? assigned[(name, (long)source[key])] : (long)source[key, DataRowVersion.Original];
                    DataRow? original = PackagedTable(name).Rows.Find(id);
                    if (!document.Tables.TryGetValue(name, out Dictionary<long, RowChange>? records))
                    {
                        records = [];
                        document.Tables[name] = records;
                    }
                    _ = records.TryGetValue(id, out RowChange? old);
                    if (!inserted && (old?.Deleted == true || (old?.New != true && original == null)))
                    {
                        throw new DBConcurrencyException($"Material catalog record {name}, {id} no longer exists.");
                    }
                    object[] values = [.. source.Table.Columns.Cast<DataColumn>().Select(column => original?[column.ColumnName] ?? DBNull.Value)];
                    values[key.Ordinal] = id;
                    if (old != null)
                    {
                        foreach (KeyValuePair<string, JsonElement> item in old.Fields)
                        {
                            DataColumn column = source.Table.Columns[item.Key]
                                ?? throw new InvalidDataException($"Unknown material column '{item.Key}'.");
                            values[column.Ordinal] = ReadCell(item.Value, column.DataType);
                        }
                    }

                    if (source.RowState == DataRowState.Deleted)
                    {
                        foreach (DataColumn column in source.Table.Columns)
                        {
                            CheckVersion(source, column, values[column.Ordinal], id, DBNull.Value, deleting: true);
                        }
                        if (original == null)
                        {
                            _ = records.Remove(id);
                        }
                        else
                        {
                            records[id] = new RowChange { Deleted = true };
                        }

                        saved.Add((source, null));
                        continue;
                    }

                    foreach (DataColumn column in source.Table.Columns)
                    {
                        if (column == key)
                        {
                            continue;
                        }
                        object value = source[column];
                        if (!inserted && Equals(value, source[column, DataRowVersion.Original]))
                        {
                            continue;
                        }
                        if (!inserted)
                        {
                            CheckVersion(source, column, values[column.Ordinal], id, value, deleting: false);
                        }
                        values[column.Ordinal] = ResolveReference(name, column.ColumnName, value, assigned);
                    }

                    Dictionary<string, JsonElement> fields = [];
                    foreach (DataColumn column in source.Table.Columns)
                    {
                        object value = values[column.Ordinal];
                        if (column != key && (original == null || !Equals(value, original[column.ColumnName])))
                        {
                            fields[column.ColumnName] = WriteCell(value);
                        }
                    }
                    if (fields.Count == 0 && original != null)
                    {
                        _ = records.Remove(id);
                    }
                    else
                    {
                        records[id] = new RowChange { New = original == null, Fields = fields };
                    }

                    saved.Add((source, values));
                }

                AtomicUserFile.Replace(userPath, output => JsonSerializer.Serialize(output, document, MaterialCatalogStoreJsonContext.Default.ChangeDocument));
                foreach ((DataRow row, object[]? values) in saved)
                {
                    if (values != null)
                    {
                        row.ItemArray = values;
                    }
                    row.AcceptChanges();
                }
            });

            return assigned;
        }

        /// <summary>Gets the highest identifier among the rows that have not been deleted.</summary>
        public static long LastId(DataTable table)
        {
            ArgumentNullException.ThrowIfNull(table);

            return table.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => r.Field<long>(table.PrimaryKey[0])).DefaultIfEmpty().Max();
        }

        private DataTable PackagedTable(string name)
        {
            return defaults.Tables[name] ?? throw new InvalidDataException($"Unknown material table '{name}'.");
        }

        private static void CheckVersion(DataRow source, DataColumn column, object saved, long id, object value, bool deleting)
        {
            if (!Equals(source[column, DataRowVersion.Original], saved) && (deleting || !Equals(value, saved)))
            {
                throw new DBConcurrencyException($"Material catalog value {source.Table.TableName}, {id}, {column.ColumnName} has changed.");
            }
        }

        private static object ResolveReference(string table, string column, object value,
            Dictionary<(string Table, long TemporaryId), long> assigned)
        {
            if (value is not long id || id >= 0)
            {
                return value;
            }

            string? parent = (table, column) switch
            {
                ("MaterialMaster", "MachineId") => "MachineMaster",
                ("MaterialType", "MaterialId") or ("MaterialThickness", "MaterialId") => "MaterialMaster",
                ("MaterialThickness", "MaterialTypeId") => "MaterialType",
                ("MaterialLeadSettings", "MaterialThicknessId") or
                    ("MaterialAlternativeLeadSettings", "MaterialThicknessId") => "MaterialThickness",
                _ => null
            };
            return parent == null
                ? value
                : assigned.TryGetValue((parent, id), out long assignedId)
                ? (object)assignedId
                : throw new InvalidOperationException($"Save the parent material record for {table}.{column}.");
        }

        private static MaterialDataSet Apply(MaterialDataSet current, ChangeDocument document)
        {
            foreach (KeyValuePair<string, Dictionary<long, RowChange>> table in document.Tables)
            {
                DataTable destination = current.Tables[table.Key]
                    ?? throw new InvalidDataException($"Unknown material table '{table.Key}'.");
                foreach (KeyValuePair<long, RowChange> change in table.Value)
                {
                    DataRow? row = destination.Rows.Find(change.Key);
                    if (change.Value.Deleted)
                    {
                        row?.Delete();
                        continue;
                    }
                    if (row == null && !change.Value.New)
                    {
                        continue;
                    }
                    bool add = row == null;
                    row ??= destination.NewRow();
                    row[destination.PrimaryKey[0]] = change.Key;
                    foreach (KeyValuePair<string, JsonElement> field in change.Value.Fields)
                    {
                        DataColumn column = destination.Columns[field.Key]
                            ?? throw new InvalidDataException($"Unknown material column '{field.Key}'.");
                        row[column] = ReadCell(field.Value, column.DataType);
                    }
                    if (add)
                    {
                        destination.Rows.Add(row);
                    }
                }
            }
            current.AcceptChanges();
            return current;
        }

        private ChangeDocument ReadChanges()
        {
            if (!File.Exists(userPath))
            {
                return new ChangeDocument();
            }

            using FileStream input = AtomicUserFile.OpenRead(userPath);
            JsonElement document = UserSettingsSchema.ReadCurrentDocument(input, DocumentVersion);
            UserSettingsSchema.RequireObject(document, nameof(ChangeDocument.Tables));
            UserSettingsSchema.RequireObject(document, nameof(ChangeDocument.LastIds));
            ChangeDocument changes = document.Deserialize(MaterialCatalogStoreJsonContext.Default.ChangeDocument)
                ?? throw new InvalidDataException("The material changes file must contain an object.");
            return changes.Tables.Values.Any(table => table == null || table.Values.Any(row => row?.Fields == null))
                ? throw new InvalidDataException("The material changes file contains an invalid table or record.")
                : changes;
        }

        // The catalog schema contains only these four primitive column types.
        // Selecting their generated contracts avoids runtime type discovery.
        private static JsonElement WriteCell(object value)
        {
            return value switch
            {
                DBNull => JsonSerializer.SerializeToElement(null, MaterialCatalogStoreJsonContext.Default.String),
                string text => JsonSerializer.SerializeToElement(text, MaterialCatalogStoreJsonContext.Default.String),
                long number => JsonSerializer.SerializeToElement(number, MaterialCatalogStoreJsonContext.Default.Int64),
                double number => JsonSerializer.SerializeToElement(number, MaterialCatalogStoreJsonContext.Default.Double),
                bool flag => JsonSerializer.SerializeToElement(flag, MaterialCatalogStoreJsonContext.Default.Boolean),
                _ => throw new InvalidDataException($"Unsupported material cell type: {value.GetType()}.")
            };
        }

        private static object ReadCell(JsonElement cell, Type type)
        {
            return cell.ValueKind == JsonValueKind.Null
                ? DBNull.Value
                : type == typeof(long)
                ? cell.GetInt64()
                : type == typeof(double)
                ? cell.GetDouble()
                : type == typeof(bool)
                ? cell.GetBoolean()
                : type == typeof(string) ? cell.GetString()! : throw new InvalidDataException($"Unsupported material column type: {type}.");
        }

        private sealed class ChangeDocument
        {
            public int Version { get; set; } = DocumentVersion;
            public Dictionary<string, Dictionary<long, RowChange>> Tables { get; set; } = [];
            public Dictionary<string, long> LastIds { get; set; } = [];
        }

        private sealed class RowChange
        {
            public bool Deleted { get; set; }
            public bool New { get; set; }
            public Dictionary<string, JsonElement> Fields { get; set; } = [];
        }
        [JsonSerializable(typeof(ChangeDocument))]
        [JsonSerializable(typeof(string))]
        [JsonSerializable(typeof(long))]
        [JsonSerializable(typeof(double))]
        [JsonSerializable(typeof(bool))]
        private sealed partial class MaterialCatalogStoreJsonContext : JsonSerializerContext;

    }
}
