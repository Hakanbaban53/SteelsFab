using SteelsFab.CadCam.Shared.Core;

internal class LeadFormulaInput
{
    public CommonEnums.LeadFormulaType FormulaType { get; set; }

    public bool IsOuter { get; set; }

    public bool IsLaser { get; set; }

    public double LeadSize { get; set; }

    public double ExtraOffset { get; set; }

    public IDrawObject? FirstObject { get; set; }

    public IDrawObject? SecondObject { get; set; }

    public LeadFormulaInput(CommonEnums.LeadFormulaType formulaType, double leadSize, double extraOffset, bool isOuter, bool isLaser)
    {
        FormulaType = formulaType;
        LeadSize = leadSize;
        ExtraOffset = extraOffset;
        IsOuter = isOuter;
        IsLaser = isLaser;
    }

    public LeadFormulaInput(CommonEnums.LeadFormulaType formulaType, double leadSize, double extraOffset, IDrawObject? firstObject, IDrawObject? secondObject, bool isOuter, bool isLaser)
    {
        FormulaType = formulaType;
        LeadSize = leadSize;
        ExtraOffset = extraOffset;
        FirstObject = firstObject;
        SecondObject = secondObject;
        IsOuter = isOuter;
        IsLaser = isLaser;
    }
}
