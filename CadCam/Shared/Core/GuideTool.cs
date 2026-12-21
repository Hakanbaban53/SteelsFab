using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class GuideTool : IDrawObject
    {
        public GuideParameter GuideParam => (GuideParameter)ShapeParam;

        [ProtoMember(2)]
        private CommonEnums.GuideType mGuideType { get; set; }

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => method_0();

        public override int MaxDrawingPoints => -1;

        private GuideTool(GuideParameter guideParameter_0)
        {
            mGuideType = guideParameter_0.GuideType;
            ShapeParam = new GuideParameter(guideParameter_0);
        }

        public static bool IsExistOnCanvas(CommonCanvas wpfcommonCanvas0, CommonEnums.eShape eShape0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            return wpfcommonCanvas0.DataModel.TemporaryLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.ObjectType == eShape0) != null;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (GuideParam?.GuideObjects.IsNullOrEmpty() != false)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (IDrawObject guideObject in GuideParam.GuideObjects)
            {
                if (guideObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
                }
            }
            return endpoints;
        }

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            return new GuideTool((GuideParameter)GuideParam.CloneParameter())
            {
                mGuideType = mGuideType
            };
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle strokeStyle, float strokeWidth)
        {
            if (GuideParam.GuideObjects == null)
            {
                return;
            }

            Pen pen = new(lineBrush, strokeWidth);
            ImmutableSolidColorBrush fill = new(((ISolidColorBrush)lineBrush).Color, 0.5);
            foreach (IDrawObject guideObject in GuideParam.GuideObjects)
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
            return GuideParam?.GuideObjects.IsNullOrEmpty() == false
                ? RectangleHelper.GetFullBoundingRectangle(GuideParam.GuideObjects)
                : RectangleF.Empty;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_4(GetPolylinePoints(isAllPoints: false));
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return GuideParam?.GuideObjects?.Any(guideObject => guideObject?.GetPointInShape(canvas, point) == true) == true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            if (GuideParam?.GuideObjects.IsNullOrEmpty() != false)
            {
                return -1;
            }

            for (int index = 0; index < GuideParam.GuideObjects.Count; index++)
            {
                int pointIndex = GuideParam.GuideObjects[index]?.IsHitPoint(canvas, pointToCheck) ?? -1;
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

        public override Entity? GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return GuideParam?.GuideObjects.IsNullOrEmpty() != false
                ? []
                : [.. GuideParam.GuideObjects
                .Where(guideObject => guideObject != null)
                .SelectMany(guideObject => guideObject.GetPolylinePoints(isAllPoints) ?? [])];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            if (GuideParam?.GuideObjects.IsNullOrEmpty() != false)
            {
                return UnitPoint.Empty;
            }

            List<UnitPoint> candidates = [.. GuideParam.GuideObjects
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

        public static GuideTool GetGuide(GuideParameter guideParameter0)
        {
            return new GuideTool(guideParameter0);
        }

        public static void RemoveGuideFromCanvas(CommonCanvas wpfcommonCanvas0, CommonEnums.eShape eShape0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.DataModel.TemporaryLayer.GuideObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == eShape0 || idrawObject_0 is GuideLineTool).ToList().ForEach(wpfcommonCanvas0.DataModel.TemporaryLayer.DeleteGuideObject);
        }

        public static void RemoveGuideFromCanvas(CommonCanvas wpfcommonCanvas0, GuideTool? guideTool0)
        {
            if (guideTool0 != null)
            {
                ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
                wpfcommonCanvas0.DataModel.TemporaryLayer.DeleteGuideObject(guideTool0);
            }
        }

        private CommonEnums.eShape method_0()
        {
            CommonEnums.eShape result = CommonEnums.eShape.CommonCutGuide;
            switch (mGuideType)
            {
                case CommonEnums.GuideType.CommonCutGuide:
                    result = CommonEnums.eShape.CommonCutGuide;
                    break;
                case CommonEnums.GuideType.CommonCutLeadGuide:
                    result = CommonEnums.eShape.CommonCutLeadGuide;
                    break;
                case CommonEnums.GuideType.CommonCutLeadDirectionGuide:
                    result = CommonEnums.eShape.CommonCutLeadDirectionGuide;
                    break;
                default:
                    break;
            }
            return result;
        }
    }
}
