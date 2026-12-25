using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal partial class Dimension
    {
        public IDrawObject? Object1 { get; set; }

        public IDrawObject? Object2 { get; set; }

        public void SetData(CommonEnums.DimensionType dimensionType1)
        {
            switch (dimensionType1)
            {
                case CommonEnums.DimensionType.Angular:
                    {
                        if (Object1 is not LineTool lineTool || Object2 is not LineTool lineTool2)
                        {
                            throw new System.InvalidOperationException();
                        }
                        AddReplace(10, lineTool2.LineParam.EndPoint.XWhole);
                        AddReplace(20, lineTool2.LineParam.EndPoint.YWhole);
                        AddReplace(13, lineTool.LineParam.StartPoint.XWhole);
                        AddReplace(23, lineTool.LineParam.StartPoint.YWhole);
                        AddReplace(14, lineTool.LineParam.EndPoint.XWhole);
                        AddReplace(24, lineTool.LineParam.EndPoint.YWhole);
                        AddReplace(15, lineTool2.LineParam.StartPoint.XWhole);
                        AddReplace(25, lineTool2.LineParam.StartPoint.YWhole);
                        AddReplace(16, ArcDefinitionPoint.X);
                        AddReplace(26, ArcDefinitionPoint.Y);
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                    AddReplace(10, OppositeCircumferencePoint.X);
                    AddReplace(20, OppositeCircumferencePoint.Y);
                    AddReplace(15, CircumferencePoint.X);
                    AddReplace(25, CircumferencePoint.Y);
                    break;
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
        }
    }
}
