using System.Diagnostics.CodeAnalysis;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal static class BevelOffset
    {
        public static CommonCanvas? CurrentCanvas { get; internal set; }

        public static bool IsTopBevelProper { get; set; }

        public static bool IsBottomBevelProper { get; set; }

        private static DataTable? MaterialThicknessDetails { get; set; }

        public static bool ApplyBevelOffset(CAMShapeTool camShape, bool recordUndo, bool resolveLoops)
        {
            if (CurrentCanvas == null)
            {
                return true;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            ArgumentNullException.ThrowIfNull(camShape);
            camShape.NeedToPreviewBevel = false;
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(camShape.CAMShapeParam.ClosedShapeOuterLayer);
            BevelShapeHelper.ConvertToNormal(camShape.CAMShapeParam.ClosedShapeOuterLayer);
            if (!RemoveBevel(camShape.CAMShapeParam.ClosedShapeOuterLayer, recordUndo, camShape.UniqueID, resolveLoops))
            {
                return false;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closedShapeInnerObject);
                BevelShapeHelper.ConvertToNormal(closedShapeInnerObject);
                if (RemoveBevel(closedShapeInnerObject, recordUndo, camShape.UniqueID, resolveLoops))
                {
                    ConvertAttachedBevelObjectsToNormal(closedShapeInnerObject);
                    continue;
                }
                return false;
            }
            camShape.InvalidateOverlayGeometry();
            return true;
        }

        internal static bool RemoveBevel(CloseShapeTool? closeShape, bool recordUndo, string uniqueID, bool resolveLoops)
        {
            if (closeShape == null)
            {
                return false;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (closeShape.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null))
            {
                CloseShapeTool original = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
                List<IDrawObject> originalEdges = original.CloseShapeParam.DrawingObjects;
                CloseShapeTool? originalTop = original.TopBevelCloseShape;
                CloseShapeTool? originalBottom = original.BottomBevelCloseShape;
                FetchMaterialThicknessDetails();
                SetOffsetFailedProperty(closeShape, offsetFailed: false);
                CloseShapeTool prepared = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
                PrepareForOffset(prepared);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(prepared);
                BevelShapeHelper.ConvertToNormal(prepared);
                bool offsetsTop;
                if (offsetsTop = NeedsOffset(BevelCuttingType.Top, prepared))
                {
                    CloseShapeTool? topContour = TryOffsetContour(prepared, BevelCuttingType.Top, resolveLoops);
                    if (topContour == null)
                    {
                        IsTopBevelProper = false;
                        SetOffsetFailedProperty(closeShape, offsetFailed: true);
                        return false;
                    }
                    IsTopBevelProper = true;
                    topContour.ForceUpdate();
                    ApplyOffsetResult(closeShape, topContour, BevelCuttingType.Top);
                }
                bool offsetsBottom;
                if (offsetsBottom = NeedsOffset(BevelCuttingType.Bottom, prepared))
                {
                    CloseShapeTool? bottomContour = TryOffsetContour(prepared, BevelCuttingType.Bottom, resolveLoops);
                    if (bottomContour == null)
                    {
                        IsBottomBevelProper = false;
                        SetOffsetFailedProperty(closeShape, offsetFailed: true);
                        return false;
                    }
                    IsBottomBevelProper = true;
                    bottomContour.ForceUpdate();
                    ApplyOffsetResult(closeShape, bottomContour, BevelCuttingType.Bottom);
                }
                if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAM)
                {
                    RemoveOffsetsWithoutBevel(closeShape);
                }
                if (recordUndo && (offsetsTop || offsetsBottom) && (closeShape.IsTopBevelDirty || closeShape.IsBottomBevelDirty)
                    && CurrentCanvas is { } canvas)
                {
                    canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShape.Id, originalTop, originalBottom, originalEdges));
                }
            }
            else
            {
                closeShape.SetTopBevelCloseShape();
                closeShape.SetBottomBevelCloseShape();
                IsTopBevelProper = true;
                IsBottomBevelProper = true;
            }
            return true;
        }

        private static void ConvertAttachedBevelObjectsToNormal(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (drawingObjects.IsNullOrEmpty())
            {
                return;
            }
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawingObjects)
            {
                BevelObjects bevelObjects = item.BevelObjects;
                if (bevelObjects.TopBevelObject != null && bevelObjects.TopBevelObject.ShapeParam.IsGenerated)
                {
                    list.Add(bevelObjects.TopBevelObject);
                }
                if (!bevelObjects.TopBevelAttachedObjects.IsNullOrEmpty())
                {
                    foreach (IDrawObject topBevelAttachedObject in bevelObjects.TopBevelAttachedObjects)
                    {
                        if (topBevelAttachedObject != null && topBevelAttachedObject.ShapeParam.IsGenerated)
                        {
                            list.Add(topBevelAttachedObject);
                        }
                    }
                }
                if (bevelObjects.BottomBevelObject != null && bevelObjects.BottomBevelObject.ShapeParam.IsGenerated)
                {
                    list.Add(bevelObjects.BottomBevelObject);
                }
                if (bevelObjects.BottomBevelAttachedObjects.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (IDrawObject bottomBevelAttachedObject in bevelObjects.BottomBevelAttachedObjects)
                {
                    if (bottomBevelAttachedObject != null && bottomBevelAttachedObject.ShapeParam.IsGenerated)
                    {
                        list.Add(bottomBevelAttachedObject);
                    }
                }
            }
            BevelShapeHelper.ConvertToNormal(list);
        }

        private static CloseShapeTool? TryOffsetContour(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool resolveLoops)
        {
            try
            {
                bool isOuterShape = false;
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        isOuterShape = closeShape.IsOuterShape;
                        break;
                    case BevelCuttingType.Bottom:
                        isOuterShape = !closeShape.IsOuterShape;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                bool uniform = HasUniformBevelParameters(bevelCuttingType, closeShape);
                ClearGeneratedBevels(closeShape, uniform);
                MarkOffsetEnabled(closeShape, bevelCuttingType, uniform);
                return OffsetContour(bevelCuttingType, closeShape, isOuterShape, uniform, resolveLoops);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
                return null;
            }
        }

        public static void SetOffsetFailedProperty(CloseShapeTool? closeShape, bool offsetFailed)
        {
            if (closeShape == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    drawingObject.ShapeParam.Bevel.OffsetFailed = offsetFailed;
                }
            }
        }

        private static bool NeedsOffset(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            bool result = false;
            List<IDrawObject> edges = [.. closeShape.CloseShapeParam.DrawingObjects.Where(edge => !edge.ShapeParam.IsGeneratedObject())];
            bool hasBevel = false;
            foreach (IDrawObject edge in edges)
            {
                if (edge.ShapeParam.Bevel != null)
                {
                    hasBevel = true;
                    break;
                }
            }
            if (!hasBevel)
            {
                return false;
            }
            if (!edges.Any(shape => shape.ShapeParam.Bevel is { } bevel
                && ((bevelCuttingType == BevelCuttingType.Top && bevel.OffsetTopBevel)
                    || (bevelCuttingType == BevelCuttingType.Bottom && bevel.OffsetBottomBevel))))
            {
                return false;
            }
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    result = closeShape.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.TopHeight > 0.0);
                    break;
                case BevelCuttingType.Bottom:
                    result = closeShape.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.BottomHeight > 0.0);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            return result;
        }

        internal static bool HasUniformBevelParameters(BevelCuttingType cuttingType, CloseShapeTool contour)
        {
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            List<IBevel> bevels = [.. edges.Select(edge => edge.ShapeParam.Bevel).OfType<IBevel>()];
            if (bevels.Count <= 1)
            {
                return false;
            }
            if (edges.Any(edge => edge.ShapeParam is { IsGenerated: true, Bevel: null }))
            {
                return false;
            }

            IEnumerable<IBevel?> originalBevels = edges.Where(edge => !edge.ShapeParam.IsGenerated).Select(edge => edge.ShapeParam.Bevel);
            return cuttingType switch
            {
                BevelCuttingType.Top => originalBevels.All(bevel => bevel is { TopAngle: not 0.0, TopHeight: not 0.0 })
                    && HasAtMostOnePositiveValue(bevels.Select(bevel => bevel.TopAngle))
                    && HasAtMostOnePositiveValue(bevels.Select(bevel => bevel.TopHeight)),
                BevelCuttingType.Bottom => originalBevels.All(bevel => bevel is { BottomAngle: not 0.0, BottomHeight: not 0.0 })
                    && HasAtMostOnePositiveValue(bevels.Select(bevel => bevel.BottomAngle))
                    && HasAtMostOnePositiveValue(bevels.Select(bevel => bevel.BottomHeight)),
                BevelCuttingType.Side or _ => false
            };
        }

        private static bool HasAtMostOnePositiveValue(IEnumerable<double> values)
        {
            return !values.Where(value => value > 0.0).Distinct().Skip(1).Any();
        }

        public static void ClearMaterialThicknessDetails()
        {
            MaterialThicknessDetails = null;
        }

        public static void FetchMaterialThicknessDetails()
        {
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count > 0)
            {
                return;
            }
            if (CurrentCanvas is not { } canvas)
            {
                return;
            }
            try
            {
                DataSet dataSet = MaterialThickness.FetchByMaterialTypeID(canvas.ConfigurationSettings.MaterialTypeId);
                if (dataSet != null && dataSet.Tables.Count != 0)
                {
                    MaterialThicknessDetails = dataSet.Tables[0].DefaultView.ToTable("dsMaterialTThicknessDetails", false, "MaterialThicknessId", "Thickness", "Offset", "CuttingSpeed");
                    MaterialThicknessDetails.DefaultView.Sort = "Thickness ASC";
                    MaterialThicknessDetails = MaterialThicknessDetails.DefaultView.ToTable();
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
            }
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public static double GetCuttingOffset(double thickness, double angle, Configuration configuration, double unitScale, out double cuttingSpeed)
        {
            cuttingSpeed = 0.0;
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                if (angle != 0.0)
                {
                    thickness /= Math.Cos(ConversionHelper.DegressToRadians(angle + (5.0 * unitScale * ((angle > 50.0) ? (1.0 * unitScale) : 0.0))));
                    DataRow[] rows = MaterialThicknessDetails.Select("Thickness > " + thickness.ToString(CultureInfo.InvariantCulture));
                    if (rows != null && rows.Length != 0)
                    {
                        cuttingSpeed = rows.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return rows.First()["Offset"].ConvertToDoubleSafe();
                    }
                    ArgumentNullException.ThrowIfNull(configuration);
                    rows = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration.MaterialThicknessId);
                    if (rows != null && rows.Length != 0)
                    {
                        cuttingSpeed = rows.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return rows.First()["Offset"].ConvertToDoubleSafe();
                    }
                    return -1.0;
                }
                ArgumentNullException.ThrowIfNull(configuration);
                DataRow[] materialRows = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration.MaterialThicknessId);
                if (materialRows != null && materialRows.Length != 0)
                {
                    cuttingSpeed = materialRows.First()["CuttingSpeed"].ConvertToDoubleSafe();
                    return materialRows.First()["Offset"].ConvertToDoubleSafe();
                }
                return -1.0;
            }
            return -1.0;
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public static double GetBevelCuttingSpeed(double angle, double thickness)
        {
            FetchMaterialThicknessDetails();
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                double slantThickness = thickness / Math.Cos(ConversionHelper.DegressToRadians(angle));
                DataRow[] rows = MaterialThicknessDetails.Select("Thickness >= " + slantThickness.ToString(CultureInfo.InvariantCulture));
                return rows != null && rows.Length != 0
                    ? rows.First()["CuttingSpeed"].ConvertToDoubleSafe()
                    : MaterialThicknessDetails.Rows[^1]["CuttingSpeed"].ConvertToDoubleSafe();
            }
            return -1.0;
        }

        private static void ClearGeneratedBevels(CloseShapeTool closeShape, bool uniform)
        {
            if (closeShape == null || uniform)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.IsGenerated)
                {
                    drawingObject.ShapeParam.Bevel = null;
                }
            }
        }

        private static void ApplyOffsetResult(CloseShapeTool contour, CloseShapeTool offsetContour, BevelCuttingType bevelCuttingType)
        {
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    contour.IsTopBevelDirty = offsetContour.IsTopBevelDirty;
                    break;
                case BevelCuttingType.Bottom:
                    contour.IsBottomBevelDirty = offsetContour.IsBottomBevelDirty;
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            List<IDrawObject> orphaned = [];
            IDrawObject? lastMatched = null;
            using (List<IDrawObject>.Enumerator enumerator = offsetContour.CloseShapeParam.DrawingObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<IDrawObject, bool>? sameId = null;
                    IDrawObject offsetEdge = enumerator.Current;
                    List<IDrawObject> drawingObjects = contour.CloseShapeParam.DrawingObjects;
                    sameId = candidate => candidate.Id == offsetEdge.Id;
                    IDrawObject? edge = drawingObjects.FirstOrDefault(sameId);
                    if (edge == null)
                    {
                        if (offsetEdge.BevelObjects == null)
                        {
                            continue;
                        }
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (offsetEdge.BevelObjects.TopBevelObject != null)
                                {
                                    orphaned.Add(offsetEdge.BevelObjects.TopBevelObject);
                                }
                                if (offsetEdge.BevelObjects.TopBevelAttachedObjects != null)
                                {
                                    orphaned.AddRange(offsetEdge.BevelObjects.TopBevelAttachedObjects);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (offsetEdge.BevelObjects.BottomBevelObject != null)
                                {
                                    orphaned.Add(offsetEdge.BevelObjects.BottomBevelObject);
                                }
                                if (offsetEdge.BevelObjects.BottomBevelAttachedObjects != null)
                                {
                                    orphaned.AddRange(offsetEdge.BevelObjects.BottomBevelAttachedObjects);
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        continue;
                    }
                    lastMatched = edge;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            if (edge.ShapeParam.Bevel != null && contour.IsTopBevelDirty)
                            {
                                edge.ShapeParam.Bevel.OffsetTopBevel = false;
                            }
                            edge.BevelObjects.TopBevelAttachedObjects = [];
                            AttachBevelObjects(edge, orphaned, bevelCuttingType);
                            edge.BevelObjects.TopBevelObject = offsetEdge.BevelObjects.TopBevelObject;
                            if (offsetEdge.BevelObjects.TopBevelAttachedObjects != null)
                            {
                                edge.BevelObjects.TopBevelAttachedObjects.AddRange(offsetEdge.BevelObjects.TopBevelAttachedObjects);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (edge.ShapeParam.Bevel != null && contour.IsBottomBevelDirty)
                            {
                                edge.ShapeParam.Bevel.OffsetBottomBevel = false;
                            }
                            edge.BevelObjects.BottomBevelAttachedObjects = [];
                            AttachBevelObjects(edge, orphaned, bevelCuttingType);
                            edge.BevelObjects.BottomBevelObject = offsetEdge.BevelObjects.BottomBevelObject;
                            if (offsetEdge.BevelObjects.BottomBevelAttachedObjects != null)
                            {
                                edge.BevelObjects.BottomBevelAttachedObjects.AddRange(offsetEdge.BevelObjects.BottomBevelAttachedObjects);
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
            }
            AttachBevelObjects(lastMatched, orphaned, bevelCuttingType);
        }

        private static void AttachBevelObjects(IDrawObject? edge, List<IDrawObject> bevelObjects, BevelCuttingType bevelCuttingType)
        {
            if (edge != null && !bevelObjects.IsNullOrEmpty())
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        edge.BevelObjects.TopBevelAttachedObjects.AddRange(bevelObjects);
                        break;
                    case BevelCuttingType.Bottom:
                        edge.BevelObjects.BottomBevelAttachedObjects.AddRange(bevelObjects);
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                bevelObjects.Clear();
            }
        }

        private static CloseShapeTool? OffsetContour(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape, bool offsetInside, bool uniform, bool resolveLoops)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = -1.0,
                OffsetInside = offsetInside
            };
            OffsetShape shape = offsetShape;
            CloseShapeTool? offsetContour = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
            ShapeHelper.BevelOffsetCloseShape(bevelCuttingType, ref offsetContour, shape, uniform, resolveLoops);
            if (offsetContour == null)
            {
                return null;
            }
            for (int i = 0; i < offsetContour.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = offsetContour.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    offsetContour.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                }
            }
            return offsetContour;
        }

        private static void RemoveOffsetsWithoutBevel(CloseShapeTool closeShape)
        {
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    IBevel bevel = drawingObject.ShapeParam.Bevel;
                    if ((bevel.TopAngle == 0.0 || bevel.TopHeight == 0.0) && drawingObject.BevelObjects.TopBevelObject != null)
                    {
                        closeShape.IsTopBevelDirty = true;
                        bevel.OffsetTopBevel = false;
                        drawingObject.BevelObjects.TopBevelObject = null;
                        drawingObject.BevelObjects.TopBevelAttachedObjects = [];
                    }
                    if ((bevel.BottomAngle == 0.0 || bevel.BottomHeight == 0.0) && drawingObject.BevelObjects.BottomBevelObject != null)
                    {
                        closeShape.IsBottomBevelDirty = true;
                        bevel.OffsetBottomBevel = false;
                        drawingObject.BevelObjects.BottomBevelObject = null;
                        drawingObject.BevelObjects.BottomBevelAttachedObjects = [];
                    }
                }
            }
        }

        private static void MarkOffsetEnabled(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool uniform)
        {
            if (closeShape == null || !uniform)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
                            break;
                        case BevelCuttingType.Bottom:
                            drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
            }
        }

        private static void PrepareForOffset(CloseShapeTool closeShape)
        {
            CommonEnums.EArc3PDirection direction = (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            List<IDrawObject> ordered = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, direction, keepIds: true);
            if (ordered != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. ordered]);
            }
            _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(closeShape);
            ordered = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, direction, keepIds: true);
            if (ordered != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. ordered]);
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, keepIds: true);
        }

        public static bool ValidateBevelOffset(CommonCanvas? canvas, CAMShapeTool camShape, BevelCuttingType bevelCuttingType, bool resolveLoops)
        {
            bool result = true;
            if (canvas == null)
            {
                return result;
            }
            CurrentCanvas = canvas;
            ArgumentNullException.ThrowIfNull(camShape);
            if (!(result = ValidateContour(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), bevelCuttingType, resolveLoops)))
            {
                return result;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (!(result = ValidateContour(closedShapeInnerObject, bevelCuttingType, resolveLoops)))
                {
                    return result;
                }
            }
            return result;
        }

        private static bool ValidateContour(CloseShapeTool contour, BevelCuttingType bevelCuttingType, bool resolveLoops)
        {
            try
            {
                if (contour.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null))
                {
                    contour.CloseShapeParam.DrawingObjects.ForEach(edge =>
                    {
                        if (edge.BevelObjects != null)
                        {
                            if (bevelCuttingType == BevelCuttingType.Top)
                            {
                                edge.BevelObjects.TopBevelObject = null;
                                edge.BevelObjects.TopBevelAttachedObjects = [];
                                if (edge.ShapeParam.Bevel != null)
                                {
                                    edge.ShapeParam.Bevel.OffsetTopBevel = true;
                                }
                            }
                            else if (bevelCuttingType == BevelCuttingType.Bottom)
                            {
                                edge.BevelObjects.BottomBevelObject = null;
                                edge.BevelObjects.BottomBevelAttachedObjects = [];
                                if (edge.ShapeParam.Bevel != null)
                                {
                                    edge.ShapeParam.Bevel.OffsetBottomBevel = true;
                                }
                            }
                        }
                    });
                    FetchMaterialThicknessDetails();
                    SetOffsetFailedProperty(contour, offsetFailed: false);
                    CloseShapeTool prepared = ShapeHelper.CloneCloseShapeWithSameId(contour);
                    if (!NeedsOffset(bevelCuttingType, prepared))
                    {
                        return true;
                    }
                    bool isOuterShape = false;
                    if (bevelCuttingType == BevelCuttingType.Top)
                    {
                        isOuterShape = contour.IsOuterShape;
                    }
                    else if (bevelCuttingType == BevelCuttingType.Bottom)
                    {
                        isOuterShape = !contour.IsOuterShape;
                    }
                    bool uniform = HasUniformBevelParameters(bevelCuttingType, prepared);
                    ClearGeneratedBevels(prepared, uniform);
                    MarkOffsetEnabled(prepared, bevelCuttingType, uniform);
                    CloseShapeTool? offsetContour = OffsetContour(bevelCuttingType, prepared, isOuterShape, uniform, resolveLoops);
                    if (offsetContour == null)
                    {
                        return false;
                    }
                    offsetContour.ForceUpdate();
                    if (bevelCuttingType == BevelCuttingType.Top)
                    {
                        contour.IsTopBevelDirty = true;
                    }
                    else if (bevelCuttingType == BevelCuttingType.Bottom)
                    {
                        contour.IsBottomBevelDirty = true;
                    }
                    ApplyOffsetResult(contour, offsetContour, bevelCuttingType);
                }
                return true;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
                return false;
            }
        }

        internal static Dictionary<CloseShapeTool, List<IDrawObject>> GetEdgesByContour(CAMShapeTool camShape, List<string> edgeIds)
        {
            Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour = [];
            using List<string>.Enumerator enumerator = edgeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? sameId = null;
                string edgeId = enumerator.Current;
                CloseShapeTool? contour = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> drawingObjects = contour.CloseShapeParam.DrawingObjects;
                sameId = edge => edge.Id == edgeId;
                IDrawObject? drawObject = drawingObjects.FirstOrDefault(sameId);
                if (drawObject == null)
                {
                    contour = null;
                    foreach (CloseShapeTool inner in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        drawObject = inner.CloseShapeParam.DrawingObjects.FirstOrDefault(edge => edge.Id == edgeId);
                        if (drawObject != null)
                        {
                            contour = inner;
                            break;
                        }
                    }
                }
                if (contour != null && drawObject != null)
                {
                    if (!edgesByContour.TryGetValue(contour, out List<IDrawObject>? edges))
                    {
                        edgesByContour.Add(contour, [drawObject]);
                    }
                    else
                    {
                        edges?.Add(drawObject);
                    }
                }
            }
            return edgesByContour;
        }

        public static void OffsetBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType, double offsetBy, bool isInsideOffset)
        {
            if (closeShape != null && BevelShapeHelper.HasBevelCloseShape(closeShape, bevelCuttingType))
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        OffsetBevelContour(closeShape.TopBevelCloseShape, offsetBy, isInsideOffset);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape.TopBevelCloseShape);
                        break;
                    case BevelCuttingType.Bottom:
                        OffsetBevelContour(closeShape.BottomBevelCloseShape, offsetBy, isInsideOffset);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape.BottomBevelCloseShape);
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
        }

        private static void OffsetBevelContour(CloseShapeTool? closeShape, double offsetBy, bool isInsideOffset)
        {
            if (closeShape == null)
            {
                return;
            }
            if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
            {
                List<IDrawObject> edges = [.. closeShape.CloseShapeParam.DrawingObjects];
                List<IDrawObject> offsetEdges = [];
                foreach (IDrawObject edge in edges)
                {
                    IDrawObject? offsetEdge = edge.Offset(offsetBy, isInsideOffset, closeShape);
                    if (offsetEdge == null)
                    {
                        if (edge.ObjectType == CommonEnums.EShape.Curve)
                        {
                            offsetEdge = LineTool.GetLine(new LineParameter(((CurveTool)edge).CurveParam.StartPoint, ((CurveTool)edge).CurveParam.EndPoint));
                        }
                        else if (edge.ObjectType == CommonEnums.EShape.Arc)
                        {
                            offsetEdge = LineTool.GetLine(new LineParameter(((ArcTool)edge).ArcParam.StartPoint, ((ArcTool)edge).ArcParam.EndPoint));
                        }
                    }
                    if (offsetEdge != null)
                    {
                        offsetEdges.Add(offsetEdge);
                    }
                }
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange(offsetEdges);
            }
            else
            {
                // Offsets the contour in place; the result is the contour itself.
                _ = closeShape.Offset(offsetBy, isInsideOffset: false, closeShape, canResolveLoops: false);
            }
            closeShape.ForceUpdate();
        }

    }
}
