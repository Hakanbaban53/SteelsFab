using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class TextMarkTool : IDrawObject
    {
        public TextMarkParameters TextMarkToolParam => (TextMarkParameters)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.TextMark;

        public override int MaxDrawingPoints => -1;

        private TextMarkTool(TextMarkParameters textMarkParameters_0)
        {
            ShapeParam = textMarkParameters_0;
        }

        public static TextMarkTool GetTextmarkShape(TextMarkParameters textMarkParameters0)
        {
            return new TextMarkTool(textMarkParameters0);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
            {
                return;
            }
            foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
            {
                textMarkCloseShape.RotateShape(degree, referencePoint);
                textMarkCloseShape.UpdateMeasurementsAndLocation();
            }
        }

        public override void Move(UnitPoint offSet)
        {
            if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
            {
                return;
            }
            foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
            {
                if (!offSet.IsEmpty)
                {
                    textMarkCloseShape.Move(offSet);
                }
                textMarkCloseShape.UpdateMeasurementsAndLocation();
            }
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (TextMarkToolParam?.TextMarkCloseShapes.IsNullOrEmpty() != false)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (CloseShapeTool shape in TextMarkToolParam.TextMarkCloseShapes)
            {
                if (shape?.GetEndPointsInfo() is { } shapeEndpoints)
                {
                    endpoints.AddRange(shapeEndpoints);
                }
            }
            return endpoints;
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            IShapeParameter shapeParameter = ShapeParam.CloneParameter();
            return new TextMarkTool((TextMarkParameters)shapeParameter);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return TextMarkToolParam?.TextInputParameter?.Text ?? string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return GetBoundingRectWOThreshold();
        }

        public override RectangleF GetBoundingRectWOThreshold()
        {
            RectangleF result = default;
            return TextMarkToolParam != null && !TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty()
                ? RectangleHelper.GetBoundingRectangle(TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList())
                : result;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(GetPolylinePoints(isAllPoints: false));
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return TextMarkToolParam?.TextMarkCloseShapes?.Any(shape => shape?.GetPointInShape(canvas, point) == true) == true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            if (TextMarkToolParam?.TextMarkCloseShapes.IsNullOrEmpty() != false)
            {
                return -1;
            }

            foreach (CloseShapeTool shape in TextMarkToolParam.TextMarkCloseShapes)
            {
                int pointIndex = shape?.IsHitPoint(canvas, pointToCheck) ?? -1;
                if (pointIndex >= 0)
                {
                    return pointIndex;
                }
            }
            return -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            RectangleF bounds = GetBoundingRectWOThreshold();
            return bounds.IsEmpty ? UnitPoint.Empty : RectangleHelper.RectangleCenterPoint(bounds);
        }

        internal override Entity? GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return TextMarkToolParam?.TextMarkCloseShapes.IsNullOrEmpty() != false
                ? []
                : [.. TextMarkToolParam.TextMarkCloseShapes
                .Where(shape => shape != null)
                .SelectMany(shape => shape.GetPolylinePoints(isAllPoints) ?? [])];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            if (TextMarkToolParam?.TextMarkCloseShapes.IsNullOrEmpty() != false)
            {
                return UnitPoint.Empty;
            }

            List<UnitPoint> candidates = [.. TextMarkToolParam.TextMarkCloseShapes
                .Where(shape => shape != null)
                .Select(shape => shape.GetNearestPointOnShape(referencePoint, type))
                .Where(point => !point.IsEmpty && !point.IsNull)];
            return candidates.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, candidates);
        }

        public override UnitPoint Minimum()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            return points.Length == 0
                ? UnitPoint.Empty
                : new UnitPoint(points.Min(point => point.XWhole), points.Min(point => point.YWhole));
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            return points.Length == 0
                ? UnitPoint.Empty
                : new UnitPoint(points.Max(point => point.XWhole), points.Max(point => point.YWhole));
        }
    }
}
