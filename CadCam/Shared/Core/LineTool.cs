using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;
using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class LineTool : IDrawObject
    {
        public LineParameter LineParam => (LineParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Line;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => false;

        public LineTool()
        {
        }

        private LineTool(LineParameter lineParameter_0)
        {
            ShapeParam = new LineParameter(lineParameter_0);
        }

        public static LineTool GetLine(LineParameter lineParameter0)
        {
            LineTool lineTool = new(lineParameter0);
            ArgumentNullException.ThrowIfNull(lineParameter0);
            lineParameter0.CloneExtraPropertiesTo(lineTool.LineParam);
            return lineTool;
        }

        public override string GetInfoAsString()
        {
            UnitPoint centerPoint = GetCenterPoint();
            return string.Format(System.Globalization.CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("LINE") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={4}  : {5} | " + CustomResourceManager.GetUIMessage("LENGTH") + "={6} | " + CustomResourceManager.GetUIMessage("ANGLE") + "={7}", LineParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), centerPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), centerPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.Length.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.Angle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
        }

        protected override IDrawObject CloneMembers()
        {
            LineTool line = GetLine(LineParam);
            line.OperationMode = OperationMode;
            return line;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw != 0 ? CommonEnums.eDrawObjectMouseDown.DoneRepeat : CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(LineParam.StartPoint, LineParam.EndPoint);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_0(LineParam.StartPoint, LineParam.EndPoint);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return LineHelper.IsPointInLine(LineParam.StartPoint, LineParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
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
            Display.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineParam.StartPoint, LineParam.EndPoint);
        }

        public override UnitPoint GetCenterPoint()
        {
            return LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint);
        }

        public override Entity GetDXFEntity()
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            return new DXFLibrary.Line("0", LineParam.StartPoint.XWhole, LineParam.StartPoint.YWhole, LineParam.EndPoint.XWhole, LineParam.EndPoint.YWhole, OperationMode.ToColorCode(), markgroupIdInCommentFormat);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            string text = string.Empty;
            if (ShapeParam.HasBevel())
            {
                text = ExportGCodeCommand.GetBevelString(ShapeParam.Bevel, ShapeParam.Bevel.CAxisStartAngle, bevelCutting);
            }
            string string_ = ("G01 X" + Math.Round(ShapeParam.Points[1].X, 1) + " Y" + Math.Round(ShapeParam.Points[1].Y, 1) + text).Trim();
            sr.WriteGcodeLine(string_);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return ShapeParam.Points;
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            LineParameter shapeParam = OffsetHelper.OffsetLine(LineParam, offsetBy, isInsideOffset, closeShape);
            return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint((LineParam.StartPoint.XWhole < LineParam.EndPoint.XWhole) ? LineParam.StartPoint.XWhole : LineParam.EndPoint.XWhole, (LineParam.StartPoint.YWhole < LineParam.EndPoint.YWhole) ? LineParam.StartPoint.YWhole : LineParam.EndPoint.YWhole);
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint((LineParam.StartPoint.XWhole > LineParam.EndPoint.XWhole) ? LineParam.StartPoint.XWhole : LineParam.EndPoint.XWhole, (LineParam.StartPoint.YWhole > LineParam.EndPoint.YWhole) ? LineParam.StartPoint.YWhole : LineParam.EndPoint.YWhole);
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            LXDEntity lXDEntity = new(CommonEnums.eShape.Point);
            lXDEntity.AddCordinate(ShapeParam.Points[1]);
            ArgumentNullException.ThrowIfNull(list);
            list.Add(lXDEntity);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [new EndPointsInfo(LineParam.StartPoint, LineParam.EndPoint)];
            return list;
        }

        public override EntityObject GetNetDXFEntity()
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            netDxf.Entities.Line line = DxfGeometry.CreateLine(LineParam.StartPoint, LineParam.EndPoint);
            line.Color = new AciColor(OperationMode.ToColorCode());
            line.SetDxfComment(markgroupIdInCommentFormat);
            return line;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                list.Add(new VertextSnapPoint(this, LineParam.StartPoint));
                list.Add(new VertextSnapPoint(this, LineParam.EndPoint));
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                if (snapPointSettings.MidPointSnapPointEnable)
                {
                    list.Add(new MidPointSnapPoint(this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint)));
                }
                if (snapPointSettings.SnapPointEnable)
                {
                    if (snapPointSettings.PerpendicularSnapPointEnable)
                    {
                        UnitPoint unitPoint = SnapPointHelper.FindPerpendicularSnap(canvas, newDrawingObject, this, mousePoint);
                        if (unitPoint != UnitPoint.Empty)
                        {
                            list.Add(new PerpendicularSnapPoint(this, unitPoint));
                        }
                    }
                    if (snapPointSettings.NearestSnapPointEnable)
                    {
                        UnitPoint unitPoint2 = SnapPointHelper.FindDirectionalSnap(canvas, newDrawingObject, this);
                        if (unitPoint2 != UnitPoint.Empty)
                        {
                            list.Add(new NearestSnapPoint(this, unitPoint2));
                        }
                    }
                    if (snapPointSettings.IntersectSnapPointEnable && canvas?.DataModel.ActiveDrawingObjects.Count >= 2)
                    {
                        list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
                    }
                }
            }
            else if (snapPointSettings.MidPointSnapPointEnable)
            {
                VertextSnapPoint item = new(this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint));
                list.Add(item);
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [new VertextSnapPoint(this, LineParam.StartPoint), new VertextSnapPoint(this, LineParam.EndPoint)];
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [];
            VertextSnapPoint item = new(this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint));
            list.Add(item);
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }
    }
}
