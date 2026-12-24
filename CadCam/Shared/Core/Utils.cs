using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class Utils
    {
        public class PerimeterDetail
        {
            [field: CompilerGenerated]
            public double CuttingPerimeter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double MarkingPerimeter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double OpenPerimeter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double ExtraPerimeter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public static void CheckInsterSectionAndSetParentQuick(List<CloseShapeTool> list0, CAMShapeToolOptions? camshapeToolOptions0 = null)
        {
            list0 = [.. list0.OrderByDescending(closeShapeTool => closeShapeTool.BoundingBox.Area())];
            list0.ForEach(closeShapeTool =>
            {
                closeShapeTool.ClearParentObjects();
            });
            int count = list0.Count;
            for (int num = 0; num < count; num++)
            {
                CloseShapeTool closeShapeTool_0 = list0[num];
                _ = Parallel.For(num + 1, count, (int_0, parallelLoopState_0) =>
                {
                    CloseShapeTool closeShapeTool = list0[int_0];
                    if (!closeShapeTool_0.CurrentLocation.IntersectsWith(closeShapeTool.CurrentLocation))
                    {
                        return;
                    }
                    try
                    {
                        if (closeShapeTool_0.IsIntersectWithAndSetParent(closeShapeTool, camshapeToolOptions0))
                        {
                            parallelLoopState_0.Stop();
                        }
                    }
                    catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                    {
                        parallelLoopState_0.Stop();
                    }
                });
            }
        }

        public static bool IsInsideSheet(RectangleLight rectangleLight0, RectangleLight rectangleLight1)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight1);
            return rectangleLight1.ContainsIn4Precision(ref rectangleLight0);
        }

        public static bool IsPointOutOfSheet(UnitPoint unitPoint0)
        {
            RectangleF rectangleF = new(new PointF(0.0, 0.0), new SizeF(Configuration.GetConfiguration().SheetWidth, Configuration.GetConfiguration().SheetHeight));
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF.X, rectangleF.Y), new UnitPoint(rectangleF.X + rectangleF.Width, rectangleF.Y + rectangleF.Height)));
            CloseShapeTool closedShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(rectangle));
            return closedShape.IsPointInside(unitPoint0);
        }

        public static double GetMinX(UnitPoint[] unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(unitPoint0);
            double x = unitPoint0[0].X;
            for (int i = 1; i < unitPoint0.Length; i++)
            {
                if (x > unitPoint0[i].X)
                {
                    x = unitPoint0[i].X;
                }
            }
            return x;
        }

        public static double GetMaxX(UnitPoint[] unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(unitPoint0);
            double x = unitPoint0[0].X;
            for (int i = 1; i < unitPoint0.Length; i++)
            {
                if (x < unitPoint0[i].X)
                {
                    x = unitPoint0[i].X;
                }
            }
            return x;
        }

        public static double GetMinY(UnitPoint[] unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(unitPoint0);
            double y = unitPoint0[0].Y;
            for (int i = 1; i < unitPoint0.Length; i++)
            {
                if (y > unitPoint0[i].Y)
                {
                    y = unitPoint0[i].Y;
                }
            }
            return y;
        }

        public static double GetMaxY(UnitPoint[] unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(unitPoint0);
            double y = unitPoint0[0].Y;
            for (int i = 1; i < unitPoint0.Length; i++)
            {
                if (y < unitPoint0[i].Y)
                {
                    y = unitPoint0[i].Y;
                }
            }
            return y;
        }

        public static string GetCurrentTimeStamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-ffff", System.Globalization.CultureInfo.CurrentCulture);
        }

        public static PerimeterDetail CalculatePerimeterRealParts(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, IReadOnlyList<CAMShapeTool>? list0 = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            PerimeterDetail perimeterDetail_ = new();
            Smethod2(wpfcamCanvas0, camshapeTool0, ref perimeterDetail_);
            if (list0 != null && list0.Count > 0)
            {
                foreach (CAMShapeTool item in list0)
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

        private static void Smethod2(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref PerimeterDetail perimeterDetail_0)
        {
            List<LeadPoint> source = [.. wpfcamCanvas_0.ToolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint)];
            List<LeadPoint> list_0 = [.. source.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
            List<LeadPoint> source2 = [.. source.Where(leadPoint_0 => !list_0.Contains(leadPoint_0) && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().Id == camshapeTool_0.Id)];
            CAMShapeTool? cAMShapeTool = ((wpfcamCanvas_0.PartsCollection.First(ipartInfo_0 => ipartInfo_0 is SinglePartInfo && ipartInfo_0.RequirePart().FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
            List<CloseShapeTool> list =
            [
                (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects,
                .. cAMShapeTool.CAMShapeParam.OpenShapes,
                .. cAMShapeTool.CAMShapeParam.MarkingShapes,
            ];
            List<CloseShapeTool> list2 =
            [
                camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects,
                .. camshapeTool_0.CAMShapeParam.OpenShapes,
                .. camshapeTool_0.CAMShapeParam.MarkingShapes,
            ];
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            using (List<CloseShapeTool>.Enumerator enumerator = list.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CloseShapeTool closeShapeTool_0 = enumerator.Current;
                    func = leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.Ordinal);
                    List<LeadPoint> list3 = [.. source2.Where(func)];
                    if (list3.Count == 0)
                    {
                        continue;
                    }
                    if (list3.First() is OpenShapeLeadPoint)
                    {
                        num4 += list3.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                        continue;
                    }
                    if (list3.First() is MarkingShapeLeadPoint)
                    {
                        num3 += list3.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                        continue;
                    }
                    IEnumerable<string> source3 = list3.Select(leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().Id).Distinct();
                    double num5 = CalculatePerimeter(closeShapeTool_0) * source3.Count();
                    num += num5;
                    IEnumerable<IDrawObject> ienumerable_ = list3.Where(leadPoint_0 => !leadPoint_0.DrawObjects.IsNullOrEmpty()).SelectMany(leadPoint_0 => leadPoint_0.DrawObjects);
                    num2 += CalculateExtraPerimeter(ienumerable_);
                }
            }
            if (list_0 != null && list_0.Count > 0)
            {
                IEnumerable<CAMShapeTool> camShapes = wpfcamCanvas_0.GetCamShapes();
                foreach (LeadPoint item in list_0)
                {
                    if (item is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint || (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails != null && !autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any(keyValuePair_0 => keyValuePair_0.Key == camshapeTool_0.Id)))
                    {
                        continue;
                    }
                    int int_0 = autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId;
                    List<CAMShapeTool> list4 = [.. camShapes.Where(cAMShapeTool2 => cAMShapeTool2.CommoncutGroupId == int_0)];
                    if (list4 == null || list4.Count == 0)
                    {
                        continue;
                    }
                    foreach (CAMShapeTool item2 in list4)
                    {
                        string? text = (camshapeTool_0.Data == null) ? string.Empty : (camshapeTool_0.Data as string);
                        string? value = (item2.Data == null) ? string.Empty : (item2.Data as string);
                        if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value) && text.Equals(value, StringComparison.OrdinalIgnoreCase))
                        {
                            CloseShapeTool closedShapeOuterLayer = item2.CAMShapeParam.RequireClosedShapeOuterLayer();
                            CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                            if (closedShapeOuterLayer2 != null)
                            {
                                double num6 = CalculatePerimeter(closedShapeOuterLayer2);
                                num += num6;
                                List<IDrawObject> ienumerable_2 = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
                                num2 += CalculateExtraPerimeter(ienumerable_2);
                            }
                        }
                    }
                }
            }
            perimeterDetail_0.CuttingPerimeter = num;
            perimeterDetail_0.ExtraPerimeter = num2;
            perimeterDetail_0.MarkingPerimeter = num3;
            perimeterDetail_0.OpenPerimeter = num4;
        }

        public static double CalculateExtraPerimeter(IEnumerable<IDrawObject>? ienumerable0)
        {
            if (ienumerable0 == null)
            {
                return 0.0;
            }
            IReadOnlyList<IDrawObject> shapes = ienumerable0 as IReadOnlyList<IDrawObject> ?? [.. ienumerable0];
            double double_0 = 0.0;
            for (int i = 0; i < shapes.Count; i++)
            {
                IDrawObject idrawObject_0 = shapes[i];
                switch (idrawObject_0.OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Loop:
                        {
                            List<IDrawObject> list = [];
                            for (int j = i; j < shapes.Count; j++)
                            {
                                IDrawObject drawObject = shapes[j];
                                if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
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
                                double_0 += CalculatePerimeter(idrawObject_0);
                            });
                            break;
                        }
                    case CommonEnums.eOperationMode.MicroJoint:
                    case CommonEnums.eOperationMode.CommoncutIgnore:
                        double_0 -= CalculatePerimeter(idrawObject_0);
                        break;
                    case CommonEnums.eOperationMode.Cutting:
                    case CommonEnums.eOperationMode.Marking:
                    case CommonEnums.eOperationMode.OpenShape:
                    case CommonEnums.eOperationMode.CommonCutConsider:
                    default:
                        break;
                }
            }
            return double_0;
        }

        private static void Smethod3(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool>? list_0, ref PerimeterDetail perimeterDetail_0)
        {
            if (list_0 == null)
            {
                return;
            }
            List<IPartInfo> source = [.. wpfcamCanvas_0.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is ConnectedPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool camshapeTool_1 = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
                func = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_1.Id;
                List<CAMShapeTool> list = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator();
                while (enumerator2.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool camshapeTool_2 = enumerator2.Current;
                    ToolPath toolPath = wpfcamCanvas_0.ToolPath;
                    func2 = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_2.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == camshapeTool_2.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list2 = [];
                    foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.ParentParts)
                    {
                        if (parentPart.Key is SinglePartInfo)
                        {
                            list2.Add((CAMShapeTool)parentPart.Key.RequirePart());
                        }
                    }
                    List<CAMShapeTool> list3 = [];
                    using (List<CAMShapeTool>.Enumerator enumerator4 = list2.GetEnumerator())
                    {
                        while (enumerator4.MoveNext())
                        {
                            Predicate<CAMShapeTool>? predicate = null;
                            CAMShapeTool camshapeTool_3 = enumerator4.Current;
                            predicate = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_3.Id;
                            if (!list3.Exists(predicate) && camshapeTool_3.Id == camshapeTool_0.Id)
                            {
                                list3.Add(camshapeTool_3);
                            }
                        }
                    }
                    foreach (CAMShapeTool camshapeTool_4 in list3)
                    {
                        ToolPath toolPath2 = wpfcamCanvas_0.ToolPath;
                        List<LeadPoint> source2 = [.. toolPath2.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_2.UniqueID)];
                        CAMShapeTool? cAMShapeTool = ((wpfcamCanvas_0.PartsCollection.First(ipartInfo_0 => ipartInfo_0 is SinglePartInfo && ipartInfo_0.RequirePart().FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
                        List<CloseShapeTool> list4 =
                        [
                            (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects,
                            .. cAMShapeTool.CAMShapeParam.OpenShapes,
                            .. cAMShapeTool.CAMShapeParam.MarkingShapes,
                        ];
                        List<CloseShapeTool> list5 =
                        [
                            camshapeTool_4.CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. camshapeTool_4.CAMShapeParam.ClosedShapeInnerObjects,
                            .. camshapeTool_4.CAMShapeParam.OpenShapes,
                            .. camshapeTool_4.CAMShapeParam.MarkingShapes,
                        ];
                        double num = 0.0;
                        double num2 = 0.0;
                        double num3 = 0.0;
                        double num4 = 0.0;
                        using (List<CloseShapeTool>.Enumerator enumerator6 = list4.GetEnumerator())
                        {
                            while (enumerator6.MoveNext())
                            {
                                Func<LeadPoint, bool>? func3 = null;
                                CloseShapeTool closeShapeTool_0 = enumerator6.Current;
                                func3 = leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.Ordinal);
                                List<LeadPoint> list6 = [.. source2.Where(func3)];
                                if (list6.Count == 0)
                                {
                                    continue;
                                }
                                if (list6.First() is MarkingShapeLeadPoint)
                                {
                                    num3 += list6.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                                    continue;
                                }
                                if (list6.First() is OpenShapeLeadPoint)
                                {
                                    num4 += list6.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Sum(idrawObject_0 => CalculatePerimeter(idrawObject_0)));
                                    continue;
                                }
                                IEnumerable<string> source3 = list6.Select(leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().Id).Distinct();
                                double num5 = CalculatePerimeter(closeShapeTool_0) * source3.Count();
                                num += num5;
                                CloseShapeTool? closeShapeTool = list5.Find(closeShapeTool2 => closeShapeTool2.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.Ordinal));
                                num2 += CalculateExtraPerimeter((closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects);
                            }
                        }
                        KeyValuePair<IPartInfo, int> keyValuePair = partInfo.ParentParts.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Part == camshapeTool_4);
                        if (keyValuePair.Key != null)
                        {
                            int value = keyValuePair.Value;
                            num += CalculatePerimeter(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) * value;
                            IEnumerable<IDrawObject> ienumerable_ = list2.Where(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_4.Id).SelectMany(cAMShapeTool2 => cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                            num2 += CalculateExtraPerimeter(ienumerable_);
                            perimeterDetail_0.CuttingPerimeter += num;
                            perimeterDetail_0.ExtraPerimeter += num2;
                            perimeterDetail_0.MarkingPerimeter += num3;
                            perimeterDetail_0.OpenPerimeter += num4;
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

        private static void Smethod4(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref PerimeterDetail perimeterDetail_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<LeadPoint> list = [.. toolPath.Where(leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camshapeTool_0.UniqueID)];
            foreach (LeadPoint leadPoint_0 in list)
            {
                if (leadPoint_0 is OuterCloseShapeLeadPoint && camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId)
                {
                    double double_0 = 0.0;
                    leadPoint_0.DrawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.eOperationMode.Cutting or CommonEnums.eOperationMode.Loop).ToList().ForEach(idrawObject_0 =>
                    {
                        double_0 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail_0.CuttingPerimeter += double_0;
                }
                if (leadPoint_0 is InnerCloseShapeLeadPoint)
                {
                    CloseShapeTool? closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId);
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    perimeterDetail_0.CuttingPerimeter += CalculatePerimeter(closeShapeTool);
                }
                if (leadPoint_0 is MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                {
                    CloseShapeTool? closeShapeTool2 = camshapeTool_0.CAMShapeParam.MarkingShapes.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId);
                    if (closeShapeTool2 == null)
                    {
                        continue;
                    }
                    perimeterDetail_0.MarkingPerimeter += CalculatePerimeter(closeShapeTool2);
                }
                if (leadPoint_0 is OpenShapeLeadPoint)
                {
                    CloseShapeTool? closeShapeTool3 = camshapeTool_0.CAMShapeParam.OpenShapes.FirstOrDefault(closeShapeTool_0 => closeShapeTool_0.FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId);
                    if (closeShapeTool3 == null)
                    {
                        continue;
                    }
                    perimeterDetail_0.OpenPerimeter += CalculatePerimeter(closeShapeTool3);
                }
                if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
                {
                    List<IDrawObject> list2 = [];
                    if (camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId)
                    {
                        list2.AddRange(leadPoint_0.DrawObjects);
                    }
                    if (list2 == null || list2.Count == 0)
                    {
                        foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (closedShapeInnerObject.FamilyId == leadPoint_0.RequireOriginalDrawObject().FamilyId)
                            {
                                (list2 ?? throw new UnreachableException("list2 has no value.")).AddRange(leadPoint_0.DrawObjects);
                                break;
                            }
                        }
                    }
                    if (list2 == null || list2.Count == 0)
                    {
                        continue;
                    }
                    double double_1 = 0.0;
                    list2.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.eOperationMode.Cutting or CommonEnums.eOperationMode.Loop).ToList().ForEach(idrawObject_0 =>
                    {
                        double_1 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail_0.CuttingPerimeter += double_1;
                }
                if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
                {
                    double double_2 = 0.0;
                    leadPoint_0.DrawObjects.ForEach(idrawObject_0 =>
                    {
                        double_2 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail_0.CuttingPerimeter += double_2;
                }
                if (leadPoint_0 is ManualCommonCutLeadPoint)
                {
                    double double_3 = 0.0;
                    leadPoint_0.DrawObjects.ForEach(idrawObject_0 =>
                    {
                        double_3 += CalculatePerimeter(idrawObject_0);
                    });
                    perimeterDetail_0.CuttingPerimeter += double_3;
                }
            }
        }

        private static List<CAMShapeTool>? Smethod5(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            List<IPartInfo> list = [.. wpfcamCanvas_0.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is ConnectedPartInfo)];
            if (list != null && list.Count != 0)
            {
                List<CAMShapeTool> list2 = [];
                {
                    foreach (IPartInfo item in list)
                    {
                        foreach (IPartInfo item2 in item.RequireParentParts().Keys.ToList())
                        {
                            if (item2 is SinglePartInfo singlePartInfo && singlePartInfo.RequirePart().Id == camshapeTool_0.Id)
                            {
                                list2.Add((CAMShapeTool)item.RequirePart());
                            }
                        }
                    }
                    return list2;
                }
            }
            return null;
        }

        public static int CalculateQuantity(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, List<CAMShapeTool>? list0 = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            int int_ = 0;
            Smethod6(wpfcamCanvas0, camshapeTool0, ref int_);
            Smethod7(wpfcamCanvas0, list0, ref int_);
            List<CAMShapeTool>? list_1 = Smethod5(wpfcamCanvas0, camshapeTool0);
            Smethod8(wpfcamCanvas0, camshapeTool0, list_1, ref int_);
            return int_;
        }

        private static void Smethod6(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref int int_0)
        {
            List<CAMShapeTool> list = [.. from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
                                       where cAMShapeTool.Id == camshapeTool_0.Id
                                       select cAMShapeTool];
            IEnumerable<LeadPoint> source = wpfcamCanvas_0.ToolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint);
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0 = [.. source.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<LeadPoint> source2 = [.. source.Where(leadPoint_0 => !list_0.Contains(leadPoint_0))];
            using List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camshapeTool_1 = enumerator.Current;
                func = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_1.UniqueID;
                bool flag;
                if (flag = source2.Any(func))
                {
                    int_0++;
                }
                if (!flag && (flag = list_0.Any(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null && autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(camshapeTool_1.UniqueID))))
                {
                    int_0++;
                }
            }
        }

        private static void Smethod7(CamCanvas wpfcamCanvas_0, List<CAMShapeTool>? list_0, ref int int_0)
        {
            if (list_0 == null)
            {
                return;
            }
            List<IPartInfo> source = [.. wpfcamCanvas_0.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                ToolPath toolPath = wpfcamCanvas_0.ToolPath;
                func = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_0.UniqueID;
                if (toolPath.Any(func))
                {
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == camshapeTool_0.Id);
                    if (partInfo != null && partInfo.ParentParts != null && partInfo.ParentParts.Count > 0)
                    {
                        int_0 += partInfo.ParentParts.FirstOrDefault().Value;
                    }
                }
            }
        }

        private static void Smethod8(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool>? list_0, ref int int_0)
        {
            if (list_0 == null)
            {
                return;
            }
            List<IPartInfo> source = [.. wpfcamCanvas_0.PartsCollection.Where(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool camshapeTool_1 = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
                func = cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id;
                List<CAMShapeTool> list = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator();
                while (enumerator2.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool camshapeTool_2 = enumerator2.Current;
                    ToolPath toolPath = wpfcamCanvas_0.ToolPath;
                    func2 = leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_2.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = source.FirstOrDefault(ipartInfo_0 => ipartInfo_0.RequirePart().Id == camshapeTool_2.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    foreach (IPartInfo item in partInfo.ParentParts.Keys.ToList())
                    {
                        if (item.RequirePart().Id == camshapeTool_0.Id)
                        {
                            int_0 += partInfo.ParentParts[item];
                        }
                    }
                }
            }
        }

        public static double CalculatePerimeter(IDrawObject? idrawObject0)
        {
            if (idrawObject0 == null)
            {
                return 0.0;
            }
            double num = 0.0;
            switch (idrawObject0)
            {
                default:
                    {
                        UnitPoint[] polylinePoints = idrawObject0.GetPolylinePoints(isAllPoints: true);
                        for (int i = 1; i < polylinePoints.Length; i++)
                        {
                            num += PointHelper.Distance(polylinePoints[i - 1], polylinePoints[i]);
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        num = Math.Abs(curveTool.CurveParam.SweepAngle) / 360.0 * 2.0 * Math.PI * curveTool.CurveParam.Radius;
                        break;
                    }
                case { ObjectType: CommonEnums.eShape.Line }:
                    num = PointHelper.Distance(idrawObject0.ShapeParam.Points[0], idrawObject0.ShapeParam.Points[1]);
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                    num = Math.PI * 2.0 * circle.CircleParam.Radius;
                    break;
                case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                    num = ArcHelper.GetArcLenght(arc.ArcParam);
                    break;
            }
            if (double.IsNaN(num))
            {
                num = 0.0;
            }
            return num;
        }

        public static double CalculatePerimeter(IReadOnlyList<IDrawObject> list0, CommonEnums.eOperationMode eOperationMode0)
        {
            double double_0 = 0.0;
            if (list0 != null && list0.Count != 0)
            {
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject drawObject = list0[i];
                    if (drawObject.OperationMode.Mode != eOperationMode0)
                    {
                        continue;
                    }
                    if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        List<IDrawObject> list = [];
                        for (int j = i; j < list0.Count && list0[j].OperationMode.Mode == CommonEnums.eOperationMode.Loop; j++)
                        {
                            list.Add(list0[j]);
                            i = j;
                        }
                        if (list.Count == 5)
                        {
                            _ = list.Remove(list.Last());
                            _ = list.Remove(list.First());
                        }
                        list.ForEach(idrawObject_0 =>
                        {
                            double_0 += CalculatePerimeter(idrawObject_0);
                        });
                    }
                    else
                    {
                        double_0 += CalculatePerimeter(drawObject);
                    }
                }
                return double_0;
            }
            return double_0;
        }

        public static double CalculateNotCutEdgesPerimeter(IReadOnlyList<IDrawObject> list0)
        {
            double num = 0.0;
            if (list0 != null && list0.Count != 0)
            {
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject drawObject = list0[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        num += CalculatePerimeter(drawObject);
                    }
                }
                return num;
            }
            return num;
        }

        public static double CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0, CommonEnums.eOperationMode eOperationMode0, IReadOnlyList<IDrawObject> list0)
        {
            double num = 0.0;
            if (list0 != null && list0.Count != 0)
            {
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject drawObject = list0[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == cutEdgeNotCutEdgeMode0 && drawObject.OperationMode.Mode == eOperationMode0)
                    {
                        num += CalculatePerimeter(drawObject);
                    }
                }
                return num;
            }
            return num;
        }

        [return: NotNullIfNotNull(nameof(string0))]
        public static string? WrapLargeWord(string? string0, int int0)
        {
            if (string.IsNullOrEmpty(string0))
            {
                return string0;
            }
            StringBuilder stringBuilder = new();
            if (int0 < 1)
            {
                return string0;
            }
            int i = 0;
            while (i < string0.Length)
            {
                int num = string0.IndexOf(Environment.NewLine, i, StringComparison.Ordinal);
                int num2 = (num != -1) ? (num + Environment.NewLine.Length) : (num = string0.Length);
                if (num > i)
                {
                    do
                    {
                        int num3 = num - i;
                        if (num3 > int0)
                        {
                            num3 = Smethod9(string0, i, int0);
                        }
                        _ = stringBuilder.Append(string0, i, num3);
                        _ = stringBuilder.Append(Environment.NewLine);
                        for (i += num3; i < num && char.IsWhiteSpace(string0[i]); i++)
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

        private static int Smethod9(string string_0, int int_0, int int_1)
        {
            int num = int_1;
            while (num >= 0 && !char.IsWhiteSpace(string_0[int_0 + num]))
            {
                num--;
            }
            if (num < 0)
            {
                return int_1;
            }
            while (num >= 0 && char.IsWhiteSpace(string_0[int_0 + num]))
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
