using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CommonResources;
using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class TextTool : IDrawObject
    {
        public TextParameter TextParam => (TextParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Text;

        public override int MaxDrawingPoints => 4;

        public override bool IsCloseShape => true;

        private TextTool(TextParameter textParameter_0)
        {
            ShapeParam = new TextParameter(textParameter_0);
        }

        public static TextTool GetText(TextParameter textParameter0)
        {
            return new TextTool(textParameter0);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("TEXT") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "= {0},{1} | " + CustomResourceManager.GetUIMessage("TEXT") + "= {2}", TextParam.FirstPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), TextParam.SecondPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), TextParam.Text);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetText(TextParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(TextParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(TextParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            foreach (IDrawObject lstShapePolyLine in TextParam.lstShapePolyLines)
            {
                if (lstShapePolyLine.GetPointInShape(canvas, point))
                {
                    return true;
                }
            }
            return false;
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

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            DrawingGroup drawing = CanvasObjectDrawing.Record([this], lineBrush, strokeWidth);
            ArgumentNullException.ThrowIfNull(target);
            target.DrawAvaloniaLayer(drawing, strokeWidth, EdgeMode.Antialias);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            foreach (IDrawObject lstShapePolyLine in TextParam.lstShapePolyLines)
            {
                lstShapePolyLine.RotateShape(degree, referencePoint);
            }
            TextParam.Angle += degree;
            ShapeParam.Points = array;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(TextParam.Points.Min(unitPoint_0 => unitPoint_0.XWhole), TextParam.Points.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(TextParam.Points.Max(unitPoint_0 => unitPoint_0.XWhole), TextParam.Points.Max(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            TextParam.ScalePoint = new PointF(scaleSize.Width, scaleSize.Height);
            ShapeParam.Points = array;
        }

        public override UnitPoint GetCenterPoint()
        {
            return TextParam.FirstPoint;
        }

        internal override Entity GetDXFEntity()
        {
            return new DXFLibrary.Text((TextParam.Text ?? throw new UnreachableException("Text has no value.")).Replace('°'.ToString(), "%%d", StringComparison.Ordinal).Replace('Ø'.ToString(), "%%c", StringComparison.Ordinal), TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, TextParam.FontSize, TextParam.XScaleFactor, TextParam.Angle, TextParam.ObliqueAngle, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            if (TextParam.lstShapePolyLines.Count == 0)
            {
                CalculatePoints();
            }
            List<IDrawObject> lstShapePolyLines = TextParam.lstShapePolyLines;
            List<UnitPoint> list = [];
            foreach (IDrawObject item in lstShapePolyLines)
            {
                list.AddRange(item.ShapeParam.Points);
            }
            return [.. list];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public void CalculatePoints()
        {
            TextParam.MidPoint12 = LineHelper.LineMidpoint(ShapeParam.Points[0], ShapeParam.Points[1]);
            TextParam.MidPoint23 = LineHelper.LineMidpoint(ShapeParam.Points[3], ShapeParam.Points[0]);
            TextParam.MidPoint34 = LineHelper.LineMidpoint(ShapeParam.Points[1], ShapeParam.Points[2]);
            TextParam.MidPoint41 = LineHelper.LineMidpoint(ShapeParam.Points[2], ShapeParam.Points[3]);
            TextParam.CalculatePoints();
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return UnitPoint.Empty;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Text text = new()
            {
                Value = TextParam.Text,
                Position = new Vector3(TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, 0.0),
                Rotation = TextParam.Angle,
                Layer = new netDxf.Tables.Layer("0"),
                Height = TextParam.FontSize,
                Color = new AciColor(OperationMode.ToColorCode())
            };
            return text;
        }

        internal Entity GetDimensionDXFEntity()
        {
            return new DXFLibrary.Text((TextParam.Text ?? throw new UnreachableException("Text has no value.")).Replace('°'.ToString(), "%%d", StringComparison.Ordinal).Replace('Ø'.ToString(), "%%c", StringComparison.Ordinal), TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, Math.Abs(TextParam.FourthPoint.YWhole - TextParam.FirstPoint.YWhole), TextParam.XScaleFactor, TextParam.Angle, TextParam.ObliqueAngle, "0", OperationMode.ToColorCode(), "SerifStyle");
        }

        public EntityObject GetNetDimensionDXFEntity()
        {
            TextStyle style = new("SerifStyle", "Microsoft Sans Serif.ttf");
            netDxf.Entities.Text text = new()
            {
                Value = TextParam.Text,
                Position = new Vector3(TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, 0.0),
                Rotation = TextParam.Angle,
                Layer = new netDxf.Tables.Layer("0"),
                Height = TextParam.FontSize,
                Color = new AciColor(OperationMode.ToColorCode()),
                Style = style
            };
            return text;
        }

    }
}
