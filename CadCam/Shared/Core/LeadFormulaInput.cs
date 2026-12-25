using SteelsFab.CadCam.Shared.Core;

internal class LeadFormulaInput
{
    public CommonEnums.LeadFormulaType LeadFormulaType_0 { get; set; }

    public bool Boolean_0 { get; set; }

    public bool Boolean_1 { get; set; }

    public double Double_0 { get; set; }

    public double Double_1 { get; set; }

    public IDrawObject? IDrawObject_0 { get; set; }

    public IDrawObject? IDrawObject_1 { get; set; }

    public LeadFormulaInput(CommonEnums.LeadFormulaType leadFormulaType_1, double double_2, double double_3, bool bool_2, bool bool_3)
    {
        LeadFormulaType_0 = leadFormulaType_1;
        Double_0 = double_2;
        Double_1 = double_3;
        Boolean_0 = bool_2;
        Boolean_1 = bool_3;
    }

    public LeadFormulaInput(CommonEnums.LeadFormulaType leadFormulaType_1, double double_2, double double_3, IDrawObject? idrawObject_2, IDrawObject? idrawObject_3, bool bool_2, bool bool_3)
    {
        LeadFormulaType_0 = leadFormulaType_1;
        Double_0 = double_2;
        Double_1 = double_3;
        IDrawObject_0 = idrawObject_2;
        IDrawObject_1 = idrawObject_3;
        Boolean_0 = bool_2;
        Boolean_1 = bool_3;
    }
}
