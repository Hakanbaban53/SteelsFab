using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class BevelOffset
    {
        public static CommonCanvas CurrentCanvas;

        private static bool bool_0 = false;

        [CompilerGenerated]
        private static bool bool_1;

        [CompilerGenerated]
        private static bool bool_2;

        [CompilerGenerated]
        private static DataTable dataTable_0;

        public static bool IsTopBevelProper
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public static bool IsBottomBevelProper
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        private static DataTable MaterialThicknessDetails
        {
            [CompilerGenerated]
            get
            {
                return dataTable_0;
            }
            [CompilerGenerated]
            set
            {
                dataTable_0 = value;
            }
        }

        public static bool ApplyBevelOffset(CAMShapeTool camshapeTool_0, bool bool_3, bool bool_4)
        {
            if (CurrentCanvas == null)
            {
                return true;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            camshapeTool_0.NeedToPreviewBevel = false;
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            BevelShapeHelper.smethod_20(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            if (!smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_3, camshapeTool_0.UniqueID, bool_4))
            {
                return false;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closedShapeInnerObject);
                BevelShapeHelper.smethod_20(closedShapeInnerObject);
                if (smethod_0(closedShapeInnerObject, bool_3, camshapeTool_0.UniqueID, bool_4))
                {
                    smethod_1(closedShapeInnerObject);
                    continue;
                }
                return false;
            }
            camshapeTool_0.InvalidateOverlayGeometry();
            return true;
        }

        internal static bool smethod_0(CloseShapeTool closeShapeTool_0, bool bool_3, string string_0, bool bool_4)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null))
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                smethod_5();
                SetOffsetFailedProperty(closeShapeTool_0, bool_3: false);
                double cuttingOffset = CurrentCanvas.ConfigurationSettings.CuttingOffset;
                bool isInsideOffset = closeShapeTool_0.IsOuterShape ? true : false;
                CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                smethod_13(closeShapeTool2);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool2);
                BevelShapeHelper.smethod_20(closeShapeTool2);
                CloseShapeTool closeShapeTool3 = null;
                if (bool_0)
                {
                    closeShapeTool3 = closeShapeTool2.ReverseOffset(cuttingOffset / 2.0, isInsideOffset, closeShapeTool2) as CloseShapeTool;
                    if (closeShapeTool3 == null)
                    {
                        return false;
                    }
                }
                else
                {
                    closeShapeTool3 = closeShapeTool2;
                }
                bool flag;
                if (flag = smethod_3(BevelCuttingType.Top, closeShapeTool3))
                {
                    CloseShapeTool closeShapeTool4 = smethod_2(closeShapeTool3, BevelCuttingType.Top, bool_4);
                    if (closeShapeTool4 == null)
                    {
                        IsTopBevelProper = false;
                        SetOffsetFailedProperty(closeShapeTool_0, bool_3: true);
                        return false;
                    }
                    IsTopBevelProper = true;
                    closeShapeTool4.ForceUpdate();
                    smethod_7(closeShapeTool_0, closeShapeTool4, BevelCuttingType.Top);
                }
                bool flag2;
                if (flag2 = smethod_3(BevelCuttingType.Bottom, closeShapeTool3))
                {
                    CloseShapeTool closeShapeTool5 = smethod_2(closeShapeTool3, BevelCuttingType.Bottom, bool_4);
                    if (closeShapeTool5 == null)
                    {
                        IsBottomBevelProper = false;
                        SetOffsetFailedProperty(closeShapeTool_0, bool_3: true);
                        return false;
                    }
                    IsBottomBevelProper = true;
                    closeShapeTool5.ForceUpdate();
                    smethod_7(closeShapeTool_0, closeShapeTool5, BevelCuttingType.Bottom);
                }
                if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.CAM)
                {
                    smethod_10(closeShapeTool_0);
                }
                if (bool_3 && (flag || flag2) && (closeShapeTool_0.IsTopBevelDirty || closeShapeTool_0.IsBottomBevelDirty))
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(string_0, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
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

        private static void smethod_1(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (drawingObjects.IsNullOrEmpty())
            {
                return;
            }
            List<IDrawObject> list = new();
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
            BevelShapeHelper.smethod_22(list);
        }

        private static CloseShapeTool smethod_2(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_3)
        {
            try
            {
                bool bool_4 = false;
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        bool_4 = closeShapeTool_0.IsOuterShape ? true : false;
                        break;
                    case BevelCuttingType.Bottom:
                        bool_4 = !closeShapeTool_0.IsOuterShape;
                        break;
                }
                bool flag = smethod_4(bevelCuttingType_0, closeShapeTool_0);
                smethod_6(closeShapeTool_0, flag);
                smethod_12(closeShapeTool_0, bevelCuttingType_0, flag);
                return smethod_9(bevelCuttingType_0, closeShapeTool_0, bool_4, flag, bool_3);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        public static void SetOffsetFailedProperty(CloseShapeTool closeShapeTool_0, bool bool_3)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    drawingObject.ShapeParam.Bevel.OffsetFailed = bool_3;
                }
            }
        }

        private static bool smethod_3(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            bool result = false;
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGeneratedObject()).ToList();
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
            bool flag2 = false;
            foreach (IDrawObject item2 in list)
            {
                if (item2.ShapeParam.Bevel == null)
                {
                    continue;
                }
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        if (!item2.ShapeParam.Bevel.OffsetTopBevel)
                        {
                            break;
                        }
                        flag2 = true;
                        goto end_IL_00ce;
                    case BevelCuttingType.Bottom:
                        if (item2.ShapeParam.Bevel.OffsetBottomBevel)
                        {
                            flag2 = true;
                            goto end_IL_00ce;
                        }
                        break;
                }
                continue;
            end_IL_00ce:
                break;
            }
            if (!flag2)
            {
                return false;
            }
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    result = closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0);
                    break;
                case BevelCuttingType.Bottom:
                    result = closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0);
                    break;
            }
            return result;
        }

        private static bool smethod_4(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null).ToList();
            if (list.Count <= 1)
            {
                return false;
            }
            if (BevelShapeHelper.bool_0 && closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGenerated && idrawObject_0.ShapeParam.Bevel == null))
            {
                return false;
            }
            List<IDrawObject> source = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGenerated).ToList();
            if (source.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel == null))
            {
                return false;
            }
            switch (bevelCuttingType_0)
            {
                default:
                    return false;
                case BevelCuttingType.Top:
                    {
                        if (source.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 || idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0))
                        {
                            return false;
                        }
                        List<double> list4 = (from idrawObject_0 in list
                                              select idrawObject_0.ShapeParam.Bevel.TopHeight into double_0
                                              where double_0 > 0.0
                                              select double_0).Distinct().ToList();
                        bool result;
                        if (!(result = list4.Count <= 1))
                        {
                            return result;
                        }
                        List<double> list5 = (from idrawObject_0 in list
                                              select idrawObject_0.ShapeParam.Bevel.TopAngle into double_0
                                              where double_0 > 0.0
                                              select double_0).Distinct().ToList();
                        return result = list5.Count <= 1;
                    }
                case BevelCuttingType.Bottom:
                    {
                        if (source.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 || idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0))
                        {
                            return false;
                        }
                        List<double> list2 = (from idrawObject_0 in list
                                              select idrawObject_0.ShapeParam.Bevel.BottomHeight into double_0
                                              where double_0 > 0.0
                                              select double_0).Distinct().ToList();
                        bool result;
                        if (!(result = list2.Count <= 1))
                        {
                            return result;
                        }
                        List<double> list3 = (from idrawObject_0 in list
                                              select idrawObject_0.ShapeParam.Bevel.BottomAngle into double_0
                                              where double_0 > 0.0
                                              select double_0).Distinct().ToList();
                        return result = list3.Count <= 1;
                    }
            }
        }

        public static void ClearMaterialThicknessDetails()
        {
            MaterialThicknessDetails = null;
        }

        public static void FetchMaterialThicknessDetails()
        {
            smethod_5();
        }

        private static void smethod_5()
        {
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count > 0)
            {
                return;
            }
            try
            {
                DataSet dataSet = new MaterialThickness().FetchByMaterialTypeID(CurrentCanvas.ConfigurationSettings.MaterialTypeId);
                if (dataSet != null && dataSet.Tables.Count != 0)
                {
                    MaterialThicknessDetails = dataSet.Tables[0].DefaultView.ToTable("dsMaterialTThicknessDetails", false, "MaterialThicknessId", "Thickness", "Offset", "CuttingSpeed");
                    MaterialThicknessDetails.DefaultView.Sort = "Thickness ASC";
                    MaterialThicknessDetails = MaterialThicknessDetails.DefaultView.ToTable();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static double GetCuttingOffset(double double_0, double double_1, Configuration configuration_0, double double_3, out double double_4)
        {
            double_4 = 0.0;
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                if (double_1 != 0.0)
                {
                    double_0 /= Math.Cos(ConversionHelper.DegressToRadians(double_1 + 5.0 * double_3 * ((double_1 > 50.0) ? (1.0 * double_3) : 0.0)));
                    DataRow[] array = MaterialThicknessDetails.Select("Thickness > " + double_0.ToString(CultureInfo.InvariantCulture));
                    if (array != null && array.Count() != 0)
                    {
                        double_4 = array.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return array.First()["Offset"].ConvertToDoubleSafe();
                    }
                    array = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration_0.MaterialThicknessId);
                    if (array != null && array.Count() != 0)
                    {
                        double_4 = array.First()["CuttingSpeed"].ConvertToDoubleSafe();
                        return array.First()["Offset"].ConvertToDoubleSafe();
                    }
                    return -1.0;
                }
                DataRow[] array2 = MaterialThicknessDetails.Select("MaterialThicknessId = " + configuration_0.MaterialThicknessId);
                if (array2 != null && array2.Count() != 0)
                {
                    double_4 = array2.First()["CuttingSpeed"].ConvertToDoubleSafe();
                    return array2.First()["Offset"].ConvertToDoubleSafe();
                }
                return -1.0;
            }
            return -1.0;
        }

        public static double GetBevelCuttingSpeed(double double_0, double double_1, Configuration configuration_0)
        {
            smethod_5();
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                double num = double_1 / Math.Cos(ConversionHelper.DegressToRadians(double_0));
                DataRow[] array = MaterialThicknessDetails.Select("Thickness >= " + num.ToString(CultureInfo.InvariantCulture));
                if (array != null && array.Count() != 0)
                {
                    return array.First()["CuttingSpeed"].ConvertToDoubleSafe();
                }
                return MaterialThicknessDetails.Rows[MaterialThicknessDetails.Rows.Count - 1]["CuttingSpeed"].ConvertToDoubleSafe();
            }
            return -1.0;
        }

        private static void smethod_6(CloseShapeTool closeShapeTool_0, bool bool_3)
        {
            if (closeShapeTool_0 == null || bool_3)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.IsGenerated)
                {
                    drawingObject.ShapeParam.Bevel = null;
                }
            }
        }

        private static void smethod_7(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    closeShapeTool_0.IsTopBevelDirty = closeShapeTool_1.IsTopBevelDirty;
                    break;
                case BevelCuttingType.Bottom:
                    closeShapeTool_0.IsBottomBevelDirty = closeShapeTool_1.IsBottomBevelDirty;
                    break;
            }
            List<IDrawObject> list = new();
            IDrawObject idrawObject_ = null;
            using (List<IDrawObject>.Enumerator enumerator = closeShapeTool_1.CloseShapeParam.DrawingObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<IDrawObject, bool> func = null;
                    IDrawObject idrawObject_2 = enumerator.Current;
                    List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                    func = (IDrawObject drawObject2) => drawObject2.Id == idrawObject_2.Id;
                    IDrawObject drawObject = drawingObjects.Where(func).FirstOrDefault();
                    if (drawObject == null)
                    {
                        if (idrawObject_2.BevelObjects == null)
                        {
                            continue;
                        }
                        switch (bevelCuttingType_0)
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
                        }
                        continue;
                    }
                    idrawObject_ = drawObject;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            if (drawObject.ShapeParam.Bevel != null && closeShapeTool_0.IsTopBevelDirty)
                            {
                                drawObject.ShapeParam.Bevel.OffsetTopBevel = false;
                            }
                            drawObject.BevelObjects.TopBevelAttachedObjects = null;
                            if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
                            {
                                drawObject.BevelObjects.TopBevelAttachedObjects = new List<IDrawObject>();
                            }
                            smethod_8(drawObject, list, bevelCuttingType_0);
                            drawObject.BevelObjects.TopBevelObject = idrawObject_2.BevelObjects.TopBevelObject;
                            if (idrawObject_2.BevelObjects.TopBevelAttachedObjects != null)
                            {
                                drawObject.BevelObjects.TopBevelAttachedObjects.AddRange(idrawObject_2.BevelObjects.TopBevelAttachedObjects);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (drawObject.ShapeParam.Bevel != null && closeShapeTool_0.IsBottomBevelDirty)
                            {
                                drawObject.ShapeParam.Bevel.OffsetBottomBevel = false;
                            }
                            drawObject.BevelObjects.BottomBevelAttachedObjects = null;
                            if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
                            {
                                drawObject.BevelObjects.BottomBevelAttachedObjects = new List<IDrawObject>();
                            }
                            smethod_8(drawObject, list, bevelCuttingType_0);
                            drawObject.BevelObjects.BottomBevelObject = idrawObject_2.BevelObjects.BottomBevelObject;
                            if (idrawObject_2.BevelObjects.BottomBevelAttachedObjects != null)
                            {
                                drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange(idrawObject_2.BevelObjects.BottomBevelAttachedObjects);
                            }
                            break;
                    }
                }
            }
            smethod_8(idrawObject_, list, bevelCuttingType_0);
        }

        private static void smethod_8(IDrawObject idrawObject_0, List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && !list_0.IsNullOrEmpty())
            {
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        idrawObject_0.BevelObjects.TopBevelAttachedObjects.AddRange(list_0);
                        break;
                    case BevelCuttingType.Bottom:
                        idrawObject_0.BevelObjects.BottomBevelAttachedObjects.AddRange(list_0);
                        break;
                }
                list_0.Clear();
            }
        }

        private static CloseShapeTool smethod_9(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, bool bool_3, bool bool_5, bool bool_6)
        {
            OffsetShape offsetShape = new();
            offsetShape.OffsetBy = -1.0;
            offsetShape.OffsetInside = bool_3;
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
            ShapeHelper.BevelOffsetCloseShape(bevelCuttingType_0, ref closeShapeTool_1, offsetShape_, bool_5, bool_6);
            if (closeShapeTool_1 == null)
            {
                return null;
            }
            for (int i = 0; i < closeShapeTool_1.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_1.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    closeShapeTool_1.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
                }
            }
            return closeShapeTool_1;
        }

        private static void smethod_10(CloseShapeTool closeShapeTool_0)
        {
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    IBevel bevel = drawingObject.ShapeParam.Bevel;
                    if ((bevel.TopAngle == 0.0 || bevel.TopHeight == 0.0) && drawingObject.BevelObjects.TopBevelObject != null)
                    {
                        closeShapeTool_0.IsTopBevelDirty = true;
                        bevel.OffsetTopBevel = false;
                        drawingObject.BevelObjects.TopBevelObject = null;
                        drawingObject.BevelObjects.TopBevelAttachedObjects = null;
                    }
                    if ((bevel.BottomAngle == 0.0 || bevel.BottomHeight == 0.0) && drawingObject.BevelObjects.BottomBevelObject != null)
                    {
                        closeShapeTool_0.IsBottomBevelDirty = true;
                        bevel.OffsetBottomBevel = false;
                        drawingObject.BevelObjects.BottomBevelObject = null;
                        drawingObject.BevelObjects.BottomBevelAttachedObjects = null;
                    }
                }
            }
        }

        private static void smethod_12(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_3)
        {
            if (closeShapeTool_0 == null || !bool_3)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
                            break;
                        case BevelCuttingType.Bottom:
                            drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                            break;
                    }
                }
            }
        }

        private static void smethod_13(CloseShapeTool closeShapeTool_0)
        {
            CommonEnums.eArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool_0: true);
            if (list != null)
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
            }
            LoopHelper.DeleteLoopsAutomaticIncludingBevel(closeShapeTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool_0: true);
            if (list != null)
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
        }

        public static bool ValidateBevelOffset(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_3)
        {
            bool result = true;
            if (wpfcommonCanvas_0 == null)
            {
                return result;
            }
            CurrentCanvas = wpfcommonCanvas_0;
            double cuttingOffset = CurrentCanvas.ConfigurationSettings.CuttingOffset;
            if (!(result = smethod_14(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bevelCuttingType_0, cuttingOffset, bool_3)))
            {
                return result;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (!(result = smethod_14(closedShapeInnerObject, bevelCuttingType_0, cuttingOffset, bool_3)))
                {
                    return result;
                }
            }
            return result;
        }

        private static bool smethod_14(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, double double_0, bool bool_3)
        {
            try
            {
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null))
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                    {
                        if (idrawObject_0.BevelObjects != null)
                        {
                            if (bevelCuttingType_0 == BevelCuttingType.Top)
                            {
                                idrawObject_0.BevelObjects.TopBevelObject = null;
                                idrawObject_0.BevelObjects.TopBevelAttachedObjects = null;
                                if (idrawObject_0.ShapeParam.Bevel != null)
                                {
                                    idrawObject_0.ShapeParam.Bevel.OffsetTopBevel = true;
                                }
                            }
                            else if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                            {
                                idrawObject_0.BevelObjects.BottomBevelObject = null;
                                idrawObject_0.BevelObjects.BottomBevelAttachedObjects = null;
                                if (idrawObject_0.ShapeParam.Bevel != null)
                                {
                                    idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel = true;
                                }
                            }
                        }
                    });
                    smethod_5();
                    SetOffsetFailedProperty(closeShapeTool_0, bool_3: false);
                    bool isInsideOffset = closeShapeTool_0.IsOuterShape ? true : false;
                    CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                    CloseShapeTool closeShapeTool2 = null;
                    if (bool_0)
                    {
                        closeShapeTool2 = closeShapeTool.ReverseOffset(double_0 / 2.0, isInsideOffset, closeShapeTool) as CloseShapeTool;
                        if (closeShapeTool2 == null)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        closeShapeTool2 = closeShapeTool;
                    }
                    if (!smethod_3(bevelCuttingType_0, closeShapeTool2))
                    {
                        return true;
                    }
                    bool bool_4 = false;
                    if (bevelCuttingType_0 == BevelCuttingType.Top)
                    {
                        bool_4 = closeShapeTool_0.IsOuterShape ? true : false;
                    }
                    else if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                    {
                        bool_4 = !closeShapeTool_0.IsOuterShape;
                    }
                    bool flag = smethod_4(bevelCuttingType_0, closeShapeTool2);
                    smethod_6(closeShapeTool2, flag);
                    smethod_12(closeShapeTool2, bevelCuttingType_0, flag);
                    CloseShapeTool closeShapeTool3 = smethod_9(bevelCuttingType_0, closeShapeTool2, bool_4, flag, bool_3);
                    if (closeShapeTool3 == null)
                    {
                        return false;
                    }
                    closeShapeTool3.ForceUpdate();
                    if (bevelCuttingType_0 == BevelCuttingType.Top)
                    {
                        closeShapeTool_0.IsTopBevelDirty = true;
                    }
                    else if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                    {
                        closeShapeTool_0.IsBottomBevelDirty = true;
                    }
                    smethod_7(closeShapeTool_0, closeShapeTool3, bevelCuttingType_0);
                }
                return true;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
        }

        internal static Dictionary<CloseShapeTool, List<IDrawObject>> smethod_15(CAMShapeTool camshapeTool_0, List<string> list_0)
        {
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = new();
            using List<string>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool> func = null;
                string string_0 = enumerator.Current;
                CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                func = (IDrawObject idrawObject_0) => idrawObject_0.Id == string_0;
                IDrawObject drawObject = drawingObjects.Where(func).FirstOrDefault();
                if (drawObject == null)
                {
                    closeShapeTool = null;
                    foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        drawObject = closedShapeInnerObject.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id == string_0).FirstOrDefault();
                        if (drawObject != null)
                        {
                            closeShapeTool = closedShapeInnerObject;
                            break;
                        }
                    }
                }
                if (closeShapeTool != null)
                {
                    if (!dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary.Add(closeShapeTool, new List<IDrawObject> { drawObject });
                    }
                    else
                    {
                        dictionary[closeShapeTool]?.Add(drawObject);
                    }
                }
            }
            return dictionary;
        }

        public static void OffsetBevelCloseShape(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, double double_0, bool bool_3)
        {
            if (closeShapeTool_0 != null && BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, bevelCuttingType_0))
            {
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        smethod_16(closeShapeTool_0.TopBevelCloseShape, double_0, bool_3);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0.TopBevelCloseShape);
                        break;
                    case BevelCuttingType.Bottom:
                        smethod_16(closeShapeTool_0.BottomBevelCloseShape, double_0, bool_3);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0.BottomBevelCloseShape);
                        break;
                }
            }
        }

        private static void smethod_16(CloseShapeTool closeShapeTool_0, double double_0, bool bool_3)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
            {
                List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
                List<IDrawObject> list2 = new();
                foreach (IDrawObject item in list)
                {
                    IDrawObject drawObject = item.Offset(double_0, bool_3, closeShapeTool_0);
                    if (drawObject == null)
                    {
                        if (item.ObjectType == CommonEnums.eShape.Curve)
                        {
                            drawObject = LineTool.GetLine(new LineParameter((item as CurveTool).CurveParam.StartPoint, (item as CurveTool).CurveParam.EndPoint));
                        }
                        else if (item.ObjectType == CommonEnums.eShape.Arc)
                        {
                            drawObject = LineTool.GetLine(new LineParameter((item as ArcTool).ArcParam.StartPoint, (item as ArcTool).ArcParam.EndPoint));
                        }
                    }
                    if (drawObject != null)
                    {
                        list2.Add(drawObject);
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2);
            }
            else if (closeShapeTool_0.Offset(double_0, isInsideOffset: false, closeShapeTool_0, canResolveLoops: false) is CloseShapeTool closeShapeTool)
            {
                closeShapeTool_0 = closeShapeTool;
            }
            closeShapeTool_0.ForceUpdate();
        }

    }
}
