using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public partial class Dimension
    {
        [field: CompilerGenerated]
        public IDrawObject? Object1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public IDrawObject? Object2
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Dimension(string string5, List<IShapeParameter> list0, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, CommonEnums.DimensionType dimensionType1, short short1)
            : base(CommonEnums.eDXFSections.DIMENSION.ToString(), string5)
        {
            System.Drawing.PointF pointF = default;
            double num = 0.0;
            switch (dimensionType1)
            {
                case CommonEnums.DimensionType.Vertical:
                    num = 90.0;
                    break;
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            InsertGroup(0, new Data(5, "0"));
            InsertGroup(1, new Data(100, "AcDbEntity"));
            AddReplace(8, "Dimensions");
            AddData(100, "AcDbDimension");
            AddReplace(10, pointF12.X);
            AddReplace(20, pointF12.Y);
            AddReplace(11, pointF.X);
            AddReplace(21, pointF.Y);
            AddData(100, "AcDbAlignedDimension");
            AddReplace(13, pointF10.X);
            AddReplace(23, pointF10.Y);
            AddReplace(14, pointF11.X);
            AddReplace(24, pointF11.Y);
            AddReplace(50, num);
            AddReplace(62, short1);
        }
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
