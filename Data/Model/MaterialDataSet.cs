using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SteelsFab.Data.Model
{
    /// <summary>Represents the typed schema and rows of an application material catalog.</summary>
    [ToolboxItem(true)]
    [HelpKeyword("vs.data.DataSet")]
    [XmlSchemaProvider("GetTypedDataSetSchema")]
    [DesignerCategory("code")]
    public class MaterialDataSet : DataSet
    {
        /// <summary>Contains the catalog rows for machines.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MachineMasterDataTable : TypedTableBase<MachineMasterRow>
        {
            /// <summary>Gets the column for the machine identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MachineIdColumn => GetRequiredColumn(Columns, "MachineId");

            /// <summary>Gets the column for the machine type name.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MachineTypeColumn => GetRequiredColumn(Columns, "MachineType");

            /// <summary>Gets the column for the flag indicating whether the machine is enabled.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsEnableColumn => GetRequiredColumn(Columns, "IsEnable");

            /// <summary>Gets the number of rows in the table.</summary>
            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MachineMasterRow this[int int_0] => (MachineMasterRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterDataTable()
            {
                TableName = "MachineMaster";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Finds a row by its machine identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterRow? FindByMachineId(long long_0)
            {
                return (MachineMasterRow?)Rows.Find(long_0);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MachineMasterDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMachineId = new DataColumn("MachineId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMachineId);
                DataColumn columnMachineType = new DataColumn("MachineType", typeof(string), null, MappingType.Element);
                Columns.Add(columnMachineType);
                DataColumn columnIsEnable = new DataColumn("IsEnable", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsEnable);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMachineId }, isPrimaryKey: true));
                columnMachineId.AutoIncrement = true;
                columnMachineId.AutoIncrementSeed = -1L;
                columnMachineId.AutoIncrementStep = -1L;
                columnMachineId.AllowDBNull = false;
                columnMachineId.Unique = true;
                columnMachineType.MaxLength = 255;
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MachineMasterRow(builder);
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(MachineMasterRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Contains the catalog rows for material types.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialTypeDataTable : TypedTableBase<MaterialTypeRow>
        {
            /// <summary>Gets the column for the material type identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialTypeIdColumn => GetRequiredColumn(Columns, "MaterialTypeId");

            /// <summary>Gets the column for the material identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialIdColumn => GetRequiredColumn(Columns, "MaterialId");

            /// <summary>Gets the column for the material type name.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialTypeNameColumn => GetRequiredColumn(Columns, "MaterialTypeName");

            /// <summary>Gets the column for the cutting process name.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn CuttingTypeColumn => GetRequiredColumn(Columns, "CuttingType");

            /// <summary>Gets the number of rows in the table.</summary>
            [DebuggerNonUserCode]
            [Browsable(false)]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow this[int int_0] => (MaterialTypeRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeDataTable()
            {
                TableName = "MaterialType";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Finds a row by its material type identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow? FindByMaterialTypeId(long long_0)
            {
                return (MaterialTypeRow?)Rows.Find(long_0);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MaterialTypeDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMaterialTypeId = new DataColumn("MaterialTypeId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialTypeId);
                DataColumn columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                DataColumn columnMaterialTypeName = new DataColumn("MaterialTypeName", typeof(string), null, MappingType.Element);
                Columns.Add(columnMaterialTypeName);
                DataColumn columnCuttingType = new DataColumn("CuttingType", typeof(string), null, MappingType.Element);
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

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialTypeRow(builder);
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(MaterialTypeRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Contains the catalog rows for alternative lead settings.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialAlternativeLeadSettingsDataTable : TypedTableBase<MaterialAlternativeLeadSettingsRow>
        {
            /// <summary>Gets the column for the identifier for the alternative lead settings.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialAlternativeLeadSettingsIdColumn => GetRequiredColumn(Columns, "MaterialAlternativeLeadSettingsId");

            /// <summary>Gets the column for the material thickness identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialThicknessIdColumn => GetRequiredColumn(Columns, "MaterialThicknessId");

            /// <summary>Gets the column for the flag indicating whether formula values are enabled.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsCalculatedUsingFormulasColumn => GetRequiredColumn(Columns, "IsCalculatedUsingFormulas");

            /// <summary>Gets the column for the angle of the line used for the outer lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInLineAngleColumn => GetRequiredColumn(Columns, "OuterLeadInLineAngle");

            /// <summary>Gets the column for the length of the line used for the outer lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInLineLengthColumn => GetRequiredColumn(Columns, "OuterLeadInLineLength");

            /// <summary>Gets the column for the radius of the arc used for the outer lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcRadiusColumn => GetRequiredColumn(Columns, "OuterLeadInArcRadius");

            /// <summary>Gets the column for the length of the arc used for the outer lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcLengthColumn => GetRequiredColumn(Columns, "OuterLeadInArcLength");

            /// <summary>Gets the column for the angle of the line used for the outer lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutLineAngleColumn => GetRequiredColumn(Columns, "OuterLeadOutLineAngle");

            /// <summary>Gets the column for the length of the line used for the outer lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutLineLengthColumn => GetRequiredColumn(Columns, "OuterLeadOutLineLength");

            /// <summary>Gets the column for the radius of the arc used for the outer lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcRadiusColumn => GetRequiredColumn(Columns, "OuterLeadOutArcRadius");

            /// <summary>Gets the column for the length of the arc used for the outer lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcLengthColumn => GetRequiredColumn(Columns, "OuterLeadOutArcLength");

            /// <summary>Gets the column for the angle of the line used for the inner lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineAngleColumn => GetRequiredColumn(Columns, "InnerLeadInLineAngle");

            /// <summary>Gets the column for the length of the line used for the inner lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineLengthColumn => GetRequiredColumn(Columns, "InnerLeadInLineLength");

            /// <summary>Gets the column for the radius of the arc used for the inner lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInArcRadiusColumn => GetRequiredColumn(Columns, "InnerLeadInArcRadius");

            /// <summary>Gets the column for the length of the arc used for the inner lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInArcLengthColumn => GetRequiredColumn(Columns, "InnerLeadInArcLength");

            /// <summary>Gets the column for the angle of the line used for the inner lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadOutLineAngleColumn => GetRequiredColumn(Columns, "InnerLeadOutLineAngle");

            /// <summary>Gets the column for the length of the line used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutLineLengthColumn => GetRequiredColumn(Columns, "InnerLeadOutLineLength");

            /// <summary>Gets the column for the radius of the arc used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcRadiusColumn => GetRequiredColumn(Columns, "InnerLeadOutArcRadius");

            /// <summary>Gets the column for the length of the arc used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcLengthColumn => GetRequiredColumn(Columns, "InnerLeadOutArcLength");

            /// <summary>Gets the number of rows in the table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [Browsable(false)]
            [DebuggerNonUserCode]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow this[int int_0] => (MaterialAlternativeLeadSettingsRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsDataTable()
            {
                TableName = "MaterialAlternativeLeadSettings";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void AddMaterialAlternativeLeadSettingsRow(MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0)
            {
                Rows.Add(materialAlternativeLeadSettingsRow_0);
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow AddMaterialAlternativeLeadSettingsRow(MaterialThicknessRow materialThicknessRow_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
            {
                MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = (MaterialAlternativeLeadSettingsRow)NewRow();
                object?[] array = new object?[19]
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

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialAlternativeLeadSettingsDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMaterialAlternativeLeadSettingsId = new DataColumn("MaterialAlternativeLeadSettingsId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialAlternativeLeadSettingsId);
                DataColumn columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                DataColumn columnIsCalculatedUsingFormulas = new DataColumn("IsCalculatedUsingFormulas", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsCalculatedUsingFormulas);
                DataColumn columnOuterLeadInLineAngle = new DataColumn("OuterLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineAngle);
                DataColumn columnOuterLeadInLineLength = new DataColumn("OuterLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineLength);
                DataColumn columnOuterLeadInArcRadius = new DataColumn("OuterLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcRadius);
                DataColumn columnOuterLeadInArcLength = new DataColumn("OuterLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcLength);
                DataColumn columnOuterLeadOutLineAngle = new DataColumn("OuterLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineAngle);
                DataColumn columnOuterLeadOutLineLength = new DataColumn("OuterLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineLength);
                DataColumn columnOuterLeadOutArcRadius = new DataColumn("OuterLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcRadius);
                DataColumn columnOuterLeadOutArcLength = new DataColumn("OuterLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcLength);
                DataColumn columnInnerLeadInLineAngle = new DataColumn("InnerLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineAngle);
                DataColumn columnInnerLeadInLineLength = new DataColumn("InnerLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineLength);
                DataColumn columnInnerLeadInArcRadius = new DataColumn("InnerLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcRadius);
                DataColumn columnInnerLeadInArcLength = new DataColumn("InnerLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcLength);
                DataColumn columnInnerLeadOutLineAngle = new DataColumn("InnerLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineAngle);
                DataColumn columnInnerLeadOutLineLength = new DataColumn("InnerLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineLength);
                DataColumn columnInnerLeadOutArcRadius = new DataColumn("InnerLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcRadius);
                DataColumn columnInnerLeadOutArcLength = new DataColumn("InnerLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcLength);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialAlternativeLeadSettingsId }, isPrimaryKey: true));
                columnMaterialAlternativeLeadSettingsId.AutoIncrement = true;
                columnMaterialAlternativeLeadSettingsId.AutoIncrementSeed = -1L;
                columnMaterialAlternativeLeadSettingsId.AutoIncrementStep = -1L;
                columnMaterialAlternativeLeadSettingsId.AllowDBNull = false;
                columnMaterialAlternativeLeadSettingsId.Unique = true;
            }

            /// <summary>Creates a detached lead settings row for this table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow NewMaterialAlternativeLeadSettingsRow()
            {
                return (MaterialAlternativeLeadSettingsRow)NewRow();
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialAlternativeLeadSettingsRow(builder);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialAlternativeLeadSettingsRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Contains the catalog rows for standard lead settings.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialLeadSettingsDataTable : TypedTableBase<MaterialLeadSettingsRow>
        {
            /// <summary>Gets the column for the identifier for the standard lead settings.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialLeadSettingsIdColumn => GetRequiredColumn(Columns, "MaterialLeadSettingsId");

            /// <summary>Gets the column for the material thickness identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialThicknessIdColumn => GetRequiredColumn(Columns, "MaterialThicknessId");

            /// <summary>Gets the column for the flag indicating whether formula values are enabled.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IsCalculatedUsingFormulasColumn => GetRequiredColumn(Columns, "IsCalculatedUsingFormulas");

            /// <summary>Gets the column for the angle of the line used for the outer lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInLineAngleColumn => GetRequiredColumn(Columns, "OuterLeadInLineAngle");

            /// <summary>Gets the column for the length of the line used for the outer lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInLineLengthColumn => GetRequiredColumn(Columns, "OuterLeadInLineLength");

            /// <summary>Gets the column for the radius of the arc used for the outer lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadInArcRadiusColumn => GetRequiredColumn(Columns, "OuterLeadInArcRadius");

            /// <summary>Gets the column for the length of the arc used for the outer lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadInArcLengthColumn => GetRequiredColumn(Columns, "OuterLeadInArcLength");

            /// <summary>Gets the column for the angle of the line used for the outer lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutLineAngleColumn => GetRequiredColumn(Columns, "OuterLeadOutLineAngle");

            /// <summary>Gets the column for the length of the line used for the outer lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutLineLengthColumn => GetRequiredColumn(Columns, "OuterLeadOutLineLength");

            /// <summary>Gets the column for the radius of the arc used for the outer lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OuterLeadOutArcRadiusColumn => GetRequiredColumn(Columns, "OuterLeadOutArcRadius");

            /// <summary>Gets the column for the length of the arc used for the outer lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OuterLeadOutArcLengthColumn => GetRequiredColumn(Columns, "OuterLeadOutArcLength");

            /// <summary>Gets the column for the angle of the line used for the inner lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInLineAngleColumn => GetRequiredColumn(Columns, "InnerLeadInLineAngle");

            /// <summary>Gets the column for the length of the line used for the inner lead-in.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadInLineLengthColumn => GetRequiredColumn(Columns, "InnerLeadInLineLength");

            /// <summary>Gets the column for the radius of the arc used for the inner lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInArcRadiusColumn => GetRequiredColumn(Columns, "InnerLeadInArcRadius");

            /// <summary>Gets the column for the length of the arc used for the inner lead-in.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadInArcLengthColumn => GetRequiredColumn(Columns, "InnerLeadInArcLength");

            /// <summary>Gets the column for the angle of the line used for the inner lead-out.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn InnerLeadOutLineAngleColumn => GetRequiredColumn(Columns, "InnerLeadOutLineAngle");

            /// <summary>Gets the column for the length of the line used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutLineLengthColumn => GetRequiredColumn(Columns, "InnerLeadOutLineLength");

            /// <summary>Gets the column for the radius of the arc used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcRadiusColumn => GetRequiredColumn(Columns, "InnerLeadOutArcRadius");

            /// <summary>Gets the column for the length of the arc used for the inner lead-out.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn InnerLeadOutArcLengthColumn => GetRequiredColumn(Columns, "InnerLeadOutArcLength");

            /// <summary>Gets the number of rows in the table.</summary>
            [DebuggerNonUserCode]
            [Browsable(false)]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsRow this[int int_0] => (MaterialLeadSettingsRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsDataTable()
            {
                TableName = "MaterialLeadSettings";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddMaterialLeadSettingsRow(MaterialLeadSettingsRow materialLeadSettingsRow_0)
            {
                Rows.Add(materialLeadSettingsRow_0);
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow AddMaterialLeadSettingsRow(MaterialThicknessRow materialThicknessRow_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
            {
                MaterialLeadSettingsRow materialLeadSettingsRow = (MaterialLeadSettingsRow)NewRow();
                object?[] array = new object?[19]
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

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new MaterialLeadSettingsDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMaterialLeadSettingsId = new DataColumn("MaterialLeadSettingsId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialLeadSettingsId);
                DataColumn columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                DataColumn columnIsCalculatedUsingFormulas = new DataColumn("IsCalculatedUsingFormulas", typeof(bool), null, MappingType.Element);
                Columns.Add(columnIsCalculatedUsingFormulas);
                DataColumn columnOuterLeadInLineAngle = new DataColumn("OuterLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineAngle);
                DataColumn columnOuterLeadInLineLength = new DataColumn("OuterLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInLineLength);
                DataColumn columnOuterLeadInArcRadius = new DataColumn("OuterLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcRadius);
                DataColumn columnOuterLeadInArcLength = new DataColumn("OuterLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadInArcLength);
                DataColumn columnOuterLeadOutLineAngle = new DataColumn("OuterLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineAngle);
                DataColumn columnOuterLeadOutLineLength = new DataColumn("OuterLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutLineLength);
                DataColumn columnOuterLeadOutArcRadius = new DataColumn("OuterLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcRadius);
                DataColumn columnOuterLeadOutArcLength = new DataColumn("OuterLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnOuterLeadOutArcLength);
                DataColumn columnInnerLeadInLineAngle = new DataColumn("InnerLeadInLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineAngle);
                DataColumn columnInnerLeadInLineLength = new DataColumn("InnerLeadInLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInLineLength);
                DataColumn columnInnerLeadInArcRadius = new DataColumn("InnerLeadInArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcRadius);
                DataColumn columnInnerLeadInArcLength = new DataColumn("InnerLeadInArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadInArcLength);
                DataColumn columnInnerLeadOutLineAngle = new DataColumn("InnerLeadOutLineAngle", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineAngle);
                DataColumn columnInnerLeadOutLineLength = new DataColumn("InnerLeadOutLineLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutLineLength);
                DataColumn columnInnerLeadOutArcRadius = new DataColumn("InnerLeadOutArcRadius", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcRadius);
                DataColumn columnInnerLeadOutArcLength = new DataColumn("InnerLeadOutArcLength", typeof(double), null, MappingType.Element);
                Columns.Add(columnInnerLeadOutArcLength);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialLeadSettingsId }, isPrimaryKey: true));
                columnMaterialLeadSettingsId.AutoIncrement = true;
                columnMaterialLeadSettingsId.AutoIncrementSeed = -1L;
                columnMaterialLeadSettingsId.AutoIncrementStep = -1L;
                columnMaterialLeadSettingsId.AllowDBNull = false;
                columnMaterialLeadSettingsId.Unique = true;
            }

            /// <summary>Creates a detached lead settings row for this table.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow NewMaterialLeadSettingsRow()
            {
                return (MaterialLeadSettingsRow)NewRow();
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialLeadSettingsRow(builder);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialLeadSettingsRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Contains the catalog rows for materials.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialMasterDataTable : TypedTableBase<MaterialMasterRow>
        {
            /// <summary>Gets the column for the material identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialIdColumn => GetRequiredColumn(Columns, "MaterialId");

            /// <summary>Gets the column for the material name.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialNameColumn => GetRequiredColumn(Columns, "MaterialName");

            /// <summary>Gets the column for the density in the selected catalog units.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialDensityColumn => GetRequiredColumn(Columns, "MaterialDensity");

            /// <summary>Gets the column for the machine identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MachineIdColumn => GetRequiredColumn(Columns, "MachineId");

            /// <summary>Gets the number of rows in the table.</summary>
            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialMasterRow this[int int_0] => (MaterialMasterRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterDataTable()
            {
                TableName = "MaterialMaster";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Finds a row by its material identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow? FindByMaterialId(long long_0)
            {
                return (MaterialMasterRow?)Rows.Find(long_0);
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialMasterDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                DataColumn columnMaterialName = new DataColumn("MaterialName", typeof(string), null, MappingType.Element);
                Columns.Add(columnMaterialName);
                DataColumn columnMaterialDensity = new DataColumn("MaterialDensity", typeof(double), null, MappingType.Element);
                Columns.Add(columnMaterialDensity);
                DataColumn columnMachineId = new DataColumn("MachineId", typeof(long), null, MappingType.Element);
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

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialMasterRow(builder);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialMasterRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Contains the catalog rows for material thicknesses.</summary>
        [XmlSchemaProvider("GetTypedTableSchema")]
        public class MaterialThicknessDataTable : TypedTableBase<MaterialThicknessRow>
        {
            /// <summary>Gets the column for the material thickness identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialThicknessIdColumn => GetRequiredColumn(Columns, "MaterialThicknessId");

            /// <summary>Gets the column for the material identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn MaterialIdColumn => GetRequiredColumn(Columns, "MaterialId");

            /// <summary>Gets the column for the material type identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MaterialTypeIdColumn => GetRequiredColumn(Columns, "MaterialTypeId");

            /// <summary>Gets the column for the material thickness in catalog units.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn ThicknessColumn => GetRequiredColumn(Columns, "Thickness");

            /// <summary>Gets the column for the cutting offset in catalog units.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn OffsetColumn => GetRequiredColumn(Columns, "Offset");

            /// <summary>Gets the column for the cutting speed for the machine and thickness.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn CuttingSpeedColumn => GetRequiredColumn(Columns, "CuttingSpeed");

            /// <summary>Gets the column for the gas flow for the selected thickness.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn GasFlowColumn => GetRequiredColumn(Columns, "GasFlow");

            /// <summary>Gets the column for the arc voltage.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn ArcVoltageColumn => GetRequiredColumn(Columns, "ArcVoltage");

            /// <summary>Gets the column for the piercing time for the selected thickness.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn PeircingTimeColumn => GetRequiredColumn(Columns, "PeircingTime");

            /// <summary>Gets the column for the oxygen setting for the selected thickness.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OxygenColumn => GetRequiredColumn(Columns, "Oxygen");

            /// <summary>Gets the column for the propane setting for the selected thickness.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn PropaneColumn => GetRequiredColumn(Columns, "Propane");

            /// <summary>Gets the column for the torch height while piercing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn TorchPiercingHeightColumn => GetRequiredColumn(Columns, "TorchPiercingHeight");

            /// <summary>Gets the column for the torch height while cutting.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public DataColumn TorchCuttingHeightColumn => GetRequiredColumn(Columns, "TorchCuttingHeight");

            /// <summary>Gets the column for the microjoint thickness in catalog units.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn MicrojointThicknessColumn => GetRequiredColumn(Columns, "MicrojointThickness");

            /// <summary>Gets the number of rows in the table.</summary>
            [Browsable(false)]
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count => Rows.Count;

            /// <summary>Gets the typed row at the specified table index.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessRow this[int int_0] => (MaterialThicknessRow)Rows[int_0];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessDataTable()
            {
                TableName = "MaterialThickness";
                BeginInit();
                method_1();
                EndInit();
            }

            /// <summary>Finds a row by its material thickness identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow? FindByMaterialThicknessId(long long_0)
            {
                return (MaterialThicknessRow?)Rows.Find(long_0);
            }

            /// <inheritdoc/>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new MaterialThicknessDataTable();
            }

            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                DataColumn columnMaterialThicknessId = new DataColumn("MaterialThicknessId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialThicknessId);
                DataColumn columnMaterialId = new DataColumn("MaterialId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialId);
                DataColumn columnMaterialTypeId = new DataColumn("MaterialTypeId", typeof(long), null, MappingType.Element);
                Columns.Add(columnMaterialTypeId);
                DataColumn columnThickness = new DataColumn("Thickness", typeof(double), null, MappingType.Element);
                Columns.Add(columnThickness);
                DataColumn columnOffset = new DataColumn("Offset", typeof(double), null, MappingType.Element);
                Columns.Add(columnOffset);
                DataColumn columnCuttingSpeed = new DataColumn("CuttingSpeed", typeof(long), null, MappingType.Element);
                Columns.Add(columnCuttingSpeed);
                DataColumn columnGasFlow = new DataColumn("GasFlow", typeof(double), null, MappingType.Element);
                Columns.Add(columnGasFlow);
                DataColumn columnArcVoltage = new DataColumn("ArcVoltage", typeof(long), null, MappingType.Element);
                Columns.Add(columnArcVoltage);
                DataColumn columnPeircingTime = new DataColumn("PeircingTime", typeof(double), null, MappingType.Element);
                Columns.Add(columnPeircingTime);
                DataColumn columnOxygen = new DataColumn("Oxygen", typeof(double), null, MappingType.Element);
                Columns.Add(columnOxygen);
                DataColumn columnPropane = new DataColumn("Propane", typeof(double), null, MappingType.Element);
                Columns.Add(columnPropane);
                DataColumn columnTorchPiercingHeight = new DataColumn("TorchPiercingHeight", typeof(double), null, MappingType.Element);
                Columns.Add(columnTorchPiercingHeight);
                DataColumn columnTorchCuttingHeight = new DataColumn("TorchCuttingHeight", typeof(double), null, MappingType.Element);
                Columns.Add(columnTorchCuttingHeight);
                DataColumn columnMicrojointThickness = new DataColumn("MicrojointThickness", typeof(double), null, MappingType.Element);
                Columns.Add(columnMicrojointThickness);
                Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnMaterialThicknessId }, isPrimaryKey: true));
                columnMaterialThicknessId.AutoIncrement = true;
                columnMaterialThicknessId.AutoIncrementSeed = -1L;
                columnMaterialThicknessId.AutoIncrementStep = -1L;
                columnMaterialThicknessId.AllowDBNull = false;
                columnMaterialThicknessId.Unique = true;
                columnCuttingSpeed.AllowDBNull = false;
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new MaterialThicknessRow(builder);
            }

            /// <inheritdoc/>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(MaterialThicknessRow);
            }

            /// <summary>Adds the typed table schema to the provided set and returns its XML type.</summary>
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
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            memoryStream2.SetLength(0L);
                            xmlSchema?.Write(memoryStream2);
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

        /// <summary>Represents one record in the catalog for machines.</summary>
        public class MachineMasterRow : DataRow
        {
            private readonly MachineMasterDataTable machineMasterDataTable_0;

            /// <summary>Gets or sets the machine identifier.</summary>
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

            /// <summary>Gets or sets the machine type name.</summary>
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

            /// <summary>Gets or sets the flag indicating whether the machine is enabled.</summary>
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
        }

        /// <summary>Represents one record in the catalog for material types.</summary>
        public class MaterialTypeRow : DataRow
        {
            private readonly MaterialTypeDataTable materialTypeDataTable_0;

            /// <summary>Gets or sets the material type identifier.</summary>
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

            /// <summary>Gets or sets the material identifier.</summary>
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

            /// <summary>Gets or sets the material type name.</summary>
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

            /// <summary>Gets or sets the cutting process name.</summary>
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

            /// <summary>Gets or sets the related row in the catalog for materials.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow? MaterialMasterRow
            {
                get
                {
                    return (MaterialMasterRow?)GetParentRow(Table.ParentRelations["FK_MaterialType_0_0"]);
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

            /// <summary>Checks whether the material identifier is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialTypeDataTable_0.MaterialIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for alternative lead settings.</summary>
        public class MaterialAlternativeLeadSettingsRow : DataRow
        {
            private readonly MaterialAlternativeLeadSettingsDataTable materialAlternativeLeadSettingsDataTable_0;

            /// <summary>Gets or sets the identifier for the alternative lead settings.</summary>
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

            /// <summary>Gets or sets the material thickness identifier.</summary>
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

            /// <summary>Gets or sets the flag indicating whether formula values are enabled.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the length of the line used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the length of the line used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the length of the line used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the length of the line used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the related row in the catalog for material thicknesses.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow? MaterialThicknessRow
            {
                get
                {
                    return (MaterialThicknessRow?)GetParentRow(Table.ParentRelations["FK_MaterialAlternativeLeadSettings_0_0"]);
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

            /// <summary>Checks whether the material thickness identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable_0.MaterialThicknessIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for standard lead settings.</summary>
        public class MaterialLeadSettingsRow : DataRow
        {
            private readonly MaterialLeadSettingsDataTable materialLeadSettingsDataTable_0;

            /// <summary>Gets or sets the identifier for the standard lead settings.</summary>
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

            /// <summary>Gets or sets the material thickness identifier.</summary>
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

            /// <summary>Gets or sets the flag indicating whether formula values are enabled.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the length of the line used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the outer lead-in.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the length of the line used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the outer lead-out.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the length of the line used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the inner lead-in.</summary>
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

            /// <summary>Gets or sets the angle of the line used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the length of the line used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the radius of the arc used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the length of the arc used for the inner lead-out.</summary>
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

            /// <summary>Gets or sets the related row in the catalog for material thicknesses.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialThicknessRow? MaterialThicknessRow
            {
                get
                {
                    return (MaterialThicknessRow?)GetParentRow(Table.ParentRelations["FK_MaterialLeadSettings_0_0"]);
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

            /// <summary>Checks whether the material thickness identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialLeadSettingsDataTable_0.MaterialThicknessIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for materials.</summary>
        public class MaterialMasterRow : DataRow
        {
            private readonly MaterialMasterDataTable materialMasterDataTable_0;

            /// <summary>Gets or sets the material identifier.</summary>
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

            /// <summary>Gets or sets the material name.</summary>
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

            /// <summary>Gets or sets the density in the selected catalog units.</summary>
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

            /// <summary>Gets or sets the machine identifier.</summary>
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

            /// <summary>Gets or sets the related row in the catalog for machines.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterRow? MachineMasterRow
            {
                get
                {
                    return (MachineMasterRow?)GetParentRow(Table.ParentRelations["FK_MaterialMaster_0_0"]);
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
        }

        /// <summary>Represents one record in the catalog for material thicknesses.</summary>
        public class MaterialThicknessRow : DataRow
        {
            private readonly MaterialThicknessDataTable materialThicknessDataTable_0;

            /// <summary>Gets or sets the material thickness identifier.</summary>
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

            /// <summary>Gets or sets the material identifier.</summary>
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

            /// <summary>Gets or sets the material type identifier.</summary>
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

            /// <summary>Gets or sets the material thickness in catalog units.</summary>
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

            /// <summary>Gets or sets the cutting offset in catalog units.</summary>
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

            /// <summary>Gets or sets the cutting speed for the machine and thickness.</summary>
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

            /// <summary>Gets or sets the gas flow for the selected thickness.</summary>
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

            /// <summary>Gets or sets the arc voltage.</summary>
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

            /// <summary>Gets or sets the piercing time for the selected thickness.</summary>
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

            /// <summary>Gets or sets the oxygen setting for the selected thickness.</summary>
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

            /// <summary>Gets or sets the propane setting for the selected thickness.</summary>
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

            /// <summary>Gets or sets the torch height while piercing.</summary>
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

            /// <summary>Gets or sets the torch height while cutting.</summary>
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

            /// <summary>Gets or sets the microjoint thickness in catalog units.</summary>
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

            /// <summary>Gets or sets the related row in the catalog for materials.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow? MaterialMasterRow
            {
                get
                {
                    return (MaterialMasterRow?)GetParentRow(Table.ParentRelations["FK_MaterialThickness_0_0"]);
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

            /// <summary>Checks whether the material identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialThicknessDataTable_0.MaterialIdColumn);
            }

            /// <summary>Checks whether the gas flow for the selected thickness is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsGasFlowNull()
            {
                return IsNull(materialThicknessDataTable_0.GasFlowColumn);
            }

            /// <summary>Checks whether the arc voltage is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsArcVoltageNull()
            {
                return IsNull(materialThicknessDataTable_0.ArcVoltageColumn);
            }

            /// <summary>Checks whether the oxygen setting for the selected thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOxygenNull()
            {
                return IsNull(materialThicknessDataTable_0.OxygenColumn);
            }

            /// <summary>Checks whether the propane setting for the selected thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsPropaneNull()
            {
                return IsNull(materialThicknessDataTable_0.PropaneColumn);
            }

            /// <summary>Checks whether the cutting speed for the machine and thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCuttingSpeedNull()
            {
                return IsNull(materialThicknessDataTable_0.CuttingSpeedColumn);
            }
        }

        private static DataColumn GetRequiredColumn(DataColumnCollection columns, string name)
        {
            return columns[name] ?? throw new DataException($"Missing material catalog column '{name}'.");
        }

        private TTable GetRequiredTable<TTable>(string name) where TTable : DataTable
        {
            return Tables[name] as TTable ?? throw new DataException($"Missing material catalog table '{name}'.");
        }

        private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

        /// <summary>Gets the typed table for machines.</summary>
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [Browsable(false)]
        public MachineMasterDataTable MachineMaster => GetRequiredTable<MachineMasterDataTable>("MachineMaster");

        /// <summary>Gets the typed table for material types.</summary>
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialTypeDataTable MaterialType => GetRequiredTable<MaterialTypeDataTable>("MaterialType");

        /// <summary>Gets the typed table for alternative lead settings.</summary>
        [DebuggerNonUserCode]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialAlternativeLeadSettingsDataTable MaterialAlternativeLeadSettings => GetRequiredTable<MaterialAlternativeLeadSettingsDataTable>("MaterialAlternativeLeadSettings");

        /// <summary>Gets the typed table for standard lead settings.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [Browsable(false)]
        public MaterialLeadSettingsDataTable MaterialLeadSettings => GetRequiredTable<MaterialLeadSettingsDataTable>("MaterialLeadSettings");

        /// <summary>Gets the typed table for materials.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [DebuggerNonUserCode]
        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public MaterialMasterDataTable MaterialMaster => GetRequiredTable<MaterialMasterDataTable>("MaterialMaster");

        /// <summary>Gets the typed table for material thicknesses.</summary>
        [Browsable(false)]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MaterialThicknessDataTable MaterialThickness => GetRequiredTable<MaterialThicknessDataTable>("MaterialThickness");

        /// <inheritdoc/>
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

        /// <summary>Gets the complete table collection for the catalog.</summary>
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataTableCollection Tables => base.Tables;

        /// <summary>Gets the catalog relationships between parent and child tables.</summary>
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataRelationCollection Relations => base.Relations;

        /// <summary>Initializes the six typed catalog tables and their relationships.</summary>
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        public MaterialDataSet()
        {
            BeginInit();
            method_2();
            EndInit();
        }

        /// <inheritdoc/>
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override void InitializeDerivedDataSet()
        {
            BeginInit();
            method_2();
            EndInit();
        }

        /// <inheritdoc/>
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        public override DataSet Clone()
        {
            MaterialDataSet materialDataSet = (MaterialDataSet)base.Clone();
            materialDataSet.SchemaSerializationMode = SchemaSerializationMode;
            return materialDataSet;
        }

        /// <inheritdoc/>
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeTables()
        {
            return false;
        }

        /// <inheritdoc/>
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeRelations()
        {
            return false;
        }

        /// <inheritdoc/>
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        [DebuggerNonUserCode]
        protected override XmlSchema GetSchemaSerializable()
        {
            MemoryStream memoryStream = new MemoryStream();
            WriteXmlSchema(new XmlTextWriter(memoryStream, null));
            memoryStream.Position = 0L;
            return XmlSchema.Read(new XmlTextReader(memoryStream), null) ?? throw new DataException("Could not read the material catalog schema.");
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
            MachineMasterDataTable tableMachineMaster = new();
            base.Tables.Add(tableMachineMaster);
            MaterialTypeDataTable tableMaterialType = new();
            base.Tables.Add(tableMaterialType);
            MaterialAlternativeLeadSettingsDataTable tableMaterialAlternativeLeadSettings = new();
            base.Tables.Add(tableMaterialAlternativeLeadSettings);
            MaterialLeadSettingsDataTable tableMaterialLeadSettings = new();
            base.Tables.Add(tableMaterialLeadSettings);
            MaterialMasterDataTable tableMaterialMaster = new();
            base.Tables.Add(tableMaterialMaster);
            MaterialThicknessDataTable tableMaterialThickness = new();
            base.Tables.Add(tableMaterialThickness);
            DataRelation relationFK_MaterialType_0_0 = new("FK_MaterialType_0_0", new DataColumn[1] { tableMaterialMaster.MaterialIdColumn }, new DataColumn[1] { tableMaterialType.MaterialIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialType_0_0);
            DataRelation relationFK_MaterialAlternativeLeadSettings_0_0 = new("FK_MaterialAlternativeLeadSettings_0_0", new DataColumn[1] { tableMaterialThickness.MaterialThicknessIdColumn }, new DataColumn[1] { tableMaterialAlternativeLeadSettings.MaterialThicknessIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialAlternativeLeadSettings_0_0);
            DataRelation relationFK_MaterialLeadSettings_0_0 = new("FK_MaterialLeadSettings_0_0", new DataColumn[1] { tableMaterialThickness.MaterialThicknessIdColumn }, new DataColumn[1] { tableMaterialLeadSettings.MaterialThicknessIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialLeadSettings_0_0);
            DataRelation relationFK_MaterialMaster_0_0 = new("FK_MaterialMaster_0_0", new DataColumn[1] { tableMachineMaster.MachineIdColumn }, new DataColumn[1] { tableMaterialMaster.MachineIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialMaster_0_0);
            DataRelation relationFK_MaterialThickness_0_0 = new("FK_MaterialThickness_0_0", new DataColumn[1] { tableMaterialMaster.MaterialIdColumn }, new DataColumn[1] { tableMaterialThickness.MaterialIdColumn }, createConstraints: false);
            Relations.Add(relationFK_MaterialThickness_0_0);
        }

        /// <summary>Adds the catalog schema to the provided set and returns its XML type.</summary>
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
                    XmlSchema? xmlSchema = null;
                    schemaSerializable.Write(memoryStream);
                    IEnumerator enumerator = xmlSchemaSet_0.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        xmlSchema = (XmlSchema?)enumerator.Current;
                        memoryStream2.SetLength(0L);
                        xmlSchema?.Write(memoryStream2);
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
