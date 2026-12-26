using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class GuideTool : IDrawObject
    {
        public GuideParameter GuideParam => (GuideParameter)ShapeParam;

        [ProtoMember(2)]
        [LegacyName("mGuideType")]
        private CommonEnums.GuideType GuideType { get; set; }

        public override bool IsCloseShape => false;

        public override CommonEnums.EShape ObjectType => GuideType switch
        {
            CommonEnums.GuideType.CommonCutGuide => CommonEnums.EShape.CommonCutGuide,
            CommonEnums.GuideType.CommonCutLeadGuide => CommonEnums.EShape.CommonCutLeadGuide,
            CommonEnums.GuideType.CommonCutLeadDirectionGuide => CommonEnums.EShape.CommonCutLeadDirectionGuide,
            _ => CommonEnums.EShape.CommonCutGuide
        };

        public override int MaxDrawingPoints => -1;

        private GuideTool(GuideParameter guideParameter)
        {
            GuideType = guideParameter.GuideType;
            ShapeParam = new GuideParameter(guideParameter);
        }

        public static bool IsExistOnCanvas(CommonCanvas commonCanvas, CommonEnums.EShape shape)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            ICanvasLayer layer = commonCanvas.DataModel.TemporaryLayer;
            return layer.GuideObjects.Exists(guide => guide.ObjectType == shape)
                || layer.Objects.Any(guide => guide.ObjectType == shape);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (GuideParam?.GuideObjects is not { Count: > 0 } guides)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (IDrawObject guideObject in guides)
            {
                if (guideObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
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
            return new GuideTool((GuideParameter)GuideParam.CloneParameter())
            {
                GuideType = GuideType
            };
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            if (GuideParam.GuideObjects is not { Count: > 0 } guides)
            {
                return;
            }

            ArgumentNullException.ThrowIfNull(lineBrush);
            Pen pen = new(lineBrush, strokeWidth);
            ImmutableSolidColorBrush fill = new(((ISolidColorBrush)lineBrush).Color, 0.5);
            foreach (IDrawObject guideObject in guides)
            {
                if (guideObject is not (CAMShapeTool or CloseShapeTool))
                {
                    guideObject?.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
                    continue;
                }
                if (CanvasContour.CreateGeometry(guideObject) is not { } geometry)
                {
                    continue;
                }

                ArgumentNullException.ThrowIfNull(target);
                target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, geometry, strokeWidth), context =>
                {
                    context.DrawGeometry(null, pen, geometry);
                    context.DrawGeometry(fill, null, geometry);
                }, EdgeMode.Antialias);
            }
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return GuideParam?.GuideObjects is { Count: > 0 } guides
                ? RectangleHelper.GetFullBoundingRectangle(guides)
                : RectangleF.Empty;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetPointsEnvelope(GetPolylinePoints(isAllPoints: false));
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return GuideParam?.GuideObjects?.Any(guideObject => guideObject?.GetPointInShape(canvas, point) == true) == true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            if (GuideParam?.GuideObjects is not { Count: > 0 } guides)
            {
                return -1;
            }

            for (int index = 0; index < guides.Count; index++)
            {
                int pointIndex = guides[index]?.IsHitPoint(canvas, pointToCheck) ?? -1;
                if (pointIndex >= 0)
                {
                    return pointIndex;
                }
            }
            return -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            RectangleF bounds = GetRectangle();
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
            return GuideParam?.GuideObjects is { Count: > 0 } guides
                ? [.. guides
                .Where(guideObject => guideObject != null)
                .SelectMany(guideObject => guideObject.GetPolylinePoints(isAllPoints) ?? [])]
                : [];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            if (GuideParam?.GuideObjects is not { Count: > 0 } guides)
            {
                return UnitPoint.Empty;
            }

            List<UnitPoint> candidates = [.. guides
                .Where(guideObject => guideObject != null)
                .Select(guideObject => guideObject.GetNearestPointOnShape(referencePoint, type))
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

        public static GuideTool GetGuide(GuideParameter guideParameter)
        {
            ArgumentNullException.ThrowIfNull(guideParameter);
            return new GuideTool(guideParameter);
        }

        public static void RemoveGuideFromCanvas(CommonCanvas commonCanvas, CommonEnums.EShape shape)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            commonCanvas.DataModel.TemporaryLayer.GuideObjects.Where(drawObject => drawObject.ObjectType == shape || drawObject is GuideLineTool).ToList().ForEach(commonCanvas.DataModel.TemporaryLayer.DeleteGuideObject);
        }

        public static void RemoveGuideFromCanvas(CommonCanvas commonCanvas, GuideTool? guideTool)
        {
            if (guideTool != null)
            {
                ArgumentNullException.ThrowIfNull(commonCanvas);
                commonCanvas.DataModel.TemporaryLayer.DeleteGuideObject(guideTool);
            }
        }

    }
}
