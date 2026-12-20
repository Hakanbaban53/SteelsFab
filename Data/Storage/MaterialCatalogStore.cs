using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Storage
{
    /// <summary>Combines a shipped catalog with the user's explicit changes.</summary>
    public sealed class MaterialCatalogStore
    {
        private const long FirstUserId = 1_000_000;
        private const int DocumentVersion = 1;
        private readonly MaterialDataSet defaults;
        private readonly string userPath;

        public MaterialCatalogStore(bool inch, string userPath)
        {
            defaults = CatalogDefaults.ForUnits(inch);
            this.userPath = userPath;
        }

        public MaterialCatalogStore(MaterialDataSet defaults, string userPath)
        {
            this.defaults = (MaterialDataSet)defaults.Copy();
            this.defaults.AcceptChanges();
            this.userPath = userPath;
        }

        public MaterialDataSet Read() => Apply(ReadPackagedCatalog(), ReadChanges());

        internal MaterialDataSet ReadPackagedCatalog() => (MaterialDataSet)defaults.Copy();

        internal double ReadDensity(long id)
        {
            ChangeDocument changes = ReadChanges();
            if (changes.Tables.TryGetValue("MaterialMaster", out Dictionary<long, RowChange> materials) &&
                materials.TryGetValue(id, out RowChange material))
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

            MaterialDataSet.MaterialMasterRow row = defaults.MaterialMaster.FindByMaterialId(id);
            return row?.Field<double?>(defaults.MaterialMaster.MaterialDensityColumn) ?? 0;
        }

        public IReadOnlyDictionary<(string Table, long TemporaryId), long> Save(IEnumerable<DataRow> rows)
        {
            DataRow[] changed = rows.Where(row => row.RowState == DataRowState.Added ||
                row.RowState == DataRowState.Deleted ||
                (row.RowState == DataRowState.Modified && row.Table.Columns.Cast<DataColumn>()
                    .Any(column => !Equals(row[column], row[column, DataRowVersion.Original])))).ToArray();
            Dictionary<(string Table, long TemporaryId), long> assigned = new();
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
                    long lastDefault = LastId(defaults.Tables[table]);
                    long last = document.LastIds.TryGetValue(table, out long reserved)
                        ? Math.Max(lastDefault, reserved) : lastDefault;
                    long id = checked(Math.Max(FirstUserId, last + 1));
                    document.LastIds[table] = id;
                    assigned.Add((table, temporaryId), id);
                }

                List<(DataRow Row, object[] Values)> saved = new();
                foreach (DataRow source in changed)
                {
                    string name = source.Table.TableName;
                    DataColumn key = source.Table.PrimaryKey[0];
                    bool inserted = source.RowState == DataRowState.Added;
                    long id = inserted ? assigned[(name, (long)source[key])] : (long)source[key, DataRowVersion.Original];
                    DataRow original = defaults.Tables[name].Rows.Find(id);
                    if (!document.Tables.TryGetValue(name, out Dictionary<long, RowChange> records))
                    {
                        records = new Dictionary<long, RowChange>();
                        document.Tables[name] = records;
                    }
                    records.TryGetValue(id, out RowChange old);
                    if (!inserted && (old?.Deleted == true || (old?.New != true && original == null)))
                    {
                        throw new DBConcurrencyException($"Material catalog record {name}, {id} no longer exists.");
                    }
                    object[] values = source.Table.Columns.Cast<DataColumn>()
                        .Select(column => original?[column.ColumnName] ?? DBNull.Value).ToArray();
                    values[key.Ordinal] = id;
                    if (old != null)
                    {
                        foreach (KeyValuePair<string, JsonElement> item in old.Fields)
                        {
                            DataColumn column = source.Table.Columns[item.Key];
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
                            records.Remove(id);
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

                    Dictionary<string, JsonElement> fields = new();
                    foreach (DataColumn column in source.Table.Columns)
                    {
                        object value = values[column.Ordinal];
                        if (column != key && (original == null || !Equals(value, original[column.ColumnName])))
                        {
                            fields[column.ColumnName] = JsonSerializer.SerializeToElement(value == DBNull.Value ? null : value);
                        }
                    }
                    if (fields.Count == 0 && original != null)
                    {
                        records.Remove(id);
                    }
                    else
                    {
                        records[id] = new RowChange { New = original == null, Fields = fields };
                    }

                    saved.Add((source, values));
                }

                AtomicUserFile.Replace(userPath, output => JsonSerializer.Serialize(output, document));
                foreach ((DataRow Row, object[] Values) item in saved)
                {
                    if (item.Values != null)
                    {
                        item.Row.ItemArray = item.Values;
                    }
                    item.Row.AcceptChanges();
                }
            });

            return assigned;
        }

        public static long LastId(DataTable table) =>
            table.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => r.Field<long>(table.PrimaryKey[0])).DefaultIfEmpty().Max();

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
            if (!(value is long id) || id >= 0)
            {
                return value;
            }

            string parent = (table, column) switch
            {
                ("MaterialMaster", "MachineId") => "MachineMaster",
                ("MaterialType", "MaterialId") or ("MaterialThickness", "MaterialId") => "MaterialMaster",
                ("MaterialThickness", "MaterialTypeId") => "MaterialType",
                ("MaterialLeadSettings", "MaterialThicknessId") or
                    ("MaterialAlternativeLeadSettings", "MaterialThicknessId") => "MaterialThickness",
                _ => null
            };
            if (parent == null)
            {
                return value;
            }

            if (assigned.TryGetValue((parent, id), out long assignedId))
            {
                return assignedId;
            }
            throw new InvalidOperationException($"Save the parent material record for {table}.{column}.");
        }

        private static MaterialDataSet Apply(MaterialDataSet current, ChangeDocument document)
        {
            foreach (KeyValuePair<string, Dictionary<long, RowChange>> table in document.Tables)
            {
                DataTable destination = current.Tables[table.Key]
                    ?? throw new InvalidDataException($"Unknown material table '{table.Key}'.");
                foreach (KeyValuePair<long, RowChange> change in table.Value)
                {
                    DataRow row = destination.Rows.Find(change.Key);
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
            ChangeDocument changes = document.Deserialize<ChangeDocument>();
            if (changes.Tables.Values.Any(table => table == null || table.Values.Any(row => row?.Fields == null)))
            {
                throw new InvalidDataException("The material changes file contains an invalid table or record.");
            }
            return changes;
        }

        private static object ReadCell(JsonElement cell, Type type)
        {
            if (cell.ValueKind == JsonValueKind.Null)
            {
                return DBNull.Value;
            }

            if (type == typeof(long))
            {
                return cell.GetInt64();
            }

            if (type == typeof(double))
            {
                return cell.GetDouble();
            }

            if (type == typeof(bool))
            {
                return cell.GetBoolean();
            }

            if (type == typeof(string))
            {
                return cell.GetString();
            }

            return cell.Deserialize(type);
        }

        private sealed class ChangeDocument
        {
            public int Version { get; set; } = DocumentVersion;
            public Dictionary<string, Dictionary<long, RowChange>> Tables { get; set; } = new();
            public Dictionary<string, long> LastIds { get; set; } = new();
        }

        private sealed class RowChange
        {
            public bool Deleted { get; set; }
            public bool New { get; set; }
            public Dictionary<string, JsonElement> Fields { get; set; } = new();
        }
    }
}
