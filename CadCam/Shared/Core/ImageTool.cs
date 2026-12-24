using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CommonResources;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia;
using Avalonia.Media;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal sealed class ImageTool : IDrawObject, IDisposable
    {
        public ImageParameter ImageParameter => (ImageParameter)ShapeParam;

        public override bool IsCloseShape => true;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Image;

        public override int MaxDrawingPoints => 4;

        public ImageTool(ImageParameter imageParameter0)
        {
            ShapeParam = imageParameter0;
        }

        public static ImageTool GetImageTool(ImageParameter imageParameter0)
        {
            return new ImageTool(imageParameter0);
        }

        public void Dispose()
        {
            ImageParameter.Dispose();
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = ImageParameter?.Points ?? [];
            if (points.Length < 2)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            for (int index = 0; index < points.Length; index++)
            {
                endpoints.Add(new EndPointsInfo(points[index], points[(index + 1) % points.Length]));
            }

            return endpoints;
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            return new ImageTool((ImageParameter)ImageParameter.CloneParameter());
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            Method0(target, canvas, target.StrokeWidth);
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            Method0(target, canvas, strokeWidth);
        }

        public override string GetInfoAsString()
        {
            return string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}: {1}={2} | {3}={4} | {5}={6} | {7}={8}%", CustomResourceManager.GetUIMessage("IMAGE"), CustomResourceManager.GetUIMessage("NAME"), ImageParameter.FileName, CustomResourceManager.GetUIMessage("HEIGHT"), ImageParameter.FixedBoundingRectangle.Height, CustomResourceManager.GetUIMessage("WIDTH"), ImageParameter.FixedBoundingRectangle.Width, CustomResourceManager.GetUIMessage("TRANSPARENCY"), ImageParameter.Opacity.ToPercentage(2));
        }

        public override RectangleF GetRectangle()
        {
            return ImageParameter.DisplayBoundingRectangle.GetRectangle();
        }

        public override Envelope GetEnvelope()
        {
            return ImageParameter.DisplayBoundingRectangle.GetEnvelope();
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return ImageParameter != null && RectangleHelper.IsPointInsideRectangle(ImageParameter.DisplayBoundingRectangle, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            return ImageParameter?.DisplayBoundingRectangle.GetCenterPoint() ?? UnitPoint.Empty;
        }

        public override void Move(UnitPoint offSet)
        {
            ShapeParam.AddOffset(offSet);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            ImageParameter.Rotate(degree, referencePoint);
        }

        public void Scale(double double0, double double1)
        {
            ImageParameter.Scale(double0, double1);
        }

        public void Scale(UnitPoint unitPoint0, double double0, double double1)
        {
            ImageParameter.Scale(unitPoint0, double0, double1);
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
            return ImageParameter?.Points ?? [];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            List<UnitPoint> points = [.. GetPolylinePoints(isAllPoints: false)];
            return points.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, points);
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(ImageParameter.Points.Min(unitPoint_0 => unitPoint_0.XWhole), ImageParameter.Points.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(ImageParameter.Points.Max(unitPoint_0 => unitPoint_0.XWhole), ImageParameter.Points.Max(unitPoint_0 => unitPoint_0.YWhole));
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            if (snapPointSettings.VertexSnapPointEnable)
            {
                List<UnitPoint> list2 = [.. ShapeParam.Points];
                for (int i = 0; i < list2.Count; i++)
                {
                    UnitPoint unitPoint_0 = list2[i];
                    if (!list.Exists(isnapPoint_0 => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
                    {
                        list.Add(new VertextSnapPoint(this, unitPoint_0));
                    }
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                list.Add(new CenterSnapPoint(this, ImageParameter.DisplayBoundingRectangle.GetCenterPoint()));
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            List<UnitPoint> list2 = [.. ShapeParam.Points];
            for (int i = 0; i < list2.Count; i++)
            {
                UnitPoint unitPoint_0 = list2[i];
                if (!list.Exists(isnapPoint_0 => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
                {
                    list.Add(new VertextSnapPoint(this, unitPoint_0));
                }
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [new CenterSnapPoint(this, ImageParameter.DisplayBoundingRectangle.GetCenterPoint())];
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
        }

        public override void OnDeSelect()
        {
            ImageParameter.ResetOpacity();
            base.OnDeSelect();
        }

        public void ResetOpacity()
        {
            ImageParameter.ResetOpacity();
        }

        public void UpdateOpacity(double double0)
        {
            ImageParameter.UpdateOpacity(double0);
        }

        public void CommitOpacity()
        {
            ImageParameter.CommitOpacity();
        }

        internal void DrawRaster(DrawingContext context, IPen? outline = null, bool rotate = true)
        {
            if (GetRaster(rotate) is not { } raster)
            {
                return;
            }

            using DrawingContext.PushedState transform = context.PushTransform(raster.Rotation);
            if (raster.Fill != null)
            {
                context.FillRectangle(raster.Fill, raster.Bounds);
            }

            if (outline != null)
            {
                context.DrawRectangle(outline, raster.Bounds);
            }
        }

        internal Drawing? RecordRaster()
        {
            return GetRaster(rotate: true) is not { Fill: not null } raster
                ? null
                : (Drawing)new DrawingGroup
                {
                    Transform = new MatrixTransform(raster.Rotation),
                    Children = { new GeometryDrawing { Brush = raster.Fill, Geometry = new RectangleGeometry(raster.Bounds) } }
                };
        }

        private (Rect Bounds, Matrix Rotation, ImageBrush? Fill)? GetRaster(bool rotate)
        {
            ImageParameter parameter = ImageParameter;
            if (parameter?.CanvasImage is not { } bitmap)
            {
                return null;
            }

            RectangleF rectangle = parameter.FixedBoundingRectangle;
            Rect bounds = new(rectangle.X, -rectangle.Bottom, rectangle.Width, rectangle.Height);
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return null;
            }

            double angle = parameter.RotationAngle;
            Matrix rotation = rotate && !double.IsNaN(angle)
                ? Matrix.CreateRotation(ConversionHelper.DegressToRadians(angle),
                    CanvasContour.ToContourPoint(parameter.DisplayBoundingRectangle.GetCenterPoint()))
                : Matrix.Identity;
            ImageBrush? fill = parameter.Opacity.GreaterOrEqualsInPrecision4(0.05)
                ? new ImageBrush(bitmap) { Stretch = Stretch.Fill, Opacity = parameter.Opacity }
                : null;
            return (bounds, rotation, fill);
        }

        private void Method0(CanvasRenderTarget target, ICanvas canvas, float float_0)
        {
            if (ImageParameter?.CanvasImage == null)
            {
                return;
            }
            SetMouseHover(isTrue: false);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            Pen? outline = IsSelected || IsMouseHover ? new Pen(colors.GetBrush(colors.SelectedObjectColor), float_0) : null;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                DrawRaster(context, outline);
            }

            target.DrawAvaloniaLayer(drawing, float_0);
            if (outline != null)
            {
                Method_1(target, canvas);
            }
        }

        private void Method_1(CanvasRenderTarget target, ICanvas canvas)
        {
            if (canvas.Type != CommonEnums.CanvasType.CAD)
            {
                return;
            }
            CadCanvas wPFCadCanvas = (CadCanvas)canvas;
            if (!CanDrawCADSnapPoints(wPFCadCanvas) || !CanDrawCADSnapPointsForCurrentObject() || !wPFCadCanvas.CanDrawNonCalculativeSnapPoints(this))
            {
                return;
            }
            List<ISnapPoint> snapPoints = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, canvas.ConfigurationSettings.SnapPointSettings, wPFCadCanvas.MousePoint, wPFCadCanvas.NewDrawingObject);
            if (snapPoints.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < snapPoints.Count; i++)
            {
                if (snapPoints[i] != null)
                {
                    if (wPFCadCanvas.SnapPoint != null && snapPoints[i].SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
                    {
                        snapPoints[i].IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
                    }
                    Display.DrawSnapPoint(target, snapPoints[i]);
                }
            }
        }

    }
}
