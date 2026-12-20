using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SteelsCAM.Data.Model
{
    [Serializable]
    [XmlRoot("MaterialDataSet")]
    [ToolboxItem(true)]
    [HelpKeyword("vs.data.DataSet")]
    [XmlSchemaProvider("GetTypedDataSetSchema")]
    [DesignerCategory("code")]
    public class MaterialDataSet : DataSet
    {
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MachineMasterRowChangeEventHandler(object object_0, MachineMasterRowChangeEvent machineMasterRowChangeEvent_0);

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MaterialTypeRowChangeEventHandler(object object_0, MaterialTypeRowChangeEvent materialTypeRowChangeEvent_0);

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MaterialAlternativeLeadSettingsRowChangeEventHandler(object object_0, MaterialAlternativeLeadSettingsRowChangeEvent materialAlternativeLeadSettingsRowChangeEvent_0);

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MaterialLeadSettingsRowChangeEventHandler(object object_0, MaterialLeadSettingsRowChangeEvent materialLeadSettingsRowChangeEvent_0);

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MaterialMasterRowChangeEventHandler(object object_0, MaterialMasterRowChangeEvent materialMasterRowChangeEvent_0);

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void MaterialThicknessRowChangeEventHandler(object object_0, MaterialThicknessRowChangeEvent materialThicknessRowChangeEvent_0);

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MachineMasterDataTable : TypedTableBase<MachineMasterRow>
        {
            private DataColumn columnMachineId;

            private DataColumn columnMachineType;

            private DataColumn columnIsEnable;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MachineIdColumn => columnMachineId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MachineTypeColumn => columnMachineType;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsEnableColumn => columnIsEnable;

            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRow this[int int_0] => (MachineMasterRow)Rows[int_0];

            public event MachineMasterRowChangeEventHandler MachineMasterRowChanging;

            public event MachineMasterRowChangeEventHandler MachineMasterRowChanged;

            public event MachineMasterRowChangeEventHandler MachineMasterRowDeleting;

            public event MachineMasterRowChangeEventHandler MachineMasterRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterDataTable()
            {
                TableName = "MachineMaster";
                BeginInit();
                method_1();
                EndInit();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal MachineMasterDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MachineMasterDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void AddMachineMasterRow(MachineMasterRow machineMasterRow_0)
            {
                Rows.Add(machineMasterRow_0);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRow AddMachineMasterRow(string string_0, bool bool_0)
            {
                MachineMasterRow machineMasterRow = (MachineMasterRow)NewRow();
                object[] itemArray = new object[3] { null, string_0, bool_0 };
                machineMasterRow.ItemArray = itemArray;
                Rows.Add(machineMasterRow);
                return machineMasterRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterRow FindByMachineId(long long_0)
            {
                return (MachineMasterRow)Rows.Find(new object[1] { long_0 });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public override DataTable Clone()
            {
                MachineMasterDataTable machineMasterDataTable = (MachineMasterDataTable)base.Clone();
                machineMasterDataTable.method_0();
                return machineMasterDataTable;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MachineMasterDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal void method_0()
            {
                columnMachineId = Columns["MachineId"];
                columnMachineType = Columns["MachineType"];
                columnIsEnable = Columns["IsEnable"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMachineId = new DataColumn("MachineId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMachineId);
                columnMachineType = new DataColumn("MachineType", typeof(string), null, MappingType.Element);
                Columns.Add(columnMachineType);
                columnIsEnable = new DataColumn("IsEnable", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsEnable);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMachineId }, isPrimaryKey: true));
                columnMachineId.AutoIncrement = true;
                columnMachineId.AutoIncrementSeed = -1L;
                columnMachineId.AutoIncrementStep = -1L;
                columnMachineId.AllowDBNull = false;
                columnMachineId.Unique = true;
                columnMachineType.MaxLength = 255;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRow NewMachineMasterRow()
            {
                return (MachineMasterRow)NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MachineMasterRow(builder);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(MachineMasterRow);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MachineMasterRowChanged != null)
                {
                    MachineMasterRowChanged(this, new MachineMasterRowChangeEvent((MachineMasterRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MachineMasterRowChanging != null)
                {
                    MachineMasterRowChanging(this, new MachineMasterRowChangeEvent((MachineMasterRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MachineMasterRowDeleted != null)
                {
                    MachineMasterRowDeleted(this, new MachineMasterRowChangeEvent((MachineMasterRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MachineMasterRowDeleting != null)
                {
                    MachineMasterRowDeleting(this, new MachineMasterRowChangeEvent((MachineMasterRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void RemoveMachineMasterRow(MachineMasterRow machineMasterRow_0)
            {
                Rows.Remove(machineMasterRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MachineMasterDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialTypeDataTable : TypedTableBase<MaterialTypeRow>
        {
            private DataColumn columnMaterialTypeId;

            private DataColumn columnMaterialId;

            private DataColumn columnMaterialTypeName;

            private DataColumn columnCuttingType;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialTypeIdColumn => columnMaterialTypeId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialIdColumn => columnMaterialId;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialTypeNameColumn => columnMaterialTypeName;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn CuttingTypeColumn => columnCuttingType;

            [DebuggerNonUserCode]
            [Browsable(false)]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow this[int int_0] => (MaterialTypeRow)Rows[int_0];

            public event MaterialTypeRowChangeEventHandler MaterialTypeRowChanging;

            public event MaterialTypeRowChangeEventHandler MaterialTypeRowChanged;

            public event MaterialTypeRowChangeEventHandler MaterialTypeRowDeleting;

            public event MaterialTypeRowChangeEventHandler MaterialTypeRowDeleted;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialTypeDataTable()
            {
                TableName = "MaterialType";
                BeginInit();
                method_1();
                EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialTypeDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MaterialTypeDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddMaterialTypeRow(MaterialTypeRow materialTypeRow_0)
            {
                Rows.Add(materialTypeRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow AddMaterialTypeRow(MaterialMasterRow materialMasterRow_0, string string_0, string string_1)
            {
                MaterialTypeRow materialTypeRow = (MaterialTypeRow)NewRow();
                object[] array = new object[4] { null, null, string_0, string_1 };
                if (materialMasterRow_0 != null)
                {
                    array[1] = materialMasterRow_0[0];
                }
                materialTypeRow.ItemArray = array;
                Rows.Add(materialTypeRow);
                return materialTypeRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow FindByMaterialTypeId(long long_0)
            {
                return (MaterialTypeRow)Rows.Find(new object[1] { long_0 });
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public override DataTable Clone()
            {
                MaterialTypeDataTable materialTypeDataTable = (MaterialTypeDataTable)base.Clone();
                materialTypeDataTable.method_0();
                return materialTypeDataTable;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MaterialTypeDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal void method_0()
            {
                columnMaterialTypeId = Columns["MaterialTypeId"];
                columnMaterialId = Columns["MaterialId"];
                columnMaterialTypeName = Columns["MaterialTypeName"];
                columnCuttingType = Columns["CuttingType"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMaterialTypeId = new DataColumn("MaterialTypeId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialTypeId);
                columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                columnMaterialTypeName = new DataColumn("MaterialTypeName", typeof(string), null, MappingType.Element);
                Columns.Add(columnMaterialTypeName);
                columnCuttingType = new DataColumn("CuttingType", typeof(string), null, MappingType.Element);
                Columns.Add(columnCuttingType);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialTypeId }, isPrimaryKey: true));
                columnMaterialTypeId.AutoIncrement = true;
                columnMaterialTypeId.AutoIncrementSeed = -1L;
                columnMaterialTypeId.AutoIncrementStep = -1L;
                columnMaterialTypeId.AllowDBNull = false;
                columnMaterialTypeId.Unique = true;
                columnMaterialTypeName.MaxLength = 255;
                columnCuttingType.MaxLength = 255;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialTypeRow NewMaterialTypeRow()
            {
                return (MaterialTypeRow)NewRow();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialTypeRow(builder);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(MaterialTypeRow);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MaterialTypeRowChanged != null)
                {
                    MaterialTypeRowChanged(this, new MaterialTypeRowChangeEvent((MaterialTypeRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MaterialTypeRowChanging != null)
                {
                    MaterialTypeRowChanging(this, new MaterialTypeRowChangeEvent((MaterialTypeRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MaterialTypeRowDeleted != null)
                {
                    MaterialTypeRowDeleted(this, new MaterialTypeRowChangeEvent((MaterialTypeRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MaterialTypeRowDeleting != null)
                {
                    MaterialTypeRowDeleting(this, new MaterialTypeRowChangeEvent((MaterialTypeRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void RemoveMaterialTypeRow(MaterialTypeRow materialTypeRow_0)
            {
                Rows.Remove(materialTypeRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MaterialTypeDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialAlternativeLeadSettingsDataTable : TypedTableBase<MaterialAlternativeLeadSettingsRow>
        {
            private DataColumn columnMaterialAlternativeLeadSettingsId;

            private DataColumn columnMaterialThicknessId;

            private DataColumn columnIsCalculatedUsingFormulas;

            private DataColumn columnOuterLeadInLineAngle;

            private DataColumn columnOuterLeadInLineLength;

            private DataColumn columnOuterLeadInArcRadius;

            private DataColumn columnOuterLeadInArcLength;

            private DataColumn columnOuterLeadOutLineAngle;

            private DataColumn columnOuterLeadOutLineLength;

            private DataColumn columnOuterLeadOutArcRadius;

            private DataColumn columnOuterLeadOutArcLength;

            private DataColumn columnInnerLeadInLineAngle;

            private DataColumn columnInnerLeadInLineLength;

            private DataColumn columnInnerLeadInArcRadius;

            private DataColumn columnInnerLeadInArcLength;

            private DataColumn columnInnerLeadOutLineAngle;

            private DataColumn columnInnerLeadOutLineLength;

            private DataColumn columnInnerLeadOutArcRadius;

            private DataColumn columnInnerLeadOutArcLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialAlternativeLeadSettingsIdColumn => columnMaterialAlternativeLeadSettingsId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialThicknessIdColumn => columnMaterialThicknessId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsCalculatedUsingFormulasColumn => columnIsCalculatedUsingFormulas;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInLineAngleColumn => columnOuterLeadInLineAngle;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInLineLengthColumn => columnOuterLeadInLineLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcRadiusColumn => columnOuterLeadInArcRadius;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcLengthColumn => columnOuterLeadInArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutLineAngleColumn => columnOuterLeadOutLineAngle;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutLineLengthColumn => columnOuterLeadOutLineLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcRadiusColumn => columnOuterLeadOutArcRadius;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcLengthColumn => columnOuterLeadOutArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineAngleColumn => columnInnerLeadInLineAngle;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineLengthColumn => columnInnerLeadInLineLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInArcRadiusColumn => columnInnerLeadInArcRadius;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInArcLengthColumn => columnInnerLeadInArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadOutLineAngleColumn => columnInnerLeadOutLineAngle;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutLineLengthColumn => columnInnerLeadOutLineLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcRadiusColumn => columnInnerLeadOutArcRadius;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcLengthColumn => columnInnerLeadOutArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [Browsable(false)]
            [DebuggerNonUserCode]
            public int Count => Rows.Count;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow this[int int_0] => (MaterialAlternativeLeadSettingsRow)Rows[int_0];

            public event MaterialAlternativeLeadSettingsRowChangeEventHandler MaterialAlternativeLeadSettingsRowChanging;

            public event MaterialAlternativeLeadSettingsRowChangeEventHandler MaterialAlternativeLeadSettingsRowChanged;

            public event MaterialAlternativeLeadSettingsRowChangeEventHandler MaterialAlternativeLeadSettingsRowDeleting;

            public event MaterialAlternativeLeadSettingsRowChangeEventHandler MaterialAlternativeLeadSettingsRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsDataTable()
            {
                TableName = "MaterialAlternativeLeadSettings";
                BeginInit();
                method_1();
                EndInit();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal MaterialAlternativeLeadSettingsDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MaterialAlternativeLeadSettingsDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void AddMaterialAlternativeLeadSettingsRow(MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0)
            {
                Rows.Add(materialAlternativeLeadSettingsRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow AddMaterialAlternativeLeadSettingsRow(MaterialThicknessRow materialThicknessRow_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
            {
                MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = (MaterialAlternativeLeadSettingsRow)NewRow();
                object[] array = new object[19]
                {
                    null, null, bool_0, double_0, double_1, double_2, double_3, double_4, double_5, double_6,
                    double_7, double_8, double_9, double_10, double_11, double_12, double_13, double_14, double_15
                };
                if (materialThicknessRow_0 != null)
                {
                    array[1] = materialThicknessRow_0[0];
                }
                materialAlternativeLeadSettingsRow.ItemArray = array;
                Rows.Add(materialAlternativeLeadSettingsRow);
                return materialAlternativeLeadSettingsRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow FindByMaterialAlternativeLeadSettingsId(long long_0)
            {
                return (MaterialAlternativeLeadSettingsRow)Rows.Find(new object[1] { long_0 });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public override DataTable Clone()
            {
                MaterialAlternativeLeadSettingsDataTable materialAlternativeLeadSettingsDataTable = (MaterialAlternativeLeadSettingsDataTable)base.Clone();
                materialAlternativeLeadSettingsDataTable.method_0();
                return materialAlternativeLeadSettingsDataTable;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialAlternativeLeadSettingsDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal void method_0()
            {
                columnMaterialAlternativeLeadSettingsId = Columns["MaterialAlternativeLeadSettingsId"];
                columnMaterialThicknessId = Columns["MaterialThicknessId"];
                columnIsCalculatedUsingFormulas = Columns["IsCalculatedUsingFormulas"];
                columnOuterLeadInLineAngle = Columns["OuterLeadInLineAngle"];
                columnOuterLeadInLineLength = Columns["OuterLeadInLineLength"];
                columnOuterLeadInArcRadius = Columns["OuterLeadInArcRadius"];
                columnOuterLeadInArcLength = Columns["OuterLeadInArcLength"];
                columnOuterLeadOutLineAngle = Columns["OuterLeadOutLineAngle"];
                columnOuterLeadOutLineLength = Columns["OuterLeadOutLineLength"];
                columnOuterLeadOutArcRadius = Columns["OuterLeadOutArcRadius"];
                columnOuterLeadOutArcLength = Columns["OuterLeadOutArcLength"];
                columnInnerLeadInLineAngle = Columns["InnerLeadInLineAngle"];
                columnInnerLeadInLineLength = Columns["InnerLeadInLineLength"];
                columnInnerLeadInArcRadius = Columns["InnerLeadInArcRadius"];
                columnInnerLeadInArcLength = Columns["InnerLeadInArcLength"];
                columnInnerLeadOutLineAngle = Columns["InnerLeadOutLineAngle"];
                columnInnerLeadOutLineLength = Columns["InnerLeadOutLineLength"];
                columnInnerLeadOutArcRadius = Columns["InnerLeadOutArcRadius"];
                columnInnerLeadOutArcLength = Columns["InnerLeadOutArcLength"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMaterialAlternativeLeadSettingsId = new DataColumn("MaterialAlternativeLeadSettingsId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialAlternativeLeadSettingsId);
                columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                columnIsCalculatedUsingFormulas = new DataColumn("IsCalculatedUsingFormulas", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsCalculatedUsingFormulas);
                columnOuterLeadInLineAngle = new DataColumn("OuterLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineAngle);
                columnOuterLeadInLineLength = new DataColumn("OuterLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineLength);
                columnOuterLeadInArcRadius = new DataColumn("OuterLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcRadius);
                columnOuterLeadInArcLength = new DataColumn("OuterLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcLength);
                columnOuterLeadOutLineAngle = new DataColumn("OuterLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineAngle);
                columnOuterLeadOutLineLength = new DataColumn("OuterLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineLength);
                columnOuterLeadOutArcRadius = new DataColumn("OuterLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcRadius);
                columnOuterLeadOutArcLength = new DataColumn("OuterLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcLength);
                columnInnerLeadInLineAngle = new DataColumn("InnerLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineAngle);
                columnInnerLeadInLineLength = new DataColumn("InnerLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineLength);
                columnInnerLeadInArcRadius = new DataColumn("InnerLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcRadius);
                columnInnerLeadInArcLength = new DataColumn("InnerLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcLength);
                columnInnerLeadOutLineAngle = new DataColumn("InnerLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineAngle);
                columnInnerLeadOutLineLength = new DataColumn("InnerLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineLength);
                columnInnerLeadOutArcRadius = new DataColumn("InnerLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcRadius);
                columnInnerLeadOutArcLength = new DataColumn("InnerLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcLength);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialAlternativeLeadSettingsId }, isPrimaryKey: true));
                columnMaterialAlternativeLeadSettingsId.AutoIncrement = true;
                columnMaterialAlternativeLeadSettingsId.AutoIncrementSeed = -1L;
                columnMaterialAlternativeLeadSettingsId.AutoIncrementStep = -1L;
                columnMaterialAlternativeLeadSettingsId.AllowDBNull = false;
                columnMaterialAlternativeLeadSettingsId.Unique = true;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow NewMaterialAlternativeLeadSettingsRow()
            {
                return (MaterialAlternativeLeadSettingsRow)NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialAlternativeLeadSettingsRow(builder);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialAlternativeLeadSettingsRow);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MaterialAlternativeLeadSettingsRowChanged != null)
                {
                    MaterialAlternativeLeadSettingsRowChanged(this, new MaterialAlternativeLeadSettingsRowChangeEvent((MaterialAlternativeLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MaterialAlternativeLeadSettingsRowChanging != null)
                {
                    MaterialAlternativeLeadSettingsRowChanging(this, new MaterialAlternativeLeadSettingsRowChangeEvent((MaterialAlternativeLeadSettingsRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MaterialAlternativeLeadSettingsRowDeleted != null)
                {
                    MaterialAlternativeLeadSettingsRowDeleted(this, new MaterialAlternativeLeadSettingsRowChangeEvent((MaterialAlternativeLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MaterialAlternativeLeadSettingsRowDeleting != null)
                {
                    MaterialAlternativeLeadSettingsRowDeleting(this, new MaterialAlternativeLeadSettingsRowChangeEvent((MaterialAlternativeLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void RemoveMaterialAlternativeLeadSettingsRow(MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0)
            {
                Rows.Remove(materialAlternativeLeadSettingsRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MaterialAlternativeLeadSettingsDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialLeadSettingsDataTable : TypedTableBase<MaterialLeadSettingsRow>
        {
            private DataColumn columnMaterialLeadSettingsId;

            private DataColumn columnMaterialThicknessId;

            private DataColumn columnIsCalculatedUsingFormulas;

            private DataColumn columnOuterLeadInLineAngle;

            private DataColumn columnOuterLeadInLineLength;

            private DataColumn columnOuterLeadInArcRadius;

            private DataColumn columnOuterLeadInArcLength;

            private DataColumn columnOuterLeadOutLineAngle;

            private DataColumn columnOuterLeadOutLineLength;

            private DataColumn columnOuterLeadOutArcRadius;

            private DataColumn columnOuterLeadOutArcLength;

            private DataColumn columnInnerLeadInLineAngle;

            private DataColumn columnInnerLeadInLineLength;

            private DataColumn columnInnerLeadInArcRadius;

            private DataColumn columnInnerLeadInArcLength;

            private DataColumn columnInnerLeadOutLineAngle;

            private DataColumn columnInnerLeadOutLineLength;

            private DataColumn columnInnerLeadOutArcRadius;

            private DataColumn columnInnerLeadOutArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialLeadSettingsIdColumn => columnMaterialLeadSettingsId;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialThicknessIdColumn => columnMaterialThicknessId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsCalculatedUsingFormulasColumn => columnIsCalculatedUsingFormulas;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInLineAngleColumn => columnOuterLeadInLineAngle;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInLineLengthColumn => columnOuterLeadInLineLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcRadiusColumn => columnOuterLeadInArcRadius;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInArcLengthColumn => columnOuterLeadInArcLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutLineAngleColumn => columnOuterLeadOutLineAngle;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutLineLengthColumn => columnOuterLeadOutLineLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutArcRadiusColumn => columnOuterLeadOutArcRadius;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcLengthColumn => columnOuterLeadOutArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineAngleColumn => columnInnerLeadInLineAngle;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInLineLengthColumn => columnInnerLeadInLineLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInArcRadiusColumn => columnInnerLeadInArcRadius;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInArcLengthColumn => columnInnerLeadInArcLength;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadOutLineAngleColumn => columnInnerLeadOutLineAngle;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutLineLengthColumn => columnInnerLeadOutLineLength;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcRadiusColumn => columnInnerLeadOutArcRadius;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcLengthColumn => columnInnerLeadOutArcLength;

            [DebuggerNonUserCode]
            [Browsable(false)]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsRow this[int int_0] => (MaterialLeadSettingsRow)Rows[int_0];

            public event MaterialLeadSettingsRowChangeEventHandler MaterialLeadSettingsRowChanging;

            public event MaterialLeadSettingsRowChangeEventHandler MaterialLeadSettingsRowChanged;

            public event MaterialLeadSettingsRowChangeEventHandler MaterialLeadSettingsRowDeleting;

            public event MaterialLeadSettingsRowChangeEventHandler MaterialLeadSettingsRowDeleted;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsDataTable()
            {
                TableName = "MaterialLeadSettings";
                BeginInit();
                method_1();
                EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialLeadSettingsDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MaterialLeadSettingsDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddMaterialLeadSettingsRow(MaterialLeadSettingsRow materialLeadSettingsRow_0)
            {
                Rows.Add(materialLeadSettingsRow_0);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow AddMaterialLeadSettingsRow(MaterialThicknessRow materialThicknessRow_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
            {
                MaterialLeadSettingsRow materialLeadSettingsRow = (MaterialLeadSettingsRow)NewRow();
                object[] array = new object[19]
                {
                    null, null, bool_0, double_0, double_1, double_2, double_3, double_4, double_5, double_6,
                    double_7, double_8, double_9, double_10, double_11, double_12, double_13, double_14, double_15
                };
                if (materialThicknessRow_0 != null)
                {
                    array[1] = materialThicknessRow_0[0];
                }
                materialLeadSettingsRow.ItemArray = array;
                Rows.Add(materialLeadSettingsRow);
                return materialLeadSettingsRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsRow FindByMaterialLeadSettingsId(long long_0)
            {
                return (MaterialLeadSettingsRow)Rows.Find(new object[1] { long_0 });
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public override DataTable Clone()
            {
                MaterialLeadSettingsDataTable materialLeadSettingsDataTable = (MaterialLeadSettingsDataTable)base.Clone();
                materialLeadSettingsDataTable.method_0();
                return materialLeadSettingsDataTable;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MaterialLeadSettingsDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal void method_0()
            {
                columnMaterialLeadSettingsId = Columns["MaterialLeadSettingsId"];
                columnMaterialThicknessId = Columns["MaterialThicknessId"];
                columnIsCalculatedUsingFormulas = Columns["IsCalculatedUsingFormulas"];
                columnOuterLeadInLineAngle = Columns["OuterLeadInLineAngle"];
                columnOuterLeadInLineLength = Columns["OuterLeadInLineLength"];
                columnOuterLeadInArcRadius = Columns["OuterLeadInArcRadius"];
                columnOuterLeadInArcLength = Columns["OuterLeadInArcLength"];
                columnOuterLeadOutLineAngle = Columns["OuterLeadOutLineAngle"];
                columnOuterLeadOutLineLength = Columns["OuterLeadOutLineLength"];
                columnOuterLeadOutArcRadius = Columns["OuterLeadOutArcRadius"];
                columnOuterLeadOutArcLength = Columns["OuterLeadOutArcLength"];
                columnInnerLeadInLineAngle = Columns["InnerLeadInLineAngle"];
                columnInnerLeadInLineLength = Columns["InnerLeadInLineLength"];
                columnInnerLeadInArcRadius = Columns["InnerLeadInArcRadius"];
                columnInnerLeadInArcLength = Columns["InnerLeadInArcLength"];
                columnInnerLeadOutLineAngle = Columns["InnerLeadOutLineAngle"];
                columnInnerLeadOutLineLength = Columns["InnerLeadOutLineLength"];
                columnInnerLeadOutArcRadius = Columns["InnerLeadOutArcRadius"];
                columnInnerLeadOutArcLength = Columns["InnerLeadOutArcLength"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMaterialLeadSettingsId = new DataColumn("MaterialLeadSettingsId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialLeadSettingsId);
                columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                columnIsCalculatedUsingFormulas = new DataColumn("IsCalculatedUsingFormulas", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsCalculatedUsingFormulas);
                columnOuterLeadInLineAngle = new DataColumn("OuterLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineAngle);
                columnOuterLeadInLineLength = new DataColumn("OuterLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineLength);
                columnOuterLeadInArcRadius = new DataColumn("OuterLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcRadius);
                columnOuterLeadInArcLength = new DataColumn("OuterLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcLength);
                columnOuterLeadOutLineAngle = new DataColumn("OuterLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineAngle);
                columnOuterLeadOutLineLength = new DataColumn("OuterLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineLength);
                columnOuterLeadOutArcRadius = new DataColumn("OuterLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcRadius);
                columnOuterLeadOutArcLength = new DataColumn("OuterLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcLength);
                columnInnerLeadInLineAngle = new DataColumn("InnerLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineAngle);
                columnInnerLeadInLineLength = new DataColumn("InnerLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineLength);
                columnInnerLeadInArcRadius = new DataColumn("InnerLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcRadius);
                columnInnerLeadInArcLength = new DataColumn("InnerLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcLength);
                columnInnerLeadOutLineAngle = new DataColumn("InnerLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineAngle);
                columnInnerLeadOutLineLength = new DataColumn("InnerLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineLength);
                columnInnerLeadOutArcRadius = new DataColumn("InnerLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcRadius);
                columnInnerLeadOutArcLength = new DataColumn("InnerLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcLength);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialLeadSettingsId }, isPrimaryKey: true));
                columnMaterialLeadSettingsId.AutoIncrement = true;
                columnMaterialLeadSettingsId.AutoIncrementSeed = -1L;
                columnMaterialLeadSettingsId.AutoIncrementStep = -1L;
                columnMaterialLeadSettingsId.AllowDBNull = false;
                columnMaterialLeadSettingsId.Unique = true;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow NewMaterialLeadSettingsRow()
            {
                return (MaterialLeadSettingsRow)NewRow();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialLeadSettingsRow(builder);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialLeadSettingsRow);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MaterialLeadSettingsRowChanged != null)
                {
                    MaterialLeadSettingsRowChanged(this, new MaterialLeadSettingsRowChangeEvent((MaterialLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MaterialLeadSettingsRowChanging != null)
                {
                    MaterialLeadSettingsRowChanging(this, new MaterialLeadSettingsRowChangeEvent((MaterialLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MaterialLeadSettingsRowDeleted != null)
                {
                    MaterialLeadSettingsRowDeleted(this, new MaterialLeadSettingsRowChangeEvent((MaterialLeadSettingsRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MaterialLeadSettingsRowDeleting != null)
                {
                    MaterialLeadSettingsRowDeleting(this, new MaterialLeadSettingsRowChangeEvent((MaterialLeadSettingsRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void RemoveMaterialLeadSettingsRow(MaterialLeadSettingsRow materialLeadSettingsRow_0)
            {
                Rows.Remove(materialLeadSettingsRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MaterialLeadSettingsDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialMasterDataTable : TypedTableBase<MaterialMasterRow>
        {
            private DataColumn columnMaterialId;

            private DataColumn columnMaterialName;

            private DataColumn columnMaterialDensity;

            private DataColumn columnMachineId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialIdColumn => columnMaterialId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialNameColumn => columnMaterialName;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialDensityColumn => columnMaterialDensity;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MachineIdColumn => columnMachineId;

            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialMasterRow this[int int_0] => (MaterialMasterRow)Rows[int_0];

            public event MaterialMasterRowChangeEventHandler MaterialMasterRowChanging;

            public event MaterialMasterRowChangeEventHandler MaterialMasterRowChanged;

            public event MaterialMasterRowChangeEventHandler MaterialMasterRowDeleting;

            public event MaterialMasterRowChangeEventHandler MaterialMasterRowDeleted;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialMasterDataTable()
            {
                TableName = "MaterialMaster";
                BeginInit();
                method_1();
                EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialMasterDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MaterialMasterDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void AddMaterialMasterRow(MaterialMasterRow materialMasterRow_0)
            {
                Rows.Add(materialMasterRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow AddMaterialMasterRow(string string_0, double double_0, MachineMasterRow machineMasterRow_0)
            {
                MaterialMasterRow materialMasterRow = (MaterialMasterRow)NewRow();
                object[] array = new object[4] { null, string_0, double_0, null };
                if (machineMasterRow_0 != null)
                {
                    array[3] = machineMasterRow_0[0];
                }
                materialMasterRow.ItemArray = array;
                Rows.Add(materialMasterRow);
                return materialMasterRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow FindByMaterialId(long long_0)
            {
                return (MaterialMasterRow)Rows.Find(new object[1] { long_0 });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public override DataTable Clone()
            {
                MaterialMasterDataTable materialMasterDataTable = (MaterialMasterDataTable)base.Clone();
                materialMasterDataTable.method_0();
                return materialMasterDataTable;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialMasterDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal void method_0()
            {
                columnMaterialId = Columns["MaterialId"];
                columnMaterialName = Columns["MaterialName"];
                columnMaterialDensity = Columns["MaterialDensity"];
                columnMachineId = Columns["MachineId"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                columnMaterialName = new DataColumn("MaterialName", typeof(string), null, MappingType.Element);
                Columns.Add(columnMaterialName);
                columnMaterialDensity = new DataColumn("MaterialDensity", typeof(double), null, MappingType.Element);
                Columns.Add(columnMaterialDensity);
                columnMachineId = new DataColumn("MachineId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMachineId);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialId }, isPrimaryKey: true));
                columnMaterialId.AutoIncrement = true;
                columnMaterialId.AutoIncrementSeed = -1L;
                columnMaterialId.AutoIncrementStep = -1L;
                columnMaterialId.AllowDBNull = false;
                columnMaterialId.Unique = true;
                columnMaterialName.MaxLength = 255;
                columnMaterialDensity.AllowDBNull = false;
                columnMachineId.AllowDBNull = false;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialMasterRow NewMaterialMasterRow()
            {
                return (MaterialMasterRow)NewRow();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialMasterRow(builder);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialMasterRow);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MaterialMasterRowChanged != null)
                {
                    MaterialMasterRowChanged(this, new MaterialMasterRowChangeEvent((MaterialMasterRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MaterialMasterRowChanging != null)
                {
                    MaterialMasterRowChanging(this, new MaterialMasterRowChangeEvent((MaterialMasterRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MaterialMasterRowDeleted != null)
                {
                    MaterialMasterRowDeleted(this, new MaterialMasterRowChangeEvent((MaterialMasterRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MaterialMasterRowDeleting != null)
                {
                    MaterialMasterRowDeleting(this, new MaterialMasterRowChangeEvent((MaterialMasterRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void RemoveMaterialMasterRow(MaterialMasterRow materialMasterRow_0)
            {
                Rows.Remove(materialMasterRow_0);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MaterialMasterDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        [Serializable]
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialThicknessDataTable : TypedTableBase<MaterialThicknessRow>
        {
            private DataColumn columnMaterialThicknessId;

            private DataColumn columnMaterialId;

            private DataColumn columnMaterialTypeId;

            private DataColumn columnThickness;

            private DataColumn columnOffset;

            private DataColumn columnCuttingSpeed;

            private DataColumn columnGasFlow;

            private DataColumn columnArcVoltage;

            private DataColumn columnPeircingTime;

            private DataColumn columnOxygen;

            private DataColumn columnPropane;

            private DataColumn columnTorchPiercingHeight;

            private DataColumn columnTorchCuttingHeight;

            private DataColumn columnMicrojointThickness;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialThicknessIdColumn => columnMaterialThicknessId;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialIdColumn => columnMaterialId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialTypeIdColumn => columnMaterialTypeId;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn ThicknessColumn => columnThickness;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OffsetColumn => columnOffset;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn CuttingSpeedColumn => columnCuttingSpeed;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn GasFlowColumn => columnGasFlow;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn ArcVoltageColumn => columnArcVoltage;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn PeircingTimeColumn => columnPeircingTime;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OxygenColumn => columnOxygen;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn PropaneColumn => columnPropane;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn TorchPiercingHeightColumn => columnTorchPiercingHeight;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn TorchCuttingHeightColumn => columnTorchCuttingHeight;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MicrojointThicknessColumn => columnMicrojointThickness;

            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessRow this[int int_0] => (MaterialThicknessRow)Rows[int_0];

            public event MaterialThicknessRowChangeEventHandler MaterialThicknessRowChanging;

            public event MaterialThicknessRowChangeEventHandler MaterialThicknessRowChanged;

            public event MaterialThicknessRowChangeEventHandler MaterialThicknessRowDeleting;

            public event MaterialThicknessRowChangeEventHandler MaterialThicknessRowDeleted;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessDataTable()
            {
                TableName = "MaterialThickness";
                BeginInit();
                method_1();
                EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialThicknessDataTable(DataTable dataTable_0)
            {
                TableName = dataTable_0.TableName;
                if (dataTable_0.CaseSensitive != dataTable_0.DataSet.CaseSensitive)
                {
                    CaseSensitive = dataTable_0.CaseSensitive;
                }
                if (dataTable_0.Locale.ToString() != dataTable_0.DataSet.Locale.ToString())
                {
                    Locale = dataTable_0.Locale;
                }
                if (dataTable_0.Namespace != dataTable_0.DataSet.Namespace)
                {
                    Namespace = dataTable_0.Namespace;
                }
                Prefix = dataTable_0.Prefix;
                MinimumCapacity = dataTable_0.MinimumCapacity;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
#if NET8_0_OR_GREATER
            [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
            protected MaterialThicknessDataTable(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
                : base(serializationInfo_0, streamingContext_0)
            {
                method_0();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddMaterialThicknessRow(MaterialThicknessRow materialThicknessRow_0)
            {
                Rows.Add(materialThicknessRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow AddMaterialThicknessRow(MaterialMasterRow materialMasterRow_0, long long_0, double double_0, double double_1, long long_1, double double_2, long long_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
            {
                MaterialThicknessRow materialThicknessRow = (MaterialThicknessRow)NewRow();
                object[] array = new object[14]
                {
                    null, null, long_0, double_0, double_1, long_1, double_2, long_2, double_3, double_4,
                    double_5, double_6, double_7, double_8
                };
                if (materialMasterRow_0 != null)
                {
                    array[1] = materialMasterRow_0[0];
                }
                materialThicknessRow.ItemArray = array;
                Rows.Add(materialThicknessRow);
                return materialThicknessRow;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow FindByMaterialThicknessId(long long_0)
            {
                return (MaterialThicknessRow)Rows.Find(new object[1] { long_0 });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public override DataTable Clone()
            {
                MaterialThicknessDataTable materialThicknessDataTable = (MaterialThicknessDataTable)base.Clone();
                materialThicknessDataTable.method_0();
                return materialThicknessDataTable;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialThicknessDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal void method_0()
            {
                columnMaterialThicknessId = Columns["MaterialThicknessId"];
                columnMaterialId = Columns["MaterialId"];
                columnMaterialTypeId = Columns["MaterialTypeId"];
                columnThickness = Columns["Thickness"];
                columnOffset = Columns["Offset"];
                columnCuttingSpeed = Columns["CuttingSpeed"];
                columnGasFlow = Columns["GasFlow"];
                columnArcVoltage = Columns["ArcVoltage"];
                columnPeircingTime = Columns["PeircingTime"];
                columnOxygen = Columns["Oxygen"];
                columnPropane = Columns["Propane"];
                columnTorchPiercingHeight = Columns["TorchPiercingHeight"];
                columnTorchCuttingHeight = Columns["TorchCuttingHeight"];
                columnMicrojointThickness = Columns["MicrojointThickness"];
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                columnMaterialTypeId = new DataColumn("MaterialTypeId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialTypeId);
                columnThickness = new DataColumn("Thickness", typeof(double), null, MappingType.Element);
                Columns.Add(columnThickness);
                columnOffset = new DataColumn("Offset", typeof(double), null, MappingType.Element);
                Columns.Add(columnOffset);
                columnCuttingSpeed = new DataColumn("CuttingSpeed", typeof(long), null, MappingType.Element);
                Columns.Add(columnCuttingSpeed);
                columnGasFlow = new DataColumn("GasFlow", typeof(double), null, MappingType.Element);
                Columns.Add(columnGasFlow);
                columnArcVoltage = new DataColumn("ArcVoltage", typeof(long), null, MappingType.Element);
                Columns.Add(columnArcVoltage);
                columnPeircingTime = new DataColumn("PeircingTime", typeof(double), null, MappingType.Element);
                Columns.Add(columnPeircingTime);
                columnOxygen = new DataColumn("Oxygen", typeof(double), null, MappingType.Element);
                Columns.Add(columnOxygen);
                columnPropane = new DataColumn("Propane", typeof(double), null, MappingType.Element);
                Columns.Add(columnPropane);
                columnTorchPiercingHeight = new DataColumn("TorchPiercingHeight", typeof(double), null, MappingType.Element);
                Columns.Add(columnTorchPiercingHeight);
                columnTorchCuttingHeight = new DataColumn("TorchCuttingHeight", typeof(double), null, MappingType.Element);
                Columns.Add(columnTorchCuttingHeight);
                columnMicrojointThickness = new DataColumn("MicrojointThickness", typeof(double), null, MappingType.Element);
                Columns.Add(columnMicrojointThickness);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialThicknessId }, isPrimaryKey: true));
                columnMaterialThicknessId.AutoIncrement = true;
                columnMaterialThicknessId.AutoIncrementSeed = -1L;
                columnMaterialThicknessId.AutoIncrementStep = -1L;
                columnMaterialThicknessId.AllowDBNull = false;
                columnMaterialThicknessId.Unique = true;
                columnCuttingSpeed.AllowDBNull = false;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow NewMaterialThicknessRow()
            {
                return (MaterialThicknessRow)NewRow();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialThicknessRow(builder);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialThicknessRow);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (MaterialThicknessRowChanged != null)
                {
                    MaterialThicknessRowChanged(this, new MaterialThicknessRowChangeEvent((MaterialThicknessRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (MaterialThicknessRowChanging != null)
                {
                    MaterialThicknessRowChanging(this, new MaterialThicknessRowChangeEvent((MaterialThicknessRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (MaterialThicknessRowDeleted != null)
                {
                    MaterialThicknessRowDeleted(this, new MaterialThicknessRowChangeEvent((MaterialThicknessRow)e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (MaterialThicknessRowDeleting != null)
                {
                    MaterialThicknessRowDeleting(this, new MaterialThicknessRowChangeEvent((MaterialThicknessRow)e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void RemoveMaterialThicknessRow(MaterialThicknessRow materialThicknessRow_0)
            {
                Rows.Remove(materialThicknessRow_0);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet_0)
            {
                XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
                XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
                MaterialDataSet materialDataSet = new MaterialDataSet();
                XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
                xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
                xmlSchemaAny.MinOccurs = 0m;
                xmlSchemaAny.MaxOccurs = decimal.MaxValue;
                xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny);
                XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
                xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                xmlSchemaAny2.MinOccurs = 1m;
                xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(xmlSchemaAny2);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
                xmlSchemaAttribute2.Name = "tableTypeName";
                xmlSchemaAttribute2.FixedValue = "MaterialThicknessDataTable";
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream memoryStream2 = new MemoryStream();
                    try
                    {
                        XmlSchema xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema.Write(memoryStream2);
                            if (memoryStream.Length == memoryStream2.Length)
                            {
                                memoryStream.Position = 0L;
                                memoryStream2.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                                {
                                }
                                if (memoryStream.Position == memoryStream.Length)
                                {
                                    return xmlSchemaComplexType;
                                }
                            }
                        }
                    }
                    finally
                    {
                        memoryStream?.Close();
                        memoryStream2?.Close();
                    }
                }
                xmlSchemaSet_0.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        public class MachineMasterRow : DataRow
        {
            private readonly MachineMasterDataTable machineMasterDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MachineId
            {
                get
                {
                    return (long)base[machineMasterDataTable_0.MachineIdColumn];
                }
                set
                {
                    base[machineMasterDataTable_0.MachineIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string MachineType
            {
                get
                {
                    try
                    {
                        return (string)base[machineMasterDataTable_0.MachineTypeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MachineType' in table 'MachineMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[machineMasterDataTable_0.MachineTypeColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsEnable
            {
                get
                {
                    try
                    {
                        return (bool)base[machineMasterDataTable_0.IsEnableColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsEnable' in table 'MachineMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[machineMasterDataTable_0.IsEnableColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MachineMasterRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                machineMasterDataTable_0 = (MachineMasterDataTable)Table;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMachineTypeNull()
            {
                return IsNull(machineMasterDataTable_0.MachineTypeColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetMachineTypeNull()
            {
                base[machineMasterDataTable_0.MachineTypeColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsIsEnableNull()
            {
                return IsNull(machineMasterDataTable_0.IsEnableColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetIsEnableNull()
            {
                base[machineMasterDataTable_0.IsEnableColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow[] GetMaterialMasterRows()
            {
                if (Table.ChildRelations["FK_MaterialMaster_0_0"] == null)
                {
                    return new MaterialMasterRow[0];
                }
                return (MaterialMasterRow[])GetChildRows(Table.ChildRelations["FK_MaterialMaster_0_0"]);
            }
        }

        public class MaterialTypeRow : DataRow
        {
            private readonly MaterialTypeDataTable materialTypeDataTable_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialTypeId
            {
                get
                {
                    return (long)base[materialTypeDataTable_0.MaterialTypeIdColumn];
                }
                set
                {
                    base[materialTypeDataTable_0.MaterialTypeIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialId
            {
                get
                {
                    try
                    {
                        return (long)base[materialTypeDataTable_0.MaterialIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialId' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable_0.MaterialIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public string MaterialTypeName
            {
                get
                {
                    try
                    {
                        return (string)base[materialTypeDataTable_0.MaterialTypeNameColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialTypeName' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable_0.MaterialTypeNameColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public string CuttingType
            {
                get
                {
                    try
                    {
                        return (string)base[materialTypeDataTable_0.CuttingTypeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'CuttingType' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable_0.CuttingTypeColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow MaterialMasterRow
            {
                get
                {
                    return (MaterialMasterRow)GetParentRow(Table.ParentRelations["FK_MaterialType_0_0"]);
                }
                set
                {
                    SetParentRow(value, Table.ParentRelations["FK_MaterialType_0_0"]);
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialTypeRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                materialTypeDataTable_0 = (MaterialTypeDataTable)Table;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialTypeDataTable_0.MaterialIdColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetMaterialIdNull()
            {
                base[materialTypeDataTable_0.MaterialIdColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMaterialTypeNameNull()
            {
                return IsNull(materialTypeDataTable_0.MaterialTypeNameColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetMaterialTypeNameNull()
            {
                base[materialTypeDataTable_0.MaterialTypeNameColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsCuttingTypeNull()
            {
                return IsNull(materialTypeDataTable_0.CuttingTypeColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCuttingTypeNull()
            {
                base[materialTypeDataTable_0.CuttingTypeColumn] = Convert.DBNull;
            }
        }

        public class MaterialAlternativeLeadSettingsRow : DataRow
        {
            private readonly MaterialAlternativeLeadSettingsDataTable materialAlternativeLeadSettingsDataTable_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialAlternativeLeadSettingsId
            {
                get
                {
                    return (long)base[materialAlternativeLeadSettingsDataTable_0.MaterialAlternativeLeadSettingsIdColumn];
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.MaterialAlternativeLeadSettingsIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialThicknessId
            {
                get
                {
                    try
                    {
                        return (long)base[materialAlternativeLeadSettingsDataTable_0.MaterialThicknessIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialThicknessId' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.MaterialThicknessIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCalculatedUsingFormulas
            {
                get
                {
                    try
                    {
                        return (bool)base[materialAlternativeLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsCalculatedUsingFormulas' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadInLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineAngleColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadInLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadInArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadInArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadOutLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadOutLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadOutArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadOutArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadInLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineAngleColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadInLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadInArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadInArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadOutLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadOutLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadOutArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadOutArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow MaterialThicknessRow
            {
                get
                {
                    return (MaterialThicknessRow)GetParentRow(Table.ParentRelations["FK_MaterialAlternativeLeadSettings_0_0"]);
                }
                set
                {
                    SetParentRow(value, Table.ParentRelations["FK_MaterialAlternativeLeadSettings_0_0"]);
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialAlternativeLeadSettingsRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                materialAlternativeLeadSettingsDataTable_0 = (MaterialAlternativeLeadSettingsDataTable)Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.MaterialThicknessIdColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetMaterialThicknessIdNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.MaterialThicknessIdColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsIsCalculatedUsingFormulasNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetIsCalculatedUsingFormulasNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOuterLeadInLineAngleNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineAngleColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInLineAngleNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineAngleColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInLineLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInLineLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInArcRadiusNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInArcRadiusNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInArcLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInArcLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadInArcLengthColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOuterLeadOutLineAngleNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadOutLineAngleNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOuterLeadOutLineLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadOutLineLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutArcRadiusNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadOutArcRadiusNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutArcLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadOutArcLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadInLineAngleNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineAngleColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadInLineAngleNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineAngleColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadInLineLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadInLineLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadInArcRadiusNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadInArcRadiusNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadInArcLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadInArcLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadInArcLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutLineAngleNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadOutLineAngleNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutLineLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadOutLineLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutArcRadiusNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadOutArcRadiusNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadOutArcLengthNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadOutArcLengthNull()
            {
                base[materialAlternativeLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn] = Convert.DBNull;
            }
        }

        public class MaterialLeadSettingsRow : DataRow
        {
            private readonly MaterialLeadSettingsDataTable materialLeadSettingsDataTable_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialLeadSettingsId
            {
                get
                {
                    return (long)base[materialLeadSettingsDataTable_0.MaterialLeadSettingsIdColumn];
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.MaterialLeadSettingsIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialThicknessId
            {
                get
                {
                    try
                    {
                        return (long)base[materialLeadSettingsDataTable_0.MaterialThicknessIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialThicknessId' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.MaterialThicknessIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsCalculatedUsingFormulas
            {
                get
                {
                    try
                    {
                        return (bool)base[materialLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsCalculatedUsingFormulas' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadInLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadInLineAngleColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadInLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadInLineLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadInArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadInArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadInArcLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadOutLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double OuterLeadOutLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadOutArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double OuterLeadOutArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadInLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadInLineAngleColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadInLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadInLineLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadInArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadInArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadInArcLengthColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadOutLineAngle
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double InnerLeadOutLineLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadOutArcRadius
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double InnerLeadOutArcLength
            {
                get
                {
                    try
                    {
                        return (double)base[materialLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessRow MaterialThicknessRow
            {
                get
                {
                    return (MaterialThicknessRow)GetParentRow(Table.ParentRelations["FK_MaterialLeadSettings_0_0"]);
                }
                set
                {
                    SetParentRow(value, Table.ParentRelations["FK_MaterialLeadSettings_0_0"]);
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal MaterialLeadSettingsRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                materialLeadSettingsDataTable_0 = (MaterialLeadSettingsDataTable)Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.MaterialThicknessIdColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetMaterialThicknessIdNull()
            {
                base[materialLeadSettingsDataTable_0.MaterialThicknessIdColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsIsCalculatedUsingFormulasNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetIsCalculatedUsingFormulasNull()
            {
                base[materialLeadSettingsDataTable_0.IsCalculatedUsingFormulasColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInLineAngleNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadInLineAngleColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInLineAngleNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadInLineAngleColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInLineLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadInLineLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadInLineLengthNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadInLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadInArcRadiusNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadInArcRadiusNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadInArcRadiusColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOuterLeadInArcLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadInArcLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadInArcLengthNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadInArcLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutLineAngleNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadOutLineAngleNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadOutLineAngleColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutLineLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadOutLineLengthNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadOutLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutArcRadiusNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOuterLeadOutArcRadiusNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadOutArcRadiusColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOuterLeadOutArcLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOuterLeadOutArcLengthNull()
            {
                base[materialLeadSettingsDataTable_0.OuterLeadOutArcLengthColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadInLineAngleNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadInLineAngleColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadInLineAngleNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadInLineAngleColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadInLineLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadInLineLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadInLineLengthNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadInLineLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadInArcRadiusNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadInArcRadiusNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadInArcRadiusColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadInArcLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadInArcLengthColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetInnerLeadInArcLengthNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadInArcLengthColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutLineAngleNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadOutLineAngleNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadOutLineAngleColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutLineLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadOutLineLengthNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadOutLineLengthColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsInnerLeadOutArcRadiusNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadOutArcRadiusNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadOutArcRadiusColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsInnerLeadOutArcLengthNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetInnerLeadOutArcLengthNull()
            {
                base[materialLeadSettingsDataTable_0.InnerLeadOutArcLengthColumn] = Convert.DBNull;
            }
        }

        public class MaterialMasterRow : DataRow
        {
            private readonly MaterialMasterDataTable materialMasterDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialId
            {
                get
                {
                    return (long)base[materialMasterDataTable_0.MaterialIdColumn];
                }
                set
                {
                    base[materialMasterDataTable_0.MaterialIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public string MaterialName
            {
                get
                {
                    try
                    {
                        return (string)base[materialMasterDataTable_0.MaterialNameColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialName' in table 'MaterialMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialMasterDataTable_0.MaterialNameColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double MaterialDensity
            {
                get
                {
                    return (double)base[materialMasterDataTable_0.MaterialDensityColumn];
                }
                set
                {
                    base[materialMasterDataTable_0.MaterialDensityColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MachineId
            {
                get
                {
                    return (long)base[materialMasterDataTable_0.MachineIdColumn];
                }
                set
                {
                    base[materialMasterDataTable_0.MachineIdColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterRow MachineMasterRow
            {
                get
                {
                    return (MachineMasterRow)GetParentRow(Table.ParentRelations["FK_MaterialMaster_0_0"]);
                }
                set
                {
                    SetParentRow(value, Table.ParentRelations["FK_MaterialMaster_0_0"]);
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialMasterRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                materialMasterDataTable_0 = (MaterialMasterDataTable)Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialNameNull()
            {
                return IsNull(materialMasterDataTable_0.MaterialNameColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetMaterialNameNull()
            {
                base[materialMasterDataTable_0.MaterialNameColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow[] GetMaterialTypeRows()
            {
                if (Table.ChildRelations["FK_MaterialType_0_0"] == null)
                {
                    return new MaterialTypeRow[0];
                }
                return (MaterialTypeRow[])GetChildRows(Table.ChildRelations["FK_MaterialType_0_0"]);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessRow[] GetMaterialThicknessRows()
            {
                if (Table.ChildRelations["FK_MaterialThickness_0_0"] == null)
                {
                    return new MaterialThicknessRow[0];
                }
                return (MaterialThicknessRow[])GetChildRows(Table.ChildRelations["FK_MaterialThickness_0_0"]);
            }
        }

        public class MaterialThicknessRow : DataRow
        {
            private readonly MaterialThicknessDataTable materialThicknessDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialThicknessId
            {
                get
                {
                    return (long)base[materialThicknessDataTable_0.MaterialThicknessIdColumn];
                }
                set
                {
                    base[materialThicknessDataTable_0.MaterialThicknessIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialId
            {
                get
                {
                    try
                    {
                        return (long)base[materialThicknessDataTable_0.MaterialIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialId' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.MaterialIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialTypeId
            {
                get
                {
                    try
                    {
                        return (long)base[materialThicknessDataTable_0.MaterialTypeIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialTypeId' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.MaterialTypeIdColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Thickness
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.ThicknessColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Thickness' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.ThicknessColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Offset
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.OffsetColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Offset' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.OffsetColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long CuttingSpeed
            {
                get
                {
                    return (long)base[materialThicknessDataTable_0.CuttingSpeedColumn];
                }
                set
                {
                    base[materialThicknessDataTable_0.CuttingSpeedColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double GasFlow
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.GasFlowColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'GasFlow' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.GasFlowColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long ArcVoltage
            {
                get
                {
                    try
                    {
                        return (long)base[materialThicknessDataTable_0.ArcVoltageColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'ArcVoltage' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.ArcVoltageColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double PeircingTime
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.PeircingTimeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'PeircingTime' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.PeircingTimeColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Oxygen
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.OxygenColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Oxygen' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.OxygenColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Propane
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.PropaneColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Propane' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.PropaneColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double TorchPiercingHeight
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.TorchPiercingHeightColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'TorchPiercingHeight' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.TorchPiercingHeightColumn] = value;
                }
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double TorchCuttingHeight
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.TorchCuttingHeightColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'TorchCuttingHeight' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.TorchCuttingHeightColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public double MicrojointThickness
            {
                get
                {
                    try
                    {
                        return (double)base[materialThicknessDataTable_0.MicrojointThicknessColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MicrojointThickness' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable_0.MicrojointThicknessColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow MaterialMasterRow
            {
                get
                {
                    return (MaterialMasterRow)GetParentRow(Table.ParentRelations["FK_MaterialThickness_0_0"]);
                }
                set
                {
                    SetParentRow(value, Table.ParentRelations["FK_MaterialThickness_0_0"]);
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MaterialThicknessRow(DataRowBuilder dataRowBuilder_0)
                : base(dataRowBuilder_0)
            {
                materialThicknessDataTable_0 = (MaterialThicknessDataTable)Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialThicknessDataTable_0.MaterialIdColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetMaterialIdNull()
            {
                base[materialThicknessDataTable_0.MaterialIdColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialTypeIdNull()
            {
                return IsNull(materialThicknessDataTable_0.MaterialTypeIdColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetMaterialTypeIdNull()
            {
                base[materialThicknessDataTable_0.MaterialTypeIdColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsThicknessNull()
            {
                return IsNull(materialThicknessDataTable_0.ThicknessColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetThicknessNull()
            {
                base[materialThicknessDataTable_0.ThicknessColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsOffsetNull()
            {
                return IsNull(materialThicknessDataTable_0.OffsetColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetOffsetNull()
            {
                base[materialThicknessDataTable_0.OffsetColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsGasFlowNull()
            {
                return IsNull(materialThicknessDataTable_0.GasFlowColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetGasFlowNull()
            {
                base[materialThicknessDataTable_0.GasFlowColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsArcVoltageNull()
            {
                return IsNull(materialThicknessDataTable_0.ArcVoltageColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetArcVoltageNull()
            {
                base[materialThicknessDataTable_0.ArcVoltageColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsPeircingTimeNull()
            {
                return IsNull(materialThicknessDataTable_0.PeircingTimeColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetPeircingTimeNull()
            {
                base[materialThicknessDataTable_0.PeircingTimeColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOxygenNull()
            {
                return IsNull(materialThicknessDataTable_0.OxygenColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetOxygenNull()
            {
                base[materialThicknessDataTable_0.OxygenColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsPropaneNull()
            {
                return IsNull(materialThicknessDataTable_0.PropaneColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetPropaneNull()
            {
                base[materialThicknessDataTable_0.PropaneColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsTorchPiercingHeightNull()
            {
                return IsNull(materialThicknessDataTable_0.TorchPiercingHeightColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCuttingSpeedNull()
            {
                return IsNull(materialThicknessDataTable_0.CuttingSpeedColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTorchPiercingHeightNull()
            {
                base[materialThicknessDataTable_0.TorchPiercingHeightColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsTorchCuttingHeightNull()
            {
                return IsNull(materialThicknessDataTable_0.TorchCuttingHeightColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void SetTorchCuttingHeightNull()
            {
                base[materialThicknessDataTable_0.TorchCuttingHeightColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMicrojointThicknessNull()
            {
                return IsNull(materialThicknessDataTable_0.MicrojointThicknessColumn);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetMicrojointThicknessNull()
            {
                base[materialThicknessDataTable_0.MicrojointThicknessColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow[] GetMaterialAlternativeLeadSettingsRows()
            {
                if (Table.ChildRelations["FK_MaterialAlternativeLeadSettings_0_0"] == null)
                {
                    return new MaterialAlternativeLeadSettingsRow[0];
                }
                return (MaterialAlternativeLeadSettingsRow[])GetChildRows(Table.ChildRelations["FK_MaterialAlternativeLeadSettings_0_0"]);
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow[] GetMaterialLeadSettingsRows()
            {
                if (Table.ChildRelations["FK_MaterialLeadSettings_0_0"] == null)
                {
                    return new MaterialLeadSettingsRow[0];
                }
                return (MaterialLeadSettingsRow[])GetChildRows(Table.ChildRelations["FK_MaterialLeadSettings_0_0"]);
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MachineMasterRowChangeEvent : EventArgs
        {
            private MachineMasterRow machineMasterRow_0;

            private DataRowAction dataRowAction_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRow Row => machineMasterRow_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action => dataRowAction_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRowChangeEvent(MachineMasterRow machineMasterRow_1, DataRowAction dataRowAction_1)
            {
                machineMasterRow_0 = machineMasterRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MaterialTypeRowChangeEvent : EventArgs
        {
            private MaterialTypeRow materialTypeRow_0;

            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow Row => materialTypeRow_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataRowAction Action => dataRowAction_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialTypeRowChangeEvent(MaterialTypeRow materialTypeRow_1, DataRowAction dataRowAction_1)
            {
                materialTypeRow_0 = materialTypeRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MaterialAlternativeLeadSettingsRowChangeEvent : EventArgs
        {
            private MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0;

            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow Row => materialAlternativeLeadSettingsRow_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action => dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRowChangeEvent(MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_1, DataRowAction dataRowAction_1)
            {
                materialAlternativeLeadSettingsRow_0 = materialAlternativeLeadSettingsRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MaterialLeadSettingsRowChangeEvent : EventArgs
        {
            private MaterialLeadSettingsRow materialLeadSettingsRow_0;

            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsRow Row => materialLeadSettingsRow_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action => dataRowAction_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRowChangeEvent(MaterialLeadSettingsRow materialLeadSettingsRow_1, DataRowAction dataRowAction_1)
            {
                materialLeadSettingsRow_0 = materialLeadSettingsRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MaterialMasterRowChangeEvent : EventArgs
        {
            private MaterialMasterRow materialMasterRow_0;

            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow Row => materialMasterRow_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataRowAction Action => dataRowAction_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialMasterRowChangeEvent(MaterialMasterRow materialMasterRow_1, DataRowAction dataRowAction_1)
            {
                materialMasterRow_0 = materialMasterRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class MaterialThicknessRowChangeEvent : EventArgs
        {
            private MaterialThicknessRow materialThicknessRow_0;

            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow Row => materialThicknessRow_0;

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action => dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRowChangeEvent(MaterialThicknessRow materialThicknessRow_1, DataRowAction dataRowAction_1)
            {
                materialThicknessRow_0 = materialThicknessRow_1;
                dataRowAction_0 = dataRowAction_1;
            }
        }

        private MachineMasterDataTable tableMachineMaster;

        private MaterialTypeDataTable tableMaterialType;

        private MaterialAlternativeLeadSettingsDataTable tableMaterialAlternativeLeadSettings;

        private MaterialLeadSettingsDataTable tableMaterialLeadSettings;

        private MaterialMasterDataTable tableMaterialMaster;

        private MaterialThicknessDataTable tableMaterialThickness;

        private DataRelation relationFK_MaterialType_0_0;

        private DataRelation relationFK_MaterialAlternativeLeadSettings_0_0;

        private DataRelation relationFK_MaterialLeadSettings_0_0;

        private DataRelation relationFK_MaterialMaster_0_0;

        private DataRelation relationFK_MaterialThickness_0_0;

        private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [Browsable(false)]
        public MachineMasterDataTable MachineMaster => tableMachineMaster;

        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialTypeDataTable MaterialType => tableMaterialType;

        [DebuggerNonUserCode]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialAlternativeLeadSettingsDataTable MaterialAlternativeLeadSettings => tableMaterialAlternativeLeadSettings;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [Browsable(false)]
        public MaterialLeadSettingsDataTable MaterialLeadSettings => tableMaterialLeadSettings;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [DebuggerNonUserCode]
        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialMasterDataTable MaterialMaster => tableMaterialMaster;

        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MaterialThicknessDataTable MaterialThickness => tableMaterialThickness;

        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(true)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public override SchemaSerializationMode SchemaSerializationMode
        {
            get
            {
                return _schemaSerializationMode;
            }
            set
            {
                _schemaSerializationMode = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataTableCollection Tables => base.Tables;

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataRelationCollection Relations => base.Relations;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        public MaterialDataSet()
        {
            BeginInit();
            method_2();
            CollectionChangeEventHandler value = method_9;
            base.Tables.CollectionChanged += value;
            base.Relations.CollectionChanged += value;
            EndInit();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
#if NET8_0_OR_GREATER
        [Obsolete("Formatter-based serialization is obsolete.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
        protected MaterialDataSet(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0)
            : base(serializationInfo_0, streamingContext_0, ConstructSchema: false)
        {
            if (IsBinarySerialized(serializationInfo_0, streamingContext_0))
            {
                method_1(bool_0: false);
                CollectionChangeEventHandler value = method_9;
                Tables.CollectionChanged += value;
                Relations.CollectionChanged += value;
                return;
            }
            string s = (string)serializationInfo_0.GetValue("XmlSchema", typeof(string));
            if (DetermineSchemaSerializationMode(serializationInfo_0, streamingContext_0) == SchemaSerializationMode.IncludeSchema)
            {
                DataSet dataSet = new DataSet();
                dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
                if (dataSet.Tables["MachineMaster"] != null)
                {
                    base.Tables.Add(new MachineMasterDataTable(dataSet.Tables["MachineMaster"]));
                }
                if (dataSet.Tables["MaterialType"] != null)
                {
                    base.Tables.Add(new MaterialTypeDataTable(dataSet.Tables["MaterialType"]));
                }
                if (dataSet.Tables["MaterialAlternativeLeadSettings"] != null)
                {
                    base.Tables.Add(new MaterialAlternativeLeadSettingsDataTable(dataSet.Tables["MaterialAlternativeLeadSettings"]));
                }
                if (dataSet.Tables["MaterialLeadSettings"] != null)
                {
                    base.Tables.Add(new MaterialLeadSettingsDataTable(dataSet.Tables["MaterialLeadSettings"]));
                }
                if (dataSet.Tables["MaterialMaster"] != null)
                {
                    base.Tables.Add(new MaterialMasterDataTable(dataSet.Tables["MaterialMaster"]));
                }
                if (dataSet.Tables["MaterialThickness"] != null)
                {
                    base.Tables.Add(new MaterialThicknessDataTable(dataSet.Tables["MaterialThickness"]));
                }
                DataSetName = dataSet.DataSetName;
                Prefix = dataSet.Prefix;
                Namespace = dataSet.Namespace;
                Locale = dataSet.Locale;
                CaseSensitive = dataSet.CaseSensitive;
                EnforceConstraints = dataSet.EnforceConstraints;
                Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
                method_0();
            }
            else
            {
                ReadXmlSchema(new XmlTextReader(new StringReader(s)));
            }
            GetSerializationData(serializationInfo_0, streamingContext_0);
            CollectionChangeEventHandler value2 = method_9;
            base.Tables.CollectionChanged += value2;
            Relations.CollectionChanged += value2;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override void InitializeDerivedDataSet()
        {
            BeginInit();
            method_2();
            EndInit();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        public override DataSet Clone()
        {
            MaterialDataSet materialDataSet = (MaterialDataSet)base.Clone();
            materialDataSet.method_0();
            materialDataSet.SchemaSerializationMode = SchemaSerializationMode;
            return materialDataSet;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeTables()
        {
            return false;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeRelations()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        protected override void ReadXmlSerializable(XmlReader reader)
        {
            if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
            {
                Reset();
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(reader);
                if (dataSet.Tables["MachineMaster"] != null)
                {
                    base.Tables.Add(new MachineMasterDataTable(dataSet.Tables["MachineMaster"]));
                }
                if (dataSet.Tables["MaterialType"] != null)
                {
                    base.Tables.Add(new MaterialTypeDataTable(dataSet.Tables["MaterialType"]));
                }
                if (dataSet.Tables["MaterialAlternativeLeadSettings"] != null)
                {
                    base.Tables.Add(new MaterialAlternativeLeadSettingsDataTable(dataSet.Tables["MaterialAlternativeLeadSettings"]));
                }
                if (dataSet.Tables["MaterialLeadSettings"] != null)
                {
                    base.Tables.Add(new MaterialLeadSettingsDataTable(dataSet.Tables["MaterialLeadSettings"]));
                }
                if (dataSet.Tables["MaterialMaster"] != null)
                {
                    base.Tables.Add(new MaterialMasterDataTable(dataSet.Tables["MaterialMaster"]));
                }
                if (dataSet.Tables["MaterialThickness"] != null)
                {
                    base.Tables.Add(new MaterialThicknessDataTable(dataSet.Tables["MaterialThickness"]));
                }
                DataSetName = dataSet.DataSetName;
                Prefix = dataSet.Prefix;
                Namespace = dataSet.Namespace;
                Locale = dataSet.Locale;
                CaseSensitive = dataSet.CaseSensitive;
                EnforceConstraints = dataSet.EnforceConstraints;
                Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
                method_0();
            }
            else
            {
                ReadXml(reader);
                method_0();
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        protected override XmlSchema GetSchemaSerializable()
        {
            MemoryStream memoryStream = new MemoryStream();
            WriteXmlSchema(new XmlTextWriter(memoryStream, null));
            memoryStream.Position = 0L;
            return XmlSchema.Read(new XmlTextReader(memoryStream), null);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        internal void method_0()
        {
            method_1(bool_0: true);
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        internal void method_1(bool bool_0)
        {
            tableMachineMaster = (MachineMasterDataTable)base.Tables["MachineMaster"];
            if (bool_0 && tableMachineMaster != null)
            {
                tableMachineMaster.method_0();
            }
            tableMaterialType = (MaterialTypeDataTable)base.Tables["MaterialType"];
            if (bool_0 && tableMaterialType != null)
            {
                tableMaterialType.method_0();
            }
            tableMaterialAlternativeLeadSettings = (MaterialAlternativeLeadSettingsDataTable)base.Tables["MaterialAlternativeLeadSettings"];
            if (bool_0 && tableMaterialAlternativeLeadSettings != null)
            {
                tableMaterialAlternativeLeadSettings.method_0();
            }
            tableMaterialLeadSettings = (MaterialLeadSettingsDataTable)base.Tables["MaterialLeadSettings"];
            if (bool_0 && tableMaterialLeadSettings != null)
            {
                tableMaterialLeadSettings.method_0();
            }
            tableMaterialMaster = (MaterialMasterDataTable)base.Tables["MaterialMaster"];
            if (bool_0 && tableMaterialMaster != null)
            {
                tableMaterialMaster.method_0();
            }
            tableMaterialThickness = (MaterialThicknessDataTable)base.Tables["MaterialThickness"];
            if (bool_0 && tableMaterialThickness != null)
            {
                tableMaterialThickness.method_0();
            }
            relationFK_MaterialType_0_0 = Relations["FK_MaterialType_0_0"];
            relationFK_MaterialAlternativeLeadSettings_0_0 = Relations["FK_MaterialAlternativeLeadSettings_0_0"];
            relationFK_MaterialLeadSettings_0_0 = Relations["FK_MaterialLeadSettings_0_0"];
            relationFK_MaterialMaster_0_0 = Relations["FK_MaterialMaster_0_0"];
            relationFK_MaterialThickness_0_0 = Relations["FK_MaterialThickness_0_0"];
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        private void method_2()
        {
            DataSetName = "MaterialDataSet";
            Prefix = "";
            Namespace = "http://tempuri.org/MaterialDataSet.xsd";
            EnforceConstraints = true;
            SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            tableMachineMaster = new MachineMasterDataTable();
            base.Tables.Add(tableMachineMaster);
            tableMaterialType = new MaterialTypeDataTable();
            base.Tables.Add(tableMaterialType);
            tableMaterialAlternativeLeadSettings = new MaterialAlternativeLeadSettingsDataTable();
            base.Tables.Add(tableMaterialAlternativeLeadSettings);
            tableMaterialLeadSettings = new MaterialLeadSettingsDataTable();
            base.Tables.Add(tableMaterialLeadSettings);
            tableMaterialMaster = new MaterialMasterDataTable();
            base.Tables.Add(tableMaterialMaster);
            tableMaterialThickness = new MaterialThicknessDataTable();
            base.Tables.Add(tableMaterialThickness);
            relationFK_MaterialType_0_0 = new DataRelation("FK_MaterialType_0_0", new DataColumn[1] { tableMaterialMaster.MaterialIdColumn }, new DataColumn[1] { tableMaterialType.MaterialIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialType_0_0);
            relationFK_MaterialAlternativeLeadSettings_0_0 = new DataRelation("FK_MaterialAlternativeLeadSettings_0_0", new DataColumn[1] { tableMaterialThickness.MaterialThicknessIdColumn }, new DataColumn[1] { tableMaterialAlternativeLeadSettings.MaterialThicknessIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialAlternativeLeadSettings_0_0);
            relationFK_MaterialLeadSettings_0_0 = new DataRelation("FK_MaterialLeadSettings_0_0", new DataColumn[1] { tableMaterialThickness.MaterialThicknessIdColumn }, new DataColumn[1] { tableMaterialLeadSettings.MaterialThicknessIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialLeadSettings_0_0);
            relationFK_MaterialMaster_0_0 = new DataRelation("FK_MaterialMaster_0_0", new DataColumn[1] { tableMachineMaster.MachineIdColumn }, new DataColumn[1] { tableMaterialMaster.MachineIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialMaster_0_0);
            relationFK_MaterialThickness_0_0 = new DataRelation("FK_MaterialThickness_0_0", new DataColumn[1] { tableMaterialMaster.MaterialIdColumn }, new DataColumn[1] { tableMaterialThickness.MaterialIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialThickness_0_0);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        private bool method_3()
        {
            return false;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_4()
        {
            return false;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_5()
        {
            return false;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_6()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        private bool method_7()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        private bool method_8()
        {
            return false;
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_9(object sender, CollectionChangeEventArgs e)
        {
            if (e.Action == CollectionChangeAction.Remove)
            {
                method_0();
            }
        }

        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xmlSchemaSet_0)
        {
            MaterialDataSet materialDataSet = new MaterialDataSet();
            XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
            XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
            XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
            xmlSchemaAny.Namespace = materialDataSet.Namespace;
            xmlSchemaSequence.Items.Add(xmlSchemaAny);
            xmlSchemaComplexType.Particle = xmlSchemaSequence;
            XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
            if (xmlSchemaSet_0.Contains(schemaSerializable.TargetNamespace))
            {
                MemoryStream memoryStream = new MemoryStream();
                MemoryStream memoryStream2 = new MemoryStream();
                try
                {
                    XmlSchema xmlSchema = null;
                    schemaSerializable.Write(memoryStream);
                    IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        xmlSchema = (XmlSchema)enumerator.Current;
                        memoryStream2.SetLength(0L);
                        xmlSchema.Write(memoryStream2);
                        if (memoryStream.Length == memoryStream2.Length)
                        {
                            memoryStream.Position = 0L;
                            memoryStream2.Position = 0L;
                            while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
                            {
                            }
                            if (memoryStream.Position == memoryStream.Length)
                            {
                                return xmlSchemaComplexType;
                            }
                        }
                    }
                }
                finally
                {
                    memoryStream?.Close();
                    memoryStream2?.Close();
                }
            }
            xmlSchemaSet_0.Add(schemaSerializable);
            return xmlSchemaComplexType;
        }
    }
}
