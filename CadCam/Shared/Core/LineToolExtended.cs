using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam
{
    public class LineToolExtended : IDrawObject
    {
        public LineExtendedParameter LineExtendedParam => (LineExtendedParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Line;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => false;

        private LineToolExtended(LineExtendedParameter lineExtendedParameter_0)
        {
            ShapeParam = new LineExtendedParameter(lineExtendedParameter_0);
        }

        private LineToolExtended(UnitPoint unitPoint_0)
        {
            ShapeParam = new LineExtendedParameter(unitPoint_0, UnitPoint.Empty);
        }

        public static LineToolExtended GetLine(LineExtendedParameter lineExtendedParameter_0)
        {
            return new LineToolExtended(lineExtendedParameter_0);
        }

        public override string GetInfoAsString()
        {
            return $"Line : StartPoint= {LineExtendedParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture)},{LineExtendedParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture)} | EndPoint= {LineExtendedParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture)},{LineExtendedParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture)}";
        }

        protected override IDrawObject CloneMembers()
        {
            return GetLine(LineExtendedParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw == 0)
            {
                return CommonEnums.eDrawObjectMouseDown.Continue;
            }
            return CommonEnums.eDrawObjectMouseDown.DoneRepeat;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_0(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return LineHelper.IsPointInLine(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint PointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), PointToCheck))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = num;
            return PointToEdit;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.Instance.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(
                Math.Min(LineExtendedParam.StartPoint.XWhole, LineExtendedParam.EndPoint.XWhole),
                Math.Min(LineExtendedParam.StartPoint.YWhole, LineExtendedParam.EndPoint.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(
                Math.Max(LineExtendedParam.StartPoint.XWhole, LineExtendedParam.EndPoint.XWhole),
                Math.Max(LineExtendedParam.StartPoint.YWhole, LineExtendedParam.EndPoint.YWhole));
        }

        public override UnitPoint GetCenterPoint()
        {
            return LineHelper.LineMidpoint(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
        }

        public override Entity GetDXFEntity()
        {
            return new DXFLibrary.Line("0", LineExtendedParam.StartPoint.XWhole, LineExtendedParam.StartPoint.YWhole, LineExtendedParam.EndPoint.XWhole, LineExtendedParam.EndPoint.YWhole, OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            sr.Write("G00 X" + ShapeParam.Points[0].X + " Y" + ShapeParam.Points[0].Y + " \n");
            double num = 10.0;
            sr.Write("G01 X" + ShapeParam.Points[1].X + " Y" + ShapeParam.Points[1].Y + " F" + num + " \n");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return ShapeParam.Points;
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return LineHelper.LineMidpoint(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return new List<EndPointsInfo>
            {
                new(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint, CommonEnums.eShape.Line)
            };
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Line line = new(new Vector2(LineExtendedParam.StartPoint.XWhole, LineExtendedParam.StartPoint.YWhole), new Vector2(LineExtendedParam.EndPoint.XWhole, LineExtendedParam.EndPoint.YWhole));
            line.Color = new AciColor(OperationMode.ToColorCode());
            return line;
        }
    }
}
