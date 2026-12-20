using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam
{
    public class ContourErrorTool : IDrawObject
    {
        [CompilerGenerated]
        private ErrorToolType errorToolType_0;

        public ErrorToolType ErrorToolType
        {
            [CompilerGenerated]
            get
            {
                return errorToolType_0;
            }
            [CompilerGenerated]
            private set
            {
                errorToolType_0 = value;
            }
        }

        public ContourErrorParameter ErrorParameter => (ContourErrorParameter)ShapeParam;

        internal IReadOnlyList<IDrawObject> InspectedSources { get; set; }

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ErrorTool;

        public override int MaxDrawingPoints => 0;

        protected double Opacity => 0.2;

        protected ContourErrorTool(ErrorToolType errorToolType_1, ContourErrorParameter errorParameterV7_0)
        {
            ErrorToolType = errorToolType_1;
            ShapeParam = errorParameterV7_0;
        }

        public override List<EndPointsInfo> GetEndPointsInfo() => [];

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            return null;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus() => CommonEnums.eDrawObjectMouseDown.Done;

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            if (ErrorParameter == null)
            {
                return;
            }

            if (ErrorParameter.OverlayGeometry is { } marker)
            {
                Pen pen = new(DisplayColors.ErrorBrush, strokeWidth);
                ImmutableSolidColorBrush fill = new(Avalonia.Media.Colors.Red, Opacity);
                target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, marker, strokeWidth), context =>
                {
                    context.DrawGeometry(null, pen, marker);
                    context.DrawGeometry(fill, null, marker);
                }, Avalonia.Media.EdgeMode.Antialias);
            }
            foreach (IDrawObject item in ErrorParameter.InnerDrawingObjects ?? [])
            {
                item?.DrawShapeDx(target, canvas, target.DisplayBrush.ErrorBrush, strokeStyle, strokeWidth);
            }
        }

        public override string GetInfoAsString() => string.Empty;

        public override RectangleF GetRectangle()
        {
            if (ErrorParameter?.OuterDrawingObject is not { } outer)
            {
                return RectangleF.Empty;
            }

            return outer.GetBoundingRect();
        }

        public override Envelope GetEnvelope()
        {
            if (ErrorParameter?.OuterDrawingObject is not { } outer)
            {
                return new Envelope();
            }

            return outer.GetEnvelope();
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return -1;
        }

        public override UnitPoint GetCenterPoint() => ErrorParameter?.OuterDrawingObject?.GetCenterPoint() ?? UnitPoint.Empty;

        public override Entity GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return new UnitPoint[0];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type) =>
            ErrorParameter?.OuterDrawingObject?.GetNearestPointOnShape(referencePoint, type) ?? UnitPoint.Empty;

        public override UnitPoint Minimum() => ErrorParameter?.OuterDrawingObject?.Minimum() ?? UnitPoint.Empty;

        public override UnitPoint Maximum() => ErrorParameter?.OuterDrawingObject?.Maximum() ?? UnitPoint.Empty;
    }
}
