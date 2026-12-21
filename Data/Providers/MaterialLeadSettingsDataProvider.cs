using System.Data;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.CommonHelpers;

namespace SteelsCAM.Data.Providers
{
    /// <summary>Provides standard lead settings for the active material catalog.</summary>
    public class MaterialLeadSettingsDataProvider
    {
        private int int_0 = -1;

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
                materialLeadSettingsRow.MaterialThicknessId = int_0;
                materialLeadSettingsRow.IsCalculatedUsingFormulas = false;
            }
        }


        internal static void Flush()
        {
            instance = null;
        }

        /// <summary>Finds the standard lead settings for the thickness or creates a detached row with default values.</summary>
        public MaterialDataSet.MaterialLeadSettingsRow GetMaterialLeadSettingRow(int int1)
        {
            int_0 = int1;
            string filterExpression = $"MaterialThicknessId={int1}";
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

        /// <summary>Adds the standard lead settings row and saves changes.</summary>
        public static void InsertMaterialLeadSettingsRow(MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow0)
        {
            MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.AddMaterialLeadSettingsRow(materialLeadSettingsRow0);
            Update();
        }

        /// <summary>Saves pending changes to standard lead settings.</summary>
        public static void Update()
        {
            try
            {
                _ = MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialLeadSettings);
            }
            catch (DBConcurrencyException exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
