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
            LineParameter copy = (LineParameter)first.CloneParameter();
            LineParameter otherCopy = (LineParameter)second.CloneParameter();
            LineTool turned = LineTool.GetLine((LineParameter)copy.CloneParameter());
            LineTool otherTurned = LineTool.GetLine((LineParameter)otherCopy.CloneParameter());
            UnitPoint start = new(copy.StartPoint);
            UnitPoint end = new(copy.EndPoint);
            UnitPoint otherStart = new(otherCopy.StartPoint);
            UnitPoint otherEnd = new(otherCopy.EndPoint);
            UnitPoint corner;
            if (start.IsEqual(otherStart) || start.IsEqual(otherEnd))
            {
                corner = start;
            }
            else if (end.IsEqual(otherStart) || end.IsEqual(otherEnd))
            {
                corner = end;
            }
            else if (start.EqualsInPrecision(otherStart, 0.001) || end.EqualsInPrecision(otherStart, 0.001) || otherEnd.EqualsInPrecision(start, 0.001) || otherEnd.EqualsInPrecision(end, 0.001))
            {
                corner = LineHelper.LinesIntersectPoint(start, end, otherStart, otherEnd, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            }
            else
            {
                return null;
            }
            if (corner == UnitPoint.Empty || await AskDistances().ConfigureAwait(true) is not { } cut)
            {
                return null;
            }

            double length = Length(copy) - cut.First;
            double otherLength = Length(otherCopy) - cut.Second;
            if (length < 0.0 || !(otherLength >= 0.0))
            {
                await ShowTooLarge().ConfigureAwait(true);
                return null;
            }

            // Each new line leaves its shortened edge at a right angle; the two meet at the step.
            UnitPoint otherCut = Shorten(copy, PointHelper.Distance(end, corner) > PointHelper.Distance(start, corner), length);
            turned.RotateShape(90.0, otherCut);
            UnitPoint secondCut = Shorten(otherCopy, !(PointHelper.Distance(otherStart, corner) > PointHelper.Distance(otherEnd, corner)), otherLength);
            otherTurned.RotateShape(90.0, secondCut);
            UnitPoint step = LineHelper.FindApparentIntersectPoint(turned.LineParam.StartPoint, turned.LineParam.EndPoint, otherTurned.LineParam.StartPoint, otherTurned.LineParam.EndPoint, requireOnFirst: true, requireOnSecond: true);
            if (step == UnitPoint.Empty)
            {
                return null;
            }

            first.StartPoint = copy.StartPoint;
            first.EndPoint = copy.EndPoint;
            second.StartPoint = otherCopy.StartPoint;
            second.EndPoint = otherCopy.EndPoint;
            return
            [
                (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherCut, step)),
                (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(secondCut, step)),
            ];
        }
    }
}
