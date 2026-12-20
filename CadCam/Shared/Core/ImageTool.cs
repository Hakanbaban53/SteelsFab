using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using Av = Avalonia;
using AvMedia = Avalonia.Media;
using Avalonia;
using Avalonia.Media;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class ImageTool : IDrawObject
    {
        public ImageParameter ImageParameter => (ImageParameter)ShapeParam;

        public override bool IsCloseShape => true;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Image;

        public override int MaxDrawingPoints => 4;

        public ImageTool(ImageParameter imageParameter_0)
        {
            ShapeParam = imageParameter_0;
        }

        public static ImageTool GetImageTool(ImageParameter imageParameter_0)
        {
            return new ImageTool(imageParameter_0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = ImageParameter?.Points ?? [];
            if (points.Length < 2)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = new();
            for (int index = 0; index < points.Length; index++)
            {
                endpoints.Add(new EndPointsInfo(points[index], points[(index + 1) % points.Length], ObjectType));
            }

            return endpoints;
        }

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            return new ImageTool(ImageParameter.CloneParameter() as ImageParameter);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            method_0(target, canvas, target.StrokeWidth);
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, AvMedia.IBrush lineBrush, AvMedia.IDashStyle strokeStyle, float strokeWidth)
        {
            method_0(target, canvas, strokeWidth);
        }

        public override string GetInfoAsString()
        {
            return string.Format("{0}: {1}={2} | {3}={4} | {5}={6} | {7}={8}%", CustomResourceManager.GetUIMessage("IMAGE"), CustomResourceManager.GetUIMessage("NAME"), ImageParameter.FileName, CustomResourceManager.GetUIMessage("HEIGHT"), ImageParameter.FixedBoundingRectangle.Height, CustomResourceManager.GetUIMessage("WIDTH"), ImageParameter.FixedBoundingRectangle.Width, CustomResourceManager.GetUIMessage("TRANSPARENCY"), ImageParameter.Opacity.ToPercentage(2));
        }

        public override DrawingGeometry.RectangleF GetRectangle()
        {
            return ImageParameter.DisplayBoundingRectangle.GetRectangle();
        }

        public override Envelope GetEnvelope()
        {
            return ImageParameter.DisplayBoundingRectangle.GetEnvelope();
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (ImageParameter == null)
            {
                return false;
            }
            return RectangleHelper.IsPointInsideRectangle(ImageParameter.DisplayBoundingRectangle, point);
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

        public void Scale(double double_0, double double_1)
        {
            ImageParameter.Scale(double_0, double_1);
        }

        public void Scale(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            ImageParameter.Scale(unitPoint_0, double_0, double_1);
        }

        public override Entity GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return ImageParameter?.Points ?? [];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            List<UnitPoint> points = GetPolylinePoints(isAllPoints: false).ToList();
            return points.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, points);
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(ImageParameter.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), ImageParameter.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(ImageParameter.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), ImageParameter.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            if (snapPointSettings.VertexSnapPointEnable)
            {
                List<UnitPoint> list2 = ShapeParam.Points.ToList();
                for (int i = 0; i < list2.Count; i++)
                {
                    UnitPoint unitPoint_0 = list2[i];
                    if (!list.Exists((ISnapPoint isnapPoint_0) => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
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

        protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            List<UnitPoint> list2 = ShapeParam.Points.ToList();
            for (int i = 0; i < list2.Count; i++)
            {
                UnitPoint unitPoint_0 = list2[i];
                if (!list.Exists((ISnapPoint isnapPoint_0) => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
                {
                    list.Add(new VertextSnapPoint(this, unitPoint_0));
                }
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = new List<ISnapPoint>();
            list.Add(new CenterSnapPoint(this, ImageParameter.DisplayBoundingRectangle.GetCenterPoint()));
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

        public void UpdateOpacity(double double_0)
        {
            ImageParameter.UpdateOpacity(double_0);
        }

        public void CommitOpacity()
        {
            ImageParameter.CommitOpacity();
        }

        internal void DrawRaster(AvMedia.DrawingContext context, AvMedia.IPen outline = null, bool rotate = true)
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

        internal AvMedia.Drawing RecordRaster()
        {
            if (GetRaster(rotate: true) is not { Fill: not null } raster)
            {
                return null;
            }

            return new AvMedia.DrawingGroup
            {
                Transform = new AvMedia.MatrixTransform(raster.Rotation),
                Children = { new AvMedia.GeometryDrawing { Brush = raster.Fill, Geometry = new AvMedia.RectangleGeometry(raster.Bounds) } }
            };
        }

        private (Av.Rect Bounds, Av.Matrix Rotation, AvMedia.ImageBrush Fill)? GetRaster(bool rotate)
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
                ? Av.Matrix.CreateRotation(ConversionHelper.DegressToRadians(angle),
                    CanvasContour.ToContourPoint(parameter.DisplayBoundingRectangle.GetCenterPoint()))
                : Av.Matrix.Identity;
            ImageBrush fill = parameter.Opacity.GreaterOrEqualsInPrecision4(0.05)
                ? new AvMedia.ImageBrush(bitmap) { Stretch = AvMedia.Stretch.Fill, Opacity = parameter.Opacity }
                : null;
            return (bounds, rotation, fill);
        }

        private void method_0(CanvasRenderTarget target, ICanvas canvas, float float_0)
        {
            if (ImageParameter?.CanvasImage == null)
            {
                return;
            }
            SetMouseHover(isTrue: false);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            Pen outline = IsSelected || IsMouseHover ? new AvMedia.Pen(colors.GetBrush(colors.SelectedObjectColor), float_0) : null;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                DrawRaster(context, outline);
            }

            target.DrawAvaloniaLayer(drawing, float_0);
            if (outline != null)
            {
                method_1(target, canvas);
            }
        }

        private void method_1(CanvasRenderTarget target, ICanvas canvas)
        {
            if (canvas.Type != CommonEnums.CanvasType.CAD)
            {
                return;
            }
            CadCanvas wPFCadCanvas = canvas as CadCanvas;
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
