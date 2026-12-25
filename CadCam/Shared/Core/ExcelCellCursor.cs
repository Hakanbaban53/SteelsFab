using System.Collections.Generic;
using SteelsFab.CadCam.CAM.Reports;

internal class ExcelCellCursor(int row, int column)
{
    public int Row { get; set; } = row;

    public int Column { get; set; } = column;

    public List<int> RememberedRows { get; set; } = [];

    public string Current()
    {
        return ExcelReportHelper.GetColumnName(Column) + Row;
    }

    public string NextRow(bool resetColumn = false)
    {
        Row++;
        if (resetColumn)
        {
            Column = 1;
        }
        return ExcelReportHelper.GetColumnName(Column) + Row;
    }

    public string NextColumn()
    {
        Column++;
        return ExcelReportHelper.GetColumnName(Column) + Row;
    }

    public string RememberRowAndAdvance()
    {
        RememberedRows.Add(Row);
        Row++;
        Column = 1;
        return ExcelReportHelper.GetColumnName(Column) + Row;
    }
}
