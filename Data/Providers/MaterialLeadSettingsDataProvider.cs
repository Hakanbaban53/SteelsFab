using System.Diagnostics.CodeAnalysis;
using System.Data;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Providers
{
    /// <summary>Provides standard lead settings for the active material catalog.</summary>
    public class MaterialLeadSettingsDataProvider
    {
        private int otherMaterialThicknessId = -1;

        private static MaterialLeadSettingsDataProvider? instance;

        /// <summary>Gets the provider for the active material catalog.</summary>
        public static MaterialLeadSettingsDataProvider Instance => instance ??= new();

        private MaterialLeadSettingsDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.TableNewRow += SetNewRowDefaults;
        }

        private void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow && materialLeadSettingsRow.IsMaterialThicknessIdNull())
            {
                materialLeadSettingsRow.MaterialThicknessId = otherMaterialThicknessId;
                materialLeadSettingsRow.IsCalculatedUsingFormulas = false;
            }
        }

        internal static void Flush()
        {
            instance = null;
        }

        /// <summary>Finds the standard lead settings for the thickness or creates a detached row with default values.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public MaterialDataSet.MaterialLeadSettingsRow GetMaterialLeadSettingRow(int materialThicknessId)
        {
            otherMaterialThicknessId = materialThicknessId;
            string filterExpression = $"MaterialThicknessId={materialThicknessId}";
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.Select(filterExpression);
            if (array.Length > 0)
            {
                return (MaterialDataSet.MaterialLeadSettingsRow)array[0];
            }
            MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow = MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.NewMaterialLeadSettingsRow();
            materialLeadSettingsRow.IsCalculatedUsingFormulas = false;
            materialLeadSettingsRow.OuterLeadInLineAngle = 0.0;
            materialLeadSettingsRow.OuterLeadInLineLength = 0.0;
            materialLeadSettingsRow.OuterLeadInArcRadius = 0.0;
            materialLeadSettingsRow.OuterLeadInArcLength = 0.0;
            materialLeadSettingsRow.OuterLeadOutLineAngle = 0.0;
            materialLeadSettingsRow.OuterLeadOutLineLength = 0.0;
            materialLeadSettingsRow.OuterLeadOutArcRadius = 0.0;
            materialLeadSettingsRow.OuterLeadOutArcLength = 0.0;
            materialLeadSettingsRow.InnerLeadInLineAngle = 0.0;
            materialLeadSettingsRow.InnerLeadInLineLength = 0.0;
            materialLeadSettingsRow.InnerLeadInArcRadius = 0.0;
            materialLeadSettingsRow.InnerLeadInArcLength = 0.0;
            materialLeadSettingsRow.InnerLeadOutLineAngle = 0.0;
            materialLeadSettingsRow.InnerLeadOutLineLength = 0.0;
            materialLeadSettingsRow.InnerLeadOutArcRadius = 0.0;
            materialLeadSettingsRow.InnerLeadOutArcLength = 0.0;
            materialLeadSettingsRow.MaterialThicknessId = -1L;
            return materialLeadSettingsRow;
        }
    }
}
