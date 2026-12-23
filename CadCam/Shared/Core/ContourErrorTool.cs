using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam
{
    public class ContourErrorTool : IDrawObject
    {
        [field: CompilerGenerated]
        public ErrorToolType ErrorToolType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public ContourErrorParameter ErrorParameter => (ContourErrorParameter)ShapeParam;

        internal IReadOnlyList<IDrawObject>? InspectedSources { get; set; }

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ErrorTool;

        public override int MaxDrawingPoints => 0;

        protected static double Opacity => 0.2;

        protected ContourErrorTool(ErrorToolType errorToolType1, ContourErrorParameter errorParameterV70)
        {
            ErrorToolType = errorToolType1;
            ShapeParam = errorParameterV70;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            return null;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            if (ErrorParameter == null)
            {
                return;
            }

            if (ErrorParameter.OverlayGeometry is { } marker)
            {
                Pen pen = new(DisplayColors.ErrorBrush, strokeWidth);
                ImmutableSolidColorBrush fill = new(Colors.Red, Opacity);
                System.ArgumentNullException.ThrowIfNull(target);
                target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, marker, strokeWidth), context =>
                {
                    context.DrawGeometry(null, pen, marker);
                    context.DrawGeometry(fill, null, marker);
                }, EdgeMode.Antialias);
            }
            foreach (IDrawObject item in ErrorParameter.InnerDrawingObjects ?? [])
            {
                item?.DrawShapeDx(target, canvas, DisplayBrushes.ErrorBrush, strokeStyle, strokeWidth);
            }
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return ErrorParameter?.OuterDrawingObject is not { } outer ? RectangleF.Empty : outer.GetBoundingRect();
        }

        public override Envelope GetEnvelope()
        {
            return ErrorParameter?.OuterDrawingObject is not { } outer ? new Envelope() : outer.GetEnvelope();
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            return ErrorParameter?.OuterDrawingObject?.GetCenterPoint() ?? UnitPoint.Empty;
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
            return [];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return ErrorParameter?.OuterDrawingObject?.GetNearestPointOnShape(referencePoint, type) ?? UnitPoint.Empty;
        }

        public override UnitPoint Minimum()
        {
            return ErrorParameter?.OuterDrawingObject?.Minimum() ?? UnitPoint.Empty;
        }

        public override UnitPoint Maximum()
        {
            return ErrorParameter?.OuterDrawingObject?.Maximum() ?? UnitPoint.Empty;
        }
    }
}
