using System.Collections.Generic;
using SteelsCAM.CadCam;

internal class Class2230
{
    private int int_0;

    private int int_1;

    private List<int> list_0 = new();

    public int Int32_0
    {
        get
        {
            return int_0;
        }
        set
        {
            int_0 = value;
        }
    }

    public int Int32_1
    {
        get
        {
            return int_1;
        }
        set
        {
            int_1 = value;
        }
    }

    public List<int> List_0
    {
        get
        {
            return list_0;
        }
        set
        {
            list_0 = value;
        }
    }

    public Class2230(int int_2, int int_3)
    {
        int_0 = int_2;
        int_1 = int_3;
    }

    public string method_0()
    {
        return ExcelReportHelper.GetColumnName(int_1) + int_0;
    }

    public string method_1(bool bool_0 = false)
    {
        int_0++;
        if (bool_0)
        {
            int_1 = 1;
        }
        return ExcelReportHelper.GetColumnName(int_1) + int_0;
    }

    public string method_3()
    {
        int_1++;
        return ExcelReportHelper.GetColumnName(int_1) + int_0;
    }

    public string method_4()
    {
        list_0.Add(int_0);
        int_0++;
        int_1 = 1;
        return ExcelReportHelper.GetColumnName(int_1) + int_0;
    }
}
