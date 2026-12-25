using System.Collections.Generic;
using SteelsFab.CadCam.CAM.Reports;

internal class ExcelCellCursor(int int_2, int int_3)
{
    public int Int32_0 { get; set; } = int_2;

    public int Int32_1 { get; set; } = int_3;

    public List<int> List_0 { get; set; } = [];

    public string Method_0()
    {
        return ExcelReportHelper.GetColumnName(Int32_1) + Int32_0;
    }

    public string Method_1(bool bool_0 = false)
    {
        Int32_0++;
        if (bool_0)
        {
            Int32_1 = 1;
        }
        return ExcelReportHelper.GetColumnName(Int32_1) + Int32_0;
    }

    public string Method_3()
    {
        Int32_1++;
        return ExcelReportHelper.GetColumnName(Int32_1) + Int32_0;
    }

    public string Method_4()
    {
        List_0.Add(Int32_0);
        Int32_0++;
        Int32_1 = 1;
        return ExcelReportHelper.GetColumnName(Int32_1) + Int32_0;
    }
}
