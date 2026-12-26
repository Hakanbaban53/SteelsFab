using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class ChamferLinesCommand : TwoEdgeCutCommand
    {
        protected override string StatusTitle => "CHAMFER";

        protected override CommonEnums.PropertyGridUserControlType DistanceDialog => CommonEnums.PropertyGridUserControlType.Chamfer;

        protected override (double First, double Second) SavedDistances =>
            (CurrentCanvas.ConfigurationSettings.Chamfer.XDim, CurrentCanvas.ConfigurationSettings.Chamfer.YDim);

        protected override void SaveDistances(double first, double second)
        {
            ChamferInputValues values = ChamferInputValues.DefaultSetting();
            values.XDim = first;
            values.YDim = second;
            CurrentCanvas.ConfigurationSettings.Chamfer = values;
        }

        protected override async Task<List<LineTool>?> JoinEdges(LineParameter first, LineParameter second)
        {
            UnitPoint start1 = new(first.StartPoint);
            UnitPoint end1 = new(first.EndPoint);
            UnitPoint start2 = new(second.StartPoint);
            UnitPoint end2 = new(second.EndPoint);
            if (!start1.EqualsInPrecision(start2, 0.001) && !end1.EqualsInPrecision(start2, 0.001) && !end2.EqualsInPrecision(start1, 0.001) && !end2.EqualsInPrecision(end1, 0.001))
            {
                return null;
            }
            UnitPoint corner = LineHelper.LinesIntersectPoint(start1, end1, start2, end2, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (corner == UnitPoint.Empty || await AskDistances().ConfigureAwait(true) is not { } cut)
            {
                return null;
            }

            double length1 = Length(first) - cut.First;
            double length2 = Length(second) - cut.Second;
            if (length1 < 0.0 || !(length2 >= 0.0))
            {
                await ShowTooLarge().ConfigureAwait(true);
                return null;
            }

            UnitPoint cut1 = Shorten(first, PointHelper.Distance(end1, corner) > PointHelper.Distance(start1, corner), length1);
            UnitPoint cut2 = Shorten(second, !(PointHelper.Distance(start2, corner) > PointHelper.Distance(end2, corner)), length2);
            return [(LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(cut1, cut2))];
        }
    }
}
