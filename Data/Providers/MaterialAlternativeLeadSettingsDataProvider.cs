using System.Data;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.CommonHelpers;

namespace SteelsCAM.Data.Providers
{
    /// <summary>Provides alternative lead settings for the active material catalog.</summary>
    public class MaterialAlternativeLeadSettingsDataProvider
    {
        private int int_0 = -1;

        private static MaterialAlternativeLeadSettingsDataProvider? instance;

        /// <summary>Gets the provider for the active material catalog.</summary>
        public static MaterialAlternativeLeadSettingsDataProvider Instance => instance ??= new();

        private MaterialAlternativeLeadSettingsDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.TableNewRow += SetNewRowDefaults;
        }

        private void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow && materialAlternativeLeadSettingsRow.IsMaterialThicknessIdNull())
            {
                materialAlternativeLeadSettingsRow.MaterialThicknessId = int_0;
                materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas = false;
            }
        }


        internal static void Flush()
        {
            instance = null;
        }

        /// <summary>Finds the alternative lead settings for the thickness or creates a detached row with default values.</summary>
        public MaterialDataSet.MaterialAlternativeLeadSettingsRow GetMaterialLeadSettingRow(int int1)
        {
            int_0 = int1;
            string filterExpression = $"MaterialThicknessId={int1}";
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.Select(filterExpression);
            if (array.Length > 0)
            {
                return (MaterialDataSet.MaterialAlternativeLeadSettingsRow)array[0];
            }
            MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.NewMaterialAlternativeLeadSettingsRow();
            materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas = false;
            materialAlternativeLeadSettingsRow.OuterLeadInLineAngle = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadInLineLength = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadInArcRadius = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadInArcLength = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadOutLineAngle = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadOutLineLength = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadOutArcRadius = 0.0;
            materialAlternativeLeadSettingsRow.OuterLeadOutArcLength = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadInLineAngle = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadInLineLength = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadInArcRadius = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadInArcLength = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadOutLineAngle = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadOutLineLength = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadOutArcRadius = 0.0;
            materialAlternativeLeadSettingsRow.InnerLeadOutArcLength = 0.0;
            materialAlternativeLeadSettingsRow.MaterialThicknessId = -1L;
            return materialAlternativeLeadSettingsRow;
        }

        /// <summary>Adds the alternative lead settings row and saves changes.</summary>
        public static void InsertMaterialAlternativeLeadSettingsRow(MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow0)
        {
            MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.AddMaterialAlternativeLeadSettingsRow(materialAlternativeLeadSettingsRow0);
            Update();
        }

        /// <summary>Saves pending changes to alternative lead settings.</summary>
        public static void Update()
        {
            try
            {
                _ = MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings);
            }
            catch (DBConcurrencyException exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
