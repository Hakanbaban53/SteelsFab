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
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class MTextTool : IDrawObject
    {
        public MTextParameter MTextParam => (MTextParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.MText;

        public override int MaxDrawingPoints => 4;

        public override bool IsCloseShape => true;

        private MTextTool(MTextParameter mtextParameter_0)
        {
            ShapeParam = new MTextParameter(mtextParameter_0);
        }

        public static MTextTool GetMText(MTextParameter mtextParameter0)
        {
            return new MTextTool(mtextParameter0);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("TEXT") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "= {0},{1} | " + CustomResourceManager.GetUIMessage("TEXT") + "= {2}", MTextParam.FirstPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), MTextParam.SecondPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), MTextParam.Text);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetMText(MTextParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(MTextParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(MTextParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            foreach (IDrawObject lstShapePolyLine in MTextParam.lstShapePolyLines)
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

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            if (MTextParam.lstShapePolyLines.Count > 0)
            {
                MTextParam.lstShapePolyLines.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
                });
            }
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            foreach (IDrawObject lstShapePolyLine in MTextParam.lstShapePolyLines)
            {
                lstShapePolyLine.RotateShape(degree, referencePoint);
            }
            MTextParam.Angle += degree;
            ShapeParam.Points = array;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(MTextParam.Points.Min(unitPoint_0 => unitPoint_0.XWhole), MTextParam.Points.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(MTextParam.Points.Max(unitPoint_0 => unitPoint_0.XWhole), MTextParam.Points.Max(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            MTextParam.ScalePoint = new PointF(scaleSize.Width, scaleSize.Height);
            ShapeParam.Points = array;
        }

        public override UnitPoint GetCenterPoint()
        {
            return MTextParam.FirstPoint;
        }

        internal override Entity GetDXFEntity()
        {
            return new DXFLibrary.MText(DxfContent, MTextParam.FirstPoint.XWhole, MTextParam.FirstPoint.YWhole,
                MTextParam.FontSize, 1, MTextParam.Angle, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            if (MTextParam.lstShapePolyLines.Count == 0)
            {
                CalculatePoints();
            }
            List<IDrawObject> lstShapePolyLines = MTextParam.lstShapePolyLines;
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
            MTextParam.MidPoint12 = LineHelper.LineMidpoint(ShapeParam.Points[0], ShapeParam.Points[1]);
            MTextParam.MidPoint23 = LineHelper.LineMidpoint(ShapeParam.Points[3], ShapeParam.Points[0]);
            MTextParam.MidPoint34 = LineHelper.LineMidpoint(ShapeParam.Points[1], ShapeParam.Points[2]);
            MTextParam.MidPoint41 = LineHelper.LineMidpoint(ShapeParam.Points[2], ShapeParam.Points[3]);
            MTextParam.CalculatePoints();
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return UnitPoint.Empty;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        private string DxfContent => MTextParam.ContainsDxfFormatting ? MTextParam.Text ?? throw new UnreachableException("Text has no value.") : DXFLibrary.MText.EncodePlainText(MTextParam.Text ?? string.Empty);

        public override EntityObject GetNetDXFEntity()
        {
            return new netDxf.Entities.MText
            {
                Position = new Vector3(MTextParam.FirstPoint.XWhole, MTextParam.FirstPoint.YWhole, 0),
                Rotation = MTextParam.Angle,
                Height = MTextParam.FontSize,
                Color = new AciColor(OperationMode.ToColorCode()),
                AttachmentPoint = MTextAttachmentPoint.TopLeft,
                Value = DxfContent
            };
        }
    }
}
