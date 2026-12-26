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
            public MachineMasterRow this[int index] => (MachineMasterRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterDataTable()
            {
                TableName = "MachineMaster";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Finds a row by its machine identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MachineMasterRow? FindByMachineId(long number)
            {
                return (MachineMasterRow?)Rows.Find(number);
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MachineMasterDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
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
            public MaterialTypeRow this[int index] => (MaterialTypeRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeDataTable()
            {
                TableName = "MaterialType";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Finds a row by its material type identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialTypeRow? FindByMaterialTypeId(long number)
            {
                return (MaterialTypeRow?)Rows.Find(number);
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MaterialTypeDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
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
            public MaterialAlternativeLeadSettingsRow this[int index] => (MaterialAlternativeLeadSettingsRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsDataTable()
            {
                TableName = "MaterialAlternativeLeadSettings";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public void AddMaterialAlternativeLeadSettingsRow(MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow)
            {
                Rows.Add(materialAlternativeLeadSettingsRow);
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialAlternativeLeadSettingsRow AddMaterialAlternativeLeadSettingsRow(MaterialThicknessRow materialThicknessRow, bool flag, double value, double outerLeadInLineLength, double outerLeadInArcRadius, double outerLeadInArcLength, double outerLeadOutLineAngle, double outerLeadOutLineLength, double outerLeadOutArcRadius, double outerLeadOutArcLength, double innerLeadInLineAngle, double innerLeadInLineLength, double innerLeadInArcRadius, double innerLeadInArcLength, double innerLeadOutLineAngle, double innerLeadOutLineLength, double innerLeadOutArcRadius, double innerLeadOutArcLength)
            {
                MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = (MaterialAlternativeLeadSettingsRow)NewRow();
                object?[] array = new object?[19]
                {
                    null, null, flag, value, outerLeadInLineLength, outerLeadInArcRadius, outerLeadInArcLength, outerLeadOutLineAngle, outerLeadOutLineLength, outerLeadOutArcRadius,
                    outerLeadOutArcLength, innerLeadInLineAngle, innerLeadInLineLength, innerLeadInArcRadius, innerLeadInArcLength, innerLeadOutLineAngle, innerLeadOutLineLength, innerLeadOutArcRadius, innerLeadOutArcLength
                };
                if (materialThicknessRow != null)
                {
                    array[1] = materialThicknessRow[0];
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MaterialAlternativeLeadSettingsDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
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
            public MaterialLeadSettingsRow this[int index] => (MaterialLeadSettingsRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialLeadSettingsDataTable()
            {
                TableName = "MaterialLeadSettings";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddMaterialLeadSettingsRow(MaterialLeadSettingsRow materialLeadSettingsRow)
            {
                Rows.Add(materialLeadSettingsRow);
            }

            /// <summary>Adds the supplied row to the lead settings table.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public MaterialLeadSettingsRow AddMaterialLeadSettingsRow(MaterialThicknessRow materialThicknessRow, bool flag, double value, double outerLeadInLineLength, double outerLeadInArcRadius, double outerLeadInArcLength, double outerLeadOutLineAngle, double outerLeadOutLineLength, double outerLeadOutArcRadius, double outerLeadOutArcLength, double innerLeadInLineAngle, double innerLeadInLineLength, double innerLeadInArcRadius, double innerLeadInArcLength, double innerLeadOutLineAngle, double innerLeadOutLineLength, double innerLeadOutArcRadius, double innerLeadOutArcLength)
            {
                MaterialLeadSettingsRow materialLeadSettingsRow = (MaterialLeadSettingsRow)NewRow();
                object?[] array = new object?[19]
                {
                    null, null, flag, value, outerLeadInLineLength, outerLeadInArcRadius, outerLeadInArcLength, outerLeadOutLineAngle, outerLeadOutLineLength, outerLeadOutArcRadius,
                    outerLeadOutArcLength, innerLeadInLineAngle, innerLeadInLineLength, innerLeadInArcRadius, innerLeadInArcLength, innerLeadOutLineAngle, innerLeadOutLineLength, innerLeadOutArcRadius, innerLeadOutArcLength
                };
                if (materialThicknessRow != null)
                {
                    array[1] = materialThicknessRow[0];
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MaterialLeadSettingsDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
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
            public MaterialMasterRow this[int index] => (MaterialMasterRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterDataTable()
            {
                TableName = "MaterialMaster";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Finds a row by its material identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialMasterRow? FindByMaterialId(long number)
            {
                return (MaterialMasterRow?)Rows.Find(number);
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MaterialMasterDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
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
            public MaterialThicknessRow this[int index] => (MaterialThicknessRow)Rows[index];

            /// <summary>Initializes the catalog table with its columns, defaults, and constraints.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessDataTable()
            {
                TableName = "MaterialThickness";
                BeginInit();
                InitColumns();
                EndInit();
            }

            /// <summary>Finds a row by its material thickness identifier, when present.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public MaterialThicknessRow? FindByMaterialThicknessId(long number)
            {
                return (MaterialThicknessRow?)Rows.Find(number);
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
            private void InitColumns()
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
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xmlSchemaSet)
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
                XmlSchemaAny otherXmlSchemaAny = new XmlSchemaAny();
                otherXmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
                otherXmlSchemaAny.MinOccurs = 1m;
                otherXmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
                xmlSchemaSequence.Items.Add(otherXmlSchemaAny);
                XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
                xmlSchemaAttribute.Name = "namespace";
                xmlSchemaAttribute.FixedValue = materialDataSet.Namespace;
                xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
                XmlSchemaAttribute otherXmlSchemaAttribute = new XmlSchemaAttribute();
                otherXmlSchemaAttribute.Name = "tableTypeName";
                otherXmlSchemaAttribute.FixedValue = "MaterialThicknessDataTable";
                xmlSchemaComplexType.Attributes.Add(otherXmlSchemaAttribute);
                xmlSchemaComplexType.Particle = xmlSchemaSequence;
                XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
                if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
                {
                    MemoryStream memoryStream = new MemoryStream();
                    MemoryStream otherMemoryStream = new MemoryStream();
                    try
                    {
                        XmlSchema? xmlSchema = null;
                        schemaSerializable.Write(memoryStream);
                        IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            xmlSchema = (XmlSchema?)enumerator.Current;
                            otherMemoryStream.SetLength(0L);
                            xmlSchema?.Write(otherMemoryStream);
                            if (memoryStream.Length == otherMemoryStream.Length)
                            {
                                memoryStream.Position = 0L;
                                otherMemoryStream.Position = 0L;
                                while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                        otherMemoryStream?.Close();
                    }
                }
                xmlSchemaSet.Add(schemaSerializable);
                return xmlSchemaComplexType;
            }
        }

        /// <summary>Represents one record in the catalog for machines.</summary>
        public class MachineMasterRow : DataRow
        {
            private readonly MachineMasterDataTable machineMasterDataTable;

            /// <summary>Gets or sets the machine identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MachineId
            {
                get
                {
                    return (long)base[machineMasterDataTable.MachineIdColumn];
                }
                set
                {
                    base[machineMasterDataTable.MachineIdColumn] = value;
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
                        return (string)base[machineMasterDataTable.MachineTypeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MachineType' in table 'MachineMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[machineMasterDataTable.MachineTypeColumn] = value;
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
                        return (bool)base[machineMasterDataTable.IsEnableColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsEnable' in table 'MachineMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[machineMasterDataTable.IsEnableColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            internal MachineMasterRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                machineMasterDataTable = (MachineMasterDataTable)Table;
            }
        }

        /// <summary>Represents one record in the catalog for material types.</summary>
        public class MaterialTypeRow : DataRow
        {
            private readonly MaterialTypeDataTable materialTypeDataTable;

            /// <summary>Gets or sets the material type identifier.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialTypeId
            {
                get
                {
                    return (long)base[materialTypeDataTable.MaterialTypeIdColumn];
                }
                set
                {
                    base[materialTypeDataTable.MaterialTypeIdColumn] = value;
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
                        return (long)base[materialTypeDataTable.MaterialIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialId' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable.MaterialIdColumn] = value;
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
                        return (string)base[materialTypeDataTable.MaterialTypeNameColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialTypeName' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable.MaterialTypeNameColumn] = value;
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
                        return (string)base[materialTypeDataTable.CuttingTypeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'CuttingType' in table 'MaterialType' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialTypeDataTable.CuttingTypeColumn] = value;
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
            internal MaterialTypeRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                materialTypeDataTable = (MaterialTypeDataTable)Table;
            }

            /// <summary>Checks whether the material identifier is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialTypeDataTable.MaterialIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for alternative lead settings.</summary>
        public class MaterialAlternativeLeadSettingsRow : DataRow
        {
            private readonly MaterialAlternativeLeadSettingsDataTable materialAlternativeLeadSettingsDataTable;

            /// <summary>Gets or sets the identifier for the alternative lead settings.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialAlternativeLeadSettingsId
            {
                get
                {
                    return (long)base[materialAlternativeLeadSettingsDataTable.MaterialAlternativeLeadSettingsIdColumn];
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.MaterialAlternativeLeadSettingsIdColumn] = value;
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
                        return (long)base[materialAlternativeLeadSettingsDataTable.MaterialThicknessIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialThicknessId' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.MaterialThicknessIdColumn] = value;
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
                        return (bool)base[materialAlternativeLeadSettingsDataTable.IsCalculatedUsingFormulasColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsCalculatedUsingFormulas' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.IsCalculatedUsingFormulasColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadInLineAngleColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadInLineLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadInArcRadiusColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadInArcLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadOutLineAngleColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadOutLineLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadOutArcRadiusColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.OuterLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.OuterLeadOutArcLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadInLineAngleColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadInLineLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadInArcRadiusColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadInArcLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineAngle' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadOutLineAngleColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadOutLineLengthColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcRadius' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadOutArcRadiusColumn] = value;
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
                        return (double)base[materialAlternativeLeadSettingsDataTable.InnerLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcLength' in table 'MaterialAlternativeLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialAlternativeLeadSettingsDataTable.InnerLeadOutArcLengthColumn] = value;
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
            internal MaterialAlternativeLeadSettingsRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                materialAlternativeLeadSettingsDataTable = (MaterialAlternativeLeadSettingsDataTable)Table;
            }

            /// <summary>Checks whether the material thickness identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialAlternativeLeadSettingsDataTable.MaterialThicknessIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for standard lead settings.</summary>
        public class MaterialLeadSettingsRow : DataRow
        {
            private readonly MaterialLeadSettingsDataTable materialLeadSettingsDataTable;

            /// <summary>Gets or sets the identifier for the standard lead settings.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public long MaterialLeadSettingsId
            {
                get
                {
                    return (long)base[materialLeadSettingsDataTable.MaterialLeadSettingsIdColumn];
                }
                set
                {
                    base[materialLeadSettingsDataTable.MaterialLeadSettingsIdColumn] = value;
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
                        return (long)base[materialLeadSettingsDataTable.MaterialThicknessIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialThicknessId' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.MaterialThicknessIdColumn] = value;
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
                        return (bool)base[materialLeadSettingsDataTable.IsCalculatedUsingFormulasColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'IsCalculatedUsingFormulas' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.IsCalculatedUsingFormulasColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadInLineAngleColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadInLineLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadInArcRadiusColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadInArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadInArcLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadOutLineAngleColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadOutLineLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadOutArcRadiusColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.OuterLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'OuterLeadOutArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.OuterLeadOutArcLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadInLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadInLineAngleColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadInLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadInLineLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadInArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadInArcRadiusColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadInArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadInArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadInArcLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadOutLineAngleColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineAngle' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadOutLineAngleColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadOutLineLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutLineLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadOutLineLengthColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadOutArcRadiusColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcRadius' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadOutArcRadiusColumn] = value;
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
                        return (double)base[materialLeadSettingsDataTable.InnerLeadOutArcLengthColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'InnerLeadOutArcLength' in table 'MaterialLeadSettings' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialLeadSettingsDataTable.InnerLeadOutArcLengthColumn] = value;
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
            internal MaterialLeadSettingsRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                materialLeadSettingsDataTable = (MaterialLeadSettingsDataTable)Table;
            }

            /// <summary>Checks whether the material thickness identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialThicknessIdNull()
            {
                return IsNull(materialLeadSettingsDataTable.MaterialThicknessIdColumn);
            }
        }

        /// <summary>Represents one record in the catalog for materials.</summary>
        public class MaterialMasterRow : DataRow
        {
            private readonly MaterialMasterDataTable materialMasterDataTable;

            /// <summary>Gets or sets the material identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialId
            {
                get
                {
                    return (long)base[materialMasterDataTable.MaterialIdColumn];
                }
                set
                {
                    base[materialMasterDataTable.MaterialIdColumn] = value;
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
                        return (string)base[materialMasterDataTable.MaterialNameColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialName' in table 'MaterialMaster' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialMasterDataTable.MaterialNameColumn] = value;
                }
            }

            /// <summary>Gets or sets the density in the selected catalog units.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double MaterialDensity
            {
                get
                {
                    return (double)base[materialMasterDataTable.MaterialDensityColumn];
                }
                set
                {
                    base[materialMasterDataTable.MaterialDensityColumn] = value;
                }
            }

            /// <summary>Gets or sets the machine identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MachineId
            {
                get
                {
                    return (long)base[materialMasterDataTable.MachineIdColumn];
                }
                set
                {
                    base[materialMasterDataTable.MachineIdColumn] = value;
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
            internal MaterialMasterRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                materialMasterDataTable = (MaterialMasterDataTable)Table;
            }
        }

        /// <summary>Represents one record in the catalog for material thicknesses.</summary>
        public class MaterialThicknessRow : DataRow
        {
            private readonly MaterialThicknessDataTable materialThicknessDataTable;

            /// <summary>Gets or sets the material thickness identifier.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long MaterialThicknessId
            {
                get
                {
                    return (long)base[materialThicknessDataTable.MaterialThicknessIdColumn];
                }
                set
                {
                    base[materialThicknessDataTable.MaterialThicknessIdColumn] = value;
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
                        return (long)base[materialThicknessDataTable.MaterialIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialId' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.MaterialIdColumn] = value;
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
                        return (long)base[materialThicknessDataTable.MaterialTypeIdColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MaterialTypeId' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.MaterialTypeIdColumn] = value;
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
                        return (double)base[materialThicknessDataTable.ThicknessColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Thickness' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.ThicknessColumn] = value;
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
                        return (double)base[materialThicknessDataTable.OffsetColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Offset' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.OffsetColumn] = value;
                }
            }

            /// <summary>Gets or sets the cutting speed for the machine and thickness.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public long CuttingSpeed
            {
                get
                {
                    return (long)base[materialThicknessDataTable.CuttingSpeedColumn];
                }
                set
                {
                    base[materialThicknessDataTable.CuttingSpeedColumn] = value;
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
                        return (double)base[materialThicknessDataTable.GasFlowColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'GasFlow' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.GasFlowColumn] = value;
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
                        return (long)base[materialThicknessDataTable.ArcVoltageColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'ArcVoltage' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.ArcVoltageColumn] = value;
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
                        return (double)base[materialThicknessDataTable.PeircingTimeColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'PeircingTime' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.PeircingTimeColumn] = value;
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
                        return (double)base[materialThicknessDataTable.OxygenColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Oxygen' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.OxygenColumn] = value;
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
                        return (double)base[materialThicknessDataTable.PropaneColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'Propane' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.PropaneColumn] = value;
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
                        return (double)base[materialThicknessDataTable.TorchPiercingHeightColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'TorchPiercingHeight' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.TorchPiercingHeightColumn] = value;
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
                        return (double)base[materialThicknessDataTable.TorchCuttingHeightColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'TorchCuttingHeight' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.TorchCuttingHeightColumn] = value;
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
                        return (double)base[materialThicknessDataTable.MicrojointThicknessColumn];
                    }
                    catch (InvalidCastException innerException)
                    {
                        throw new StrongTypingException("The value for column 'MicrojointThickness' in table 'MaterialThickness' is DBNull.", innerException);
                    }
                }
                set
                {
                    base[materialThicknessDataTable.MicrojointThicknessColumn] = value;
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
            internal MaterialThicknessRow(DataRowBuilder dataRowBuilder)
                : base(dataRowBuilder)
            {
                materialThicknessDataTable = (MaterialThicknessDataTable)Table;
            }

            /// <summary>Checks whether the material identifier is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsMaterialIdNull()
            {
                return IsNull(materialThicknessDataTable.MaterialIdColumn);
            }

            /// <summary>Checks whether the gas flow for the selected thickness is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsGasFlowNull()
            {
                return IsNull(materialThicknessDataTable.GasFlowColumn);
            }

            /// <summary>Checks whether the arc voltage is missing.</summary>
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            [DebuggerNonUserCode]
            public bool IsArcVoltageNull()
            {
                return IsNull(materialThicknessDataTable.ArcVoltageColumn);
            }

            /// <summary>Checks whether the oxygen setting for the selected thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsOxygenNull()
            {
                return IsNull(materialThicknessDataTable.OxygenColumn);
            }

            /// <summary>Checks whether the propane setting for the selected thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsPropaneNull()
            {
                return IsNull(materialThicknessDataTable.PropaneColumn);
            }

            /// <summary>Checks whether the cutting speed for the machine and thickness is missing.</summary>
            [DebuggerNonUserCode]
            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCuttingSpeedNull()
            {
                return IsNull(materialThicknessDataTable.CuttingSpeedColumn);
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
            InitTables();
            EndInit();
        }

        /// <inheritdoc/>
        [DebuggerNonUserCode]
        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override void InitializeDerivedDataSet()
        {
            BeginInit();
            InitTables();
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
        private void InitTables()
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
        public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xmlSchemaSet)
        {
            MaterialDataSet materialDataSet = new MaterialDataSet();
            XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
            XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
            XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
            xmlSchemaAny.Namespace = materialDataSet.Namespace;
            xmlSchemaSequence.Items.Add(xmlSchemaAny);
            xmlSchemaComplexType.Particle = xmlSchemaSequence;
            XmlSchema schemaSerializable = materialDataSet.GetSchemaSerializable();
            if (xmlSchemaSet.Contains(schemaSerializable.TargetNamespace))
            {
                MemoryStream memoryStream = new MemoryStream();
                MemoryStream otherMemoryStream = new MemoryStream();
                try
                {
                    XmlSchema? xmlSchema = null;
                    schemaSerializable.Write(memoryStream);
                    IEnumerator enumerator = xmlSchemaSet.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        xmlSchema = (XmlSchema?)enumerator.Current;
                        otherMemoryStream.SetLength(0L);
                        xmlSchema?.Write(otherMemoryStream);
                        if (memoryStream.Length == otherMemoryStream.Length)
                        {
                            memoryStream.Position = 0L;
                            otherMemoryStream.Position = 0L;
                            while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == otherMemoryStream.ReadByte())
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
                    otherMemoryStream?.Close();
                }
            }
            xmlSchemaSet.Add(schemaSerializable);
            return xmlSchemaComplexType;
        }
    }
}
