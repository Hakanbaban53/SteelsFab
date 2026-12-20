using System.Data;
using SteelsCAM.Data.Model;
using CommonHelpers;

namespace SteelsCAM.Data.Providers
{
    public class MaterialLeadSettingsDataProvider
    {
        private int int_0 = -1;

        private static MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

        public static MaterialLeadSettingsDataProvider GetMaterialLeadSettingsDataProvider()
        {
            if (materialLeadSettingsDataProvider_0 == null)
            {
                materialLeadSettingsDataProvider_0 = new MaterialLeadSettingsDataProvider();
            }
            return materialLeadSettingsDataProvider_0;
        }

        private MaterialLeadSettingsDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow && materialLeadSettingsRow.IsMaterialThicknessIdNull())
            {
                materialLeadSettingsRow.MaterialThicknessId = int_0;
                materialLeadSettingsRow.IsCalculatedUsingFormulas = false;
            }
        }

        private void method_1(object object_0, MaterialDataSet.MaterialLeadSettingsRowChangeEvent materialLeadSettingsRowChangeEvent_0)
        {
            Update();
        }

        public static void Flush()
        {
            materialLeadSettingsDataProvider_0 = null;
        }

        public MaterialDataSet.MaterialLeadSettingsRow GetMaterialLeadSettingRow(int int_1)
        {
            int_0 = int_1;
            string filterExpression = $"MaterialThicknessId={int_1}";
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.Select(filterExpression);
            if (array.Length > 0)
            {
                return array[0] as MaterialDataSet.MaterialLeadSettingsRow;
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

        public void InsertMaterialLeadSettingsRow(MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow_0)
        {
            MaterialDataProvider.MaterialDataSet.MaterialLeadSettings.AddMaterialLeadSettingsRow(materialLeadSettingsRow_0);
            Update();
        }

        public void Update()
        {
            try
            {
                MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialLeadSettings);
            }
            catch (DBConcurrencyException exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
