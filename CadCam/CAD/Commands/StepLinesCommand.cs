using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class StepLinesCommand : TwoEdgeCutCommand
    {
        protected override string StatusTitle => "STEPLINE";

        protected override CommonEnums.PropertyGridUserControlType DistanceDialog => CommonEnums.PropertyGridUserControlType.StepLine;

        protected override (double First, double Second) SavedDistances =>
            (CurrentCanvas.ConfigurationSettings.StepLine.XDim, CurrentCanvas.ConfigurationSettings.StepLine.YDim);

        protected override void SaveDistances(double first, double second)
        {
            StepLinesInputValues values = StepLinesInputValues.DefaultSetting();
            values.XDim = first;
            values.YDim = second;
            CurrentCanvas.ConfigurationSettings.StepLine = values;
        }

        protected override async Task<List<LineTool>?> JoinEdges(LineParameter first, LineParameter second)
        {
            // Work on copies: the edges only change if the step can be made.
            LineParameter copy1 = (LineParameter)first.CloneParameter();
            LineParameter copy2 = (LineParameter)second.CloneParameter();
            LineTool turned1 = LineTool.GetLine((LineParameter)copy1.CloneParameter());
            LineTool turned2 = LineTool.GetLine((LineParameter)copy2.CloneParameter());
            UnitPoint start1 = new(copy1.StartPoint);
            UnitPoint end1 = new(copy1.EndPoint);
            UnitPoint start2 = new(copy2.StartPoint);
            UnitPoint end2 = new(copy2.EndPoint);
            UnitPoint corner;
            if (start1.IsEqual(start2) || start1.IsEqual(end2))
            {
                corner = start1;
            }
            else if (end1.IsEqual(start2) || end1.IsEqual(end2))
            {
                corner = end1;
            }
            else if (start1.EqualsInPrecision(start2, 0.001) || end1.EqualsInPrecision(start2, 0.001) || end2.EqualsInPrecision(start1, 0.001) || end2.EqualsInPrecision(end1, 0.001))
            {
                corner = LineHelper.LinesIntersectPoint(start1, end1, start2, end2, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            }
            else
            {
                return null;
            }
            if (corner == UnitPoint.Empty || await AskDistances().ConfigureAwait(true) is not { } cut)
            {
                return null;
            }

            double length1 = Length(copy1) - cut.First;
            double length2 = Length(copy2) - cut.Second;
            if (length1 < 0.0 || !(length2 >= 0.0))
            {
                await ShowTooLarge().ConfigureAwait(true);
                return null;
            }

            // Each new line leaves its shortened edge at a right angle; the two meet at the step.
            UnitPoint cut1 = Shorten(copy1, PointHelper.Distance(end1, corner) > PointHelper.Distance(start1, corner), length1);
            turned1.RotateShape(90.0, cut1);
            UnitPoint cut2 = Shorten(copy2, !(PointHelper.Distance(start2, corner) > PointHelper.Distance(end2, corner)), length2);
            turned2.RotateShape(90.0, cut2);
            UnitPoint step = LineHelper.FindApparentIntersectPoint(turned1.LineParam.StartPoint, turned1.LineParam.EndPoint, turned2.LineParam.StartPoint, turned2.LineParam.EndPoint, requireOnFirst: true, requireOnSecond: true);
            if (step == UnitPoint.Empty)
            {
                return null;
            }

            first.StartPoint = copy1.StartPoint;
            first.EndPoint = copy1.EndPoint;
            second.StartPoint = copy2.StartPoint;
            second.EndPoint = copy2.EndPoint;
            return
            [
                (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(cut1, step)),
                (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(cut2, step)),
            ];
        }
    }
}
