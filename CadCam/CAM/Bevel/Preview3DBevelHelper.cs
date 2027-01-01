using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Point = Avalonia.Point;
using System.Numerics;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal static class Preview3DBevelHelper
    {
        private class BevelPreviewData
        {
            public PreviewContour Outer { get; set; }

            public List<PreviewContour> Inner { get; set; }

            public BevelPreviewData()
            {
                Outer = new PreviewContour();
                Inner = [];
            }
        }

        private class PreviewContour
        {
            public List<PreviewEdge> TopEdges { get; set; }

            public List<PreviewEdge> SideEdges { get; set; }

            public List<PreviewEdge> BottomEdges { get; set; }

            public PreviewContour()
            {
                SideEdges = [];
                TopEdges = [];
                BottomEdges = [];
            }
        }

        private class PreviewEdge
        {
            public string? Id { get; set; }

            public CommonEnums.EShape ObjectType { get; set; }

            public IBevel? Bevel { get; set; }

            public List<UnitPoint> Points { get; set; }

            public PreviewEdge()
            {
                Points = [];
                ObjectType = CommonEnums.EShape.Point;
            }
        }

        private class BevelFaceShapes
        {
            public CloseShapeTool? Outer { get; set; }

            public List<CloseShapeTool> Inner { get; set; }

            public BevelFaceShapes()
            {
                Inner = [];
            }
        }

        private class ExtrusionContours
        {
            public List<ExtrusionPoint> Outer { get; set; }

            public List<List<ExtrusionPoint>> Inner { get; set; }

            public ExtrusionContours()
            {
                Outer = [];
                Inner = [];
            }
        }

        private class ExtrusionPoint
        {
            public Point SidePoint { get; set; }

            public Point TopPoint { get; set; }

            public Point BottomPoint { get; set; }

            public required ExtrusionHeights Heights { get; set; }
        }

        private class ExtrusionHeights
        {
            public double TopHeight { get; set; }

            public double SideHeight { get; set; }

            public double BottomHeight { get; set; }

            public double TopAngle { get; set; }

            public double BottomAngle { get; set; }
        }

        internal sealed record PointsData(CommonEnums.EShape ObjectType, IReadOnlyList<UnitPoint> Points);

        internal sealed record BevelFaceContours(IReadOnlyList<PointsData> Side, IReadOnlyList<PointsData> Top);

        internal sealed record BevelFaces(CAMShapeTool TopShape, BevelFaceContours Outer, IReadOnlyList<BevelFaceContours> Inner);

        private static CAMShapeTool? _shape;

        private static BevelPreviewData? _previewData;

        private static IReadOnlyList<string>? _edgeIds;

        private static double _thickness;

        public static bool ValidAdjacentEdges { get; private set; } = true;

        private static BevelFaceShapes? MSideBevelCamShape { get; set; }

        private static BevelFaceShapes? MTopBevelCamShape { get; set; }

        private static BevelFaceShapes? MBottomBevelCamShape { get; set; }

        private static CommonCanvas? MCurrentCanvas { get; set; }

        public static bool IsTopBevelProper { get; set; }

        public static bool IsBottomBevelProper { get; set; }

        public static void Initialize3DPreview(CommonCanvas commonCanvas, CAMShapeTool camShapeTool, int mode, double thickness, IReadOnlyList<string>? edgeIds)
        {
            _edgeIds = edgeIds;
            PrepareShape(commonCanvas, camShapeTool, mode, thickness);
        }

        public static void GeneratePreviewDataOnDemand(IBevel? bevel)
        {
            PreviewBevel(bevel);
        }

        public static void Dispose()
        {
            _shape = null;
            MCurrentCanvas = null;
            _previewData = null;
        }

        internal static BevelFaces? GetBevelFaces(CAMShapeTool camShapeTool)
        {
            CAMShapeTool cAMShapeTool = ShapeHelper.CloneCamShapeWithSameId(camShapeTool);
            if (LoopHelper.HasLoops(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                ShapeHelper.ConvertCurveToArc(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, keepIds: true);
            }
            MSideBevelCamShape = new BevelFaceShapes();
            MTopBevelCamShape = new BevelFaceShapes();
            MBottomBevelCamShape = new BevelFaceShapes();
            try
            {
                int appliedOn = 0;
                if (!BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    appliedOn = 2;
                }
                AddBevelContours(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), appliedOn);
                for (int i = 0; i < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i];
                    if (closeShapeTool != null)
                    {
                        appliedOn = 0;
                        if (!BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool))
                        {
                            appliedOn = 2;
                        }
                        AddBevelContours(closeShapeTool, appliedOn);
                    }
                }
                if (MSideBevelCamShape is not { Outer: { } sideOuter } side ||
                    MTopBevelCamShape is not { Outer: { } topOuter } top ||
                    MBottomBevelCamShape is not { Outer: { } bottomOuter } bottom ||
                    side.Inner.Count != top.Inner.Count || side.Inner.Count != bottom.Inner.Count)
                {
                    return null;
                }

                List<CloseShapeTool> topContours =
                [
                    (CloseShapeTool)topOuter.Clone(),
                    .. top.Inner.Select(contour => (CloseShapeTool)contour.Clone())
                ];
                CAMShapeTool topShape = new(topContours, null, null, null, keepExisting: true);
                if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                {
                    topShape.CAMShapeParam.ClosedShapeOuterLayer = topContours[0];
                    topShape.CAMShapeParam.ClosedShapeInnerObjects = [.. topContours.Skip(1)];
                }

                BevelPreviewData preview = new();
                if (!CollectBevelPoints(preview, sideOuter, topOuter, bottomOuter))
                {
                    return null;
                }

                for (int index = 0; index < side.Inner.Count; index++)
                {
                    if (!CollectBevelPoints(preview, side.Inner[index], top.Inner[index], bottom.Inner[index]))
                    {
                        return null;
                    }
                }

                BevelFaceContours outer = ReadBevelFace(preview.Outer);
                IReadOnlyList<BevelFaceContours> inner = [.. preview.Inner.Select(ReadBevelFace)];
                return new(topShape, outer, inner);
            }
            finally
            {
                MSideBevelCamShape = null;
                MTopBevelCamShape = null;
                MBottomBevelCamShape = null;
            }
        }

        private static BevelFaceContours ReadBevelFace(PreviewContour contour)
        {
            return new(ReadBevelPoints(contour.SideEdges), ReadBevelPoints(contour.TopEdges));
        }

        internal static ViewportCamera GetDefaultPerspectiveCamera()
        {
            return new(new(2521.148f, -1432.062f, 615.151f), new(-2093.643f, 1575.211f, -752.092f),
                new(-0.2f, 0.2f, 1), FieldOfView: 60);
        }

        private static void PrepareShape(CommonCanvas mCurrentCanvas, CAMShapeTool camShape, int mode, double thickness)
        {
            MCurrentCanvas = mCurrentCanvas;
            _thickness = thickness;
            _shape = ShapeHelper.CloneCamShapeWithSameId(camShape);
            _shape.Move(new UnitPoint(0.0 - _shape.BoundingBoxCenter.X, 0.0 - _shape.BoundingBoxCenter.Y));
            _shape.UpdateMeasurementsAndLocation();
            CopyOriginalBevelParameters(camShape, _shape);
            if (LoopHelper.HasLoops(_shape.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(_shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                if (list != null)
                {
                    _shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    _shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(_shape.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(_shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                if (list != null)
                {
                    _shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    _shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                ShapeHelper.ConvertCurveToArc(_shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, keepIds: true);
            }
            RemoveGeneratedCurves(_shape.CAMShapeParam.RequireClosedShapeOuterLayer());
            for (int i = 0; i < _shape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                RemoveGeneratedCurves(_shape.CAMShapeParam.ClosedShapeInnerObjects[i]);
            }
            PreviewWithoutBevel(mode);
        }

        private static void PreviewWithoutBevel(int mode)
        {
            if (_shape is not { } shape)
            {
                return;
            }

            try
            {
                CAMShapeTool camShape = ShapeHelper.CloneCamShapeWithSameId(shape);
                BuildPreview(camShape, null, mode);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static void PreviewBevel(IBevel? bevel)
        {
            try
            {
                if (_shape != null)
                {
                    int appliedOn = 0;
                    CAMShapeTool camShape = ShapeHelper.CloneCamShapeWithSameId(_shape);
                    if (bevel != null)
                    {
                        appliedOn = bevel.AppliedOn;
                        ApplyBevelToShape(ref camShape, bevel);
                    }
                    BuildPreview(camShape, bevel, appliedOn);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static void ApplyBevelToShape(ref CAMShapeTool camShape, IBevel? bevel)
        {
            if (camShape == null || bevel == null)
            {
                return;
            }
            bevel.OffsetTopBevel = true;
            bevel.OffsetBottomBevel = true;
            CloseShapeTool? closeShapeTool = null;
            switch (bevel.AppliedOn)
            {
                case 0:
                    if (_edgeIds is null)
                    {
                        break;
                    }
                    foreach (string edgeId in _edgeIds)
                    {
                        List<IDrawObject> outerEdges = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        IDrawObject? edge = outerEdges.Find(shape => shape.Id == edgeId);
                        if (edge is null)
                        {
                            foreach (CloseShapeTool contour in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                edge = contour?.CloseShapeParam.DrawingObjects.Find(shape => shape.Id == edgeId);
                                if (edge is not null)
                                {
                                    break;
                                }
                            }
                        }
                        if (edge is not null)
                        {
                            edge.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        }
                    }
                    break;
                case 1:
                    {
                        closeShapeTool = FindContourWithoutId(camShape);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        for (int index = 0; index < closeShapeTool.CloseShapeParam.DrawingObjects.Count; index++)
                        {
                            IDrawObject otherDrawObject = closeShapeTool.CloseShapeParam.DrawingObjects[index];
                            if (otherDrawObject != null)
                            {
                                otherDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            }
                        }
                        break;
                    }
                case 2:
                    {
                        for (int i = 0; i < camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count; i++)
                        {
                            IDrawObject drawObject = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[i];
                            if (drawObject != null)
                            {
                                drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            }
                        }
                        for (int j = 0; j < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                        {
                            CloseShapeTool closeShape = camShape.CAMShapeParam.ClosedShapeInnerObjects[j];
                            if (closeShape == null)
                            {
                                continue;
                            }
                            for (int k = 0; k < closeShape.CloseShapeParam.DrawingObjects.Count; k++)
                            {
                                IDrawObject thirdDrawObject = closeShape.CloseShapeParam.DrawingObjects[k];
                                if (thirdDrawObject != null)
                                {
                                    thirdDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                }
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        private static void BuildPreview(CAMShapeTool camShape, IBevel? bevel, int appliedOn)
        {
            MSideBevelCamShape = new BevelFaceShapes();
            MTopBevelCamShape = new BevelFaceShapes();
            MBottomBevelCamShape = new BevelFaceShapes();
            AddBevelContours(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), appliedOn);
            for (int i = 0; i < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool = camShape.CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool != null)
                {
                    AddBevelContours(closeShapeTool, appliedOn);
                }
            }
            if (ValidateBevel(bevel) &&
                MSideBevelCamShape.Outer is { } sideOuter &&
                MTopBevelCamShape.Outer is { } topOuter &&
                MBottomBevelCamShape.Outer is { } bottomOuter)
            {
                BevelPreviewData preview = new();
                _previewData = preview;
                if (CollectBevelPoints(preview, sideOuter, topOuter, bottomOuter))
                {
                    for (int j = 0; j < MSideBevelCamShape.Inner.Count; j++)
                    {
                        CloseShapeTool contour = MSideBevelCamShape.Inner[j];
                        CloseShapeTool closeShape = MTopBevelCamShape.Inner[j];
                        CloseShapeTool otherBottomOuter = MBottomBevelCamShape.Inner[j];
                        if (!CollectBevelPoints(preview, contour, closeShape, otherBottomOuter))
                        {
                            break;
                        }
                    }
                }
            }
            MSideBevelCamShape = null;
            MTopBevelCamShape = null;
            MBottomBevelCamShape = null;
        }

        private static void AddBevelContours(CloseShapeTool contour, int appliedOn)
        {
            bool isInsideOffset = contour.IsOuterShape;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contour);
            CloseShapeTool otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool);
            List<IDrawObject> drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherCloseShape.CloseShapeParam.DrawingObjects);
            int firstOriginalEdge = drawingObjects.FindIndex(edge => !edge.ShapeParam.IsGenerated);
            if (firstOriginalEdge < 0)
            {
                return;
            }
            if (firstOriginalEdge > 0)
            {
                drawingObjects = [.. drawingObjects.Skip(firstOriginalEdge), .. drawingObjects.Take(firstOriginalEdge)];
            }
            CommonEnums.EArc3PDirection eArc3PDirection = (!contour.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection);
            otherCloseShape.CloseShapeParam.DrawingObjects.Clear();
            otherCloseShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
            StoreBevelContour(otherCloseShape, BevelCuttingType.Side);
            CloseShapeTool thirdCloseShape = (CloseShapeTool)otherCloseShape.Clone();
            List<IDrawObject> collection = drawingObjects.CloneWithSameId();
            thirdCloseShape.CloseShapeParam.DrawingObjects.Clear();
            thirdCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            CloseShapeTool fourthCloseShape = (CloseShapeTool)otherCloseShape.Clone();
            List<IDrawObject> otherCollection = drawingObjects.CloneWithSameId();
            fourthCloseShape.CloseShapeParam.DrawingObjects.Clear();
            fourthCloseShape.CloseShapeParam.DrawingObjects.AddRange(otherCollection);
            switch (appliedOn)
            {
                case 0:
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(otherCloseShape);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(thirdCloseShape, HasNoEdgeAppliedBevel);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(fourthCloseShape, HasNoEdgeAppliedBevel);
                    OffsetBevelledEdges(thirdCloseShape, otherCloseShape, BevelCuttingType.Top);
                    OffsetBevelledEdges(fourthCloseShape, otherCloseShape, BevelCuttingType.Bottom);
                    break;
                case 1:
                case 2:
                    OffsetContour(thirdCloseShape, BevelCuttingType.Top, eArc3PDirection);
                    OffsetContour(fourthCloseShape, BevelCuttingType.Bottom, eArc3PDirection);
                    break;
                default:
                    break;
            }
            RemoveGeneratedCurves(thirdCloseShape);
            RemoveGeneratedCurves(fourthCloseShape);
        }

        private static bool HasNoEdgeAppliedBevel(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel == null || drawObject.ShapeParam.Bevel.AppliedOn != 0;
        }

        private static bool CollectBevelPoints(BevelPreviewData preview,
            CloseShapeTool sideOuter, CloseShapeTool topOuter, CloseShapeTool bottomOuter)
        {
            bool topMatched = false;
            bool bottomMatched = false;
            PreviewContour @class = new();
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            AlignStartEdges(ref sideOuter, ref topOuter, ref bottomOuter);
            for (int i = 0; i < sideOuter.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = sideOuter.CloseShapeParam.DrawingObjects[i];
                if (drawObject != null)
                {
                    PreviewEdge class2 = new()
                    {
                        Id = drawObject.Id
                    };
                    class2.Points.AddRange(SampleEdge(drawObject));
                    class2.Bevel = drawObject.ShapeParam.Bevel;
                    class2.ObjectType = drawObject.ObjectType;
                    @class.SideEdges.Add(class2);
                    class2 = FindMatchingEdge(topOuter, drawObject, @class.SideEdges, @class.TopEdges, list, ref topMatched);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.TopEdges.Add(class2);
                    }
                    class2 = FindMatchingEdge(bottomOuter, drawObject, @class.SideEdges, @class.BottomEdges, drawObjects, ref bottomMatched);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.BottomEdges.Add(class2);
                    }
                }
            }
            list.ForEach(otherDrawObject =>
            {
                _ = topOuter.CloseShapeParam.DrawingObjects.Remove(otherDrawObject);
            });
            InsertCornerEdges(list, @class.TopEdges, topOuter, sideOuter, @class.SideEdges, @class.BottomEdges);
            drawObjects.ForEach(secondDrawObject =>
            {
                _ = bottomOuter.CloseShapeParam.DrawingObjects.Remove(secondDrawObject);
            });
            InsertCornerEdges(drawObjects, @class.BottomEdges, bottomOuter, sideOuter, @class.SideEdges, @class.TopEdges);
            if (sideOuter.IsOuterShape)
            {
                preview.Outer = @class;
            }
            else
            {
                preview.Inner.Add(@class);
            }
            if (topMatched && bottomMatched)
            {
                return true;
            }
            if (!topMatched)
            {
                IsTopBevelProper = false;
                return false;
            }
            if (!bottomMatched)
            {
                IsBottomBevelProper = false;
                return false;
            }
            return false;
        }

        private static PreviewEdge FindMatchingEdge(CloseShapeTool closeShape, IDrawObject sideEdge, List<PreviewEdge> firstPreviewEdges, List<PreviewEdge> secondPreviewEdges, List<IDrawObject> drawObjects, ref bool matched)
        {
            PreviewEdge @class = new();
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == sideEdge.Id);
            if (!matched)
            {
                matched = IsSameShapeType(sideEdge, drawObject);
            }
            if (drawObject != null)
            {
                @class.Id = drawObject.Id;
                @class.ObjectType = drawObject.ObjectType;
                ShapeHelper.OrderShape(sideEdge, drawObject);
                drawObjects.Add(drawObject);
                if (sideEdge.ObjectType == drawObject.ObjectType)
                {
                    List<UnitPoint> list = SampleEdge(drawObject);
                    if (firstPreviewEdges.Last().Points.Count != list.Count)
                    {
                        @class = CreateCornerEdge(sideEdge, drawObject);
                    }
                    else
                    {
                        @class.Points.AddRange(list);
                    }
                }
                else
                {
                    @class = CreateCornerEdge(sideEdge, drawObject);
                }
            }
            else
            {
                @class.Id = sideEdge.Id;
                PreviewEdge? class2 = secondPreviewEdges.LastOrDefault();
                if (class2 != null && class2.Points != null && class2.Points.Count > 0)
                {
                    UnitPoint item = class2.Points.Last();
                    int count = firstPreviewEdges.Last().Points.Count;
                    for (int num = 0; num < count; num++)
                    {
                        @class.Points.Add(item);
                    }
                }
            }
            return @class;
        }

        private static void InsertCornerEdges(List<IDrawObject> drawObjects, List<PreviewEdge> firstPreviewEdges, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, List<PreviewEdge> secondPreviewEdges, List<PreviewEdge> thirdPreviewEdges)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject firstDrawObject = drawObjects[i];
                int index = (i + 1) % drawObjects.Count;
                IDrawObject secondDrawObject = drawObjects[index];
                if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.FindConnectedShape(firstDrawObject, useFirstStart: false, useSecondStart: true, firstCloseShape.CloseShapeParam.DrawingObjects);
                if (drawObject == null || !ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                {
                    continue;
                }
                int num = firstPreviewEdges.FindIndex(item => item.Id == secondDrawObject.Id);
                if (num == -1)
                {
                    continue;
                }
                int otherIndex = secondPreviewEdges.FindIndex(item => item.Id == secondDrawObject.Id);
                otherIndex = ShapeHelper.GetPreviousIndex(otherIndex, secondPreviewEdges.Count);
                if (otherIndex == -1)
                {
                    continue;
                }
                int secondIndex = thirdPreviewEdges.FindIndex(item => item.Id == secondDrawObject.Id);
                secondIndex = ShapeHelper.GetPreviousIndex(secondIndex, thirdPreviewEdges.Count);
                if (secondIndex != -1)
                {
                    List<UnitPoint> list = SampleEdge(drawObject);
                    PreviewEdge @class = new()
                    {
                        Id = drawObject.Id,
                        Points = list,
                        ObjectType = drawObject.ObjectType
                    };
                    PreviewEdge item = @class;
                    firstPreviewEdges.Insert(num, item);
                    UnitPoint unitPoint = secondPreviewEdges[otherIndex].Points.Last();
                    UnitPoint otherUnitPoint = thirdPreviewEdges[secondIndex].Points.Last();
                    PreviewEdge class2 = new();
                    PreviewEdge class3 = new();
                    for (int edgeIndex = 0; edgeIndex < list.Count; edgeIndex++)
                    {
                        class2.Points.Add(unitPoint);
                        class3.Points.Add(otherUnitPoint);
                    }
                    IDrawObject? otherDrawObject = secondCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(thirdDrawObject => thirdDrawObject.Id == firstDrawObject.Id);
                    if (otherDrawObject != null)
                    {
                        class2.Bevel = otherDrawObject.ShapeParam.Bevel;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(otherIndex, secondPreviewEdges.Count);
                    secondPreviewEdges.Insert(nextIndex, class2);
                    int otherNextIndex = ShapeHelper.GetNextIndex(secondIndex, thirdPreviewEdges.Count);
                    thirdPreviewEdges.Insert(otherNextIndex, class3);
                }
            }
        }

        private static IReadOnlyList<PointsData> ReadBevelPoints(IReadOnlyList<PreviewEdge> edges)
        {
            return [.. edges.Select(edge => new PointsData(edge.ObjectType, [.. edge.Points]))];
        }

        private static void OffsetContour(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, CommonEnums.EArc3PDirection direction)
        {
            double offsetBy = 0.0;
            IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects.First();
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        offsetBy = HorizontalBevelOffset(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                        break;
                    case BevelCuttingType.Bottom:
                        offsetBy = HorizontalBevelOffset(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        break;
                    default:
                        break;
                }
                bool offsetInside = closeShape.IsOuterShape;
                OffsetShape offsetShape = new()
                {
                    OffsetBy = offsetBy,
                    OffsetInside = offsetInside
                };
                OffsetShape otherOffsetShape = offsetShape;
                CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
                ShapeHelper.ReverseOffsetCloseShape(ref otherCloseShape, otherOffsetShape);
                if (otherCloseShape != null)
                {
                    List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                    drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, direction, keepIds: true);
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShape.UpdateMeasurementsAndLocation();
                }
                StoreBevelContour(closeShape, bevelCuttingType);
            }
            else
            {
                StoreBevelContour(closeShape, bevelCuttingType);
            }
        }

        private static void OffsetBevelledEdges(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType)
        {
            double offsetBy = 0.0;
            bool flag = firstCloseShape.IsOuterShape;
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            for (int i = 0; i < firstCloseShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = firstCloseShape.CloseShapeParam.DrawingObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                if (drawObject.ShapeParam.Bevel == null)
                {
                    list.Add(drawObject);
                    continue;
                }
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        if (drawObject.ShapeParam.Bevel.TopAngle != 0.0 && drawObject.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            offsetBy = HorizontalBevelOffset(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                            break;
                        }
                        list.Add(drawObject);
                        continue;
                    case BevelCuttingType.Bottom:
                        if (drawObject.ShapeParam.Bevel.BottomAngle == 0.0 || drawObject.ShapeParam.Bevel.BottomHeight == 0.0)
                        {
                            list.Add(drawObject);
                            continue;
                        }
                        offsetBy = HorizontalBevelOffset(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        break;
                    default:
                        break;
                }
                if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                {
                    list.Add(drawObject);
                    drawObjects.Add(drawObject);
                    continue;
                }
                IDrawObject? secondDrawObject = drawObject.Offset(offsetBy, flag, firstCloseShape);
                if (secondDrawObject == null && drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    secondDrawObject = LineTool.GetLine(new LineParameter(((CurveTool)drawObject).CurveParam.StartPoint, ((CurveTool)drawObject).CurveParam.EndPoint));
                }
                if (secondDrawObject != null)
                {
                    ShapeHelper.OrderShape(drawObject, secondDrawObject);
                    ShapeHelper.AssignExistingObjectId(drawObject, secondDrawObject);
                    secondDrawObject = OneBlastingHelper.ExtendToNeighbourLines(secondDrawObject, secondCloseShape.CloseShapeParam.DrawingObjects);
                    if (secondDrawObject != null)
                    {
                        list.Add(secondDrawObject);
                        drawObjects.Add(secondDrawObject);
                    }
                }
            }
            if (drawObjects != null && drawObjects.Count > 0)
            {
                OneBlastingHelper.JoinSeparatedLines(drawObjects, secondCloseShape.CloseShapeParam.DrawingObjects);
            }
            List<IDrawObject>? edges = JoinOffsetEdges(list, firstCloseShape.CloseShapeParam.DrawingObjects, flag);
            if (edges != null)
            {
                TrimOffsetIntersections(edges);
                firstCloseShape.CloseShapeParam.DrawingObjects.Clear();
                firstCloseShape.CloseShapeParam.DrawingObjects.AddRange(edges);
            }
            firstCloseShape.UpdateMeasurementsAndLocation();
            StoreBevelContour(firstCloseShape, bevelCuttingType);
        }

        internal static List<IDrawObject>? JoinOffsetEdges(IReadOnlyList<IDrawObject> offsetEdges,
            IReadOnlyList<IDrawObject> referenceEdges, bool useInternalJoin)
        {
            List<IDrawObject> contour = [];
            List<IDrawObject>? joined = null;
            IDrawObject? previous = null;
            for (int index = 0; index < offsetEdges.Count; index++)
            {
                IDrawObject edge = offsetEdges[index];
                IDrawObject next = offsetEdges[(index + 1) % offsetEdges.Count];
                if (edge.ObjectType == next.ObjectType &&
                    edge.ObjectType is CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse)
                {
                    joined ??= [];
                    joined.Add(edge);
                    joined.Add(next);
                }
                else
                {
                    if (index >= referenceEdges.Count)
                    {
                        return null;
                    }

                    UnitPoint? joint = referenceEdges[index] switch
                    {
                        { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => line.EndPoint,
                        { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => curve.EndPoint,
                        _ => null
                    };
                    if (joint is not { } endPoint)
                    {
                        return null;
                    }

                    joined = JoinOffsetPair(edge, next, previous, endPoint, useInternalJoin);
                }

                if (joined is not { Count: > 0 } ||
                    (previous != null && !TryCarryJoinPoint(joined[0], previous, IsClockwiseCurve(edge))))
                {
                    return null;
                }

                for (int piece = 0; piece < joined.Count - 1; piece++)
                {
                    contour.Add(joined[piece]);
                }
                previous = joined[^1];
            }

            return previous == null ||
                (contour.Count != 0 && TryCarryJoinPoint(contour[0], previous, IsClockwiseCurve(contour[0])))
                ? contour
                : null;
        }

        private static List<IDrawObject>? JoinOffsetPair(IDrawObject edge, IDrawObject next, IDrawObject? previous,
            UnitPoint joint, bool useInternalJoin)
        {
            return (edge.ObjectType, next.ObjectType) is not (CommonEnums.EShape.Line or CommonEnums.EShape.Curve, CommonEnums.EShape.Line or CommonEnums.EShape.Curve)
                ? null
                : (edge.CloneDrawingObjectWithSameId(), next.CloneDrawingObjectWithSameId()) switch
                {
                    (LineTool first, LineTool second) => MeetLines(first, second, useInternalJoin, joint),
                    (LineTool first, CurveTool second) => MeetLineCurve(first, second, useInternalJoin, joint),
                    (CurveTool first, LineTool second) when previous is null or CurveTool => MeetCurveLine(previous as CurveTool ?? first, second, useInternalJoin, joint),
                    (CurveTool first, CurveTool second) => MeetCurveCurve(first, second, joint),
                    _ => null
                };
        }

        private static bool IsClockwiseCurve(IDrawObject edge)
        {
            return edge is
            {
                ObjectType: CommonEnums.EShape.Curve,
                ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW }
            };
        }

        private static bool TryCarryJoinPoint(IDrawObject edge, IDrawObject previous, bool clockwiseCurve)
        {
            UnitPoint[] points = edge.ShapeParam.Points;
            UnitPoint[] previousPoints = previous.ShapeParam.Points;
            if (points.Length == 0 || previousPoints.Length == 0)
            {
                return false;
            }

            if (clockwiseCurve)
            {
                if (points.Length < 2 || previousPoints.Length < 3)
                {
                    return false;
                }
                points = [previousPoints[2], points[1], points[0]];
            }
            else
            {
                points[0] = previousPoints[0];
            }
            edge.ShapeParam.Points = points;
            return true;
        }

        private static List<IDrawObject> MeetLines(LineTool first, LineTool second, bool useInternalJoin, UnitPoint joint)
        {
            UnitPoint start = first.LineParam.EndPoint;
            UnitPoint end = second.LineParam.StartPoint;
            if (start.IsConnected(end, CommonConstants.MeetTolerance))
            {
                first.LineParam.EndPoint = end;
                return [first, second];
            }
            UnitPoint hit = UnitPoint.Empty;
            if (!LineHelper.LinesIntersect(first.LineParam.StartPoint, start, end, second.LineParam.EndPoint, ref hit, requireOnFirst: true, requireOnSecond: true))
            {
                return [first, ArcBridge(new CurveParameter(start, joint, end), joint, checkCenter: false) ?? LineBridge(start, end), second];
            }
            bool isOnFirst = LineHelper.IsPointInLine(first.LineParam.StartPoint, start, hit, CommonConstants.PointTolerance);
            bool isOnSecond = LineHelper.IsPointInLine(end, second.LineParam.EndPoint, hit, CommonConstants.PointTolerance);
            if (useInternalJoin ? isOnFirst || isOnSecond : isOnFirst && isOnSecond)
            {
                first.LineParam.EndPoint = hit;
                second.LineParam.StartPoint = hit;
                ClearNormalBevel(first);
                ClearNormalBevel(second);
                return [first, second];
            }
            IDrawObject bridge = LineBridge(start, end);
            if (isOnFirst || isOnSecond)
            {
                LineTool crossed = isOnFirst ? first : second;
                if (!IntersectionHelper.ContainsPointOnEdge(crossed, bridge.ShapeParam.Points.First()) ||
                    !IntersectionHelper.ContainsPointOnEdge(crossed, bridge.ShapeParam.Points.Last()))
                {
                    return [first, bridge, second];
                }
                if (isOnFirst)
                {
                    first.LineParam.EndPoint = end;
                }
                else
                {
                    second.LineParam.StartPoint = start;
                }
                return [first, second];
            }
            double radius = PointHelper.Distance(joint, start).RoundToSmallPrecision();
            if (radius > 0.0 && radius.EqualsInPrecision4(PointHelper.Distance(joint, end).RoundToSmallPrecision()))
            {
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection([first, LineTool.GetLine(new LineParameter(start, end)), second]);
                bridge = ArcBridge(new CurveParameter(joint, radius, start, end, direction), joint, checkCenter: false) ?? bridge;
            }
            return [first, bridge, second];
        }

        private static List<IDrawObject> MeetLineCurve(LineTool line, CurveTool curve, bool useInternalJoin, UnitPoint joint)
        {
            UnitPoint start = line.LineParam.EndPoint;
            UnitPoint end = curve.CurveParam.StartPoint;
            if (start.IsConnected(end, CommonConstants.MeetTolerance))
            {
                line.LineParam.EndPoint = end;
                return [line, curve];
            }
            bool useArc = true;
            if (TryFindLineCurveHit(line, curve, nearEnd: true, out UnitPoint hit))
            {
                bool isOnLine = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, hit, CommonConstants.PointTolerance);
                bool isOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, hit, CommonConstants.LineIntersectionTolerance);
                if (isOnLine && isOnCurve)
                {
                    line.LineParam.EndPoint = hit;
                    curve.CurveParam.StartPoint = hit;
                    ClearNormalBevel(line);
                    ClearNormalBevel(curve);
                    return [line, curve];
                }
                useArc = !isOnLine && !isOnCurve && !useInternalJoin;
            }
            IDrawObject? bridge = useArc ? ArcBridge(new CurveParameter(start, joint, end), joint) : null;
            return [line, bridge ?? LineBridge(start, end), curve];
        }

        private static List<IDrawObject> MeetCurveLine(CurveTool curve, LineTool line, bool useInternalJoin, UnitPoint joint)
        {
            UnitPoint start = curve.CurveParam.EndPoint;
            UnitPoint end = line.LineParam.StartPoint;
            if (start.IsConnected(end, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = end;
                return [curve, line];
            }
            bool useArc = true;
            if (TryFindLineCurveHit(line, curve, nearEnd: false, out UnitPoint hit))
            {
                bool isOnLine = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, hit, CommonConstants.PointTolerance);
                bool isOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, hit, CommonConstants.LineIntersectionTolerance);
                if (isOnLine && isOnCurve)
                {
                    line.LineParam.StartPoint = hit;
                    curve.CurveParam.EndPoint = hit;
                    ClearNormalBevel(line);
                    ClearNormalBevel(curve);
                    return [curve, line];
                }
                useArc = !isOnLine && !isOnCurve && !useInternalJoin;
            }
            IDrawObject? bridge = useArc ? ArcBridge(new CurveParameter(start, joint, end), joint) : null;
            return [curve, bridge ?? LineBridge(start, end), line];
        }

        private static List<IDrawObject> MeetCurveCurve(CurveTool first, CurveTool second, UnitPoint joint)
        {
            CurveParameter firstCurve = first.CurveParam;
            CurveParameter secondCurve = second.CurveParam;
            if (firstCurve.EndPoint.IsConnected(secondCurve.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.EndPoint = secondCurve.StartPoint;
                return [first, second];
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CenterPoint.X, firstCurve.CenterPoint.Y, firstCurve.Radius, secondCurve.CenterPoint.X, secondCurve.CenterPoint.Y, secondCurve.Radius, ref firstX, ref firstY, ref secondX, ref secondY) != 0)
            {
                UnitPoint hit = ChooseJoinPoint(first, second, new UnitPoint(firstX, firstY), new UnitPoint(secondX, secondY));
                if (firstCurve.EndPoint.IsConnected(hit, CommonConstants.MeetTolerance))
                {
                    firstCurve.EndPoint = hit;
                }
                if (secondCurve.StartPoint.IsConnected(hit, CommonConstants.MeetTolerance))
                {
                    secondCurve.StartPoint = hit;
                }
                bool isOnFirst = ArcHelper.IsPointOnCurve(firstCurve, hit, CommonConstants.PointTolerance);
                bool isOnSecond = ArcHelper.IsPointOnCurve(secondCurve, hit, CommonConstants.PointTolerance);
                if (isOnFirst && isOnSecond)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(firstCurve, secondCurve, hit);
                    return [first, second];
                }
                if (isOnFirst || isOnSecond)
                {
                    return [first, LineBridge(firstCurve.EndPoint, secondCurve.StartPoint), second];
                }
            }
            CurveParameter arc = new(firstCurve.EndPoint, joint, secondCurve.StartPoint);
            if (firstCurve.Direction == secondCurve.Direction)
            {
                arc.Direction = firstCurve.Direction;
            }
            IDrawObject bridge = Math.Round(Math.Abs(arc.StartAngle - arc.EndAngle), 1) < 0.1
                ? LineBridge(firstCurve.EndPoint, secondCurve.StartPoint)
                : ArcBridge(arc, joint) ?? LineBridge(first.GetPolylinePoints(isAllPoints: true)[^1], second.GetPolylinePoints(isAllPoints: true)[0]);
            return [first, bridge, second];
        }

        private static bool TryFindLineCurveHit(LineTool line, CurveTool curve, bool nearEnd, out UnitPoint hit)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int count = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius,
                line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            hit = new UnitPoint(firstX, firstY);
            if (count == 2)
            {
                hit = IntersectionHelper.ChooseLineCurveIntersection(line, hit, new UnitPoint(secondX, secondY), nearEnd);
            }
            return count != 0;
        }

        /// <summary>An arc around the joint that fills the gap between two edges. Null when the arc would be flat or off center.</summary>
        private static IDrawObject? ArcBridge(CurveParameter arc, UnitPoint joint, bool checkCenter = true)
        {
            arc.IsGenerated = true;
            if (PointHelper.GetDirection(arc.StartPoint, joint, arc.EndPoint) == CommonEnums.PointDirection.Collinear)
            {
                arc.CenterPoint = UnitPoint.Empty;
            }
            return arc.CenterPoint.IsNaN || (checkCenter && !arc.ArcCenter.EqualsInPrecision(joint, CommonConstants.ArrangeTolerance))
                ? null
                : WithoutBevel(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc));
        }

        private static IDrawObject LineBridge(UnitPoint start, UnitPoint end)
        {
            return WithoutBevel(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(start, end)));
        }

        private static IDrawObject WithoutBevel(IDrawObject edge)
        {
            edge.ShapeParam.Bevel = null;
            edge.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
            return edge;
        }

        private static void ClearNormalBevel(IDrawObject edge)
        {
            if (edge.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
            {
                _ = WithoutBevel(edge);
            }
        }

        private static UnitPoint ChooseJoinPoint(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool useFirstPoint = flag && isPointOnCurve;
            bool secondOnFirstCurve = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool secondOnSecondCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool useSecondPoint = secondOnFirstCurve && secondOnSecondCurve;
            return useFirstPoint && useSecondPoint
                ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : useFirstPoint ? firstUnitPoint : useSecondPoint ? secondUnitPoint : !flag && !isPointOnCurve ? !secondOnFirstCurve && !secondOnSecondCurve ? firstUnitPoint : secondUnitPoint : firstUnitPoint;
        }

        internal static void TrimOffsetIntersections(List<IDrawObject> edges)
        {
            for (int index = 0; index < edges.Count - 1; index++)
            {
                IDrawObject first = edges[index];
                bool trimmed = false;
                for (int otherIndex = index + 1; otherIndex < edges.Count; otherIndex++)
                {
                    IDrawObject second = edges[otherIndex];
                    UnitPoint intersection = UnitPoint.Empty;
                    UnitPoint otherIntersection = UnitPoint.Empty;
                    HitUtil.ResolveIntersectionStatus status = first switch
                    {
                        LineTool { ObjectType: CommonEnums.EShape.Line } line =>
                            HitUtil.IsIntersectsWithLine(line, second, ref intersection, ref otherIntersection, CommonConstants.ResolveTolerance),
                        CurveTool { ObjectType: CommonEnums.EShape.Curve } curve =>
                            HitUtil.IsIntersectsWithCurve(curve, second, ref intersection, ref otherIntersection, CommonConstants.ResolveTolerance),
                        _ => HitUtil.ResolveIntersectionStatus.NonIntersecting
                    };
                    switch (status)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            edges.RemoveAt(index);
                            trimmed = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            edges.RemoveAt(otherIndex);
                            trimmed = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (ShapeOffsetHelper.IsRunBetweenShorterThanRest(edges, index, otherIndex))
                            {
                                SetOffsetEndpoint(first, intersection, trimStart: false);
                                SetOffsetEndpoint(second, intersection, trimStart: true);
                                edges.RemoveRange(index + 1, otherIndex - index - 1);
                            }
                            else
                            {
                                SetOffsetEndpoint(first, intersection, trimStart: true);
                                SetOffsetEndpoint(second, intersection, trimStart: false);
                                if (index == 0 && otherIndex == edges.Count - 1)
                                {
                                    break;
                                }
                                ShapeHelper.KeepShapesBetween(edges, index, otherIndex);
                            }
                            trimmed = true;
                            break;
                        default:
                            continue;
                    }
                    break;
                }

                if (trimmed)
                {
                    index = -1;
                }
            }
        }

        private static void SetOffsetEndpoint(IDrawObject edge, UnitPoint point, bool trimStart)
        {
            if (edge is LineTool { ObjectType: CommonEnums.EShape.Line } line)
            {
                if (trimStart)
                {
                    line.LineParam.StartPoint = point;
                }
                else
                {
                    line.LineParam.EndPoint = point;
                }
            }
            else if (edge is CurveTool { ObjectType: CommonEnums.EShape.Curve } curve)
            {
                if (trimStart)
                {
                    curve.CurveParam.StartPoint = point;
                }
                else
                {
                    curve.CurveParam.EndPoint = point;
                }
            }
        }

        private static void CopyOriginalBevelParameters(CAMShapeTool source, CAMShapeTool preview)
        {
            if (preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects != null && preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 0)
            {
                for (int i = 0; i < source.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count; i++)
                {
                    IDrawObject otherDrawObject = source.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[i];
                    if (otherDrawObject != null)
                    {
                        IDrawObject? drawObject = preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.Id == otherDrawObject.Id);
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
                        }
                    }
                }
            }
            if (preview.CAMShapeParam.ClosedShapeInnerObjects == null)
            {
                return;
            }
            for (int num = 0; num < source.CAMShapeParam.ClosedShapeInnerObjects.Count; num++)
            {
                CloseShapeTool closeShape = source.CAMShapeParam.ClosedShapeInnerObjects[num];
                if (closeShape == null)
                {
                    continue;
                }
                CloseShapeTool? closeShapeTool = preview.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(otherCloseShapeTool => otherCloseShapeTool.Id == closeShape.Id);
                if (closeShapeTool == null)
                {
                    continue;
                }
                for (int index = 0; index < closeShape.CloseShapeParam.DrawingObjects.Count; index++)
                {
                    IDrawObject thirdDrawObject = closeShape.CloseShapeParam.DrawingObjects[index];
                    if (thirdDrawObject != null)
                    {
                        IDrawObject? fourthDrawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.Id == thirdDrawObject.Id);
                        if (fourthDrawObject != null)
                        {
                            fourthDrawObject.ShapeParam.Bevel = thirdDrawObject.ShapeParam.Bevel;
                        }
                    }
                }
            }
        }

        private static PreviewEdge CreateCornerEdge(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            PreviewEdge @class = new();
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve &&
                secondDrawObject is LineTool { ObjectType: CommonEnums.EShape.Line } line)
            {
                List<UnitPoint> list = SampleEdge(firstDrawObject);
                UnitPoint[] polylinePoints = LineHelper.GetPolylinePoints(line, list.Count);
                @class.Points.AddRange(polylinePoints);
            }
            else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                List<UnitPoint> unitPoints = SampleEdge(firstDrawObject);
                List<UnitPoint> otherUnitPoints = SampleEdge(secondDrawObject);
                int num = unitPoints.Count - otherUnitPoints.Count;
                if (num > 0)
                {
                    @class.Points.AddRange(otherUnitPoints);
                    for (int i = 0; i < num; i++)
                    {
                        @class.Points.Add(otherUnitPoints.Last());
                    }
                }
                else if (num < 0)
                {
                    for (int j = 0; j < Math.Abs(num); j++)
                    {
                        _ = otherUnitPoints.Remove(otherUnitPoints.Last());
                    }
                    @class.Points.AddRange(otherUnitPoints);
                }
                else if (num == 0)
                {
                    @class.Points.AddRange(otherUnitPoints);
                }
            }
            return @class;
        }

        private static double HorizontalBevelOffset(double angle, double height)
        {
            return height * Math.Tan(ConversionHelper.DegressToRadians(angle));
        }

        private static CloseShapeTool? FindContourWithoutId(CAMShapeTool camShape)
        {
            bool flag = false;
            CloseShapeTool? result = null;
            if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id is null)
            {
                result = camShape.CAMShapeParam.ClosedShapeOuterLayer;
                flag = true;
            }
            if (!flag)
            {
                for (int i = 0; i < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = camShape.CAMShapeParam.ClosedShapeInnerObjects[i];
                    if (closeShapeTool is { Id: null })
                    {
                        result = closeShapeTool;
                        break;
                    }
                }
            }
            return result;
        }

        private static List<UnitPoint> SampleEdge(IDrawObject edge)
        {
            const int samplePoints = 180;
            return edge switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => [.. ArcHelper.GetPolylinePoints(curve, samplePoints)],
                CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => [.. CircleHelper.GetPolylinePoints(circle, samplePoints)],
                _ => [.. edge.GetPolylinePoints(isAllPoints: true)]
            };
        }

        private static List<Point> ToPoints(List<UnitPoint> unitPoints)
        {
            List<Point> pointCollection = new(unitPoints.Count);
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
                pointCollection.Add(new Point(unitPoint.X, unitPoint.Y));
            }
            return pointCollection;
        }

        private static ExtrusionHeights ResolveHeights(IBevel? bevel, ExtrusionHeights? previous)
        {
            if (bevel == null)
            {
                if (previous == null)
                {
                    ExtrusionHeights @class = new()
                    {
                        SideHeight = _thickness
                    };
                    return @class;
                }
                ExtrusionHeights class2 = new()
                {
                    BottomAngle = previous.BottomAngle,
                    BottomHeight = previous.BottomHeight,
                    SideHeight = previous.SideHeight,
                    TopAngle = previous.TopAngle,
                    TopHeight = previous.TopHeight
                };
                return class2;
            }
            ExtrusionHeights class3 = new()
            {
                BottomAngle = bevel.BottomAngle,
                BottomHeight = bevel.BottomHeight,
                SideHeight = bevel.SideHeight,
                TopAngle = bevel.TopAngle,
                TopHeight = bevel.TopHeight
            };
            return class3;
        }

        private static void StoreBevelContour(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType)
        {
            BevelFaceShapes? preview = bevelCuttingType switch
            {
                BevelCuttingType.Side => MSideBevelCamShape,
                BevelCuttingType.Top => MTopBevelCamShape,
                BevelCuttingType.Bottom => MBottomBevelCamShape,
                _ => null
            };
            if (closeShape == null || preview == null)
            {
                return;
            }

            if (closeShape.IsOuterShape)
            {
                preview.Outer = closeShape;
            }
            else
            {
                preview.Inner.Add(closeShape);
            }
        }

        private static void AlignStartEdges(ref CloseShapeTool firstCloseShape, ref CloseShapeTool secondCloseShape, ref CloseShapeTool thirdCloseShape)
        {
            int num = -1;
            int firstIndex = 0;
            int secondIndex;
            int thirdIndex;
            while (true)
            {
                if (firstIndex >= firstCloseShape.CloseShapeParam.DrawingObjects.Count)
                {
                    return;
                }
                IDrawObject otherDrawObject = firstCloseShape.CloseShapeParam.DrawingObjects[firstIndex];
                if (otherDrawObject != null)
                {
                    num++;
                    secondIndex = secondCloseShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == otherDrawObject.Id);
                    if (secondIndex != -1)
                    {
                        thirdIndex = thirdCloseShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == otherDrawObject.Id);
                        if (thirdIndex != -1)
                        {
                            break;
                        }
                    }
                }
                firstIndex++;
            }
            firstCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num, firstCloseShape.CloseShapeParam.DrawingObjects);
            secondCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(secondIndex, secondCloseShape.CloseShapeParam.DrawingObjects);
            thirdCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(thirdIndex, thirdCloseShape.CloseShapeParam.DrawingObjects);
        }

        private static bool ValidateBevel(IBevel? bevel)
        {
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (_shape is not { } shape)
            {
                return false;
            }

            CAMShapeTool camShape = ShapeHelper.CloneCamShapeWithSameId(shape);
            ApplyBevelToShape(ref camShape, bevel);
            IsTopBevelProper = IsBevelFaceValid(camShape, MTopBevelCamShape, bevel, BevelCuttingType.Top);
            IsBottomBevelProper = IsBevelFaceValid(camShape, MBottomBevelCamShape, bevel, BevelCuttingType.Bottom);
            ValidAdjacentEdges = true;
            bool topContinuous = true;
            bool bottomContinuous = true;
            if (bevel != null && bevel.AppliedOn == 0)
            {
                topContinuous = AreBevelContoursContinuous(camShape, BevelCuttingType.Top);
                bottomContinuous = AreBevelContoursContinuous(camShape, BevelCuttingType.Bottom);
            }
            if (!topContinuous || !bottomContinuous)
            {
                ValidAdjacentEdges = false;
            }
            return IsTopBevelProper && IsBottomBevelProper;
        }

        private static bool IsBevelFaceValid(CAMShapeTool camShape, BevelFaceShapes? face, IBevel? bevel, BevelCuttingType bevelCuttingType)
        {
            return face != null && MSideBevelCamShape is { } side
                && BevelOffset.ValidateBevelOffset(MCurrentCanvas, camShape, bevelCuttingType, resolveLoops: false)
                && HasNoContourCollisions(face) && IsFaceConsistentWithSide(side, face, bevelCuttingType, bevel);
        }

        private static bool HasNoContourCollisions(BevelFaceShapes face)
        {
            if (face.Outer is not { } outer)
            {
                return false;
            }

            bool intersects = false;
            bool notContained = false;
            if (face.Inner.Count > 0)
            {
                for (int i = 0; i < face.Inner.Count; i++)
                {
                    CloseShapeTool closeShapeTool = face.Inner[i];
                    if (closeShapeTool != null && ((intersects = ContoursIntersect(outer, closeShapeTool)) || (notContained = IsNotContained(outer, closeShapeTool))))
                    {
                        break;
                    }
                }
                if (face.Inner.Count > 1 && !intersects && !notContained)
                {
                    bool hasCollision = false;
                    for (int j = 0; j < face.Inner.Count; j++)
                    {
                        CloseShapeTool contour = face.Inner[j];
                        for (int k = j + 1; k < face.Inner.Count; k++)
                        {
                            CloseShapeTool closeShape = face.Inner[k];
                            if (intersects = ContoursIntersect(contour, closeShape))
                            {
                                hasCollision = true;
                                break;
                            }
                        }
                        if (hasCollision)
                        {
                            break;
                        }
                    }
                }
            }
            return !intersects && !notContained;
        }

        private static bool ContoursIntersect(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
        }

        private static bool IsNotContained(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.CheckBevelContourContainment(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool IsSameShapeType(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            return firstDrawObject != null && secondDrawObject != null && firstDrawObject.ObjectType == secondDrawObject.ObjectType;
        }

        private static bool IsFaceConsistentWithSide(BevelFaceShapes side, BevelFaceShapes face, BevelCuttingType bevelCuttingType, IBevel? bevel)
        {
            try
            {
                if (bevel != null && (bevel.TopHeight != 0.0 || bevel.BottomHeight != 0.0))
                {
                    bool flag = true;
                    if (bevel.AppliedOn == 0)
                    {
                        return true;
                    }
                    if (side.Outer is not { } sideOuter || face.Outer is not { } bevelOuter)
                    {
                        return false;
                    }
                    if (bevel.AppliedOn == 1)
                    {
                        CloseShapeTool? closeShapeTool = sideOuter.Id is null
                            ? sideOuter
                            : side.Inner.Find(contour => contour.Id is null);
                        if (closeShapeTool == null)
                        {
                            return false;
                        }
                        int num = side.Inner.IndexOf(closeShapeTool);
                        CloseShapeTool otherContour = bevelOuter;
                        if (num > -1)
                        {
                            otherContour = face.Inner[num];
                        }
                        flag = IsContourOnExpectedSide(closeShapeTool, otherContour, bevelCuttingType, bevel);
                    }
                    else
                    {
                        if (!(flag = IsContourOnExpectedSide(sideOuter, bevelOuter, bevelCuttingType, bevel)))
                        {
                            return flag;
                        }
                        for (int index = 0; index < side.Inner.Count; index++)
                        {
                            CloseShapeTool closeShape = side.Inner[index];
                            CloseShapeTool secondCloseShape = face.Inner[index];
                            if (flag = IsContourOnExpectedSide(closeShape, secondCloseShape, bevelCuttingType, bevel))
                            {
                                flag = IsContourInside(bevelOuter, closeShape) && IsContourInside(bevelOuter, secondCloseShape);
                            }
                            if (!flag)
                            {
                                break;
                            }
                        }
                    }
                    return flag;
                }
                return true;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                IsTopBevelProper = false;
                return false;
            }
        }

        private static bool IsContourOnExpectedSide(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType, IBevel bevel)
        {
            bool flag = false;
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    flag = bevel.TopHeight > 0.0 && bevel.TopAngle > 0.0;
                    break;
                case BevelCuttingType.Bottom:
                    flag = bevel.BottomHeight > 0.0 && bevel.BottomAngle > 0.0;
                    break;
                default:
                    break;
            }
            bool isContourInside = true;
            if (firstCloseShape.IsOuterShape)
            {
                if (flag)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            isContourInside = IsContourInside(firstCloseShape, secondCloseShape);
                            break;
                        case BevelCuttingType.Bottom:
                            isContourInside = IsContourInside(secondCloseShape, firstCloseShape);
                            break;
                        default:
                            break;
                    }
                }
                if (!isContourInside)
                {
                    return isContourInside;
                }
            }
            else
            {
                if (flag)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            isContourInside = IsContourInside(secondCloseShape, firstCloseShape);
                            break;
                        case BevelCuttingType.Bottom:
                            isContourInside = IsContourInside(firstCloseShape, secondCloseShape);
                            break;
                        default:
                            break;
                    }
                }
                if (!isContourInside)
                {
                    return isContourInside;
                }
            }
            return isContourInside;
        }

        private static bool IsContourInside(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool AreBevelContoursContinuous(CAMShapeTool camShape, BevelCuttingType bevelCuttingType)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? topBevelCloseShape = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape;
            if (bevelCuttingType == BevelCuttingType.Bottom)
            {
                topBevelCloseShape = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape;
            }
            if (!IsContourContinuous(closedShapeOuterLayer, topBevelCloseShape))
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = camShape.CAMShapeParam.ClosedShapeInnerObjects[num];
                    if (closeShapeTool != null)
                    {
                        topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                        if (bevelCuttingType == BevelCuttingType.Bottom)
                        {
                            topBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                        }
                        if (!IsContourContinuous(closeShapeTool, topBevelCloseShape))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        private static bool IsContourContinuous(CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape)
        {
            if (firstCloseShape != null && secondCloseShape != null)
            {
                List<IDrawObject> drawingObjects = secondCloseShape.CloseShapeParam.DrawingObjects;
                List<IDrawObject> otherDrawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
                if (drawingObjects.Count == 1)
                {
                    return true;
                }
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IDrawObject firstDrawObject = drawingObjects[num];
                        int nextIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                        IDrawObject secondDrawObject = drawingObjects[nextIndex];
                        if (secondDrawObject != null)
                        {
                            bool flag = ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject);
                            CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(firstDrawObject, secondDrawObject);
                            if (flag || collisionStatus is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection })
                            {
                                IDrawObject? drawObject = otherDrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == firstDrawObject.Id || otherDrawObject.FamilyId == firstDrawObject.FamilyId);
                                IDrawObject? otherSecondDrawObject = otherDrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == secondDrawObject.Id || otherDrawObject.FamilyId == secondDrawObject.FamilyId);
                                if (drawObject != null && otherSecondDrawObject != null && !ShapeHelper.IsBetweenNeighbours(drawObject, otherSecondDrawObject, otherDrawingObjects))
                                {
                                    break;
                                }
                            }
                        }
                        num++;
                        continue;
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        internal static IReadOnlyList<SceneMesh>? Get3DMeshGeometries()
        {
            List<SceneMesh>? meshes = BuildMeshes(BuildExtrusionContours(), out bool topValid, out bool bottomValid);
            IsTopBevelProper &= topValid;
            IsBottomBevelProper &= bottomValid;
            return meshes;
        }

        internal static Func<IReadOnlyList<SceneMesh>?>? Prepare3DMeshGeneration()
        {
            if (!IsTopBevelProper || !IsBottomBevelProper)
            {
                return null;
            }

            ExtrusionContours contours = BuildExtrusionContours();
            return () => BuildMeshes(contours, out _, out _);
        }

        private static ExtrusionContours BuildExtrusionContours()
        {
            ExtrusionContours @class = new();
            if (_previewData == null)
            {
                return @class;
            }
            BevelPreviewData class2 = _previewData;
            @class.Outer = BuildExtrusionPoints(class2.Outer);
            for (int i = 0; i < class2.Inner.Count; i++)
            {
                PreviewContour previewContour = class2.Inner[i];
                List<ExtrusionPoint> item = BuildExtrusionPoints(previewContour);
                @class.Inner.Add(item);
            }
            _previewData = null;
            return @class;
        }

        private static List<ExtrusionPoint> BuildExtrusionPoints(PreviewContour contour)
        {
            List<ExtrusionPoint> list = [];
            int num = FirstBevelledEdgeIndex(contour.SideEdges);
            int sideIndex = 0;
            ExtrusionHeights? extrusionHeights = null;
            while (sideIndex < contour.SideEdges.Count)
            {
                PreviewEdge @class = contour.SideEdges[num];
                List<Point> pointCollection = ToPoints(@class.Points);
                List<Point> otherPointCollection = ToPoints(@class.Points);
                List<Point> secondPointCollection = ToPoints(@class.Points);
                if (num < contour.TopEdges.Count)
                {
                    PreviewEdge class2 = contour.TopEdges[num];
                    otherPointCollection = ToPoints(class2.Points);
                }
                if (num < contour.BottomEdges.Count)
                {
                    PreviewEdge class3 = contour.BottomEdges[num];
                    secondPointCollection = ToPoints(class3.Points);
                }
                ExtrusionHeights class4 = ResolveHeights(@class.Bevel, extrusionHeights);
                ExtrusionHeights class5 = new()
                {
                    BottomAngle = class4.BottomAngle,
                    BottomHeight = class4.BottomHeight,
                    SideHeight = class4.SideHeight,
                    TopAngle = class4.TopAngle,
                    TopHeight = class4.TopHeight
                };
                extrusionHeights = class5;
                if (pointCollection.Count == otherPointCollection.Count && pointCollection.Count == secondPointCollection.Count)
                {
                    for (int i = 0; i < pointCollection.Count; i++)
                    {
                        list.Add(new ExtrusionPoint
                        {
                            SidePoint = pointCollection[i],
                            BottomPoint = secondPointCollection[i],
                            TopPoint = otherPointCollection[i],
                            Heights = class4
                        });
                    }
                }
                else
                {
                    bool flag = pointCollection.Count != otherPointCollection.Count;
                    bool pointCountsDiffer = pointCollection.Count != secondPointCollection.Count;
                    if (flag && pointCountsDiffer)
                    {
                        for (int j = 0; j < pointCollection.Count; j++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                SidePoint = pointCollection[j],
                                BottomPoint = pointCollection[j],
                                TopPoint = pointCollection[j],
                                Heights = class4
                            });
                        }
                    }
                    else if (flag)
                    {
                        for (int k = 0; k < pointCollection.Count; k++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                SidePoint = pointCollection[k],
                                BottomPoint = secondPointCollection[k],
                                TopPoint = pointCollection[k],
                                Heights = class4
                            });
                        }
                    }
                    else if (pointCountsDiffer)
                    {
                        for (int l = 0; l < pointCollection.Count; l++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                SidePoint = pointCollection[l],
                                BottomPoint = pointCollection[l],
                                TopPoint = otherPointCollection[l],
                                Heights = class4
                            });
                        }
                    }
                }
                sideIndex++;
                num++;
                if (num == contour.SideEdges.Count)
                {
                    num = 0;
                }
            }
            return list;
        }

        private static int FirstBevelledEdgeIndex(List<PreviewEdge> previewEdges)
        {
            int num = previewEdges.FindIndex(edge => edge.Bevel != null);
            return num < 0 ? 0 : num;
        }

        private static List<SceneMesh>? BuildMeshes(ExtrusionContours contours, out bool topValid, out bool bottomValid)
        {
            topValid = true;
            bottomValid = true;
            List<SceneMesh> meshes = [];
            int last = contours.Outer.Count - 1;
            if (last > 0)
            {
                SceneMesh? top = BuildCapMesh(contours.Outer, contours.Inner, isTop: true);
                if (top == null)
                {
                    topValid = false;
                    return null;
                }

                SceneMesh? bottom = BuildCapMesh(contours.Outer, contours.Inner, isTop: false);
                if (bottom == null)
                {
                    bottomValid = false;
                    return null;
                }

                meshes.Add(top);
                meshes.Add(bottom);
                meshes.Add(BuildWallMesh(contours.Outer));
            }

            foreach (List<ExtrusionPoint> inner in contours.Inner)
            {
                if (inner.Count > 1)
                {
                    meshes.Add(BuildWallMesh(inner));
                }
            }
            return meshes;
        }

        private static SceneMesh BuildWallMesh(List<ExtrusionPoint> contour)
        {
            List<Vector3> positions = new(contour.Count * 12);
            List<int> indices = new(contour.Count * 18);
            for (int i = 1; i < contour.Count; i++)
            {
                AddSegmentFaces(contour[i - 1], contour[i], positions, indices);
            }

            AddSegmentFaces(contour[^1], contour[0], positions, indices);
            return new SceneMesh([.. positions], [], [.. indices]);
        }

        private static SceneMesh? BuildCapMesh(List<ExtrusionPoint> firstExtrusionPoints, List<List<ExtrusionPoint>> secondExtrusionPoints, bool isTop)
        {
            ExtrusionPoint? @class = firstExtrusionPoints.FirstOrDefault();
            if (@class == null)
            {
                return null;
            }

            List<Point> list = [];
            double num;
            if (isTop)
            {
                num = @class.Heights.SideHeight + @class.Heights.TopHeight + @class.Heights.BottomHeight;
                foreach (ExtrusionPoint item in firstExtrusionPoints)
                {
                    list.Add(item.TopPoint);
                }
            }
            else
            {
                num = 0.0;
                foreach (ExtrusionPoint extrusionPoint in firstExtrusionPoints)
                {
                    list.Add(extrusionPoint.BottomPoint);
                }
            }
            List<List<Point>> holes = [];
            if (isTop)
            {
                foreach (List<ExtrusionPoint> extrusionPoints in secondExtrusionPoints)
                {
                    List<Point> points = [];
                    foreach (ExtrusionPoint otherExtrusionPoint in extrusionPoints)
                    {
                        points.Add(otherExtrusionPoint.TopPoint);
                    }
                    holes.Add(points);
                }
            }
            else
            {
                foreach (List<ExtrusionPoint> otherExtrusionPoints in secondExtrusionPoints)
                {
                    List<Point> otherPoints = [];
                    foreach (ExtrusionPoint thirdExtrusionPoint in otherExtrusionPoints)
                    {
                        otherPoints.Add(thirdExtrusionPoint.BottomPoint);
                    }
                    holes.Add(otherPoints);
                }
            }

            return Surface3DHelper.CreateSurface(list, holes, num);
        }

        private static void AddSegmentFaces(ExtrusionPoint start, ExtrusionPoint end, List<Vector3> positions, List<int> indices)
        {
            Vector3 vector = ToVertex(start.BottomPoint.X, start.BottomPoint.Y, 0.0);
            Vector3 otherVector = ToVertex(end.BottomPoint.X, end.BottomPoint.Y, 0.0);
            Vector3 secondVector = ToVertex(end.SidePoint.X, end.SidePoint.Y, end.Heights.BottomHeight);
            Vector3 thirdVector = ToVertex(start.SidePoint.X, start.SidePoint.Y, start.Heights.BottomHeight);
            Vector3 fourthVector = ToVertex(start.SidePoint.X, start.SidePoint.Y, start.Heights.BottomHeight);
            Vector3 fifthVector = ToVertex(end.SidePoint.X, end.SidePoint.Y, end.Heights.BottomHeight);
            Vector3 sixthVector = ToVertex(end.SidePoint.X, end.SidePoint.Y, end.Heights.SideHeight + end.Heights.BottomHeight);
            Vector3 seventhVector = ToVertex(start.SidePoint.X, start.SidePoint.Y, start.Heights.SideHeight + start.Heights.BottomHeight);
            Vector3 eighthVector = ToVertex(start.SidePoint.X, start.SidePoint.Y, start.Heights.BottomHeight + start.Heights.SideHeight);
            Vector3 ninthVector = ToVertex(end.SidePoint.X, end.SidePoint.Y, end.Heights.BottomHeight + end.Heights.SideHeight);
            Vector3 tenthVector = ToVertex(end.TopPoint.X, end.TopPoint.Y, end.Heights.SideHeight + end.Heights.BottomHeight + end.Heights.TopHeight);
            Vector3 eleventhVector = ToVertex(start.TopPoint.X, start.TopPoint.Y, start.Heights.SideHeight + start.Heights.BottomHeight + start.Heights.TopHeight);
            AddQuad(vector, otherVector, secondVector, thirdVector, positions, indices);
            AddQuad(fourthVector, fifthVector, sixthVector, seventhVector, positions, indices);
            AddQuad(eighthVector, ninthVector, tenthVector, eleventhVector, positions, indices);
        }

        private static void AddQuad(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth, List<Vector3> positions, List<int> indices)
        {
            int index = positions.Count;
            positions.Add(first);
            positions.Add(second);
            positions.Add(third);
            positions.Add(fourth);
            indices.Add(index);
            indices.Add(index + 1);
            indices.Add(index + 2);
            indices.Add(index + 2);
            indices.Add(index + 3);
            indices.Add(index);
        }

        private static Vector3 ToVertex(double x, double y, double z)
        {
            return new((float)x, (float)y, (float)z);
        }

        private static void RemoveGeneratedCurves(CloseShapeTool closeShape)
        {
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
        }

    }
}
