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
            public PreviewContour Class1309_0 { get; set; }

            public List<PreviewContour> List_0 { get; set; }

            public BevelPreviewData()
            {
                Class1309_0 = new PreviewContour();
                List_0 = [];
            }
        }

        private class PreviewContour
        {
            public List<PreviewEdge> List_0 { get; set; }

            public List<PreviewEdge> List_1 { get; set; }

            public List<PreviewEdge> List_2 { get; set; }

            public PreviewContour()
            {
                List_1 = [];
                List_0 = [];
                List_2 = [];
            }
        }

        private class PreviewEdge
        {
            public string? String_0 { get; set; }

            public CommonEnums.EShape EShape_0 { get; set; }

            public IBevel? Bevel { get; set; }

            public List<UnitPoint> Points { get; set; }

            public PreviewEdge()
            {
                Points = [];
                EShape_0 = CommonEnums.EShape.Point;
            }
        }

        private class BevelFaceShapes
        {
            public CloseShapeTool? CloseShapeTool_0 { get; set; }

            public List<CloseShapeTool> List_0 { get; set; }

            public BevelFaceShapes()
            {
                List_0 = [];
            }
        }

        private class ExtrusionContours
        {
            public List<ExtrusionPoint> List_0 { get; set; }

            public List<List<ExtrusionPoint>> List_1 { get; set; }

            public ExtrusionContours()
            {
                List_0 = [];
                List_1 = [];
            }
        }

        private class ExtrusionPoint
        {
            public Point Point_0 { get; set; }

            public Point Point_1 { get; set; }

            public Point Point_2 { get; set; }

            public required ExtrusionHeights Class1314_0 { get; set; }
        }

        private class ExtrusionHeights
        {
            public double Double_0 { get; set; }

            public double Double_1 { get; set; }

            public double Double_2 { get; set; }

            public double Double_3 { get; set; }

            public double Double_4 { get; set; }
        }

        internal sealed record PointsData(CommonEnums.EShape ObjectType, IReadOnlyList<UnitPoint> Points);

        internal sealed record BevelFaceContours(IReadOnlyList<PointsData> Side, IReadOnlyList<PointsData> Top);

        internal sealed record BevelFaces(CAMShapeTool TopShape, BevelFaceContours Outer, IReadOnlyList<BevelFaceContours> Inner);

        private static double double_0;

        private static CAMShapeTool? camshapeTool_0;

        private static BevelPreviewData? class1308_0;

        private static IReadOnlyList<string>? list_0;

        private static double double_1;

        private const bool bool_0 = false;

        private const bool bool_1 = false;

        public static bool ValidAdjacentEdges { get; private set; } = true;

        private static BevelFaceShapes? MSideBevelCamShape { get; set; }

        private static BevelFaceShapes? MTopBevelCamShape { get; set; }

        private static BevelFaceShapes? MBottomBevelCamShape { get; set; }

        private static CommonCanvas? MCurrentCanvas { get; set; }

        public static bool IsTopBevelProper { get; set; }

        public static bool IsBottomBevelProper { get; set; }

        public static void Initialize3DPreview(CommonCanvas wpfcommonCanvas1, CAMShapeTool camshapeTool1, int mode, double thickness, IReadOnlyList<string>? edgeIds, double cuttingOffset)
        {
            list_0 = edgeIds;
            Smethod0(wpfcommonCanvas1, camshapeTool1, mode, thickness, cuttingOffset);
        }

        public static void GeneratePreviewDataOnDemand(IBevel? ibevel0)
        {
            Smethod2(ibevel0);
        }

        public static void Dispose()
        {
            camshapeTool_0 = null;
            MCurrentCanvas = null;
            class1308_0 = null;
        }

        internal static BevelFaces? GetBevelFaces(CAMShapeTool camshapeTool1)
        {
            CAMShapeTool cAMShapeTool = ShapeHelper.CloneCamShapeWithSameId(camshapeTool1);
            if (LoopHelper.HasLoops(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                ShapeHelper.ConvertCurveToArc(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, bool0: true);
            }
            MSideBevelCamShape = new BevelFaceShapes();
            MTopBevelCamShape = new BevelFaceShapes();
            MBottomBevelCamShape = new BevelFaceShapes();
            try
            {
                int int_ = 0;
                if (!BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    int_ = 2;
                }
                Smethod5(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), int_);
                for (int i = 0; i < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i];
                    if (closeShapeTool != null)
                    {
                        int_ = 0;
                        if (!BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool))
                        {
                            int_ = 2;
                        }
                        Smethod5(closeShapeTool, int_);
                    }
                }
                if (MSideBevelCamShape is not { CloseShapeTool_0: { } sideOuter } side ||
                    MTopBevelCamShape is not { CloseShapeTool_0: { } topOuter } top ||
                    MBottomBevelCamShape is not { CloseShapeTool_0: { } bottomOuter } bottom ||
                    side.List_0.Count != top.List_0.Count || side.List_0.Count != bottom.List_0.Count)
                {
                    return null;
                }

                List<CloseShapeTool> topContours =
                [
                    (CloseShapeTool)topOuter.Clone(),
                    .. top.List_0.Select(contour => (CloseShapeTool)contour.Clone())
                ];
                CAMShapeTool topShape = new(topContours, null, null, null, bool0: true);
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

                for (int index = 0; index < side.List_0.Count; index++)
                {
                    if (!CollectBevelPoints(preview, side.List_0[index], top.List_0[index], bottom.List_0[index]))
                    {
                        return null;
                    }
                }

                BevelFaceContours outer = ReadBevelFace(preview.Class1309_0);
                IReadOnlyList<BevelFaceContours> inner = [.. preview.List_0.Select(ReadBevelFace)];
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
            return new(ReadBevelPoints(contour.List_1), ReadBevelPoints(contour.List_0));
        }

        internal static ViewportCamera GetDefaultPerspectiveCamera()
        {
            return new(new(2521.148f, -1432.062f, 615.151f), new(-2093.643f, 1575.211f, -752.092f),
                new(-0.2f, 0.2f, 1), FieldOfView: 60);
        }

        private static void Smethod0(CommonCanvas mCurrentCanvas, CAMShapeTool camShape, int mode, double thickness, double cuttingOffset)
        {
            MCurrentCanvas = mCurrentCanvas;
            double_1 = thickness;
            double_0 = cuttingOffset;
            camshapeTool_0 = ShapeHelper.CloneCamShapeWithSameId(camShape);
            camshapeTool_0.Move(new UnitPoint(0.0 - camshapeTool_0.BoundingBoxCenter.X, 0.0 - camshapeTool_0.BoundingBoxCenter.Y));
            camshapeTool_0.UpdateMeasurementsAndLocation();
            CopyOriginalBevelParameters(camShape, camshapeTool_0);
            if (LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                if (list != null)
                {
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                if (list != null)
                {
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange([.. list]);
                }
                ShapeHelper.ConvertCurveToArc(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, bool0: true);
            }
            Smethod61(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
            for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                Smethod61(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i]);
            }
            Smethod1(mode);
        }

        private static void Smethod1(int mode)
        {
            if (camshapeTool_0 is not { } shape)
            {
                return;
            }

            try
            {
                CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(shape);
                Smethod4(camshapeTool_, null, mode);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod2(IBevel? bevel)
        {
            try
            {
                if (camshapeTool_0 != null)
                {
                    int int_ = 0;
                    CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_0);
                    if (bevel != null)
                    {
                        int_ = bevel.AppliedOn;
                        Smethod3(ref camshapeTool_, bevel);
                    }
                    Smethod4(camshapeTool_, bevel, int_);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod3(ref CAMShapeTool camShape, IBevel? bevel)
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
                    if (list_0 is null)
                    {
                        break;
                    }
                    foreach (string edgeId in list_0)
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
                        closeShapeTool = Smethod26(camShape);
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

        private static void Smethod4(CAMShapeTool camShape, IBevel? bevel, int int_0)
        {
            MSideBevelCamShape = new BevelFaceShapes();
            MTopBevelCamShape = new BevelFaceShapes();
            MBottomBevelCamShape = new BevelFaceShapes();
            Smethod5(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), int_0);
            for (int i = 0; i < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool = camShape.CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool != null)
                {
                    Smethod5(closeShapeTool, int_0);
                }
            }
            if (Smethod32(bevel) &&
                MSideBevelCamShape.CloseShapeTool_0 is { } sideOuter &&
                MTopBevelCamShape.CloseShapeTool_0 is { } topOuter &&
                MBottomBevelCamShape.CloseShapeTool_0 is { } bottomOuter)
            {
                BevelPreviewData preview = new();
                class1308_0 = preview;
                if (CollectBevelPoints(preview, sideOuter, topOuter, bottomOuter))
                {
                    for (int j = 0; j < MSideBevelCamShape.List_0.Count; j++)
                    {
                        CloseShapeTool closeShapeTool_ = MSideBevelCamShape.List_0[j];
                        CloseShapeTool closeShape = MTopBevelCamShape.List_0[j];
                        CloseShapeTool otherBottomOuter = MBottomBevelCamShape.List_0[j];
                        if (!CollectBevelPoints(preview, closeShapeTool_, closeShape, otherBottomOuter))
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

        private static void Smethod5(CloseShapeTool closeShapeTool_0, int int_0)
        {
            bool isInsideOffset = closeShapeTool_0.IsOuterShape;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
            CloseShapeTool? closeShape = null;
            closeShape = (!bool_1) ? closeShapeTool : (closeShapeTool.ReverseOffset(double_0, isInsideOffset, closeShapeTool) as CloseShapeTool);
            CloseShapeTool otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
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
            CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_);
            otherCloseShape.CloseShapeParam.DrawingObjects.Clear();
            otherCloseShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
            Smethod30(otherCloseShape, BevelCuttingType.Side);
            CloseShapeTool thirdCloseShape = (CloseShapeTool)otherCloseShape.Clone();
            List<IDrawObject> collection = drawingObjects.CloneWithSameId();
            thirdCloseShape.CloseShapeParam.DrawingObjects.Clear();
            thirdCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            CloseShapeTool fourthCloseShape = (CloseShapeTool)otherCloseShape.Clone();
            List<IDrawObject> collection2 = drawingObjects.CloneWithSameId();
            fourthCloseShape.CloseShapeParam.DrawingObjects.Clear();
            fourthCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection2);
            switch (int_0)
            {
                case 0:
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(otherCloseShape);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(thirdCloseShape, Smethod6);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(fourthCloseShape, Smethod6);
                    Smethod12(thirdCloseShape, otherCloseShape, BevelCuttingType.Top, eArc3PDirection_);
                    Smethod12(fourthCloseShape, otherCloseShape, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
                case 1:
                case 2:
                    Smethod11(thirdCloseShape, BevelCuttingType.Top, eArc3PDirection_);
                    Smethod11(fourthCloseShape, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
                default:
                    break;
            }
            Smethod61(thirdCloseShape);
            Smethod61(fourthCloseShape);
        }

        private static bool Smethod6(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel == null || drawObject.ShapeParam.Bevel.AppliedOn != 0;
        }

        private static bool CollectBevelPoints(BevelPreviewData preview,
            CloseShapeTool sideOuter, CloseShapeTool topOuter, CloseShapeTool bottomOuter)
        {
            bool bool_ = false;
            bool bool_2 = false;
            PreviewContour @class = new();
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            Smethod31(ref sideOuter, ref topOuter, ref bottomOuter);
            for (int i = 0; i < sideOuter.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = sideOuter.CloseShapeParam.DrawingObjects[i];
                if (drawObject != null)
                {
                    PreviewEdge class2 = new()
                    {
                        String_0 = drawObject.Id
                    };
                    class2.Points.AddRange(Smethod27(drawObject));
                    class2.Bevel = drawObject.ShapeParam.Bevel;
                    class2.EShape_0 = drawObject.ObjectType;
                    @class.List_1.Add(class2);
                    class2 = Smethod8(topOuter, drawObject, @class.List_1, @class.List_0, list, ref bool_);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_0.Add(class2);
                    }
                    class2 = Smethod8(bottomOuter, drawObject, @class.List_1, @class.List_2, drawObjects, ref bool_2);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_2.Add(class2);
                    }
                }
            }
            list.ForEach(idrawObject_0 =>
            {
                _ = topOuter.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            Smethod9(list, @class.List_0, topOuter, sideOuter, @class.List_1, @class.List_2);
            drawObjects.ForEach(idrawObject_0 =>
            {
                _ = bottomOuter.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            Smethod9(drawObjects, @class.List_2, bottomOuter, sideOuter, @class.List_1, @class.List_0);
            if (sideOuter.IsOuterShape)
            {
                preview.Class1309_0 = @class;
            }
            else
            {
                preview.List_0.Add(@class);
            }
            if (bool_ && bool_2)
            {
                return true;
            }
            if (!bool_)
            {
                IsTopBevelProper = false;
                return false;
            }
            if (!bool_2)
            {
                IsBottomBevelProper = false;
                return false;
            }
            return false;
        }

        private static PreviewEdge Smethod8(CloseShapeTool closeShape, IDrawObject idrawObject_0, List<PreviewEdge> firstPreviewEdges, List<PreviewEdge> secondPreviewEdges, List<IDrawObject> drawObjects, ref bool bool_4)
        {
            PreviewEdge @class = new();
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
            if (!bool_4)
            {
                bool_4 = Smethod39(idrawObject_0, drawObject);
            }
            if (drawObject != null)
            {
                @class.String_0 = drawObject.Id;
                @class.EShape_0 = drawObject.ObjectType;
                ShapeHelper.OrderShape(idrawObject_0, drawObject);
                drawObjects.Add(drawObject);
                if (idrawObject_0.ObjectType == drawObject.ObjectType)
                {
                    List<UnitPoint> list = Smethod27(drawObject);
                    if (firstPreviewEdges.Last().Points.Count != list.Count)
                    {
                        @class = Smethod24(idrawObject_0, drawObject);
                    }
                    else
                    {
                        @class.Points.AddRange(list);
                    }
                }
                else
                {
                    @class = Smethod24(idrawObject_0, drawObject);
                }
            }
            else
            {
                @class.String_0 = idrawObject_0.Id;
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

        private static void Smethod9(List<IDrawObject> drawObjects, List<PreviewEdge> firstPreviewEdges, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, List<PreviewEdge> secondPreviewEdges, List<PreviewEdge> thirdPreviewEdges)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject firstDrawObject = drawObjects[i];
                int index = (i + 1) % drawObjects.Count;
                IDrawObject secondDrawObject = drawObjects[index];
                if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, bool0: false, bool1: true))
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.FindConnectedShape(firstDrawObject, bool_0: false, bool_1: true, firstCloseShape.CloseShapeParam.DrawingObjects);
                if (drawObject == null || !ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject, bool0: false, bool1: true))
                {
                    continue;
                }
                int num = firstPreviewEdges.FindIndex(item => item.String_0 == secondDrawObject.Id);
                if (num == -1)
                {
                    continue;
                }
                int int_ = secondPreviewEdges.FindIndex(item => item.String_0 == secondDrawObject.Id);
                int_ = ShapeHelper.GetPreviousIndex(int_, secondPreviewEdges.Count);
                if (int_ == -1)
                {
                    continue;
                }
                int int_2 = thirdPreviewEdges.FindIndex(item => item.String_0 == secondDrawObject.Id);
                int_2 = ShapeHelper.GetPreviousIndex(int_2, thirdPreviewEdges.Count);
                if (int_2 != -1)
                {
                    List<UnitPoint> list = Smethod27(drawObject);
                    PreviewEdge @class = new()
                    {
                        String_0 = drawObject.Id,
                        Points = list,
                        EShape_0 = drawObject.ObjectType
                    };
                    PreviewEdge item = @class;
                    firstPreviewEdges.Insert(num, item);
                    UnitPoint unitPoint = secondPreviewEdges[int_].Points.Last();
                    UnitPoint otherUnitPoint = thirdPreviewEdges[int_2].Points.Last();
                    PreviewEdge class2 = new();
                    PreviewEdge class3 = new();
                    for (int num2 = 0; num2 < list.Count; num2++)
                    {
                        class2.Points.Add(unitPoint);
                        class3.Points.Add(otherUnitPoint);
                    }
                    IDrawObject? otherDrawObject = secondCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject3 => drawObject3.Id == firstDrawObject.Id);
                    if (otherDrawObject != null)
                    {
                        class2.Bevel = otherDrawObject.ShapeParam.Bevel;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(int_, secondPreviewEdges.Count);
                    secondPreviewEdges.Insert(nextIndex, class2);
                    int nextIndex2 = ShapeHelper.GetNextIndex(int_2, thirdPreviewEdges.Count);
                    thirdPreviewEdges.Insert(nextIndex2, class3);
                }
            }
        }

        private static IReadOnlyList<PointsData> ReadBevelPoints(IReadOnlyList<PreviewEdge> edges)
        {
            return [.. edges.Select(edge => new PointsData(edge.EShape_0, [.. edge.Points]))];
        }

        private static void Smethod11(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            double offsetBy = 0.0;
            IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects.First();
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        offsetBy = Smethod25(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                        break;
                    case BevelCuttingType.Bottom:
                        offsetBy = Smethod25(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                bool offsetInside = closeShape.IsOuterShape;
                OffsetShape offsetShape = new()
                {
                    OffsetBy = offsetBy,
                    OffsetInside = offsetInside
                };
                OffsetShape offsetShape_ = offsetShape;
                CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
                ShapeHelper.ReverseOffsetCloseShape(ref otherCloseShape, offsetShape_);
                if (otherCloseShape != null)
                {
                    List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                    drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_0, bool0: true);
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShape.UpdateMeasurementsAndLocation();
                }
                Smethod30(closeShape, bevelCuttingType);
            }
            else
            {
                Smethod30(closeShape, bevelCuttingType);
            }
        }

        private static void Smethod12(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType, CommonEnums.EArc3PDirection eArc3PDirection_0)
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
                            offsetBy = Smethod25(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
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
                        offsetBy = Smethod25(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        break;
                    case BevelCuttingType.Side:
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
                    secondDrawObject = OneBlastingHelper.Smethod15(secondDrawObject, secondCloseShape.CloseShapeParam.DrawingObjects);
                    if (secondDrawObject != null)
                    {
                        list.Add(secondDrawObject);
                        drawObjects.Add(secondDrawObject);
                    }
                }
            }
            if (drawObjects != null && drawObjects.Count > 0)
            {
                OneBlastingHelper.Smethod14(drawObjects, secondCloseShape.CloseShapeParam.DrawingObjects);
            }
            List<IDrawObject>? list_ = JoinOffsetEdges(list, firstCloseShape.CloseShapeParam.DrawingObjects,
                flag, eArc3PDirection_0);
            if (list_ != null)
            {
                TrimOffsetIntersections(list_);
                firstCloseShape.CloseShapeParam.DrawingObjects.Clear();
                firstCloseShape.CloseShapeParam.DrawingObjects.AddRange(list_);
            }
            firstCloseShape.UpdateMeasurementsAndLocation();
            Smethod30(firstCloseShape, bevelCuttingType);
        }

        internal static List<IDrawObject>? JoinOffsetEdges(IReadOnlyList<IDrawObject> offsetEdges,
            IReadOnlyList<IDrawObject> referenceEdges, bool useInternalJoin, CommonEnums.EArc3PDirection direction)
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

                    joined = JoinOffsetPair(edge, next, previous, endPoint, useInternalJoin, direction);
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
            UnitPoint joint, bool useInternalJoin, CommonEnums.EArc3PDirection direction)
        {
            if (edge.ObjectType is not (CommonEnums.EShape.Line or CommonEnums.EShape.Curve) ||
                next.ObjectType is not (CommonEnums.EShape.Line or CommonEnums.EShape.Curve))
            {
                return null;
            }

            const double offset = 0.0;
            return (edge.CloneDrawingObjectWithSameId(), next.CloneDrawingObjectWithSameId()) switch
            {
                (LineTool first, LineTool second) => useInternalJoin
                    ? MeetLinesInternal(first, second, offset, useInternalJoin, joint, direction)
                    : MeetLines(first, second, offset, useInternalJoin, joint, direction),
                (LineTool first, CurveTool second) => useInternalJoin
                    ? MeetLineCurveInternal(first, second, offset, useInternalJoin, joint, direction)
                    : MeetLineCurve(first, second, offset, useInternalJoin, joint, direction),
                (CurveTool first, LineTool second) when previous is null or CurveTool => useInternalJoin
                    ? MeetCurveLineInternal(previous as CurveTool ?? first, second, offset, useInternalJoin, joint, direction)
                    : MeetCurveLine(previous as CurveTool ?? first, second, offset, useInternalJoin, joint, direction),
                (CurveTool first, CurveTool second) => MeetCurveCurve(first, second, offset, useInternalJoin, joint, direction),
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

        public static List<IDrawObject> MeetLines(LineTool firstLine, LineTool secondLine, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                list.Add(firstLine);
                list.Add(secondLine);
                return list;
            }
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref otherUnitPoint, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointInLine = LineHelper.IsPointInLine(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                if (flag && isPointInLine)
                {
                    firstLine.LineParam.EndPoint = otherUnitPoint;
                    secondLine.LineParam.StartPoint = otherUnitPoint;
                    if (firstLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        firstLine.LineParam.Bevel = null;
                        firstLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (secondLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        secondLine.LineParam.Bevel = null;
                        secondLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                else if (flag)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag3 = IntersectionHelper.ContainsPointOnEdge(firstLine, drawObject.ShapeParam.Points.First());
                    bool flag4 = IntersectionHelper.ContainsPointOnEdge(firstLine, drawObject.ShapeParam.Points.Last());
                    if (flag3 && flag4)
                    {
                        firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                        list.Add(firstLine);
                        list.Add(secondLine);
                    }
                    else
                    {
                        list.Add(firstLine);
                        list.Add(drawObject);
                        list.Add(secondLine);
                    }
                }
                else if (isPointInLine)
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag5 = IntersectionHelper.ContainsPointOnEdge(secondLine, shape.ShapeParam.Points.First());
                    bool flag6 = IntersectionHelper.ContainsPointOnEdge(secondLine, shape.ShapeParam.Points.Last());
                    if (flag5 && flag6)
                    {
                        secondLine.LineParam.StartPoint = firstLine.LineParam.EndPoint;
                        list.Add(firstLine);
                        list.Add(secondLine);
                    }
                    else
                    {
                        list.Add(firstLine);
                        list.Add(shape);
                        list.Add(secondLine);
                    }
                }
                else
                {
                    if (offset == 0.0)
                    {
                        double num = PointHelper.Distance(joint, firstLine.LineParam.EndPoint);
                        double distance = PointHelper.Distance(joint, secondLine.LineParam.StartPoint);
                        if (num.RoundToSmallPrecision().EqualsInPrecision4(distance.RoundToSmallPrecision()))
                        {
                            offset = num.RoundToSmallPrecision();
                        }
                    }
                    if (offset > 0.0)
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        List<IDrawObject> drawObjects = [firstLine, line, secondLine];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects);
                        CurveParameter curveParameter = new(joint, offset, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, direction)
                        {
                            IsGenerated = true
                        };
                        CurveParameter shapeParam = curveParameter;
                        CommonEnums.PointDirection direction2 = PointHelper.GetDirection(firstLine.LineParam.EndPoint, joint, secondLine.LineParam.StartPoint);
                        if (direction2 == CommonEnums.PointDirection.Collinear)
                        {
                            shapeParam.CenterPoint = UnitPoint.Empty;
                        }
                        if (!shapeParam.CenterPoint.IsNaN)
                        {
                            IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                            otherShape.ShapeParam.Bevel = null;
                            otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(firstLine);
                            list.Add(otherShape);
                            list.Add(secondLine);
                        }
                        else
                        {
                            IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                            thirdShape.ShapeParam.Bevel = null;
                            thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(firstLine);
                            list.Add(thirdShape);
                            list.Add(secondLine);
                        }
                    }
                    else
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        fourthShape.ShapeParam.Bevel = null;
                        fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstLine);
                        list.Add(fourthShape);
                        list.Add(secondLine);
                    }
                }
            }
            else
            {
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter otherCurveParameter = new(firstLine.LineParam.EndPoint, unitPoint, secondLine.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter otherShapeParam = otherCurveParameter;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(firstLine.LineParam.EndPoint, unitPoint, secondLine.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    otherShapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!otherShapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(drawObject6);
                    list.Add(secondLine);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(drawObject7);
                    list.Add(secondLine);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool first, CurveTool curve, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(curve);
            if (first.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                first.LineParam.EndPoint = curve.CurveParam.StartPoint;
                list.Add(first);
                list.Add(curve);
                return list;
            }
            double double_3 = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, first.LineParam.StartPoint.X, first.LineParam.StartPoint.Y, first.LineParam.EndPoint.X, first.LineParam.EndPoint.Y, ref double_3, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool secondLine = Smethod15(curve, bool_4: true);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(first, secondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter curveParameter = new(first.LineParam.EndPoint, unitPoint, curve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(first.LineParam.EndPoint, joint, curve.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    shapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(drawObject);
                    list.Add(curve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(shape);
                    list.Add(curve);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(double_3, firstY);
                UnitPoint second = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = IntersectionHelper.ChooseLineCurveIntersection(first, otherUnitPoint, second, true);
                }
                bool flag = LineHelper.IsPointInLine(first.LineParam.StartPoint, first.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    first.LineParam.EndPoint = otherUnitPoint;
                    curve.CurveParam.StartPoint = otherUnitPoint;
                    if (first.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        first.ShapeParam.Bevel = null;
                        first.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(first);
                    list.Add(curve);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(otherShape);
                    list.Add(curve);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(thirdShape);
                    list.Add(curve);
                }
                else
                {
                    LineTool line = Smethod15(curve, bool_4: true);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(first, line, offset, useInternalJoin, joint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(first.LineParam.EndPoint, thirdUnitPoint, curve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(first.LineParam.EndPoint, thirdUnitPoint, curve.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        otherShapeParam.CenterPoint = UnitPoint.Empty;
                    }
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        fourthShape.ShapeParam.Bevel = null;
                        fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(first);
                        list.Add(fourthShape);
                        list.Add(curve);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(first);
                        list.Add(drawObject6);
                        list.Add(curve);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curve, LineTool second, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(second);
            if (curve.CurveParam.EndPoint.IsConnected(second.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = second.LineParam.StartPoint;
                list.Add(curve);
                list.Add(second);
                return list;
            }
            double double_3 = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, second.LineParam.StartPoint.X, second.LineParam.StartPoint.Y, second.LineParam.EndPoint.X, second.LineParam.EndPoint.Y, ref double_3, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool firstLine = Smethod15(curve, bool_4: false);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, second, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter curveParameter = new(curve.CurveParam.EndPoint, unitPoint, second.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curve.CurveParam.EndPoint, unitPoint, second.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    shapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(drawObject);
                    list.Add(second);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(shape);
                    list.Add(second);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(double_3, firstY);
                UnitPoint otherSecond = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = IntersectionHelper.ChooseLineCurveIntersection(second, otherUnitPoint, otherSecond, false);
                }
                bool flag = LineHelper.IsPointInLine(second.LineParam.StartPoint, second.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    second.LineParam.StartPoint = otherUnitPoint;
                    curve.CurveParam.EndPoint = otherUnitPoint;
                    if (second.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        second.ShapeParam.Bevel = null;
                        second.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curve);
                    list.Add(second);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(otherShape);
                    list.Add(second);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(thirdShape);
                    list.Add(second);
                }
                else
                {
                    LineTool line = Smethod15(curve, bool_4: false);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(line, second, offset, useInternalJoin, joint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(curve.CurveParam.EndPoint, thirdUnitPoint, second.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curve.CurveParam.EndPoint, thirdUnitPoint, second.LineParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        otherShapeParam.CenterPoint = UnitPoint.Empty;
                    }
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        fourthShape.ShapeParam.Bevel = null;
                        fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curve);
                        list.Add(fourthShape);
                        list.Add(second);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curve);
                        list.Add(drawObject6);
                        list.Add(second);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool firstCurve, CurveTool secondCurve, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.CurveParam.EndPoint = secondCurve.CurveParam.StartPoint;
                list.Add(firstCurve);
                list.Add(secondCurve);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.X, firstCurve.CurveParam.CenterPoint.Y, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.X, secondCurve.CurveParam.CenterPoint.Y, secondCurve.CurveParam.Radius, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
            {
                LineTool lineTool = Smethod15(firstCurve, bool_4: false);
                LineTool secondLine = Smethod15(secondCurve, bool_4: true);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(lineTool, secondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter curveParameter = new(firstCurve.CurveParam.EndPoint, unitPoint, secondCurve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (firstCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && secondCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    shapeParam.Direction = CommonEnums.EArc3PDirection.kCW;
                }
                else if (firstCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && secondCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    shapeParam.Direction = CommonEnums.EArc3PDirection.kCCW;
                }
                if (Math.Round(Math.Abs(shapeParam.StartAngle - shapeParam.EndAngle), 1) < 0.1)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    line.ShapeParam.Bevel = null;
                    line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(line);
                    list.Add(secondCurve);
                    return list;
                }
                CommonEnums.PointDirection direction = PointHelper.GetDirection(firstCurve.CurveParam.EndPoint, unitPoint, secondCurve.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    shapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(drawObject);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(shape);
                    list.Add(secondCurve);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(double_3, double_4);
                UnitPoint secondUnitPoint = new(double_5, double_6);
                otherUnitPoint = Smethod17(firstCurve, secondCurve, otherUnitPoint, secondUnitPoint);
                if (firstCurve.CurveParam.EndPoint.IsConnected(otherUnitPoint, CommonConstants.MeetTolerance))
                {
                    firstCurve.CurveParam.EndPoint = otherUnitPoint;
                }
                if (secondCurve.CurveParam.StartPoint.IsConnected(otherUnitPoint, CommonConstants.MeetTolerance))
                {
                    secondCurve.CurveParam.StartPoint = otherUnitPoint;
                }
                bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, otherUnitPoint, CommonConstants.PointTolerance);
                if (flag && isPointOnCurve)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(firstCurve.CurveParam, secondCurve.CurveParam, otherUnitPoint);
                    list.Add(firstCurve);
                    list.Add(secondCurve);
                }
                else if (!flag && !isPointOnCurve)
                {
                    LineTool firstLine = Smethod15(firstCurve, bool_4: false);
                    LineTool otherSecondLine = Smethod15(secondCurve, bool_4: true);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, otherSecondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(firstCurve.CurveParam.EndPoint, thirdUnitPoint, secondCurve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (firstCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && secondCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                    {
                        otherShapeParam.Direction = CommonEnums.EArc3PDirection.kCW;
                    }
                    else if (firstCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && secondCurve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                    {
                        otherShapeParam.Direction = CommonEnums.EArc3PDirection.kCCW;
                    }
                    if (Math.Round(Math.Abs(otherShapeParam.StartAngle - otherShapeParam.EndAngle), 1) < 0.1)
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                        line2.ShapeParam.Bevel = null;
                        line2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstCurve);
                        list.Add(line2);
                        list.Add(secondCurve);
                        return list;
                    }
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(firstCurve.CurveParam.EndPoint, thirdUnitPoint, secondCurve.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        otherShapeParam.CenterPoint = UnitPoint.Empty;
                    }
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        otherShape.ShapeParam.Bevel = null;
                        otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstCurve);
                        list.Add(otherShape);
                        list.Add(secondCurve);
                    }
                    else
                    {
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, otherSecondLine.LineParam.StartPoint));
                        thirdShape.ShapeParam.Bevel = null;
                        thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstCurve);
                        list.Add(thirdShape);
                        list.Add(secondCurve);
                    }
                }
                else
                {
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    fourthShape.ShapeParam.Bevel = null;
                    fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(fourthShape);
                    list.Add(secondCurve);
                }
            }
            return list;
        }

        private static LineTool Smethod15(CurveTool curve, bool bool_4)
        {
            UnitPoint[] polylinePoints = curve.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = bool_4 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 3)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list.Last()));
        }

        private static UnitPoint Smethod17(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 && flag6
                ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : flag3 ? firstUnitPoint : flag6 ? secondUnitPoint : !flag && !flag2 ? !flag4 && !flag5 ? firstUnitPoint : secondUnitPoint : firstUnitPoint;
        }

        private static List<IDrawObject> MeetLinesInternal(LineTool firstLine, LineTool secondLine, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                list.Add(firstLine);
                list.Add(secondLine);
                return list;
            }
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref otherUnitPoint, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointInLine = LineHelper.IsPointInLine(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                if (!flag && !isPointInLine)
                {
                    if (flag)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        drawObject.ShapeParam.Bevel = null;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag3 = IntersectionHelper.ContainsPointOnEdge(firstLine, drawObject.ShapeParam.Points.First());
                        bool flag4 = IntersectionHelper.ContainsPointOnEdge(firstLine, drawObject.ShapeParam.Points.Last());
                        if (flag3 && flag4)
                        {
                            firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                            list.Add(firstLine);
                            list.Add(secondLine);
                        }
                        else
                        {
                            list.Add(firstLine);
                            list.Add(drawObject);
                            list.Add(secondLine);
                        }
                    }
                    else if (isPointInLine)
                    {
                        IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        shape.ShapeParam.Bevel = null;
                        shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag5 = IntersectionHelper.ContainsPointOnEdge(secondLine, shape.ShapeParam.Points.First());
                        bool flag6 = IntersectionHelper.ContainsPointOnEdge(secondLine, shape.ShapeParam.Points.Last());
                        if (flag5 && flag6)
                        {
                            secondLine.LineParam.StartPoint = firstLine.LineParam.EndPoint;
                            list.Add(firstLine);
                            list.Add(secondLine);
                        }
                        else
                        {
                            list.Add(firstLine);
                            list.Add(shape);
                            list.Add(secondLine);
                        }
                    }
                    else
                    {
                        if (offset == 0.0)
                        {
                            double num = PointHelper.Distance(joint, firstLine.LineParam.EndPoint);
                            double distance = PointHelper.Distance(joint, secondLine.LineParam.StartPoint);
                            if (num.RoundToSmallPrecision().EqualsInPrecision4(distance.RoundToSmallPrecision()))
                            {
                                offset = num.RoundToSmallPrecision();
                            }
                        }
                        if (offset > 0.0)
                        {
                            LineTool line = LineTool.GetLine(new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                            List<IDrawObject> drawObjects = [firstLine, line, secondLine];
                            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects);
                            CurveParameter curveParameter = new(joint, offset, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, direction)
                            {
                                IsGenerated = true
                            };
                            CurveParameter shapeParam = curveParameter;
                            CommonEnums.PointDirection direction2 = PointHelper.GetDirection(firstLine.LineParam.EndPoint, joint, secondLine.LineParam.StartPoint);
                            if (direction2 == CommonEnums.PointDirection.Collinear)
                            {
                                shapeParam.CenterPoint = UnitPoint.Empty;
                            }
                            if (!shapeParam.CenterPoint.IsNaN)
                            {
                                IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                                otherShape.ShapeParam.Bevel = null;
                                otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(firstLine);
                                list.Add(otherShape);
                                list.Add(secondLine);
                            }
                            else
                            {
                                IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                                thirdShape.ShapeParam.Bevel = null;
                                thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(firstLine);
                                list.Add(thirdShape);
                                list.Add(secondLine);
                            }
                        }
                        else
                        {
                            IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                            fourthShape.ShapeParam.Bevel = null;
                            fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(firstLine);
                            list.Add(fourthShape);
                            list.Add(secondLine);
                        }
                    }
                }
                else
                {
                    firstLine.LineParam.EndPoint = otherUnitPoint;
                    secondLine.LineParam.StartPoint = otherUnitPoint;
                    if (firstLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        firstLine.LineParam.Bevel = null;
                        firstLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (secondLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        secondLine.LineParam.Bevel = null;
                        secondLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
            }
            else
            {
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter otherCurveParameter = new(firstLine.LineParam.EndPoint, unitPoint, secondLine.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter otherShapeParam = otherCurveParameter;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(firstLine.LineParam.EndPoint, unitPoint, secondLine.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    otherShapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!otherShapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(drawObject6);
                    list.Add(secondLine);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(drawObject7);
                    list.Add(secondLine);
                }
            }
            return list;
        }

        private static List<IDrawObject> MeetLineCurveInternal(LineTool first, CurveTool curve, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(curve);
            if (first.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                first.LineParam.EndPoint = curve.CurveParam.StartPoint;
                list.Add(first);
                list.Add(curve);
                return list;
            }
            double double_3 = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, first.LineParam.StartPoint.X, first.LineParam.StartPoint.Y, first.LineParam.EndPoint.X, first.LineParam.EndPoint.Y, ref double_3, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool secondLine = Smethod15(curve, bool_4: true);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(first, secondLine, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter curveParameter = new(first.LineParam.EndPoint, unitPoint, curve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(first.LineParam.EndPoint, joint, curve.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    shapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(drawObject);
                    list.Add(curve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(shape);
                    list.Add(curve);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(double_3, firstY);
                UnitPoint second = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = IntersectionHelper.ChooseLineCurveIntersection(first, otherUnitPoint, second, true);
                }
                bool flag = LineHelper.IsPointInLine(first.LineParam.StartPoint, first.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    first.LineParam.EndPoint = otherUnitPoint;
                    curve.CurveParam.StartPoint = otherUnitPoint;
                    if (first.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        first.ShapeParam.Bevel = null;
                        first.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(first);
                    list.Add(curve);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(otherShape);
                    list.Add(curve);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(thirdShape);
                    list.Add(curve);
                }
                else
                {
                    LineTool line = Smethod15(curve, bool_4: true);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(first, line, offset, useInternalJoin, joint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(first.LineParam.EndPoint, thirdUnitPoint, curve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter thirdCurveParameter = otherCurveParameter;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(first.LineParam.EndPoint, thirdUnitPoint, curve.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        thirdCurveParameter.CenterPoint = UnitPoint.Empty;
                    }
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(first.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    fourthShape.ShapeParam.Bevel = null;
                    fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(first);
                    list.Add(fourthShape);
                    list.Add(curve);
                }
            }
            return list;
        }

        private static List<IDrawObject> MeetCurveLineInternal(CurveTool curve, LineTool second, double offset, bool useInternalJoin, UnitPoint joint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(second);
            if (curve.CurveParam.EndPoint.IsConnected(second.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = second.LineParam.StartPoint;
                list.Add(curve);
                list.Add(second);
                return list;
            }
            double double_3 = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, second.LineParam.StartPoint.X, second.LineParam.StartPoint.Y, second.LineParam.EndPoint.X, second.LineParam.EndPoint.Y, ref double_3, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool firstLine = Smethod15(curve, bool_4: false);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, second, offset, useInternalJoin, joint, eArc3PDirection0);
                CurveParameter curveParameter = new(curve.CurveParam.EndPoint, unitPoint, second.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curve.CurveParam.EndPoint, unitPoint, second.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    shapeParam.CenterPoint = UnitPoint.Empty;
                }
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(drawObject);
                    list.Add(second);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(shape);
                    list.Add(second);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(double_3, firstY);
                UnitPoint otherSecond = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = IntersectionHelper.ChooseLineCurveIntersection(second, otherUnitPoint, otherSecond, false);
                }
                bool flag = LineHelper.IsPointInLine(second.LineParam.StartPoint, second.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    second.LineParam.StartPoint = otherUnitPoint;
                    curve.CurveParam.EndPoint = otherUnitPoint;
                    if (second.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        second.ShapeParam.Bevel = null;
                        second.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curve);
                    list.Add(second);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(otherShape);
                    list.Add(second);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(thirdShape);
                    list.Add(second);
                }
                else
                {
                    LineTool line = Smethod15(curve, bool_4: false);
                    UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(line, second, offset, useInternalJoin, joint, eArc3PDirection0);
                    _ = new CurveParameter(curve.CurveParam.EndPoint, p, second.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, second.LineParam.StartPoint));
                    fourthShape.ShapeParam.Bevel = null;
                    fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(fourthShape);
                    list.Add(second);
                }
            }
            return list;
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
                                Smethod22(edges, index, otherIndex);
                            }
                            trimmed = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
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

        private static void Smethod22(List<IDrawObject> drawObjects, int index, int otherIndex)
        {
            int count = drawObjects.Count;
            for (int i = otherIndex + 1; i < count; i++)
            {
                drawObjects.RemoveAt(otherIndex + 1);
            }
            for (int j = 0; j < index; j++)
            {
                drawObjects.RemoveAt(0);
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
                CloseShapeTool? closeShapeTool = preview.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.Id == closeShape.Id);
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

        private static PreviewEdge Smethod24(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            PreviewEdge @class = new();
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve &&
                secondDrawObject is LineTool { ObjectType: CommonEnums.EShape.Line } line)
            {
                List<UnitPoint> list = Smethod27(firstDrawObject);
                UnitPoint[] polylinePoints = LineHelper.GetPolylinePoints(line, list.Count);
                @class.Points.AddRange(polylinePoints);
            }
            else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                List<UnitPoint> unitPoints = Smethod27(firstDrawObject);
                List<UnitPoint> otherUnitPoints = Smethod27(secondDrawObject);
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

        private static double Smethod25(double double_2, double double_3)
        {
            return double_3 * Math.Tan(ConversionHelper.DegressToRadians(double_2));
        }

        private static CloseShapeTool? Smethod26(CAMShapeTool camShape)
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

        private static List<UnitPoint> Smethod27(IDrawObject edge)
        {
            int samplePoints = bool_0 ? 360 : 180;
            return edge switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => [.. ArcHelper.GetPolylinePoints(curve, samplePoints)],
                CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => [.. CircleHelper.GetPolylinePoints(circle, samplePoints)],
                _ => [.. edge.GetPolylinePoints(isAllPoints: true)]
            };
        }

        private static List<Point> Smethod28(List<UnitPoint> unitPoints)
        {
            List<Point> pointCollection = new(unitPoints.Count);
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
                pointCollection.Add(new Point(unitPoint.X, unitPoint.Y));
            }
            return pointCollection;
        }

        private static ExtrusionHeights Smethod29(IBevel? bevel, ExtrusionHeights? class1314_0)
        {
            if (bevel == null)
            {
                if (class1314_0 == null)
                {
                    ExtrusionHeights @class = new()
                    {
                        Double_1 = double_1
                    };
                    return @class;
                }
                ExtrusionHeights class2 = new()
                {
                    Double_4 = class1314_0.Double_4,
                    Double_2 = class1314_0.Double_2,
                    Double_1 = class1314_0.Double_1,
                    Double_3 = class1314_0.Double_3,
                    Double_0 = class1314_0.Double_0
                };
                return class2;
            }
            ExtrusionHeights class3 = new()
            {
                Double_4 = bevel.BottomAngle,
                Double_2 = bevel.BottomHeight,
                Double_1 = bevel.SideHeight,
                Double_3 = bevel.TopAngle,
                Double_0 = bevel.TopHeight
            };
            return class3;
        }

        private static void Smethod30(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType)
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
                preview.CloseShapeTool_0 = closeShape;
            }
            else
            {
                preview.List_0.Add(closeShape);
            }
        }

        private static void Smethod31(ref CloseShapeTool firstCloseShape, ref CloseShapeTool secondCloseShape, ref CloseShapeTool thirdCloseShape)
        {
            int num = -1;
            int num2 = 0;
            int num3;
            int num4;
            while (true)
            {
                if (num2 >= firstCloseShape.CloseShapeParam.DrawingObjects.Count)
                {
                    return;
                }
                IDrawObject otherDrawObject = firstCloseShape.CloseShapeParam.DrawingObjects[num2];
                if (otherDrawObject != null)
                {
                    num++;
                    num3 = secondCloseShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == otherDrawObject.Id);
                    if (num3 != -1)
                    {
                        num4 = thirdCloseShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == otherDrawObject.Id);
                        if (num4 != -1)
                        {
                            break;
                        }
                    }
                }
                num2++;
            }
            firstCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num, firstCloseShape.CloseShapeParam.DrawingObjects);
            secondCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num3, secondCloseShape.CloseShapeParam.DrawingObjects);
            thirdCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num4, thirdCloseShape.CloseShapeParam.DrawingObjects);
        }

        private static bool Smethod32(IBevel? bevel)
        {
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (camshapeTool_0 is not { } shape)
            {
                return false;
            }

            CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(shape);
            Smethod3(ref camshapeTool_, bevel);
            IsTopBevelProper = Smethod33(camshapeTool_, MTopBevelCamShape, bevel, BevelCuttingType.Top);
            IsBottomBevelProper = Smethod33(camshapeTool_, MBottomBevelCamShape, bevel, BevelCuttingType.Bottom);
            ValidAdjacentEdges = true;
            bool flag = true;
            bool flag2 = true;
            if (bevel != null && bevel.AppliedOn == 0)
            {
                flag = Smethod44(camshapeTool_, BevelCuttingType.Top);
                flag2 = Smethod44(camshapeTool_, BevelCuttingType.Bottom);
            }
            if (!flag || !flag2)
            {
                ValidAdjacentEdges = false;
            }
            return IsTopBevelProper && IsBottomBevelProper;
        }

        private static bool Smethod33(CAMShapeTool camShape, BevelFaceShapes? class1311_3, IBevel? bevel, BevelCuttingType bevelCuttingType)
        {
            return class1311_3 != null && MSideBevelCamShape is { } side
                && BevelOffset.ValidateBevelOffset(MCurrentCanvas, camShape, bevelCuttingType, bool3: false)
                && Smethod34(class1311_3) && Smethod40(side, class1311_3, bevelCuttingType, bevel);
        }

        private static bool Smethod34(BevelFaceShapes class1311_3)
        {
            if (class1311_3.CloseShapeTool_0 is not { } outer)
            {
                return false;
            }

            bool flag = false;
            bool flag2 = false;
            if (class1311_3.List_0.Count > 0)
            {
                for (int i = 0; i < class1311_3.List_0.Count; i++)
                {
                    CloseShapeTool closeShapeTool = class1311_3.List_0[i];
                    if (closeShapeTool != null && ((flag = Smethod35(outer, closeShapeTool)) || (flag2 = Smethod36(outer, closeShapeTool))))
                    {
                        break;
                    }
                }
                if (class1311_3.List_0.Count > 1 && !flag && !flag2)
                {
                    bool flag3 = false;
                    for (int j = 0; j < class1311_3.List_0.Count; j++)
                    {
                        CloseShapeTool closeShapeTool_ = class1311_3.List_0[j];
                        for (int k = j + 1; k < class1311_3.List_0.Count; k++)
                        {
                            CloseShapeTool closeShape = class1311_3.List_0[k];
                            if (flag = Smethod35(closeShapeTool_, closeShape))
                            {
                                flag3 = true;
                                break;
                            }
                        }
                        if (flag3)
                        {
                            break;
                        }
                    }
                }
            }
            return !flag && !flag2;
        }

        private static bool Smethod35(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
        }

        private static bool Smethod36(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.CheckBevelContourContainment(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool Smethod39(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            return firstDrawObject != null && secondDrawObject != null && firstDrawObject.ObjectType == secondDrawObject.ObjectType;
        }

        private static bool Smethod40(BevelFaceShapes class1311_3, BevelFaceShapes class1311_4, BevelCuttingType bevelCuttingType, IBevel? bevel)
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
                    if (class1311_3.CloseShapeTool_0 is not { } sideOuter || class1311_4.CloseShapeTool_0 is not { } bevelOuter)
                    {
                        return false;
                    }
                    if (bevel.AppliedOn == 1)
                    {
                        CloseShapeTool? closeShapeTool = sideOuter.Id is null
                            ? sideOuter
                            : class1311_3.List_0.Find(contour => contour.Id is null);
                        if (closeShapeTool == null)
                        {
                            return false;
                        }
                        int num = class1311_3.List_0.IndexOf(closeShapeTool);
                        CloseShapeTool closeShapeTool_ = bevelOuter;
                        if (num > -1)
                        {
                            closeShapeTool_ = class1311_4.List_0[num];
                        }
                        flag = Smethod41(closeShapeTool, closeShapeTool_, bevelCuttingType, bevel);
                    }
                    else
                    {
                        if (!(flag = Smethod41(sideOuter, bevelOuter, bevelCuttingType, bevel)))
                        {
                            return flag;
                        }
                        for (int index = 0; index < class1311_3.List_0.Count; index++)
                        {
                            CloseShapeTool closeShape = class1311_3.List_0[index];
                            CloseShapeTool secondCloseShape = class1311_4.List_0[index];
                            if (flag = Smethod41(closeShape, secondCloseShape, bevelCuttingType, bevel))
                            {
                                flag = Smethod42(bevelOuter, closeShape) && Smethod42(bevelOuter, secondCloseShape);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                IsTopBevelProper = false;
                return false;
            }
        }

        private static bool Smethod41(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType, IBevel bevel)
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
                case BevelCuttingType.Side:
                default:
                    break;
            }
            bool flag2 = true;
            if (firstCloseShape.IsOuterShape)
            {
                if (flag)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            flag2 = Smethod42(firstCloseShape, secondCloseShape);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = Smethod42(secondCloseShape, firstCloseShape);
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                if (!flag2)
                {
                    return flag2;
                }
            }
            else
            {
                if (flag)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            flag2 = Smethod42(secondCloseShape, firstCloseShape);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = Smethod42(firstCloseShape, secondCloseShape);
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                if (!flag2)
                {
                    return flag2;
                }
            }
            return flag2;
        }

        private static bool Smethod42(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool Smethod44(CAMShapeTool camShape, BevelCuttingType bevelCuttingType)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? closeShapeTool_ = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape;
            if (bevelCuttingType == BevelCuttingType.Bottom)
            {
                closeShapeTool_ = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape;
            }
            if (!Smethod45(closedShapeOuterLayer, closeShapeTool_))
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
                        closeShapeTool_ = closeShapeTool.TopBevelCloseShape;
                        if (bevelCuttingType == BevelCuttingType.Bottom)
                        {
                            closeShapeTool_ = closeShapeTool.BottomBevelCloseShape;
                        }
                        if (!Smethod45(closeShapeTool, closeShapeTool_))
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

        private static bool Smethod45(CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape)
        {
            if (firstCloseShape != null && secondCloseShape != null)
            {
                List<IDrawObject> drawingObjects = secondCloseShape.CloseShapeParam.DrawingObjects;
                List<IDrawObject> drawingObjects2 = firstCloseShape.CloseShapeParam.DrawingObjects;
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
                                IDrawObject? drawObject = drawingObjects2.FirstOrDefault(drawObject3 => drawObject3.Id == firstDrawObject.Id || drawObject3.FamilyId == firstDrawObject.FamilyId);
                                IDrawObject? otherSecondDrawObject = drawingObjects2.FirstOrDefault(drawObject3 => drawObject3.Id == secondDrawObject.Id || drawObject3.FamilyId == secondDrawObject.FamilyId);
                                if (drawObject != null && otherSecondDrawObject != null && !ShapeHelper.IsBetweenNeighbours(drawObject, otherSecondDrawObject, drawingObjects2))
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
            List<SceneMesh>? meshes = Smethod56(Smethod53(), out bool topValid, out bool bottomValid);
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

            ExtrusionContours contours = Smethod53();
            return () => Smethod56(contours, out _, out _);
        }

        private static ExtrusionContours Smethod53()
        {
            ExtrusionContours @class = new();
            if (class1308_0 == null)
            {
                return @class;
            }
            BevelPreviewData class2 = class1308_0;
            @class.List_0 = Smethod54(class2.Class1309_0);
            for (int i = 0; i < class2.List_0.Count; i++)
            {
                PreviewContour class1309_ = class2.List_0[i];
                List<ExtrusionPoint> item = Smethod54(class1309_);
                @class.List_1.Add(item);
            }
            class1308_0 = null;
            return @class;
        }

        private static List<ExtrusionPoint> Smethod54(PreviewContour class1309_0)
        {
            List<ExtrusionPoint> list = [];
            int num = Smethod55(class1309_0.List_1);
            int num2 = 0;
            ExtrusionHeights? class1314_ = null;
            while (num2 < class1309_0.List_1.Count)
            {
                PreviewEdge @class = class1309_0.List_1[num];
                List<Point> pointCollection = Smethod28(@class.Points);
                List<Point> pointCollection2 = Smethod28(@class.Points);
                List<Point> pointCollection3 = Smethod28(@class.Points);
                if (num < class1309_0.List_0.Count)
                {
                    PreviewEdge class2 = class1309_0.List_0[num];
                    pointCollection2 = Smethod28(class2.Points);
                }
                if (num < class1309_0.List_2.Count)
                {
                    PreviewEdge class3 = class1309_0.List_2[num];
                    pointCollection3 = Smethod28(class3.Points);
                }
                ExtrusionHeights class4 = Smethod29(@class.Bevel, class1314_);
                ExtrusionHeights class5 = new()
                {
                    Double_4 = class4.Double_4,
                    Double_2 = class4.Double_2,
                    Double_1 = class4.Double_1,
                    Double_3 = class4.Double_3,
                    Double_0 = class4.Double_0
                };
                class1314_ = class5;
                if (pointCollection.Count == pointCollection2.Count && pointCollection.Count == pointCollection3.Count)
                {
                    for (int i = 0; i < pointCollection.Count; i++)
                    {
                        list.Add(new ExtrusionPoint
                        {
                            Point_0 = pointCollection[i],
                            Point_2 = pointCollection3[i],
                            Point_1 = pointCollection2[i],
                            Class1314_0 = class4
                        });
                    }
                }
                else
                {
                    bool flag = pointCollection.Count != pointCollection2.Count;
                    bool flag2 = pointCollection.Count != pointCollection3.Count;
                    if (flag && flag2)
                    {
                        for (int j = 0; j < pointCollection.Count; j++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                Point_0 = pointCollection[j],
                                Point_2 = pointCollection[j],
                                Point_1 = pointCollection[j],
                                Class1314_0 = class4
                            });
                        }
                    }
                    else if (flag)
                    {
                        for (int k = 0; k < pointCollection.Count; k++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                Point_0 = pointCollection[k],
                                Point_2 = pointCollection3[k],
                                Point_1 = pointCollection[k],
                                Class1314_0 = class4
                            });
                        }
                    }
                    else if (flag2)
                    {
                        for (int l = 0; l < pointCollection.Count; l++)
                        {
                            list.Add(new ExtrusionPoint
                            {
                                Point_0 = pointCollection[l],
                                Point_2 = pointCollection[l],
                                Point_1 = pointCollection2[l],
                                Class1314_0 = class4
                            });
                        }
                    }
                }
                num2++;
                num++;
                if (num == class1309_0.List_1.Count)
                {
                    num = 0;
                }
            }
            return list;
        }

        private static int Smethod55(List<PreviewEdge> previewEdges)
        {
            int num = previewEdges.FindIndex(edge => edge.Bevel != null);
            return num < 0 ? 0 : num;
        }

        private static List<SceneMesh>? Smethod56(ExtrusionContours contours, out bool topValid, out bool bottomValid)
        {
            topValid = true;
            bottomValid = true;
            List<SceneMesh> meshes = [];
            int last = contours.List_0.Count - 1;
            if (last > 0)
            {
                SceneMesh? top = Smethod58(contours.List_0, contours.List_1, bool_4: true);
                if (top == null)
                {
                    topValid = false;
                    return null;
                }

                SceneMesh? bottom = Smethod58(contours.List_0, contours.List_1, bool_4: false);
                if (bottom == null)
                {
                    bottomValid = false;
                    return null;
                }

                meshes.Add(top);
                meshes.Add(bottom);
                meshes.Add(Smethod57(contours.List_0));
            }

            foreach (List<ExtrusionPoint> inner in contours.List_1)
            {
                if (inner.Count > 1)
                {
                    meshes.Add(Smethod57(inner));
                }
            }
            return meshes;
        }

        private static SceneMesh Smethod57(List<ExtrusionPoint> contour)
        {
            List<Vector3> positions = new(contour.Count * 12);
            List<int> indices = new(contour.Count * 18);
            for (int i = 1; i < contour.Count; i++)
            {
                Smethod59(contour[i - 1], contour[i], positions, indices);
            }

            Smethod59(contour[^1], contour[0], positions, indices);
            return new SceneMesh([.. positions], [], [.. indices]);
        }

        private static SceneMesh? Smethod58(List<ExtrusionPoint> firstExtrusionPoints, List<List<ExtrusionPoint>> secondExtrusionPoints, bool bool_4)
        {
            ExtrusionPoint? @class = firstExtrusionPoints.FirstOrDefault();
            if (@class == null)
            {
                return null;
            }

            List<Point> list = [];
            double num;
            if (bool_4)
            {
                num = @class.Class1314_0.Double_1 + @class.Class1314_0.Double_0 + @class.Class1314_0.Double_2;
                foreach (ExtrusionPoint item in firstExtrusionPoints)
                {
                    list.Add(item.Point_1);
                }
            }
            else
            {
                num = 0.0;
                foreach (ExtrusionPoint extrusionPoint in firstExtrusionPoints)
                {
                    list.Add(extrusionPoint.Point_2);
                }
            }
            List<List<Point>> holes = [];
            if (bool_4)
            {
                foreach (List<ExtrusionPoint> extrusionPoints in secondExtrusionPoints)
                {
                    List<Point> points = [];
                    foreach (ExtrusionPoint otherExtrusionPoint in extrusionPoints)
                    {
                        points.Add(otherExtrusionPoint.Point_1);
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
                        otherPoints.Add(thirdExtrusionPoint.Point_2);
                    }
                    holes.Add(otherPoints);
                }
            }

            return Surface3DHelper.CreateSurface(list, holes, num);
        }

        private static void Smethod59(ExtrusionPoint class1313_0, ExtrusionPoint class1313_1, List<Vector3> positions, List<int> indices)
        {
            Vector3 point3D_ = ToVertex(class1313_0.Point_2.X, class1313_0.Point_2.Y, 0.0);
            Vector3 point3D_2 = ToVertex(class1313_1.Point_2.X, class1313_1.Point_2.Y, 0.0);
            Vector3 point3D_3 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2);
            Vector3 point3D_4 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2);
            Vector3 point3D_5 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2);
            Vector3 point3D_6 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2);
            Vector3 point3D_7 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_1 + class1313_1.Class1314_0.Double_2);
            Vector3 point3D_8 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_1 + class1313_0.Class1314_0.Double_2);
            Vector3 point3D_9 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2 + class1313_0.Class1314_0.Double_1);
            Vector3 point3D_10 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2 + class1313_1.Class1314_0.Double_1);
            Vector3 point3D_11 = ToVertex(class1313_1.Point_1.X, class1313_1.Point_1.Y, class1313_1.Class1314_0.Double_1 + class1313_1.Class1314_0.Double_2 + class1313_1.Class1314_0.Double_0);
            Vector3 point3D_12 = ToVertex(class1313_0.Point_1.X, class1313_0.Point_1.Y, class1313_0.Class1314_0.Double_1 + class1313_0.Class1314_0.Double_2 + class1313_0.Class1314_0.Double_0);
            Smethod60(point3D_, point3D_2, point3D_3, point3D_4, positions, indices);
            Smethod60(point3D_5, point3D_6, point3D_7, point3D_8, positions, indices);
            Smethod60(point3D_9, point3D_10, point3D_11, point3D_12, positions, indices);
        }

        private static void Smethod60(Vector3 point3D_0, Vector3 point3D_1, Vector3 point3D_2, Vector3 point3D_3, List<Vector3> positions, List<int> indices)
        {
            int index = positions.Count;
            positions.Add(point3D_0);
            positions.Add(point3D_1);
            positions.Add(point3D_2);
            positions.Add(point3D_3);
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

        private static void Smethod61(CloseShapeTool closeShape)
        {
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
        }

    }
}
