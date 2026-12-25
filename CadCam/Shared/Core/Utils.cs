using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class Utils
    {
        public class PerimeterDetail
        {
            public double CuttingPerimeter { get; set; }

            public double MarkingPerimeter { get; set; }

            public double OpenPerimeter { get; set; }

            public double ExtraPerimeter { get; set; }
        }

        public static void CheckInsterSectionAndSetParentQuick(List<CloseShapeTool> closeShapes, CAMShapeToolOptions? camshapeToolOptions0 = null)
        {
            closeShapes = [.. closeShapes.OrderByDescending(closeShapeTool => closeShapeTool.BoundingBox.Area())];
            closeShapes.ForEach(closeShapeTool =>
            {
                closeShapeTool.ClearParentObjects();
            });
            int count = closeShapes.Count;
            for (int num = 0; num < count; num++)
            {
                CloseShapeTool closeShape = closeShapes[num];
                _ = Parallel.For(num + 1, count, (int_0, parallelLoopState) =>
                {
                    CloseShapeTool closeShapeTool = closeShapes[int_0];
                    if (!closeShape.CurrentLocation.IntersectsWith(closeShapeTool.CurrentLocation))
                    {
                        return;
                    }
                    try
                    {
                        if (closeShape.IsIntersectWithAndSetParent(closeShapeTool, camshapeToolOptions0))
                        {
                            parallelLoopState.Stop();
                        }
                    }
                    catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                    {
                        parallelLoopState.Stop();
                    }
                });
            }
        }

        public static bool IsInsideSheet(RectangleLight rectangleLight0, RectangleLight rectangleLight1)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight1);
            return rectangleLight1.ContainsIn4Precision(ref rectangleLight0);
        }

        public static bool IsPointOutOfSheet(UnitPoint unitPoint)
        {
            RectangleF rectangleF = new(new PointF(0.0, 0.0), new SizeF(Configuration.GetConfiguration().SheetWidth, Configuration.GetConfiguration().SheetHeight));
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF.X, rectangleF.Y), new UnitPoint(rectangleF.X + rectangleF.Width, rectangleF.Y + rectangleF.Height)));
            CloseShapeTool closedShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(rectangle));
            return closedShape.IsPointInside(unitPoint);
        }

        public static double GetMinX(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            double x = unitPoints[0].X;
            for (int i = 1; i < unitPoints.Length; i++)
            {
                if (x > unitPoints[i].X)
                {
                    x = unitPoints[i].X;
                }
            }
            return x;
        }

        public static double GetMaxX(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            double x = unitPoints[0].X;
            for (int i = 1; i < unitPoints.Length; i++)
            {
                if (x < unitPoints[i].X)
                {
                    x = unitPoints[i].X;
                }
            }
            return x;
        }

        public static double GetMinY(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            double y = unitPoints[0].Y;
            for (int i = 1; i < unitPoints.Length; i++)
            {
                if (y > unitPoints[i].Y)
                {
                    y = unitPoints[i].Y;
                }
            }
            return y;
        }

        public static double GetMaxY(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            double y = unitPoints[0].Y;
            for (int i = 1; i < unitPoints.Length; i++)
            {
                if (y < unitPoints[i].Y)
                {
                    y = unitPoints[i].Y;
                }
            }
            return y;
        }

        public static string GetCurrentTimeStamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-ffff", System.Globalization.CultureInfo.CurrentCulture);
        }

        public static PerimeterDetail CalculatePerimeterRealParts(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, IReadOnlyList<CAMShapeTool>? camShapes = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            PerimeterDetail perimeterDetail_ = new();
            Smethod2(wpfcamCanvas0, camshapeTool0, ref perimeterDetail_);
            if (camShapes != null && camShapes.Count > 0)
            {
                foreach (CAMShapeTool item in camShapes)
                {
                    Smethod4(wpfcamCanvas0, item, ref perimeterDetail_);
                }
            }
            List<CAMShapeTool>? list = Smethod5(wpfcamCanvas0, camshapeTool0);
            if (list != null && list.Count > 0)
            {
                Smethod3(wpfcamCanvas0, camshapeTool0, list, ref perimeterDetail_);
            }
            return perimeterDetail_;
        }

        private static void Smethod2(CamCanvas camCanvas, CAMShapeTool camShape, ref PerimeterDetail perimeterDetail)
        {
            List<LeadPoint> source = [.. camCanvas.ToolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint)];
            List<LeadPoint> leadPoints = [.. source.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
            List<LeadPoint> source2 = [.. source.Where(leadPoint_0 => !leadPoints.Contains(leadPoint_0) && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().Id == camShape.Id)];
            CAMShapeTool? cAMShapeTool = ((camCanvas.PartsCollection.First(partInfo => partInfo is SinglePartInfo && partInfo.RequirePart().FamilyId.ToString().Equals(camShape.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
            List<CloseShapeTool> list =
            [
                (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects,
                .. cAMShapeTool.CAMShapeParam.OpenShapes,
                .. cAMShapeTool.CAMShapeParam.MarkingShapes,
            ];
            List<CloseShapeTool> closeShapes =
            [
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. camShape.CAMShapeParam.ClosedShapeInnerObjects,
                .. camShape.CAMShapeParam.OpenShapes,
                .. camShape.CAMShapeParam.MarkingShapes,
            ];
            double num = 0.0;
            double extraPerimeter = 0.0;
            double markingPerimeter = 0.0;
            double openPerimeter = 0.0;
            using (List<CloseShapeTool>.Enumerator enumerator = list.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CloseShapeTool closeShape = enumerator.Current;
                    func = leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().FamilyId.Equals(closeShape.FamilyId, StringComparison.Ordinal);
                    List<LeadPoint> otherLeadPoints = [.. source2.Where(func)];
                    if (otherLeadPoints.Count == 0)
                    {
                        continue;
                    }
                    if (otherLeadPoints.First() is OpenShapeLeadPoint)
                    {
                        openPerimeter += otherLeadPoints.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                        continue;
                    }
                    if (otherLeadPoints.First() is MarkingShapeLeadPoint)
                    {
                        markingPerimeter += otherLeadPoints.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                        continue;
                    }
                    IEnumerable<string> source3 = otherLeadPoints.Select(leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().Id).Distinct();
                    double num5 = CalculatePerimeter(closeShape) * source3.Count();
                    num += num5;
                    IEnumerable<IDrawObject> ienumerable_ = otherLeadPoints.Where(leadPoint_0 => !leadPoint_0.DrawObjects.IsNullOrEmpty()).SelectMany(leadPoint_0 => leadPoint_0.DrawObjects);
                    extraPerimeter += CalculateExtraPerimeter(ienumerable_);
                }
            }
            if (leadPoints != null && leadPoints.Count > 0)
            {
                IEnumerable<CAMShapeTool> camShapes = camCanvas.GetCamShapes();
                foreach (LeadPoint item in leadPoints)
                {
                    if (item is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint || (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails != null && !autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any(keyValuePair_0 => keyValuePair_0.Key == camShape.Id)))
                    {
                        continue;
                    }
                    int commoncutGroupId = autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId;
                    List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool2 => cAMShapeTool2.CommoncutGroupId == commoncutGroupId)];
                    if (otherCamShapes == null || otherCamShapes.Count == 0)
                    {
                        continue;
                    }
                    foreach (CAMShapeTool otherCamShape in otherCamShapes)
                    {
                        string? text = (camShape.Data == null) ? string.Empty : (camShape.Data as string);
                        string? value = (otherCamShape.Data == null) ? string.Empty : (otherCamShape.Data as string);
                        if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value) && text.Equals(value, StringComparison.OrdinalIgnoreCase))
                        {
                            CloseShapeTool closedShapeOuterLayer = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                            CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                            if (closedShapeOuterLayer2 != null)
                            {
                                double perimeter = CalculatePerimeter(closedShapeOuterLayer2);
                                num += perimeter;
                                List<IDrawObject> drawObjects = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
                                extraPerimeter += CalculateExtraPerimeter(drawObjects);
                            }
                        }
                    }
                }
            }
            perimeterDetail.CuttingPerimeter = num;
            perimeterDetail.ExtraPerimeter = extraPerimeter;
            perimeterDetail.MarkingPerimeter = markingPerimeter;
            perimeterDetail.OpenPerimeter = openPerimeter;
        }

        public static double CalculateExtraPerimeter(IEnumerable<IDrawObject>? ienumerable0)
        {
            if (ienumerable0 == null)
            {
                return 0.0;
            }
            IReadOnlyList<IDrawObject> shapes = ienumerable0 as IReadOnlyList<IDrawObject> ?? [.. ienumerable0];
            double perimeter = 0.0;
            for (int i = 0; i < shapes.Count; i++)
            {
                IDrawObject otherDrawObject = shapes[i];
                switch (otherDrawObject.OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Loop:
                        {
                            List<IDrawObject> list = [];
                            for (int j = i; j < shapes.Count; j++)
                            {
                                IDrawObject drawObject = shapes[j];
                                if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                                {
                                    break;
                                }
                                list.Add(drawObject);
                                i = j;
                            }
                            if (list.Count == 5)
                            {
                                _ = list.Remove(list.Last());
                                _ = list.Remove(list.First());
                            }
                            list.ForEach(drawObject2 =>
                            {
                                perimeter += CalculatePerimeter(otherDrawObject);
                            });
                            break;
                        }
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                        perimeter -= CalculatePerimeter(otherDrawObject);
                        break;
                    case CommonEnums.EOperationMode.Cutting:
                    case CommonEnums.EOperationMode.Marking:
                    case CommonEnums.EOperationMode.OpenShape:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    default:
                        break;
                }
            }
            return perimeter;
        }

        private static void Smethod3(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool>? camShapes, ref PerimeterDetail perimeterDetail)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> source = [.. camCanvas.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is ConnectedPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool otherCamShape = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
                func = cAMShapeTool2 => cAMShapeTool2.Id == otherCamShape.Id;
                List<CAMShapeTool> list = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator otherEnumerator = list.GetEnumerator();
                while (otherEnumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool thirdCamShape = otherEnumerator.Current;
                    ToolPath toolPath = camCanvas.ToolPath;
                    func2 = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == thirdCamShape.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == thirdCamShape.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    List<CAMShapeTool> otherCamShapes = [];
                    foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.ParentParts)
                    {
                        if (parentPart.Key is SinglePartInfo)
                        {
                            otherCamShapes.Add((CAMShapeTool)parentPart.Key.RequirePart());
                        }
                    }
                    List<CAMShapeTool> thirdCamShapes = [];
                    using (List<CAMShapeTool>.Enumerator thirdEnumerator = otherCamShapes.GetEnumerator())
                    {
                        while (thirdEnumerator.MoveNext())
                        {
                            Predicate<CAMShapeTool>? predicate = null;
                            CAMShapeTool fourthCamShape = thirdEnumerator.Current;
                            predicate = cAMShapeTool2 => cAMShapeTool2.Id == fourthCamShape.Id;
                            if (!thirdCamShapes.Exists(predicate) && fourthCamShape.Id == camShape.Id)
                            {
                                thirdCamShapes.Add(fourthCamShape);
                            }
                        }
                    }
                    foreach (CAMShapeTool camshapeTool_4 in thirdCamShapes)
                    {
                        ToolPath toolPath2 = camCanvas.ToolPath;
                        List<LeadPoint> source2 = [.. toolPath2.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == thirdCamShape.UniqueID)];
                        CAMShapeTool? cAMShapeTool = ((camCanvas.PartsCollection.First(ipartInfo_0 => ipartInfo_0 is SinglePartInfo && ipartInfo_0.RequirePart().FamilyId.ToString().Equals(camShape.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
                        List<CloseShapeTool> closeShapes =
                        [
                            (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects,
                            .. cAMShapeTool.CAMShapeParam.OpenShapes,
                            .. cAMShapeTool.CAMShapeParam.MarkingShapes,
                        ];
                        List<CloseShapeTool> otherCloseShapes =
                        [
                            camshapeTool_4.CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. camshapeTool_4.CAMShapeParam.ClosedShapeInnerObjects,
                            .. camshapeTool_4.CAMShapeParam.OpenShapes,
                            .. camshapeTool_4.CAMShapeParam.MarkingShapes,
                        ];
                        double num = 0.0;
                        double extraPerimeter = 0.0;
                        double num3 = 0.0;
                        double num4 = 0.0;
                        using (List<CloseShapeTool>.Enumerator fourthEnumerator = closeShapes.GetEnumerator())
                        {
                            while (fourthEnumerator.MoveNext())
                            {
                                Func<LeadPoint, bool>? func3 = null;
                                CloseShapeTool drawObject = fourthEnumerator.Current;
                                func3 = leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().FamilyId.Equals(drawObject.FamilyId, StringComparison.Ordinal);
                                List<LeadPoint> leadPoints = [.. source2.Where(func3)];
                                if (leadPoints.Count == 0)
                                {
                                    continue;
                                }
                                if (leadPoints.First() is MarkingShapeLeadPoint)
                                {
                                    num3 += leadPoints.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                                    continue;
                                }
                                if (leadPoints.First() is OpenShapeLeadPoint)
                                {
                                    num4 += leadPoints.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                                    continue;
                                }
                                IEnumerable<string> source3 = leadPoints.Select(leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().Id).Distinct();
                                double num5 = CalculatePerimeter(drawObject) * source3.Count();
                                num += num5;
                                CloseShapeTool? closeShapeTool = otherCloseShapes.Find(closeShape => closeShape.FamilyId.Equals(drawObject.FamilyId, StringComparison.Ordinal));
                                extraPerimeter += CalculateExtraPerimeter((closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects);
                            }
                        }
                        KeyValuePair<IPartInfo, int> keyValuePair = partInfo.ParentParts.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Part == camshapeTool_4);
                        if (keyValuePair.Key != null)
                        {
                            int value = keyValuePair.Value;
                            num += CalculatePerimeter(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) * value;
                            IEnumerable<IDrawObject> ienumerable_ = otherCamShapes.Where(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_4.Id).SelectMany(cAMShapeTool2 => cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                            extraPerimeter += CalculateExtraPerimeter(ienumerable_);
                            perimeterDetail.CuttingPerimeter += num;
                            perimeterDetail.ExtraPerimeter += extraPerimeter;
                            perimeterDetail.MarkingPerimeter += num3;
                            perimeterDetail.OpenPerimeter += num4;
                        }
                    }
                }
            }
        }

        public static PerimeterDetail GetCamShapePerimeter(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            PerimeterDetail perimeterDetail = new()
            {
                MarkingPerimeter = camshapeTool0.CAMShapeParam.MarkingShapes.Sum(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0))),
                OpenPerimeter = camshapeTool0.CAMShapeParam.OpenShapes.Sum(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0))),
                CuttingPerimeter = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Sum(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)))
            };
            perimeterDetail.CuttingPerimeter += camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Sum(CalculatePerimeter);
            return perimeterDetail;
        }

        private static void Smethod4(CamCanvas camCanvas, CAMShapeTool camShape, ref PerimeterDetail perimeterDetail)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            List<LeadPoint> list = [.. toolPath.Where(leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID)];
            foreach (LeadPoint otherLeadPoint in list)
            {
                if (otherLeadPoint is OuterCloseShapeLeadPoint && camShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId)
                {
                    double double_0 = 0.0;
                    otherLeadPoint.DrawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop).ToList().ForEach(idrawObject_0 =>
                    {
                        double_0 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail.CuttingPerimeter += double_0;
                }
                if (otherLeadPoint is InnerCloseShapeLeadPoint)
                {
                    CloseShapeTool? closeShapeTool = camShape.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId);
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    perimeterDetail.CuttingPerimeter += CalculatePerimeter(closeShapeTool);
                }
                if (otherLeadPoint is MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                {
                    CloseShapeTool? drawObject = camShape.CAMShapeParam.MarkingShapes.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId);
                    if (drawObject == null)
                    {
                        continue;
                    }
                    perimeterDetail.MarkingPerimeter += CalculatePerimeter(drawObject);
                }
                if (otherLeadPoint is OpenShapeLeadPoint)
                {
                    CloseShapeTool? otherDrawObject = camShape.CAMShapeParam.OpenShapes.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId);
                    if (otherDrawObject == null)
                    {
                        continue;
                    }
                    perimeterDetail.OpenPerimeter += CalculatePerimeter(otherDrawObject);
                }
                if (otherLeadPoint is MicroJointCloseShapeLeadPoint)
                {
                    List<IDrawObject> drawObjects = [];
                    if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId)
                    {
                        drawObjects.AddRange(otherLeadPoint.DrawObjects);
                    }
                    if (drawObjects == null || drawObjects.Count == 0)
                    {
                        foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (closedShapeInnerObject.FamilyId == otherLeadPoint.RequireOriginalDrawObject().FamilyId)
                            {
                                (drawObjects ?? throw new UnreachableException("list2 has no value.")).AddRange(otherLeadPoint.DrawObjects);
                                break;
                            }
                        }
                    }
                    if (drawObjects == null || drawObjects.Count == 0)
                    {
                        continue;
                    }
                    double double_1 = 0.0;
                    drawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop).ToList().ForEach(idrawObject_0 =>
                    {
                        double_1 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail.CuttingPerimeter += double_1;
                }
                if (otherLeadPoint is AutoOrderedCommonCutLeadPoint)
                {
                    double double_2 = 0.0;
                    otherLeadPoint.DrawObjects.ForEach(idrawObject_0 =>
                    {
                        double_2 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail.CuttingPerimeter += double_2;
                }
                if (otherLeadPoint is ManualCommonCutLeadPoint)
                {
                    double double_3 = 0.0;
                    otherLeadPoint.DrawObjects.ForEach(idrawObject_0 =>
                    {
                        double_3 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail.CuttingPerimeter += double_3;
                }
            }
        }

        private static List<CAMShapeTool>? Smethod5(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            List<IPartInfo> list = [.. camCanvas.PartsCollection.Where(partInfo => partInfo is ConnectedPartInfo)];
            if (list != null && list.Count != 0)
            {
                List<CAMShapeTool> camShapes = [];
                {
                    foreach (IPartInfo item in list)
                    {
                        foreach (IPartInfo otherPartInfo in item.RequireParentParts().Keys.ToList())
                        {
                            if (otherPartInfo is SinglePartInfo singlePartInfo && singlePartInfo.RequirePart().Id == camShape.Id)
                            {
                                camShapes.Add((CAMShapeTool)item.RequirePart());
                            }
                        }
                    }
                    return camShapes;
                }
            }
            return null;
        }

        public static int CalculateQuantity(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, List<CAMShapeTool>? camShapes = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            int int_ = 0;
            Smethod6(wpfcamCanvas0, camshapeTool0, ref int_);
            Smethod7(wpfcamCanvas0, camShapes, ref int_);
            List<CAMShapeTool>? otherCamShapes = Smethod5(wpfcamCanvas0, camshapeTool0);
            Smethod8(wpfcamCanvas0, camshapeTool0, otherCamShapes, ref int_);
            return int_;
        }

        private static void Smethod6(CamCanvas camCanvas, CAMShapeTool camShape, ref int int_0)
        {
            List<CAMShapeTool> list = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                       where cAMShapeTool.Id == camShape.Id
                                       select cAMShapeTool];
            IEnumerable<LeadPoint> source = camCanvas.ToolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint);
            List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = [.. source.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<LeadPoint> source2 = [.. source.Where(leadPoint_0 => !autoOrderedCommonCutCloseShapeLeadPoints.Contains(leadPoint_0))];
            using List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool otherCamShape = enumerator.Current;
                func = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == otherCamShape.UniqueID;
                bool flag;
                if (flag = source2.Any(func))
                {
                    int_0++;
                }
                if (!flag && (flag = autoOrderedCommonCutCloseShapeLeadPoints.Any(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null && autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(otherCamShape.UniqueID))))
                {
                    int_0++;
                }
            }
        }

        private static void Smethod7(CamCanvas camCanvas, List<CAMShapeTool>? camShapes, ref int int_0)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> source = [.. camCanvas.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camShape = enumerator.Current;
                ToolPath toolPath = camCanvas.ToolPath;
                func = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID;
                if (toolPath.Any(func))
                {
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == camShape.Id);
                    if (partInfo != null && partInfo.ParentParts != null && partInfo.ParentParts.Count > 0)
                    {
                        int_0 += partInfo.ParentParts.FirstOrDefault().Value;
                    }
                }
            }
        }

        private static void Smethod8(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool>? camShapes, ref int int_0)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> source = [.. camCanvas.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool otherCamShape = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
                func = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                List<CAMShapeTool> list = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator otherEnumerator = list.GetEnumerator();
                while (otherEnumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool thirdCamShape = otherEnumerator.Current;
                    ToolPath toolPath = camCanvas.ToolPath;
                    func2 = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == thirdCamShape.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == thirdCamShape.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    foreach (IPartInfo item in partInfo.ParentParts.Keys.ToList())
                    {
                        if (item.RequirePart().Id == camShape.Id)
                        {
                            int_0 += partInfo.ParentParts[item];
                        }
                    }
                }
            }
        }

        public static double CalculatePerimeter(IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return 0.0;
            }
            double num = 0.0;
            switch (drawObject)
            {
                default:
                    {
                        UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                        for (int i = 1; i < polylinePoints.Length; i++)
                        {
                            num += PointHelper.Distance(polylinePoints[i - 1], polylinePoints[i]);
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        num = Math.Abs(curveTool.CurveParam.SweepAngle) / 360.0 * 2.0 * Math.PI * curveTool.CurveParam.Radius;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    num = PointHelper.Distance(drawObject.ShapeParam.Points[0], drawObject.ShapeParam.Points[1]);
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    num = Math.PI * 2.0 * circle.CircleParam.Radius;
                    break;
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    num = ArcHelper.GetArcLenght(arc.ArcParam);
                    break;
            }
            if (double.IsNaN(num))
            {
                num = 0.0;
            }
            return num;
        }

        public static double CalculatePerimeter(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EOperationMode eOperationMode0)
        {
            double perimeter = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.OperationMode.Mode != eOperationMode0)
                    {
                        continue;
                    }
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<IDrawObject> list = [];
                        for (int j = i; j < drawObjects.Count && drawObjects[j].OperationMode.Mode == CommonEnums.EOperationMode.Loop; j++)
                        {
                            list.Add(drawObjects[j]);
                            i = j;
                        }
                        if (list.Count == 5)
                        {
                            _ = list.Remove(list.Last());
                            _ = list.Remove(list.First());
                        }
                        list.ForEach(idrawObject_0 =>
                        {
                            perimeter += CalculatePerimeter(idrawObject_0);
                        });
                    }
                    else
                    {
                        perimeter += CalculatePerimeter(drawObject);
                    }
                }
                return perimeter;
            }
            return perimeter;
        }

        public static double CalculateNotCutEdgesPerimeter(IReadOnlyList<IDrawObject> drawObjects)
        {
            double num = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        num += CalculatePerimeter(drawObject);
                    }
                }
                return num;
            }
            return num;
        }

        public static double CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0, CommonEnums.EOperationMode eOperationMode0, IReadOnlyList<IDrawObject> drawObjects)
        {
            double num = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == cutEdgeNotCutEdgeMode0 && drawObject.OperationMode.Mode == eOperationMode0)
                    {
                        num += CalculatePerimeter(drawObject);
                    }
                }
                return num;
            }
            return num;
        }

        [return: NotNullIfNotNull(nameof(empty))]
        public static string? WrapLargeWord(string? empty, int wrapLength)
        {
            if (string.IsNullOrEmpty(empty))
            {
                return empty;
            }
            StringBuilder stringBuilder = new();
            if (wrapLength < 1)
            {
                return empty;
            }
            int i = 0;
            while (i < empty.Length)
            {
                int num = empty.IndexOf(Environment.NewLine, i, StringComparison.Ordinal);
                int num2 = (num != -1) ? (num + Environment.NewLine.Length) : (num = empty.Length);
                if (num > i)
                {
                    do
                    {
                        int num3 = num - i;
                        if (num3 > wrapLength)
                        {
                            num3 = Smethod9(empty, i, wrapLength);
                        }
                        _ = stringBuilder.Append(empty, i, num3);
                        _ = stringBuilder.Append(Environment.NewLine);
                        for (i += num3; i < num && char.IsWhiteSpace(empty[i]); i++)
                        {
                        }
                    }
                    while (num > i);
                }
                else
                {
                    _ = stringBuilder.Append(Environment.NewLine);
                }
                i = num2;
            }
            return stringBuilder.ToString();
        }

        private static int Smethod9(string empty, int int_0, int wrapLength)
        {
            int num = wrapLength;
            while (num >= 0 && !char.IsWhiteSpace(empty[int_0 + num]))
            {
                num--;
            }
            if (num < 0)
            {
                return wrapLength;
            }
            while (num >= 0 && char.IsWhiteSpace(empty[int_0 + num]))
            {
                num--;
            }
            return num + 1;
        }

        public static bool IsStringASCII([NotNullWhen(true)] string? string0)
        {
            if (string.IsNullOrEmpty(string0))
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < string0.Length)
                {
                    if (string0[num] > '\u007f')
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        public static void DeleteFiles(IEnumerable<string> paths)
        {
            ArgumentNullException.ThrowIfNull(paths);
            foreach (string path in paths)
            {
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }
                try
                {
                    File.Delete(path);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException
                    or NotSupportedException or System.Security.SecurityException)
                {
                    ExceptionHelper.LogError(exception);
                }
            }
        }

    }
}
