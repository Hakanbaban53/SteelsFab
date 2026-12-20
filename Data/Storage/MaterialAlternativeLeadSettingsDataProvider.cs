using System.Data;
using SteelsCAM.Data.Model;
using CommonHelpers;

namespace SteelsCAM.Data.Providers
{
    public class MaterialAlternativeLeadSettingsDataProvider
    {
        private int int_0 = -1;

        private static MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;

        public static MaterialAlternativeLeadSettingsDataProvider GetMaterialAlternativeLeadSettingsDataProvider()
        {
            if (materialAlternativeLeadSettingsDataProvider_0 == null)
            {
                materialAlternativeLeadSettingsDataProvider_0 = new MaterialAlternativeLeadSettingsDataProvider();
            }
            return materialAlternativeLeadSettingsDataProvider_0;
        }

        private MaterialAlternativeLeadSettingsDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow && materialAlternativeLeadSettingsRow.IsMaterialThicknessIdNull())
            {
                materialAlternativeLeadSettingsRow.MaterialThicknessId = int_0;
                materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas = false;
            }
        }

        private void method_1(object object_0, MaterialDataSet.MaterialAlternativeLeadSettingsRowChangeEvent materialAlternativeLeadSettingsRowChangeEvent_0)
        {
            Update();
        }

        public static void Flush()
        {
            materialAlternativeLeadSettingsDataProvider_0 = null;
        }

        public MaterialDataSet.MaterialAlternativeLeadSettingsRow GetMaterialLeadSettingRow(int int_1)
        {
            int_0 = int_1;
            string filterExpression = $"MaterialThicknessId={int_1}";
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.Select(filterExpression);
            if (array.Length > 0)
            {
                return array[0] as MaterialDataSet.MaterialAlternativeLeadSettingsRow;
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

        public void InsertMaterialAlternativeLeadSettingsRow(MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0)
        {
            MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings.AddMaterialAlternativeLeadSettingsRow(materialAlternativeLeadSettingsRow_0);
            Update();
        }

        public void Update()
        {
            try
            {
                MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialAlternativeLeadSettings);
            }
            catch (DBConcurrencyException exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
