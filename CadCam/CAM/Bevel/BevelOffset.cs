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

        public static bool ApplyBevelOffset(CAMShapeTool camshapeTool0, bool bool3, bool bool4)
        {
            if (CurrentCanvas == null)
            {
                return true;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.NeedToPreviewBevel = false;
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            BevelShapeHelper.Smethod20(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            if (!Smethod_0(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bool3, camshapeTool0.UniqueID, bool4))
            {
                return false;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closedShapeInnerObject);
                BevelShapeHelper.Smethod20(closedShapeInnerObject);
                if (Smethod_0(closedShapeInnerObject, bool3, camshapeTool0.UniqueID, bool4))
                {
                    Smethod1(closedShapeInnerObject);
                    continue;
                }
                return false;
            }
            camshapeTool0.InvalidateOverlayGeometry();
            return true;
        }

        internal static bool Smethod_0(CloseShapeTool? closeShapeTool_0, bool bool_3, string uniqueID, bool bool_4)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null))
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                Smethod5();
                SetOffsetFailedProperty(closeShapeTool_0, offsetFailed: false);
                CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                Smethod13(closeShapeTool3);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool3);
                BevelShapeHelper.Smethod20(closeShapeTool3);
                bool flag;
                if (flag = Smethod3(BevelCuttingType.Top, closeShapeTool3))
                {
                    CloseShapeTool? closeShapeTool4 = Smethod2(closeShapeTool3, BevelCuttingType.Top, bool_4);
                    if (closeShapeTool4 == null)
                    {
                        IsTopBevelProper = false;
                        SetOffsetFailedProperty(closeShapeTool_0, offsetFailed: true);
                        return false;
                    }
                    IsTopBevelProper = true;
                    closeShapeTool4.ForceUpdate();
                    Smethod7(closeShapeTool_0, closeShapeTool4, BevelCuttingType.Top);
                }
                bool flag2;
                if (flag2 = Smethod3(BevelCuttingType.Bottom, closeShapeTool3))
                {
                    CloseShapeTool? closeShapeTool5 = Smethod2(closeShapeTool3, BevelCuttingType.Bottom, bool_4);
                    if (closeShapeTool5 == null)
                    {
                        IsBottomBevelProper = false;
                        SetOffsetFailedProperty(closeShapeTool_0, offsetFailed: true);
                        return false;
                    }
                    IsBottomBevelProper = true;
                    closeShapeTool5.ForceUpdate();
                    Smethod7(closeShapeTool_0, closeShapeTool5, BevelCuttingType.Bottom);
                }
                if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAM)
                {
                    Smethod10(closeShapeTool_0);
                }
                if (bool_3 && (flag || flag2) && (closeShapeTool_0.IsTopBevelDirty || closeShapeTool_0.IsBottomBevelDirty)
                    && CurrentCanvas is { } canvas)
                {
                    canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
            }
            else
            {
                closeShapeTool_0.SetTopBevelCloseShape();
                closeShapeTool_0.SetBottomBevelCloseShape();
                IsTopBevelProper = true;
                IsBottomBevelProper = true;
            }
            return true;
        }

        private static void Smethod1(CloseShapeTool? closeShape)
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
            BevelShapeHelper.Smethod22(list);
        }

        private static CloseShapeTool? Smethod2(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool bool_3)
        {
            try
            {
                bool bool_4 = false;
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        bool_4 = closeShape.IsOuterShape;
                        break;
                    case BevelCuttingType.Bottom:
                        bool_4 = !closeShape.IsOuterShape;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                bool flag = HasUniformBevelParameters(bevelCuttingType, closeShape);
                Smethod6(closeShape, flag);
                Smethod12(closeShape, bevelCuttingType, flag);
                return Smethod9(bevelCuttingType, closeShape, bool_4, flag, bool_3);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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

        private static bool Smethod3(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            bool result = false;
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject())];
            bool flag = false;
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                return false;
            }
            if (!list.Any(shape => shape.ShapeParam.Bevel is { } bevel
                && ((bevelCuttingType == BevelCuttingType.Top && bevel.OffsetTopBevel)
                    || (bevelCuttingType == BevelCuttingType.Bottom && bevel.OffsetBottomBevel))))
            {
                return false;
            }
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    result = closeShape.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0);
                    break;
                case BevelCuttingType.Bottom:
                    result = closeShape.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0);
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
            if (BevelShapeHelper.bool_0 && edges.Any(edge => edge.ShapeParam is { IsGenerated: true, Bevel: null }))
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
            Smethod5();
        }

        private static void Smethod5()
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static double GetCuttingOffset(double num, double double1, Configuration configuration0, double mMScan, out double cuttingSpeed)
        {
            cuttingSpeed = 0.0;
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                if (double1 != 0.0)
                {
                    num /= Math.Cos(ConversionHelper.DegressToRadians(double1 + (5.0 * mMScan * ((double1 > 50.0) ? (1.0 * mMScan) : 0.0))));
                    DataRow[] array = MaterialThicknessDetails.Select("Thickness > " + num.ToString(CultureInfo.InvariantCulture));
                    if (array != null && array.Length != 0)
                    {
                        cuttingSpeed = array.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return array.First()["Offset"].ConvertToDoubleSafe();
                    }
                    ArgumentNullException.ThrowIfNull(configuration0);
                    array = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration0.MaterialThicknessId);
                    if (array != null && array.Length != 0)
                    {
                        cuttingSpeed = array.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return array.First()["Offset"].ConvertToDoubleSafe();
                    }
                    return -1.0;
                }
                ArgumentNullException.ThrowIfNull(configuration0);
                DataRow[] dataRows = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration0.MaterialThicknessId);
                if (dataRows != null && dataRows.Length != 0)
                {
                    cuttingSpeed = dataRows.First()["CuttingSpeed"].ConvertToDoubleSafe();
                    return dataRows.First()["Offset"].ConvertToDoubleSafe();
                }
                return -1.0;
            }
            return -1.0;
        }

        public static double GetBevelCuttingSpeed(double double0, double double1)
        {
            Smethod5();
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                double num = double1 / Math.Cos(ConversionHelper.DegressToRadians(double0));
                DataRow[] array = MaterialThicknessDetails.Select("Thickness >= " + num.ToString(CultureInfo.InvariantCulture));
                return array != null && array.Length != 0
                    ? array.First()["CuttingSpeed"].ConvertToDoubleSafe()
                    : MaterialThicknessDetails.Rows[^1]["CuttingSpeed"].ConvertToDoubleSafe();
            }
            return -1.0;
        }

        private static void Smethod6(CloseShapeTool closeShape, bool bool_3)
        {
            if (closeShape == null || bool_3)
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

        private static void Smethod7(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType)
        {
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    firstCloseShape.IsTopBevelDirty = secondCloseShape.IsTopBevelDirty;
                    break;
                case BevelCuttingType.Bottom:
                    firstCloseShape.IsBottomBevelDirty = secondCloseShape.IsBottomBevelDirty;
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            List<IDrawObject> list = [];
            IDrawObject? idrawObject_ = null;
            using (List<IDrawObject>.Enumerator enumerator = secondCloseShape.CloseShapeParam.DrawingObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<IDrawObject, bool>? func = null;
                    IDrawObject idrawObject_2 = enumerator.Current;
                    List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
                    func = drawObject2 => drawObject2.Id == idrawObject_2.Id;
                    IDrawObject? drawObject = drawingObjects.FirstOrDefault(func);
                    if (drawObject == null)
                    {
                        if (idrawObject_2.BevelObjects == null)
                        {
                            continue;
                        }
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (idrawObject_2.BevelObjects.TopBevelObject != null)
                                {
                                    list.Add(idrawObject_2.BevelObjects.TopBevelObject);
                                }
                                if (idrawObject_2.BevelObjects.TopBevelAttachedObjects != null)
                                {
                                    list.AddRange(idrawObject_2.BevelObjects.TopBevelAttachedObjects);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (idrawObject_2.BevelObjects.BottomBevelObject != null)
                                {
                                    list.Add(idrawObject_2.BevelObjects.BottomBevelObject);
                                }
                                if (idrawObject_2.BevelObjects.BottomBevelAttachedObjects != null)
                                {
                                    list.AddRange(idrawObject_2.BevelObjects.BottomBevelAttachedObjects);
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        continue;
                    }
                    idrawObject_ = drawObject;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            if (drawObject.ShapeParam.Bevel != null && firstCloseShape.IsTopBevelDirty)
                            {
                                drawObject.ShapeParam.Bevel.OffsetTopBevel = false;
                            }
                            drawObject.BevelObjects.TopBevelAttachedObjects = [];
                            if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
                            {
                                drawObject.BevelObjects.TopBevelAttachedObjects = [];
                            }
                            Smethod8(drawObject, list, bevelCuttingType);
                            drawObject.BevelObjects.TopBevelObject = idrawObject_2.BevelObjects.TopBevelObject;
                            if (idrawObject_2.BevelObjects.TopBevelAttachedObjects != null)
                            {
                                drawObject.BevelObjects.TopBevelAttachedObjects.AddRange(idrawObject_2.BevelObjects.TopBevelAttachedObjects);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (drawObject.ShapeParam.Bevel != null && firstCloseShape.IsBottomBevelDirty)
                            {
                                drawObject.ShapeParam.Bevel.OffsetBottomBevel = false;
                            }
                            drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                            if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
                            {
                                drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                            }
                            Smethod8(drawObject, list, bevelCuttingType);
                            drawObject.BevelObjects.BottomBevelObject = idrawObject_2.BevelObjects.BottomBevelObject;
                            if (idrawObject_2.BevelObjects.BottomBevelAttachedObjects != null)
                            {
                                drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange(idrawObject_2.BevelObjects.BottomBevelAttachedObjects);
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
            }
            Smethod8(idrawObject_, list, bevelCuttingType);
        }

        private static void Smethod8(IDrawObject? drawObject, List<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType)
        {
            if (drawObject != null && !drawObjects.IsNullOrEmpty())
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        drawObject.BevelObjects.TopBevelAttachedObjects.AddRange(drawObjects);
                        break;
                    case BevelCuttingType.Bottom:
                        drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange(drawObjects);
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                drawObjects.Clear();
            }
        }

        private static CloseShapeTool? Smethod9(BevelCuttingType bevelCuttingType, CloseShapeTool closeShapeTool_0, bool offsetInside, bool bool_5, bool bool_6)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = -1.0,
                OffsetInside = offsetInside
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool? closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
            ShapeHelper.BevelOffsetCloseShape(bevelCuttingType, ref closeShapeTool_1, offsetShape_, bool_5, bool_6);
            if (closeShapeTool_1 == null)
            {
                return null;
            }
            for (int i = 0; i < closeShapeTool_1.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_1.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    closeShapeTool_1.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                }
            }
            return closeShapeTool_1;
        }

        private static void Smethod10(CloseShapeTool closeShape)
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

        private static void Smethod12(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool bool_3)
        {
            if (closeShape == null || !bool_3)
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

        private static void Smethod13(CloseShapeTool closeShape)
        {
            CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool0: true);
            if (list != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. list]);
            }
            _ = LoopHelper.DeleteLoopsAutomaticIncludingBevel(closeShape);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool0: true);
            if (list != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. list]);
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, bool0: true);
        }

        public static bool ValidateBevelOffset(CommonCanvas? wpfcommonCanvas0, CAMShapeTool camshapeTool0, BevelCuttingType bevelCuttingType0, bool bool3)
        {
            bool result = true;
            if (wpfcommonCanvas0 == null)
            {
                return result;
            }
            CurrentCanvas = wpfcommonCanvas0;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            if (!(result = Smethod14(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bevelCuttingType0, bool3)))
            {
                return result;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (!(result = Smethod14(closedShapeInnerObject, bevelCuttingType0, bool3)))
                {
                    return result;
                }
            }
            return result;
        }

        private static bool Smethod14(CloseShapeTool closedShapeInnerObject, BevelCuttingType bevelCuttingType, bool bool_3)
        {
            try
            {
                if (closedShapeInnerObject.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null))
                {
                    closedShapeInnerObject.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                    {
                        if (idrawObject_0.BevelObjects != null)
                        {
                            if (bevelCuttingType == BevelCuttingType.Top)
                            {
                                idrawObject_0.BevelObjects.TopBevelObject = null;
                                idrawObject_0.BevelObjects.TopBevelAttachedObjects = [];
                                if (idrawObject_0.ShapeParam.Bevel != null)
                                {
                                    idrawObject_0.ShapeParam.Bevel.OffsetTopBevel = true;
                                }
                            }
                            else if (bevelCuttingType == BevelCuttingType.Bottom)
                            {
                                idrawObject_0.BevelObjects.BottomBevelObject = null;
                                idrawObject_0.BevelObjects.BottomBevelAttachedObjects = [];
                                if (idrawObject_0.ShapeParam.Bevel != null)
                                {
                                    idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel = true;
                                }
                            }
                        }
                    });
                    Smethod5();
                    SetOffsetFailedProperty(closedShapeInnerObject, offsetFailed: false);
                    CloseShapeTool closeShape = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject);
                    if (!Smethod3(bevelCuttingType, closeShape))
                    {
                        return true;
                    }
                    bool bool_4 = false;
                    if (bevelCuttingType == BevelCuttingType.Top)
                    {
                        bool_4 = closedShapeInnerObject.IsOuterShape;
                    }
                    else if (bevelCuttingType == BevelCuttingType.Bottom)
                    {
                        bool_4 = !closedShapeInnerObject.IsOuterShape;
                    }
                    bool flag = HasUniformBevelParameters(bevelCuttingType, closeShape);
                    Smethod6(closeShape, flag);
                    Smethod12(closeShape, bevelCuttingType, flag);
                    CloseShapeTool? secondCloseShape = Smethod9(bevelCuttingType, closeShape, bool_4, flag, bool_3);
                    if (secondCloseShape == null)
                    {
                        return false;
                    }
                    secondCloseShape.ForceUpdate();
                    if (bevelCuttingType == BevelCuttingType.Top)
                    {
                        closedShapeInnerObject.IsTopBevelDirty = true;
                    }
                    else if (bevelCuttingType == BevelCuttingType.Bottom)
                    {
                        closedShapeInnerObject.IsBottomBevelDirty = true;
                    }
                    Smethod7(closedShapeInnerObject, secondCloseShape, bevelCuttingType);
                }
                return true;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
        }

        internal static Dictionary<CloseShapeTool, List<IDrawObject>> Smethod15(CAMShapeTool camShape, List<string> edgeIds)
        {
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = [];
            using List<string>.Enumerator enumerator = edgeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? func = null;
                string current = enumerator.Current;
                CloseShapeTool? closeShapeTool = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                func = idrawObject_0 => idrawObject_0.Id == current;
                IDrawObject? drawObject = drawingObjects.FirstOrDefault(func);
                if (drawObject == null)
                {
                    closeShapeTool = null;
                    foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        drawObject = closedShapeInnerObject.CloseShapeParam.DrawingObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id == current);
                        if (drawObject != null)
                        {
                            closeShapeTool = closedShapeInnerObject;
                            break;
                        }
                    }
                }
                if (closeShapeTool != null && drawObject != null)
                {
                    if (!dictionary.TryGetValue(closeShapeTool, out List<IDrawObject>? value))
                    {
                        dictionary.Add(closeShapeTool, [drawObject]);
                    }
                    else
                    {
                        value?.Add(drawObject);
                    }
                }
            }
            return dictionary;
        }

        public static void OffsetBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0, double offsetBy, bool bool3)
        {
            if (closeShape != null && BevelShapeHelper.HasBevelCloseShape(closeShape, bevelCuttingType0))
            {
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Top:
                        Smethod16(closeShape.TopBevelCloseShape, offsetBy, bool3);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape.TopBevelCloseShape);
                        break;
                    case BevelCuttingType.Bottom:
                        Smethod16(closeShape.BottomBevelCloseShape, offsetBy, bool3);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape.BottomBevelCloseShape);
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
        }

        private static void Smethod16(CloseShapeTool? closeShape, double offsetBy, bool bool_3)
        {
            if (closeShape == null)
            {
                return;
            }
            if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
            {
                List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects];
                List<IDrawObject> drawObjects = [];
                foreach (IDrawObject item in list)
                {
                    IDrawObject? drawObject = item.Offset(offsetBy, bool_3, closeShape);
                    if (drawObject == null)
                    {
                        if (item.ObjectType == CommonEnums.EShape.Curve)
                        {
                            drawObject = LineTool.GetLine(new LineParameter(((CurveTool)item).CurveParam.StartPoint, ((CurveTool)item).CurveParam.EndPoint));
                        }
                        else if (item.ObjectType == CommonEnums.EShape.Arc)
                        {
                            drawObject = LineTool.GetLine(new LineParameter(((ArcTool)item).ArcParam.StartPoint, ((ArcTool)item).ArcParam.EndPoint));
                        }
                    }
                    if (drawObject != null)
                    {
                        drawObjects.Add(drawObject);
                    }
                }
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            }
            else if (closeShape.Offset(offsetBy, isInsideOffset: false, closeShape, canResolveLoops: false) is CloseShapeTool closeShapeTool)
            {
                closeShape = closeShapeTool;
            }
            closeShape.ForceUpdate();
        }

    }
}
