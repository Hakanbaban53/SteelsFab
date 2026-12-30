using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class ChamferLinesCommand : TwoEdgeCutCommand
    {
        protected override string StatusTitle => "CHAMFER";

        protected override string TitleResource => "Wpf.mainwindow.ChamferLines";

        protected override (double First, double Second) SavedDistances =>
            (CurrentCanvas.ConfigurationSettings.Chamfer.XDim, CurrentCanvas.ConfigurationSettings.Chamfer.YDim);

        protected override void SaveDistances(double first, double second)
        {
            ChamferInputValues values = ChamferInputValues.DefaultSetting();
            values.XDim = first;
            values.YDim = second;
            CurrentCanvas.ConfigurationSettings.Chamfer = values;
        }

        protected override List<LineTool>? JoinEdges(LineParameter first, LineParameter second, (double First, double Second) cut)
        {
            UnitPoint start = new(first.StartPoint);
            UnitPoint end = new(first.EndPoint);
            UnitPoint otherStart = new(second.StartPoint);
            UnitPoint otherEnd = new(second.EndPoint);
            if (!start.EqualsInPrecision(otherStart, 0.001) && !end.EqualsInPrecision(otherStart, 0.001) && !otherEnd.EqualsInPrecision(start, 0.001) && !otherEnd.EqualsInPrecision(end, 0.001))
            {
                return null;
            }
            UnitPoint corner = LineHelper.LinesIntersectPoint(start, end, otherStart, otherEnd, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (corner == UnitPoint.Empty)
            {
                return null;
            }

            double length = Length(first) - cut.First;
            double otherLength = Length(second) - cut.Second;
            if (length < 0.0 || !(otherLength >= 0.0))
            {
                ShowTooLarge();
                return null;
            }

            UnitPoint otherCut = Shorten(first, PointHelper.Distance(end, corner) > PointHelper.Distance(start, corner), length);
            UnitPoint secondCut = Shorten(second, !(PointHelper.Distance(otherStart, corner) > PointHelper.Distance(otherEnd, corner)), otherLength);
            return [(LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherCut, secondCut))];
        }
    }
}
