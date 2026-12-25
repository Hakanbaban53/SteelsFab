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
using System.Runtime.CompilerServices;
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
            [field: CompilerGenerated]
            public PreviewContour Class1309_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<PreviewContour> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public BevelPreviewData()
            {
                Class1309_0 = new PreviewContour();
                List_0 = [];
            }
        }

        private class PreviewContour
        {
            [field: CompilerGenerated]
            public List<PreviewEdge> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<PreviewEdge> List_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<PreviewEdge> List_2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public PreviewContour()
            {
                List_1 = [];
                List_0 = [];
                List_2 = [];
            }
        }

        private class PreviewEdge
        {
            [field: CompilerGenerated]
            public string? String_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public CommonEnums.EShape EShape_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IBevel? Bevel
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<UnitPoint> Points
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public PreviewEdge()
            {
                Points = [];
                EShape_0 = CommonEnums.EShape.Point;
            }
        }

        private class BevelFaceShapes
        {
            [field: CompilerGenerated]
            public CloseShapeTool? CloseShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<CloseShapeTool> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public BevelFaceShapes()
            {
                List_0 = [];
            }
        }

        private class ExtrusionContours
        {
            [field: CompilerGenerated]
            public List<ExtrusionPoint> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<List<ExtrusionPoint>> List_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public ExtrusionContours()
            {
                List_0 = [];
                List_1 = [];
            }
        }

        private class ExtrusionPoint
        {
            [field: CompilerGenerated]
            public Point Point_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Point Point_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Point Point_2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required ExtrusionHeights Class1314_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class ExtrusionHeights
        {
            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_3
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_4
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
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

        [field: CompilerGenerated]
        private static BevelFaceShapes? MSideBevelCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static BevelFaceShapes? MTopBevelCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static BevelFaceShapes? MBottomBevelCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static CommonCanvas? MCurrentCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static bool IsTopBevelProper
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static bool IsBottomBevelProper
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static void Initialize3DPreview(CommonCanvas wpfcommonCanvas1, CAMShapeTool camshapeTool1, int int0, double double2, IReadOnlyList<string>? list1, double double3)
        {
            list_0 = list1;
            Smethod0(wpfcommonCanvas1, camshapeTool1, int0, double2, double3);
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

        private static void Smethod0(CommonCanvas wpfcommonCanvas_1, CAMShapeTool camshapeTool_1, int int_0, double double_2, double double_3)
        {
            MCurrentCanvas = wpfcommonCanvas_1;
            double_1 = double_2;
            double_0 = double_3;
            camshapeTool_0 = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_1);
            camshapeTool_0.Move(new UnitPoint(0.0 - camshapeTool_0.BoundingBoxCenter.X, 0.0 - camshapeTool_0.BoundingBoxCenter.Y));
            camshapeTool_0.UpdateMeasurementsAndLocation();
            CopyOriginalBevelParameters(camshapeTool_1, camshapeTool_0);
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
            Smethod1(int_0);
        }

        private static void Smethod1(int int_0)
        {
            if (camshapeTool_0 is not { } shape)
            {
                return;
            }

            try
            {
                CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(shape);
                Smethod4(camshapeTool_, null, int_0);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod2(IBevel? ibevel_0)
        {
            try
            {
                if (camshapeTool_0 != null)
                {
                    int int_ = 0;
                    CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_0);
                    if (ibevel_0 != null)
                    {
                        int_ = ibevel_0.AppliedOn;
                        Smethod3(ref camshapeTool_, ibevel_0);
                    }
                    Smethod4(camshapeTool_, ibevel_0, int_);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod3(ref CAMShapeTool camshapeTool_1, IBevel? ibevel_0)
        {
            if (camshapeTool_1 == null || ibevel_0 == null)
            {
                return;
            }
            ibevel_0.OffsetTopBevel = true;
            ibevel_0.OffsetBottomBevel = true;
            CloseShapeTool? closeShapeTool = null;
            switch (ibevel_0.AppliedOn)
            {
                case 0:
                    if (list_0 is null)
                    {
                        break;
                    }
                    foreach (string edgeId in list_0)
                    {
                        List<IDrawObject> outerEdges = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        IDrawObject? edge = outerEdges.Find(shape => shape.Id == edgeId);
                        if (edge is null)
                        {
                            foreach (CloseShapeTool contour in camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects)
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
                            edge.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                        }
                    }
                    break;
                case 1:
                    {
                        closeShapeTool = Smethod26(camshapeTool_1);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        for (int num3 = 0; num3 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num3++)
                        {
                            IDrawObject drawObject5 = closeShapeTool.CloseShapeParam.DrawingObjects[num3];
                            if (drawObject5 != null)
                            {
                                drawObject5.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                            }
                        }
                        break;
                    }
                case 2:
                    {
                        for (int i = 0; i < camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count; i++)
                        {
                            IDrawObject drawObject = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[i];
                            if (drawObject != null)
                            {
                                drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                            }
                        }
                        for (int j = 0; j < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                        {
                            CloseShapeTool closeShapeTool2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[j];
                            if (closeShapeTool2 == null)
                            {
                                continue;
                            }
                            for (int k = 0; k < closeShapeTool2.CloseShapeParam.DrawingObjects.Count; k++)
                            {
                                IDrawObject drawObject2 = closeShapeTool2.CloseShapeParam.DrawingObjects[k];
                                if (drawObject2 != null)
                                {
                                    drawObject2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                                }
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        private static void Smethod4(CAMShapeTool camshapeTool_1, IBevel? ibevel_0, int int_0)
        {
            MSideBevelCamShape = new BevelFaceShapes();
            MTopBevelCamShape = new BevelFaceShapes();
            MBottomBevelCamShape = new BevelFaceShapes();
            Smethod5(camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer(), int_0);
            for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool != null)
                {
                    Smethod5(closeShapeTool, int_0);
                }
            }
            if (Smethod32(ibevel_0) &&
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
                        CloseShapeTool closeShapeTool_2 = MTopBevelCamShape.List_0[j];
                        CloseShapeTool closeShapeTool_3 = MBottomBevelCamShape.List_0[j];
                        if (!CollectBevelPoints(preview, closeShapeTool_, closeShapeTool_2, closeShapeTool_3))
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
            CloseShapeTool? closeShapeTool2 = null;
            closeShapeTool2 = (!bool_1) ? closeShapeTool : (closeShapeTool.ReverseOffset(double_0, isInsideOffset, closeShapeTool) as CloseShapeTool);
            CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool2);
            List<IDrawObject> drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects);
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
            closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
            Smethod30(closeShapeTool3, BevelCuttingType.Side);
            CloseShapeTool closeShapeTool4 = (CloseShapeTool)closeShapeTool3.Clone();
            List<IDrawObject> collection = drawingObjects.CloneWithSameId();
            closeShapeTool4.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool4.CloseShapeParam.DrawingObjects.AddRange(collection);
            CloseShapeTool closeShapeTool5 = (CloseShapeTool)closeShapeTool3.Clone();
            List<IDrawObject> collection2 = drawingObjects.CloneWithSameId();
            closeShapeTool5.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool5.CloseShapeParam.DrawingObjects.AddRange(collection2);
            switch (int_0)
            {
                case 0:
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool3);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(closeShapeTool4, Smethod6);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(closeShapeTool5, Smethod6);
                    Smethod12(closeShapeTool4, closeShapeTool3, BevelCuttingType.Top, eArc3PDirection_);
                    Smethod12(closeShapeTool5, closeShapeTool3, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
                case 1:
                case 2:
                    Smethod11(closeShapeTool4, BevelCuttingType.Top, eArc3PDirection_);
                    Smethod11(closeShapeTool5, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
                default:
                    break;
            }
            Smethod61(closeShapeTool4);
            Smethod61(closeShapeTool5);
        }

        private static bool Smethod6(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.Bevel == null || idrawObject_0.ShapeParam.Bevel.AppliedOn != 0;
        }

        private static bool CollectBevelPoints(BevelPreviewData preview,
            CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CloseShapeTool closeShapeTool_2)
        {
            bool bool_ = false;
            bool bool_2 = false;
            PreviewContour @class = new();
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            Smethod31(ref closeShapeTool_0, ref closeShapeTool_1, ref closeShapeTool_2);
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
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
                    class2 = Smethod8(closeShapeTool_1, drawObject, @class.List_1, @class.List_0, list, ref bool_);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_0.Add(class2);
                    }
                    class2 = Smethod8(closeShapeTool_2, drawObject, @class.List_1, @class.List_2, list2, ref bool_2);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_2.Add(class2);
                    }
                }
            }
            list.ForEach(idrawObject_0 =>
            {
                _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            Smethod9(list, @class.List_0, closeShapeTool_1, closeShapeTool_0, @class.List_1, @class.List_2);
            list2.ForEach(idrawObject_0 =>
            {
                _ = closeShapeTool_2.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            Smethod9(list2, @class.List_2, closeShapeTool_2, closeShapeTool_0, @class.List_1, @class.List_0);
            if (closeShapeTool_0.IsOuterShape)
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

        private static PreviewEdge Smethod8(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, List<PreviewEdge> list_1, List<PreviewEdge> list_2, List<IDrawObject> list_3, ref bool bool_4)
        {
            PreviewEdge @class = new();
            IDrawObject? drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
            if (!bool_4)
            {
                bool_4 = Smethod39(idrawObject_0, drawObject);
            }
            if (drawObject != null)
            {
                @class.String_0 = drawObject.Id;
                @class.EShape_0 = drawObject.ObjectType;
                ShapeHelper.OrderShape(idrawObject_0, drawObject);
                list_3.Add(drawObject);
                if (idrawObject_0.ObjectType == drawObject.ObjectType)
                {
                    List<UnitPoint> list = Smethod27(drawObject);
                    if (list_1.Last().Points.Count != list.Count)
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
                PreviewEdge? class2 = list_2.LastOrDefault();
                if (class2 != null && class2.Points != null && class2.Points.Count > 0)
                {
                    UnitPoint item = class2.Points.Last();
                    int count = list_1.Last().Points.Count;
                    for (int num = 0; num < count; num++)
                    {
                        @class.Points.Add(item);
                    }
                }
            }
            return @class;
        }

        private static void Smethod9(List<IDrawObject> list_1, List<PreviewEdge> list_2, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<PreviewEdge> list_3, List<PreviewEdge> list_4)
        {
            for (int i = 0; i < list_1.Count; i++)
            {
                IDrawObject idrawObject_0 = list_1[i];
                int index = (i + 1) % list_1.Count;
                IDrawObject idrawObject_1 = list_1[index];
                if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool0: false, bool1: true))
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.FindConnectedShape(idrawObject_0, bool_0: false, bool_1: true, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                if (drawObject == null || !ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1, bool0: false, bool1: true))
                {
                    continue;
                }
                int num = list_2.FindIndex(item => item.String_0 == idrawObject_1.Id);
                if (num == -1)
                {
                    continue;
                }
                int int_ = list_3.FindIndex(item => item.String_0 == idrawObject_1.Id);
                int_ = ShapeHelper.GetPreviousIndex(int_, list_3.Count);
                if (int_ == -1)
                {
                    continue;
                }
                int int_2 = list_4.FindIndex(item => item.String_0 == idrawObject_1.Id);
                int_2 = ShapeHelper.GetPreviousIndex(int_2, list_4.Count);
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
                    list_2.Insert(num, item);
                    UnitPoint item2 = list_3[int_].Points.Last();
                    UnitPoint item3 = list_4[int_2].Points.Last();
                    PreviewEdge class2 = new();
                    PreviewEdge class3 = new();
                    for (int num2 = 0; num2 < list.Count; num2++)
                    {
                        class2.Points.Add(item2);
                        class3.Points.Add(item3);
                    }
                    IDrawObject? drawObject2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_0.Id);
                    if (drawObject2 != null)
                    {
                        class2.Bevel = drawObject2.ShapeParam.Bevel;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(int_, list_3.Count);
                    list_3.Insert(nextIndex, class2);
                    int nextIndex2 = ShapeHelper.GetNextIndex(int_2, list_4.Count);
                    list_4.Insert(nextIndex2, class3);
                }
            }
        }

        private static IReadOnlyList<PointsData> ReadBevelPoints(IReadOnlyList<PreviewEdge> edges)
        {
            return [.. edges.Select(edge => new PointsData(edge.EShape_0, [.. edge.Points]))];
        }

        private static void Smethod11(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            double offsetBy = 0.0;
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.First();
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType_0)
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
                bool offsetInside = closeShapeTool_0.IsOuterShape;
                OffsetShape offsetShape = new()
                {
                    OffsetBy = offsetBy,
                    OffsetInside = offsetInside
                };
                OffsetShape offsetShape_ = offsetShape;
                CloseShapeTool? closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                ShapeHelper.ReverseOffsetCloseShape(ref closeShapeTool_1, offsetShape_);
                if (closeShapeTool_1 != null)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                    drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_0, bool0: true);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShapeTool_0.UpdateMeasurementsAndLocation();
                }
                Smethod30(closeShapeTool_0, bevelCuttingType_0);
            }
            else
            {
                Smethod30(closeShapeTool_0, bevelCuttingType_0);
            }
        }

        private static void Smethod12(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            double offsetBy = 0.0;
            bool flag = closeShapeTool_0.IsOuterShape;
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                if (drawObject.ShapeParam.Bevel == null)
                {
                    list.Add(drawObject);
                    continue;
                }
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        if (drawObject.ShapeParam.Bevel.TopAngle != 0.0 && drawObject.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            offsetBy = Smethod25(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                            goto default;
                        }
                        list.Add(drawObject);
                        continue;
                    case BevelCuttingType.Bottom:
                        if (drawObject.ShapeParam.Bevel.BottomAngle == 0.0 || drawObject.ShapeParam.Bevel.BottomHeight == 0.0)
                        {
                            break;
                        }
                        offsetBy = Smethod25(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        goto default;
                    case BevelCuttingType.Side:
                    default:
                        {
                            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                            {
                                list.Add(drawObject);
                                list2.Add(drawObject);
                                continue;
                            }
                            IDrawObject? drawObject2 = drawObject.Offset(offsetBy, flag, closeShapeTool_0);
                            if (drawObject2 == null && drawObject.ObjectType == CommonEnums.EShape.Curve)
                            {
                                drawObject2 = LineTool.GetLine(new LineParameter(((CurveTool)drawObject).CurveParam.StartPoint, ((CurveTool)drawObject).CurveParam.EndPoint));
                            }
                            if (drawObject2 != null)
                            {
                                ShapeHelper.OrderShape(drawObject, drawObject2);
                                ShapeHelper.AssignExistingObjectId(drawObject, drawObject2);
                                drawObject2 = OneBlastingHelper.Smethod15(drawObject2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                if (drawObject2 != null)
                                {
                                    list.Add(drawObject2);
                                    list2.Add(drawObject2);
                                }
                            }
                            continue;
                        }
                }
                list.Add(drawObject);
            }
            if (list2 != null && list2.Count > 0)
            {
                OneBlastingHelper.Smethod14(list2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            }
            List<IDrawObject>? list_ = JoinOffsetEdges(list, closeShapeTool_0.CloseShapeParam.DrawingObjects,
                flag, eArc3PDirection_0);
            if (list_ != null)
            {
                TrimOffsetIntersections(list_);
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_);
            }
            closeShapeTool_0.UpdateMeasurementsAndLocation();
            Smethod30(closeShapeTool_0, bevelCuttingType_0);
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
                (CurveTool first, CurveTool second) => useInternalJoin
                    ? MeetCurveCurveInternal(first, second, offset, useInternalJoin, joint, direction)
                    : MeetCurveCurve(first, second, offset, useInternalJoin, joint, direction),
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

        public static List<IDrawObject> MeetLines(LineTool lineTool0, LineTool lineTool1, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (lineTool0.LineParam.EndPoint.IsConnected(lineTool1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                list.Add(lineTool0);
                list.Add(lineTool1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, ref unitPoint_1, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    lineTool0.LineParam.EndPoint = unitPoint_1;
                    lineTool1.LineParam.StartPoint = unitPoint_1;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.LineParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (lineTool1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool1.LineParam.Bevel = null;
                        lineTool1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                else if (flag)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag3 = IntersectionHelper.ContainsPointOnEdge(lineTool0, drawObject.ShapeParam.Points.First());
                    bool flag4 = IntersectionHelper.ContainsPointOnEdge(lineTool0, drawObject.ShapeParam.Points.Last());
                    if (flag3 && flag4)
                    {
                        lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                        list.Add(lineTool0);
                        list.Add(lineTool1);
                    }
                    else
                    {
                        list.Add(lineTool0);
                        list.Add(drawObject);
                        list.Add(lineTool1);
                    }
                }
                else if (flag2)
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag5 = IntersectionHelper.ContainsPointOnEdge(lineTool1, drawObject2.ShapeParam.Points.First());
                    bool flag6 = IntersectionHelper.ContainsPointOnEdge(lineTool1, drawObject2.ShapeParam.Points.Last());
                    if (flag5 && flag6)
                    {
                        lineTool1.LineParam.StartPoint = lineTool0.LineParam.EndPoint;
                        list.Add(lineTool0);
                        list.Add(lineTool1);
                    }
                    else
                    {
                        list.Add(lineTool0);
                        list.Add(drawObject2);
                        list.Add(lineTool1);
                    }
                }
                else
                {
                    if (double2 == 0.0)
                    {
                        double num = PointHelper.Distance(unitPoint0, lineTool0.LineParam.EndPoint);
                        double num2 = PointHelper.Distance(unitPoint0, lineTool1.LineParam.StartPoint);
                        if (num.RoundToSmallPrecision().EqualsInPrecision4(num2.RoundToSmallPrecision()))
                        {
                            double2 = num.RoundToSmallPrecision();
                        }
                    }
                    if (double2 > 0.0)
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        List<IDrawObject> list2 = [lineTool0, line, lineTool1];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list2);
                        CurveParameter curveParameter = new(unitPoint0, double2, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, direction)
                        {
                            IsGenerated = true
                        };
                        CurveParameter curveParameter2 = curveParameter;
                        CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint0, lineTool1.LineParam.StartPoint);
                        if (direction2 == CommonEnums.PointDirection.Collinear)
                        {
                            curveParameter2.CenterPoint = UnitPoint.Empty;
                        }
                        if (!curveParameter2.CenterPoint.IsNaN)
                        {
                            IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                            drawObject3.ShapeParam.Bevel = null;
                            drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool0);
                            list.Add(drawObject3);
                            list.Add(lineTool1);
                        }
                        else
                        {
                            IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                            drawObject4.ShapeParam.Bevel = null;
                            drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool0);
                            list.Add(drawObject4);
                            list.Add(lineTool1);
                        }
                    }
                    else
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject5);
                        list.Add(lineTool1);
                    }
                }
            }
            else
            {
                UnitPoint unitPoint = Smethod16(lineTool0, lineTool1, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint, lineTool1.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter4 = curveParameter3;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint, lineTool1.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter4.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter4.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject6);
                    list.Add(lineTool1);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject7);
                    list.Add(lineTool1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool lineTool0, CurveTool curveTool0, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(curveTool0);
            if (lineTool0.LineParam.EndPoint.IsConnected(curveTool0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = curveTool0.CurveParam.StartPoint;
                list.Add(lineTool0);
                list.Add(curveTool0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = Smethod15(curveTool0, bool_4: true);
                UnitPoint unitPoint = Smethod16(lineTool0, lineTool_1, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, unitPoint, curveTool0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint0, curveTool0.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject);
                    list.Add(curveTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = Smethod18(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool_4: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.EndPoint = unitPoint2;
                    curveTool0.CurveParam.StartPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(curveTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject3);
                    list.Add(curveTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject4);
                    list.Add(curveTool0);
                }
                else
                {
                    LineTool lineTool_2 = Smethod15(curveTool0, bool_4: true);
                    UnitPoint unitPoint3 = Smethod16(lineTool0, lineTool_2, double2, bool4, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint3, curveTool0.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint3, curveTool0.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject5);
                        list.Add(curveTool0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject6);
                        list.Add(curveTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curveTool0, LineTool lineTool0, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(lineTool0);
            if (curveTool0.CurveParam.EndPoint.IsConnected(lineTool0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = lineTool0.LineParam.StartPoint;
                list.Add(curveTool0);
                list.Add(lineTool0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = Smethod15(curveTool0, bool_4: false);
                UnitPoint unitPoint = Smethod16(lineTool_1, lineTool0, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, lineTool0.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint, lineTool0.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(lineTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(lineTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = Smethod18(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool_4: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.StartPoint = unitPoint2;
                    curveTool0.CurveParam.EndPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curveTool0);
                    list.Add(lineTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject3);
                    list.Add(lineTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject4);
                    list.Add(lineTool0);
                }
                else
                {
                    LineTool lineTool_2 = Smethod15(curveTool0, bool_4: false);
                    UnitPoint unitPoint3 = Smethod16(lineTool_2, lineTool0, double2, bool4, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint3, lineTool0.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint3, lineTool0.LineParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject5);
                        list.Add(lineTool0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject6);
                        list.Add(lineTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool curveTool0, CurveTool curveTool1, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(curveTool1);
            if (curveTool0.CurveParam.EndPoint.IsConnected(curveTool1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = curveTool1.CurveParam.StartPoint;
                list.Add(curveTool0);
                list.Add(curveTool1);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.X, curveTool1.CurveParam.CenterPoint.Y, curveTool1.CurveParam.Radius, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
            {
                LineTool lineTool = Smethod15(curveTool0, bool_4: false);
                LineTool lineTool2 = Smethod15(curveTool1, bool_4: true);
                UnitPoint unitPoint = Smethod16(lineTool, lineTool2, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, curveTool1.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    curveParameter2.Direction = CommonEnums.EArc3PDirection.kCW;
                }
                else if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    curveParameter2.Direction = CommonEnums.EArc3PDirection.kCCW;
                }
                if (Math.Round(Math.Abs(curveParameter2.StartAngle - curveParameter2.EndAngle), 1) < 0.1)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    line.ShapeParam.Bevel = null;
                    line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(line);
                    list.Add(curveTool1);
                    return list;
                }
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint, curveTool1.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_3, double_4);
                UnitPoint unitPoint_2 = new(double_5, double_6);
                unitPoint_1 = Smethod17(curveTool0, curveTool1, unitPoint_1, unitPoint_2);
                if (curveTool0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool0.CurveParam, curveTool1.CurveParam, unitPoint_1);
                    list.Add(curveTool0);
                    list.Add(curveTool1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineTool3 = Smethod15(curveTool0, bool_4: false);
                    LineTool lineTool4 = Smethod15(curveTool1, bool_4: true);
                    UnitPoint unitPoint2 = Smethod16(lineTool3, lineTool4, double2, bool4, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint2, curveTool1.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                    {
                        curveParameter4.Direction = CommonEnums.EArc3PDirection.kCW;
                    }
                    else if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                    {
                        curveParameter4.Direction = CommonEnums.EArc3PDirection.kCCW;
                    }
                    if (Math.Round(Math.Abs(curveParameter4.StartAngle - curveParameter4.EndAngle), 1) < 0.1)
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                        line2.ShapeParam.Bevel = null;
                        line2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(line2);
                        list.Add(curveTool1);
                        return list;
                    }
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint2, curveTool1.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject3);
                        list.Add(curveTool1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject4);
                        list.Add(curveTool1);
                    }
                }
                else
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject5);
                    list.Add(curveTool1);
                }
            }
            return list;
        }

        private static LineTool Smethod15(CurveTool curveTool_0, bool bool_4)
        {
            UnitPoint[] polylinePoints = curveTool_0.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = bool_4 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 3)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list.Last()));
        }

        private static UnitPoint Smethod16(LineTool lineTool_0, LineTool lineTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCW && !bool_4)
            {
                num = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
                num2 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                flag = true;
            }
            else
            {
                num = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                num2 = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
            }
            if (num2 < num)
            {
                num2 += 360.0;
            }
            double num3 = ((num2 - num) / 2.0) + num;
            if (num == num2)
            {
                num3 = num + 90.0;
            }
            if (flag)
            {
                num3 += 180.0;
            }
            if (num3 > 360.0)
            {
                num3 -= 360.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num3), double_2, bool0: false);
        }

        private static UnitPoint Smethod17(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 && flag6
                ? (PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0) < PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1)) ? unitPoint_0 : unitPoint_1
                : flag3 ? unitPoint_0 : flag6 ? unitPoint_1 : !flag && !flag2 ? !flag4 && !flag5 ? unitPoint_0 : unitPoint_1 : unitPoint_0;
        }

        private static UnitPoint Smethod18(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_4)
        {
            bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
            bool flag3;
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.LineIntersectionTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool_4) ? ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0) : ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
                return result;
            }
            if (!flag3 && !flag6)
            {
                if (!flag && !flag4)
                {
                    return bool_4
                        ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                        : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                UnitPoint result2 = bool_4
                    ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                    : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                return result2;
            }
            UnitPoint result3 = bool_4
                ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
            return result3;
        }

        private static List<IDrawObject> MeetLinesInternal(LineTool lineTool0, LineTool lineTool1, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (lineTool0.LineParam.EndPoint.IsConnected(lineTool1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                list.Add(lineTool0);
                list.Add(lineTool1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, ref unitPoint_1, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                if (!flag && !flag2)
                {
                    if (flag)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        drawObject.ShapeParam.Bevel = null;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag3 = IntersectionHelper.ContainsPointOnEdge(lineTool0, drawObject.ShapeParam.Points.First());
                        bool flag4 = IntersectionHelper.ContainsPointOnEdge(lineTool0, drawObject.ShapeParam.Points.Last());
                        if (flag3 && flag4)
                        {
                            lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                            list.Add(lineTool0);
                            list.Add(lineTool1);
                        }
                        else
                        {
                            list.Add(lineTool0);
                            list.Add(drawObject);
                            list.Add(lineTool1);
                        }
                    }
                    else if (flag2)
                    {
                        IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        drawObject2.ShapeParam.Bevel = null;
                        drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag5 = IntersectionHelper.ContainsPointOnEdge(lineTool1, drawObject2.ShapeParam.Points.First());
                        bool flag6 = IntersectionHelper.ContainsPointOnEdge(lineTool1, drawObject2.ShapeParam.Points.Last());
                        if (flag5 && flag6)
                        {
                            lineTool1.LineParam.StartPoint = lineTool0.LineParam.EndPoint;
                            list.Add(lineTool0);
                            list.Add(lineTool1);
                        }
                        else
                        {
                            list.Add(lineTool0);
                            list.Add(drawObject2);
                            list.Add(lineTool1);
                        }
                    }
                    else
                    {
                        if (double2 == 0.0)
                        {
                            double num = PointHelper.Distance(unitPoint0, lineTool0.LineParam.EndPoint);
                            double num2 = PointHelper.Distance(unitPoint0, lineTool1.LineParam.StartPoint);
                            if (num.RoundToSmallPrecision().EqualsInPrecision4(num2.RoundToSmallPrecision()))
                            {
                                double2 = num.RoundToSmallPrecision();
                            }
                        }
                        if (double2 > 0.0)
                        {
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                            List<IDrawObject> list2 = [lineTool0, line, lineTool1];
                            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list2);
                            CurveParameter curveParameter = new(unitPoint0, double2, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, direction)
                            {
                                IsGenerated = true
                            };
                            CurveParameter curveParameter2 = curveParameter;
                            CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint0, lineTool1.LineParam.StartPoint);
                            if (direction2 == CommonEnums.PointDirection.Collinear)
                            {
                                curveParameter2.CenterPoint = UnitPoint.Empty;
                            }
                            if (!curveParameter2.CenterPoint.IsNaN)
                            {
                                IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                                drawObject3.ShapeParam.Bevel = null;
                                drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(lineTool0);
                                list.Add(drawObject3);
                                list.Add(lineTool1);
                            }
                            else
                            {
                                IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                                drawObject4.ShapeParam.Bevel = null;
                                drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(lineTool0);
                                list.Add(drawObject4);
                                list.Add(lineTool1);
                            }
                        }
                        else
                        {
                            IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                            drawObject5.ShapeParam.Bevel = null;
                            drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool0);
                            list.Add(drawObject5);
                            list.Add(lineTool1);
                        }
                    }
                }
                else
                {
                    lineTool0.LineParam.EndPoint = unitPoint_1;
                    lineTool1.LineParam.StartPoint = unitPoint_1;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.LineParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (lineTool1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool1.LineParam.Bevel = null;
                        lineTool1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
            }
            else
            {
                UnitPoint unitPoint = Smethod16(lineTool0, lineTool1, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint, lineTool1.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter4 = curveParameter3;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint, lineTool1.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter4.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter4.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject6);
                    list.Add(lineTool1);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject7);
                    list.Add(lineTool1);
                }
            }
            return list;
        }

        private static List<IDrawObject> MeetLineCurveInternal(LineTool lineTool0, CurveTool curveTool0, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(curveTool0);
            if (lineTool0.LineParam.EndPoint.IsConnected(curveTool0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = curveTool0.CurveParam.StartPoint;
                list.Add(lineTool0);
                list.Add(curveTool0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = Smethod15(curveTool0, bool_4: true);
                UnitPoint unitPoint = Smethod16(lineTool0, lineTool_1, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, unitPoint, curveTool0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint0, curveTool0.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject);
                    list.Add(curveTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = Smethod18(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool_4: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.EndPoint = unitPoint2;
                    curveTool0.CurveParam.StartPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(curveTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject3);
                    list.Add(curveTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject4);
                    list.Add(curveTool0);
                }
                else
                {
                    LineTool lineTool_2 = Smethod15(curveTool0, bool_4: true);
                    UnitPoint unitPoint3 = Smethod16(lineTool0, lineTool_2, double2, bool4, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint3, curveTool0.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool0.LineParam.EndPoint, unitPoint3, curveTool0.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject5);
                    list.Add(curveTool0);
                }
            }
            return list;
        }

        private static List<IDrawObject> MeetCurveLineInternal(CurveTool curveTool0, LineTool lineTool0, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(lineTool0);
            if (curveTool0.CurveParam.EndPoint.IsConnected(lineTool0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = lineTool0.LineParam.StartPoint;
                list.Add(curveTool0);
                list.Add(lineTool0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = Smethod15(curveTool0, bool_4: false);
                UnitPoint unitPoint = Smethod16(lineTool_1, lineTool0, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, lineTool0.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint, lineTool0.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(lineTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(lineTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = Smethod18(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool_4: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.StartPoint = unitPoint2;
                    curveTool0.CurveParam.EndPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curveTool0);
                    list.Add(lineTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject3);
                    list.Add(lineTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject4);
                    list.Add(lineTool0);
                }
                else
                {
                    LineTool lineTool_2 = Smethod15(curveTool0, bool_4: false);
                    UnitPoint p = Smethod16(lineTool_2, lineTool0, double2, bool4, unitPoint0, eArc3PDirection0);
                    _ = new CurveParameter(curveTool0.CurveParam.EndPoint, p, lineTool0.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject5);
                    list.Add(lineTool0);
                }
            }
            return list;
        }

        private static List<IDrawObject> MeetCurveCurveInternal(CurveTool curveTool0, CurveTool curveTool1, double double2, bool bool4, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(curveTool1);
            if (curveTool0.CurveParam.EndPoint.IsConnected(curveTool1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = curveTool1.CurveParam.StartPoint;
                list.Add(curveTool0);
                list.Add(curveTool1);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.X, curveTool1.CurveParam.CenterPoint.Y, curveTool1.CurveParam.Radius, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
            {
                LineTool lineTool = Smethod15(curveTool0, bool_4: false);
                LineTool lineTool2 = Smethod15(curveTool1, bool_4: true);
                UnitPoint unitPoint = Smethod16(lineTool, lineTool2, double2, bool4, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, curveTool1.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    curveParameter2.Direction = CommonEnums.EArc3PDirection.kCW;
                }
                else if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    curveParameter2.Direction = CommonEnums.EArc3PDirection.kCCW;
                }
                if (Math.Round(Math.Abs(curveParameter2.StartAngle - curveParameter2.EndAngle), 1) < 0.1)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    line.ShapeParam.Bevel = null;
                    line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(line);
                    list.Add(curveTool1);
                    return list;
                }
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint, curveTool1.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_3, double_4);
                UnitPoint unitPoint_2 = new(double_5, double_6);
                unitPoint_1 = Smethod17(curveTool0, curveTool1, unitPoint_1, unitPoint_2);
                if (curveTool0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool0.CurveParam, curveTool1.CurveParam, unitPoint_1);
                    list.Add(curveTool0);
                    list.Add(curveTool1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineTool3 = Smethod15(curveTool0, bool_4: false);
                    LineTool lineTool4 = Smethod15(curveTool1, bool_4: true);
                    UnitPoint unitPoint2 = Smethod16(lineTool3, lineTool4, double2, bool4, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint2, curveTool1.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                    {
                        curveParameter4.Direction = CommonEnums.EArc3PDirection.kCW;
                    }
                    else if (curveTool0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW && curveTool1.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                    {
                        curveParameter4.Direction = CommonEnums.EArc3PDirection.kCCW;
                    }
                    if (Math.Round(Math.Abs(curveParameter4.StartAngle - curveParameter4.EndAngle), 1) < 0.1)
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                        line2.ShapeParam.Bevel = null;
                        line2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(line2);
                        list.Add(curveTool1);
                        return list;
                    }
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool0.CurveParam.EndPoint, unitPoint2, curveTool1.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject3);
                        list.Add(curveTool1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject4);
                        list.Add(curveTool1);
                    }
                }
                else
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject5);
                    list.Add(curveTool1);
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
                            if (Smethod21(edges, index, otherIndex))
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

        private static bool Smethod21(List<IDrawObject> list_1, int int_0, int int_1)
        {
            if (int_0 + 1 == int_1)
            {
                return true;
            }
            double num = 0.0;
            double num2 = 0.0;
            for (int i = int_0 + 1; i < int_1; i++)
            {
                IDrawObject drawObject = list_1[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            for (int j = int_1 + 1; j < list_1.Count; j++)
            {
                IDrawObject drawObject = list_1[j];
                switch (drawObject)
                {
                    case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool2 = curve2;
                            num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool2 = (LineTool)drawObject;
                            num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            if (int_0 > 0)
            {
                for (int k = 0; k < int_0; k++)
                {
                    IDrawObject drawObject = list_1[k];
                    switch (drawObject)
                    {
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool3 = curve3;
                                num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                LineTool lineTool3 = (LineTool)drawObject;
                                num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            return num < num2;
        }

        private static void Smethod22(List<IDrawObject> list_1, int int_0, int int_1)
        {
            int count = list_1.Count;
            for (int i = int_1 + 1; i < count; i++)
            {
                list_1.RemoveAt(int_1 + 1);
            }
            for (int j = 0; j < int_0; j++)
            {
                list_1.RemoveAt(0);
            }
        }

        private static void CopyOriginalBevelParameters(CAMShapeTool source, CAMShapeTool preview)
        {
            if (preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects != null && preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 0)
            {
                for (int i = 0; i < source.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count; i++)
                {
                    IDrawObject idrawObject_0 = source.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[i];
                    if (idrawObject_0 != null)
                    {
                        IDrawObject? drawObject = preview.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.Id == idrawObject_0.Id);
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_0.ShapeParam.Bevel);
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
                CloseShapeTool closeShapeTool_0 = source.CAMShapeParam.ClosedShapeInnerObjects[num];
                if (closeShapeTool_0 == null)
                {
                    continue;
                }
                CloseShapeTool? closeShapeTool = preview.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.Id == closeShapeTool_0.Id);
                if (closeShapeTool == null)
                {
                    continue;
                }
                for (int num2 = 0; num2 < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; num2++)
                {
                    IDrawObject idrawObject_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num2];
                    if (idrawObject_1 != null)
                    {
                        IDrawObject? drawObject2 = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.Id == idrawObject_1.Id);
                        if (drawObject2 != null)
                        {
                            drawObject2.ShapeParam.Bevel = idrawObject_1.ShapeParam.Bevel;
                        }
                    }
                }
            }
        }

        private static PreviewEdge Smethod24(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            PreviewEdge @class = new();
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve &&
                idrawObject_1 is LineTool { ObjectType: CommonEnums.EShape.Line } line)
            {
                List<UnitPoint> list = Smethod27(idrawObject_0);
                UnitPoint[] polylinePoints = LineHelper.GetPolylinePoints(line, list.Count);
                @class.Points.AddRange(polylinePoints);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
            {
                List<UnitPoint> list2 = Smethod27(idrawObject_0);
                List<UnitPoint> list3 = Smethod27(idrawObject_1);
                int num = list2.Count - list3.Count;
                if (num > 0)
                {
                    @class.Points.AddRange(list3);
                    for (int i = 0; i < num; i++)
                    {
                        @class.Points.Add(list3.Last());
                    }
                }
                else if (num < 0)
                {
                    for (int j = 0; j < Math.Abs(num); j++)
                    {
                        _ = list3.Remove(list3.Last());
                    }
                    @class.Points.AddRange(list3);
                }
                else if (num == 0)
                {
                    @class.Points.AddRange(list3);
                }
            }
            return @class;
        }

        private static double Smethod25(double double_2, double double_3)
        {
            return double_3 * Math.Tan(ConversionHelper.DegressToRadians(double_2));
        }

        private static CloseShapeTool? Smethod26(CAMShapeTool camshapeTool_1)
        {
            bool flag = false;
            CloseShapeTool? result = null;
            if (camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().Id is null)
            {
                result = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
                flag = true;
            }
            if (!flag)
            {
                for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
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

        private static List<Point> Smethod28(List<UnitPoint> list_1)
        {
            List<Point> pointCollection = new(list_1.Count);
            for (int i = 0; i < list_1.Count; i++)
            {
                UnitPoint unitPoint = list_1[i];
                pointCollection.Add(new Point(unitPoint.X, unitPoint.Y));
            }
            return pointCollection;
        }

        private static ExtrusionHeights Smethod29(IBevel? ibevel_0, ExtrusionHeights? class1314_0)
        {
            if (ibevel_0 == null)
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
                Double_4 = ibevel_0.BottomAngle,
                Double_2 = ibevel_0.BottomHeight,
                Double_1 = ibevel_0.SideHeight,
                Double_3 = ibevel_0.TopAngle,
                Double_0 = ibevel_0.TopHeight
            };
            return class3;
        }

        private static void Smethod30(CloseShapeTool? closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            BevelFaceShapes? preview = bevelCuttingType_0 switch
            {
                BevelCuttingType.Side => MSideBevelCamShape,
                BevelCuttingType.Top => MTopBevelCamShape,
                BevelCuttingType.Bottom => MBottomBevelCamShape,
                _ => null
            };
            if (closeShapeTool_0 == null || preview == null)
            {
                return;
            }

            if (closeShapeTool_0.IsOuterShape)
            {
                preview.CloseShapeTool_0 = closeShapeTool_0;
            }
            else
            {
                preview.List_0.Add(closeShapeTool_0);
            }
        }

        private static void Smethod31(ref CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1, ref CloseShapeTool closeShapeTool_2)
        {
            int num = -1;
            int num2 = 0;
            int num3;
            int num4;
            while (true)
            {
                if (num2 >= closeShapeTool_0.CloseShapeParam.DrawingObjects.Count)
                {
                    return;
                }
                IDrawObject idrawObject_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num2];
                if (idrawObject_0 != null)
                {
                    num++;
                    num3 = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == idrawObject_0.Id);
                    if (num3 != -1)
                    {
                        num4 = closeShapeTool_2.CloseShapeParam.DrawingObjects.FindIndex(drawObject => drawObject.Id == idrawObject_0.Id);
                        if (num4 != -1)
                        {
                            break;
                        }
                    }
                }
                num2++;
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            closeShapeTool_1.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num3, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            closeShapeTool_2.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num4, closeShapeTool_2.CloseShapeParam.DrawingObjects);
        }

        private static bool Smethod32(IBevel? ibevel_0)
        {
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (camshapeTool_0 is not { } shape)
            {
                return false;
            }

            CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(shape);
            Smethod3(ref camshapeTool_, ibevel_0);
            IsTopBevelProper = Smethod33(camshapeTool_, MTopBevelCamShape, ibevel_0, BevelCuttingType.Top);
            IsBottomBevelProper = Smethod33(camshapeTool_, MBottomBevelCamShape, ibevel_0, BevelCuttingType.Bottom);
            ValidAdjacentEdges = true;
            bool flag = true;
            bool flag2 = true;
            if (ibevel_0 != null && ibevel_0.AppliedOn == 0)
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

        private static bool Smethod33(CAMShapeTool camshapeTool_1, BevelFaceShapes? class1311_3, IBevel? ibevel_0, BevelCuttingType bevelCuttingType_0)
        {
            return class1311_3 != null && MSideBevelCamShape is { } side
                && BevelOffset.ValidateBevelOffset(MCurrentCanvas, camshapeTool_1, bevelCuttingType_0, bool3: false)
                && Smethod34(class1311_3) && Smethod40(side, class1311_3, bevelCuttingType_0, ibevel_0);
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
                            CloseShapeTool closeShapeTool_2 = class1311_3.List_0[k];
                            if (flag = Smethod35(closeShapeTool_, closeShapeTool_2))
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

        private static bool Smethod35(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
        }

        private static bool Smethod36(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.CheckBevelContourContainment(closeShapeTool_0, closeShapeTool_1);
            return manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool Smethod39(IDrawObject? idrawObject_0, IDrawObject? idrawObject_1)
        {
            return idrawObject_0 != null && idrawObject_1 != null && idrawObject_0.ObjectType == idrawObject_1.ObjectType;
        }

        private static bool Smethod40(BevelFaceShapes class1311_3, BevelFaceShapes class1311_4, BevelCuttingType bevelCuttingType_0, IBevel? ibevel_0)
        {
            try
            {
                if (ibevel_0 != null && (ibevel_0.TopHeight != 0.0 || ibevel_0.BottomHeight != 0.0))
                {
                    bool flag = true;
                    if (ibevel_0.AppliedOn == 0)
                    {
                        return true;
                    }
                    if (class1311_3.CloseShapeTool_0 is not { } sideOuter || class1311_4.CloseShapeTool_0 is not { } bevelOuter)
                    {
                        return false;
                    }
                    if (ibevel_0.AppliedOn == 1)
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
                        flag = Smethod41(closeShapeTool, closeShapeTool_, bevelCuttingType_0, ibevel_0);
                    }
                    else
                    {
                        if (!(flag = Smethod41(sideOuter, bevelOuter, bevelCuttingType_0, ibevel_0)))
                        {
                            return flag;
                        }
                        for (int num2 = 0; num2 < class1311_3.List_0.Count; num2++)
                        {
                            CloseShapeTool closeShapeTool2 = class1311_3.List_0[num2];
                            CloseShapeTool closeShapeTool_2 = class1311_4.List_0[num2];
                            if (flag = Smethod41(closeShapeTool2, closeShapeTool_2, bevelCuttingType_0, ibevel_0))
                            {
                                flag = Smethod42(bevelOuter, closeShapeTool2) && Smethod42(bevelOuter, closeShapeTool_2);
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

        private static bool Smethod41(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0, IBevel ibevel_0)
        {
            bool flag = false;
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    flag = ibevel_0.TopHeight > 0.0 && ibevel_0.TopAngle > 0.0;
                    break;
                case BevelCuttingType.Bottom:
                    flag = ibevel_0.BottomHeight > 0.0 && ibevel_0.BottomAngle > 0.0;
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            bool flag2 = true;
            if (closeShapeTool_0.IsOuterShape)
            {
                if (flag)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            flag2 = Smethod42(closeShapeTool_0, closeShapeTool_1);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = Smethod42(closeShapeTool_1, closeShapeTool_0);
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
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            flag2 = Smethod42(closeShapeTool_1, closeShapeTool_0);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = Smethod42(closeShapeTool_0, closeShapeTool_1);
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

        private static bool Smethod42(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool Smethod44(CAMShapeTool camshapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? closeShapeTool_ = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape;
            if (bevelCuttingType_0 == BevelCuttingType.Bottom)
            {
                closeShapeTool_ = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape;
            }
            if (!Smethod45(closedShapeOuterLayer, closeShapeTool_))
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[num];
                    if (closeShapeTool != null)
                    {
                        closeShapeTool_ = closeShapeTool.TopBevelCloseShape;
                        if (bevelCuttingType_0 == BevelCuttingType.Bottom)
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

        private static bool Smethod45(CloseShapeTool? closeShapeTool_0, CloseShapeTool? closeShapeTool_1)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                List<IDrawObject> drawingObjects2 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                if (drawingObjects.Count == 1)
                {
                    return true;
                }
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IDrawObject idrawObject_0 = drawingObjects[num];
                        int nextIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                        IDrawObject idrawObject_1 = drawingObjects[nextIndex];
                        if (idrawObject_1 != null)
                        {
                            bool flag = ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1);
                            CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(idrawObject_0, idrawObject_1);
                            if (flag || collisionStatus is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection })
                            {
                                IDrawObject? drawObject = drawingObjects2.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
                                IDrawObject? drawObject2 = drawingObjects2.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_1.Id || drawObject3.FamilyId == idrawObject_1.FamilyId);
                                if (drawObject != null && drawObject2 != null && !ShapeHelper.IsBetweenNeighbours(drawObject, drawObject2, drawingObjects2))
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

        private static int Smethod55(List<PreviewEdge> list_1)
        {
            int num = list_1.FindIndex(edge => edge.Bevel != null);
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

        private static SceneMesh? Smethod58(List<ExtrusionPoint> list_1, List<List<ExtrusionPoint>> list_2, bool bool_4)
        {
            ExtrusionPoint? @class = list_1.FirstOrDefault();
            if (@class == null)
            {
                return null;
            }

            List<Point> list = [];
            double num;
            if (bool_4)
            {
                num = @class.Class1314_0.Double_1 + @class.Class1314_0.Double_0 + @class.Class1314_0.Double_2;
                foreach (ExtrusionPoint item in list_1)
                {
                    list.Add(item.Point_1);
                }
            }
            else
            {
                num = 0.0;
                foreach (ExtrusionPoint item2 in list_1)
                {
                    list.Add(item2.Point_2);
                }
            }
            List<List<Point>> list2 = [];
            if (bool_4)
            {
                foreach (List<ExtrusionPoint> item3 in list_2)
                {
                    List<Point> list3 = [];
                    foreach (ExtrusionPoint item4 in item3)
                    {
                        list3.Add(item4.Point_1);
                    }
                    list2.Add(list3);
                }
            }
            else
            {
                foreach (List<ExtrusionPoint> item5 in list_2)
                {
                    List<Point> list4 = [];
                    foreach (ExtrusionPoint item6 in item5)
                    {
                        list4.Add(item6.Point_2);
                    }
                    list2.Add(list4);
                }
            }

            return Surface3DHelper.CreateSurface(list, list2, num);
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

        private static void Smethod61(CloseShapeTool closeShapeTool_0)
        {
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
        }

    }
}
