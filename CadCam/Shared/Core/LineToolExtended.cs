using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;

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

        public static LineToolExtended GetLine(LineExtendedParameter lineExtendedParameter0)
        {
            return new LineToolExtended(lineExtendedParameter0);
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
            return PointToDraw == 0 ? CommonEnums.eDrawObjectMouseDown.Continue : CommonEnums.eDrawObjectMouseDown.DoneRepeat;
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
            ArgumentNullException.ThrowIfNull(canvas);
            return LineHelper.IsPointInLine(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
            Display.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineExtendedParam.StartPoint, LineExtendedParam.EndPoint);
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

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            ArgumentNullException.ThrowIfNull(sr);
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
            return
            [
                new(LineExtendedParam.StartPoint, LineExtendedParam.EndPoint)
            ];
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Line line = new(new Vector2(LineExtendedParam.StartPoint.XWhole, LineExtendedParam.StartPoint.YWhole), new Vector2(LineExtendedParam.EndPoint.XWhole, LineExtendedParam.EndPoint.YWhole))
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            return line;
        }
    }
}
