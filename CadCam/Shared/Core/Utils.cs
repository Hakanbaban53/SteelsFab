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

        public static void CheckInsterSectionAndSetParentQuick(List<CloseShapeTool> closeShapes, CAMShapeToolOptions? options = null)
        {
            closeShapes = [.. closeShapes.OrderByDescending(contour => contour.BoundingBox.Area())];
            closeShapes.ForEach(contour =>
            {
                contour.ClearParentObjects();
            });
            int count = closeShapes.Count;
            for (int i = 0; i < count; i++)
            {
                CloseShapeTool parent = closeShapes[i];
                _ = Parallel.For(i + 1, count, (index, parallelLoopState) =>
                {
                    CloseShapeTool contour = closeShapes[index];
                    if (!parent.CurrentLocation.IntersectsWith(contour.CurrentLocation))
                    {
                        return;
                    }
                    try
                    {
                        if (parent.IsIntersectWithAndSetParent(contour, options))
                        {
                            parallelLoopState.Stop();
                        }
                    }
                    catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                    {
                        parallelLoopState.Stop();
                    }
                });
            }
        }

        public static bool IsInsideSheet(RectangleLight inner, RectangleLight sheet)
        {
            ArgumentNullException.ThrowIfNull(sheet);
            return sheet.ContainsIn4Precision(ref inner);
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

        public static PerimeterDetail CalculatePerimeterRealParts(CamCanvas camCanvas, CAMShapeTool camShape, IReadOnlyList<CAMShapeTool>? camShapes = null)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(camShape);
            PerimeterDetail detail = new();
            AddOwnPerimeter(camCanvas, camShape, ref detail);
            if (camShapes != null && camShapes.Count > 0)
            {
                foreach (CAMShapeTool part in camShapes)
                {
                    AddToolPathPerimeter(camCanvas, part, ref detail);
                }
            }
            List<CAMShapeTool>? connectedShapes = FindConnectedShapes(camCanvas, camShape);
            if (connectedShapes != null && connectedShapes.Count > 0)
            {
                AddConnectedShapesPerimeter(camCanvas, camShape, connectedShapes, ref detail);
            }
            return detail;
        }

        private static void AddOwnPerimeter(CamCanvas camCanvas, CAMShapeTool camShape, ref PerimeterDetail perimeterDetail)
        {
            List<LeadPoint> cutLeads = [.. camCanvas.ToolPath.Where(leadPoint => leadPoint is not OriginLeadPoint)];
            List<LeadPoint> sliceCutLeads = [.. cutLeads.Where(leadPoint => leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint sliceLead && sliceLead.IsSliceCut)];
            List<LeadPoint> ownLeads = [.. cutLeads.Where(leadPoint => !sliceCutLeads.Contains(leadPoint) && leadPoint.CamShape != null && leadPoint.RequireCamShape().Id == camShape.Id)];
            CAMShapeTool? realPart = ((camCanvas.PartsCollection.First(partInfo => partInfo is SinglePartInfo && partInfo.RequirePart().FamilyId.ToString().Equals(camShape.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
            List<CloseShapeTool> realContours =
            [
                (realPart ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. realPart.CAMShapeParam.ClosedShapeInnerObjects,
                .. realPart.CAMShapeParam.OpenShapes,
                .. realPart.CAMShapeParam.MarkingShapes,
            ];
            List<CloseShapeTool> contours =
            [
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer(),
                .. camShape.CAMShapeParam.ClosedShapeInnerObjects,
                .. camShape.CAMShapeParam.OpenShapes,
                .. camShape.CAMShapeParam.MarkingShapes,
            ];
            double cutting = 0.0;
            double extraPerimeter = 0.0;
            double markingPerimeter = 0.0;
            double openPerimeter = 0.0;
            using (List<CloseShapeTool>.Enumerator enumerator = realContours.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CloseShapeTool contour = enumerator.Current;
                    func = leadPoint => leadPoint.RequireOriginalDrawObject().FamilyId.Equals(contour.FamilyId, StringComparison.Ordinal);
                    List<LeadPoint> contourLeads = [.. ownLeads.Where(func)];
                    if (contourLeads.Count == 0)
                    {
                        continue;
                    }
                    if (contourLeads.First() is OpenShapeLeadPoint)
                    {
                        openPerimeter += contourLeads.Sum(leadPoint => leadPoint.DrawObjects.Sum(drawObject => CalculatePerimeter(drawObject)));
                        continue;
                    }
                    if (contourLeads.First() is MarkingShapeLeadPoint)
                    {
                        markingPerimeter += contourLeads.Sum(leadPoint => leadPoint.DrawObjects.Sum(drawObject => CalculatePerimeter(drawObject)));
                        continue;
                    }
                    IEnumerable<string> originalIds = contourLeads.Select(leadPoint => leadPoint.RequireOriginalDrawObject().Id).Distinct();
                    double length = CalculatePerimeter(contour) * originalIds.Count();
                    cutting += length;
                    IEnumerable<IDrawObject> leadShapes = contourLeads.Where(leadPoint => !leadPoint.DrawObjects.IsNullOrEmpty()).SelectMany(leadPoint => leadPoint.DrawObjects);
                    extraPerimeter += CalculateExtraPerimeter(leadShapes);
                }
            }
            if (sliceCutLeads != null && sliceCutLeads.Count > 0)
            {
                IEnumerable<CAMShapeTool> camShapes = camCanvas.GetCamShapes();
                foreach (LeadPoint lead in sliceCutLeads)
                {
                    if (lead is not AutoOrderedCommonCutCloseShapeLeadPoint sliceLead || (sliceLead.PartQtyDetails != null && !sliceLead.PartQtyDetails.Any(entry => entry.Key == camShape.Id)))
                    {
                        continue;
                    }
                    int commoncutGroupId = sliceLead.RequireCamShape().CommoncutGroupId;
                    List<CAMShapeTool> groupShapes = [.. camShapes.Where(shape => shape.CommoncutGroupId == commoncutGroupId)];
                    if (groupShapes == null || groupShapes.Count == 0)
                    {
                        continue;
                    }
                    foreach (CAMShapeTool groupShape in groupShapes)
                    {
                        string? ownFile = (camShape.Data == null) ? string.Empty : (camShape.Data as string);
                        string? groupFile = (groupShape.Data == null) ? string.Empty : (groupShape.Data as string);
                        if (!string.IsNullOrEmpty(ownFile) && !string.IsNullOrEmpty(groupFile) && ownFile.Equals(groupFile, StringComparison.OrdinalIgnoreCase))
                        {
                            CloseShapeTool groupOutline = groupShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                            CloseShapeTool realOutline = realPart.CAMShapeParam.RequireClosedShapeOuterLayer();
                            if (realOutline != null)
                            {
                                double perimeter = CalculatePerimeter(realOutline);
                                cutting += perimeter;
                                List<IDrawObject> drawObjects = [.. groupOutline.CloseShapeParam.DrawingObjects];
                                extraPerimeter += CalculateExtraPerimeter(drawObjects);
                            }
                        }
                    }
                }
            }
            perimeterDetail.CuttingPerimeter = cutting;
            perimeterDetail.ExtraPerimeter = extraPerimeter;
            perimeterDetail.MarkingPerimeter = markingPerimeter;
            perimeterDetail.OpenPerimeter = openPerimeter;
        }

        public static double CalculateExtraPerimeter(IEnumerable<IDrawObject>? drawObjects)
        {
            if (drawObjects == null)
            {
                return 0.0;
            }
            IReadOnlyList<IDrawObject> shapes = drawObjects as IReadOnlyList<IDrawObject> ?? [.. drawObjects];
            double perimeter = 0.0;
            for (int i = 0; i < shapes.Count; i++)
            {
                IDrawObject current = shapes[i];
                switch (current.OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Loop:
                        {
                            List<IDrawObject> loop = [];
                            for (int j = i; j < shapes.Count; j++)
                            {
                                IDrawObject drawObject = shapes[j];
                                if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                                {
                                    break;
                                }
                                loop.Add(drawObject);
                                i = j;
                            }
                            if (loop.Count == 5)
                            {
                                _ = loop.Remove(loop.Last());
                                _ = loop.Remove(loop.First());
                            }
                            loop.ForEach(edge =>
                            {
                                perimeter += CalculatePerimeter(current);
                            });
                            break;
                        }
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                        perimeter -= CalculatePerimeter(current);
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

        private static void AddConnectedShapesPerimeter(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool>? camShapes, ref PerimeterDetail perimeterDetail)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> connectedParts = [.. camCanvas.PartsCollection.Where(partInfo => partInfo is ConnectedPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool connectedShape = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
                func = shape => shape.Id == connectedShape.Id;
                List<CAMShapeTool> placed = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator otherEnumerator = placed.GetEnumerator();
                while (otherEnumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool placedShape = otherEnumerator.Current;
                    ToolPath toolPath = camCanvas.ToolPath;
                    func2 = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == placedShape.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = connectedParts.FirstOrDefault(partInfo => partInfo.RequirePart().Id == placedShape.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    List<CAMShapeTool> parentShapes = [];
                    foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.ParentParts)
                    {
                        if (parentPart.Key is SinglePartInfo)
                        {
                            parentShapes.Add((CAMShapeTool)parentPart.Key.RequirePart());
                        }
                    }
                    List<CAMShapeTool> ownParents = [];
                    using (List<CAMShapeTool>.Enumerator thirdEnumerator = parentShapes.GetEnumerator())
                    {
                        while (thirdEnumerator.MoveNext())
                        {
                            Predicate<CAMShapeTool>? predicate = null;
                            CAMShapeTool parentShape = thirdEnumerator.Current;
                            predicate = shape => shape.Id == parentShape.Id;
                            if (!ownParents.Exists(predicate) && parentShape.Id == camShape.Id)
                            {
                                ownParents.Add(parentShape);
                            }
                        }
                    }
                    foreach (CAMShapeTool parent in ownParents)
                    {
                        ToolPath toolPath2 = camCanvas.ToolPath;
                        List<LeadPoint> placedLeads = [.. toolPath2.Where(leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == placedShape.UniqueID)];
                        CAMShapeTool? realPart = ((camCanvas.PartsCollection.First(partInfo => partInfo is SinglePartInfo && partInfo.RequirePart().FamilyId.ToString().Equals(camShape.FamilyId.ToString(), StringComparison.Ordinal)) as SinglePartInfo) ?? throw new UnreachableException("Ordinal has no value.")).RealPart as CAMShapeTool;
                        List<CloseShapeTool> realContours =
                        [
                            (realPart ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. realPart.CAMShapeParam.ClosedShapeInnerObjects,
                            .. realPart.CAMShapeParam.OpenShapes,
                            .. realPart.CAMShapeParam.MarkingShapes,
                        ];
                        List<CloseShapeTool> parentContours =
                        [
                            parent.CAMShapeParam.RequireClosedShapeOuterLayer(),
                            .. parent.CAMShapeParam.ClosedShapeInnerObjects,
                            .. parent.CAMShapeParam.OpenShapes,
                            .. parent.CAMShapeParam.MarkingShapes,
                        ];
                        double cutting = 0.0;
                        double extraPerimeter = 0.0;
                        double marking = 0.0;
                        double open = 0.0;
                        using (List<CloseShapeTool>.Enumerator fourthEnumerator = realContours.GetEnumerator())
                        {
                            while (fourthEnumerator.MoveNext())
                            {
                                Func<LeadPoint, bool>? func3 = null;
                                CloseShapeTool contour = fourthEnumerator.Current;
                                func3 = leadPoint => leadPoint.RequireOriginalDrawObject().FamilyId.Equals(contour.FamilyId, StringComparison.Ordinal);
                                List<LeadPoint> leadPoints = [.. placedLeads.Where(func3)];
                                if (leadPoints.Count == 0)
                                {
                                    continue;
                                }
                                if (leadPoints.First() is MarkingShapeLeadPoint)
                                {
                                    marking += leadPoints.Sum(leadPoint => leadPoint.DrawObjects.Sum(drawObject => CalculatePerimeter(drawObject)));
                                    continue;
                                }
                                if (leadPoints.First() is OpenShapeLeadPoint)
                                {
                                    open += leadPoints.Sum(leadPoint => leadPoint.DrawObjects.Sum(drawObject => CalculatePerimeter(drawObject)));
                                    continue;
                                }
                                IEnumerable<string> originalIds = leadPoints.Select(leadPoint => leadPoint.RequireOriginalDrawObject().Id).Distinct();
                                double length = CalculatePerimeter(contour) * originalIds.Count();
                                cutting += length;
                                CloseShapeTool? parentContour = parentContours.Find(candidate => candidate.FamilyId.Equals(contour.FamilyId, StringComparison.Ordinal));
                                extraPerimeter += CalculateExtraPerimeter((parentContour ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects);
                            }
                        }
                        KeyValuePair<IPartInfo, int> parentEntry = partInfo.ParentParts.FirstOrDefault(entry => entry.Key.Part == parent);
                        if (parentEntry.Key != null)
                        {
                            int quantity = parentEntry.Value;
                            cutting += CalculatePerimeter(realPart.CAMShapeParam.ClosedShapeOuterLayer) * quantity;
                            IEnumerable<IDrawObject> parentOutline = parentShapes.Where(shape => shape.Id == parent.Id).SelectMany(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                            extraPerimeter += CalculateExtraPerimeter(parentOutline);
                            perimeterDetail.CuttingPerimeter += cutting;
                            perimeterDetail.ExtraPerimeter += extraPerimeter;
                            perimeterDetail.MarkingPerimeter += marking;
                            perimeterDetail.OpenPerimeter += open;
                        }
                    }
                }
            }
        }

        public static PerimeterDetail GetCamShapePerimeter(CAMShapeTool camShape)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            PerimeterDetail perimeterDetail = new()
            {
                MarkingPerimeter = camShape.CAMShapeParam.MarkingShapes.Sum(contour => contour.CloseShapeParam.DrawingObjects.Sum(drawObject => CalculatePerimeter(drawObject))),
                OpenPerimeter = camShape.CAMShapeParam.OpenShapes.Sum(contour => contour.CloseShapeParam.DrawingObjects.Sum(drawObject => CalculatePerimeter(drawObject))),
                CuttingPerimeter = camShape.CAMShapeParam.ClosedShapeInnerObjects.Sum(contour => contour.CloseShapeParam.DrawingObjects.Sum(drawObject => CalculatePerimeter(drawObject)))
            };
            perimeterDetail.CuttingPerimeter += camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Sum(CalculatePerimeter);
            return perimeterDetail;
        }

        private static void AddToolPathPerimeter(CamCanvas camCanvas, CAMShapeTool camShape, ref PerimeterDetail perimeterDetail)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            List<LeadPoint> ownLeads = [.. toolPath.Where(leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID)];
            foreach (LeadPoint lead in ownLeads)
            {
                if (lead is OuterCloseShapeLeadPoint && camShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == lead.RequireOriginalDrawObject().FamilyId)
                {
                    double cutting = 0.0;
                    lead.DrawObjects.Where(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop).ToList().ForEach(drawObject =>
                    {
                        cutting += CalculatePerimeter(drawObject);
                    });
                    perimeterDetail.CuttingPerimeter += cutting;
                }
                if (lead is InnerCloseShapeLeadPoint)
                {
                    CloseShapeTool? contour = camShape.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(contour => contour.FamilyId == lead.RequireOriginalDrawObject().FamilyId);
                    if (contour == null)
                    {
                        continue;
                    }
                    perimeterDetail.CuttingPerimeter += CalculatePerimeter(contour);
                }
                if (lead is MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                {
                    CloseShapeTool? contour = camShape.CAMShapeParam.MarkingShapes.FirstOrDefault(contour => contour.FamilyId == lead.RequireOriginalDrawObject().FamilyId);
                    if (contour == null)
                    {
                        continue;
                    }
                    perimeterDetail.MarkingPerimeter += CalculatePerimeter(contour);
                }
                if (lead is OpenShapeLeadPoint)
                {
                    CloseShapeTool? contour = camShape.CAMShapeParam.OpenShapes.FirstOrDefault(contour => contour.FamilyId == lead.RequireOriginalDrawObject().FamilyId);
                    if (contour == null)
                    {
                        continue;
                    }
                    perimeterDetail.OpenPerimeter += CalculatePerimeter(contour);
                }
                if (lead is MicroJointCloseShapeLeadPoint)
                {
                    List<IDrawObject> edges = [];
                    if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId == lead.RequireOriginalDrawObject().FamilyId)
                    {
                        edges.AddRange(lead.DrawObjects);
                    }
                    if (edges == null || edges.Count == 0)
                    {
                        foreach (CloseShapeTool inner in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (inner.FamilyId == lead.RequireOriginalDrawObject().FamilyId)
                            {
                                (edges ?? throw new UnreachableException("list2 has no value.")).AddRange(lead.DrawObjects);
                                break;
                            }
                        }
                    }
                    if (edges == null || edges.Count == 0)
                    {
                        continue;
                    }
                    double jointLength = 0.0;
                    edges.Where(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop).ToList().ForEach(drawObject =>
                    {
                        jointLength += CalculatePerimeter(drawObject);
                    });
                    perimeterDetail.CuttingPerimeter += jointLength;
                }
                if (lead is AutoOrderedCommonCutLeadPoint)
                {
                    double autoLength = 0.0;
                    lead.DrawObjects.ForEach(drawObject =>
                    {
                        autoLength += CalculatePerimeter(drawObject);
                    });
                    perimeterDetail.CuttingPerimeter += autoLength;
                }
                if (lead is ManualCommonCutLeadPoint)
                {
                    double manualLength = 0.0;
                    lead.DrawObjects.ForEach(drawObject =>
                    {
                        manualLength += CalculatePerimeter(drawObject);
                    });
                    perimeterDetail.CuttingPerimeter += manualLength;
                }
            }
        }

        private static List<CAMShapeTool>? FindConnectedShapes(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            List<IPartInfo> connectedParts = [.. camCanvas.PartsCollection.Where(partInfo => partInfo is ConnectedPartInfo)];
            if (connectedParts != null && connectedParts.Count != 0)
            {
                List<CAMShapeTool> camShapes = [];
                {
                    foreach (IPartInfo connected in connectedParts)
                    {
                        foreach (IPartInfo parentPart in connected.RequireParentParts().Keys.ToList())
                        {
                            if (parentPart is SinglePartInfo singlePartInfo && singlePartInfo.RequirePart().Id == camShape.Id)
                            {
                                camShapes.Add((CAMShapeTool)connected.RequirePart());
                            }
                        }
                    }
                    return camShapes;
                }
            }
            return null;
        }

        public static int CalculateQuantity(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool>? camShapes = null)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(camShape);
            int quantity = 0;
            CountCutShapes(camCanvas, camShape, ref quantity);
            CountCommonCutShapes(camCanvas, camShapes, ref quantity);
            List<CAMShapeTool>? connectedShapes = FindConnectedShapes(camCanvas, camShape);
            CountConnectedShapes(camCanvas, camShape, connectedShapes, ref quantity);
            return quantity;
        }

        private static void CountCutShapes(CamCanvas camCanvas, CAMShapeTool camShape, ref int quantity)
        {
            List<CAMShapeTool> shapes = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                       where cAMShapeTool.Id == camShape.Id
                                       select cAMShapeTool];
            IEnumerable<LeadPoint> leads = camCanvas.ToolPath.Where(leadPoint => leadPoint is not OriginLeadPoint);
            List<AutoOrderedCommonCutCloseShapeLeadPoint> sliceCutLeads = [.. leads.Where(leadPoint => leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint sliceLead && sliceLead.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<LeadPoint> otherLeads = [.. leads.Where(leadPoint => !sliceCutLeads.Contains(leadPoint))];
            using List<CAMShapeTool>.Enumerator enumerator = shapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool shape = enumerator.Current;
                func = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == shape.UniqueID;
                bool flag;
                if (flag = otherLeads.Any(func))
                {
                    quantity++;
                }
                if (!flag && (flag = sliceCutLeads.Any(sliceLead => sliceLead.ParticipatedCamShapesUniqueIds != null && sliceLead.ParticipatedCamShapesUniqueIds.Contains(shape.UniqueID))))
                {
                    quantity++;
                }
            }
        }

        private static void CountCommonCutShapes(CamCanvas camCanvas, List<CAMShapeTool>? camShapes, ref int quantity)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> commonCutParts = [.. camCanvas.PartsCollection.Where(partInfo => partInfo is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camShape = enumerator.Current;
                ToolPath toolPath = camCanvas.ToolPath;
                func = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID;
                if (toolPath.Any(func))
                {
                    IPartInfo? partInfo = commonCutParts.FirstOrDefault(partInfo => partInfo.RequirePart().Id == camShape.Id);
                    if (partInfo != null && partInfo.ParentParts != null && partInfo.ParentParts.Count > 0)
                    {
                        quantity += partInfo.ParentParts.FirstOrDefault().Value;
                    }
                }
            }
        }

        private static void CountConnectedShapes(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool>? camShapes, ref int quantity)
        {
            if (camShapes == null)
            {
                return;
            }
            List<IPartInfo> commonCutParts = [.. camCanvas.PartsCollection.Where(partInfo => partInfo is CommonCutPartInfo)];
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool connectedShape = enumerator.Current;
                List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
                func = cAMShapeTool => cAMShapeTool.Id == connectedShape.Id;
                List<CAMShapeTool> placed = [.. currentCamShapes.Where(func)];
                using List<CAMShapeTool>.Enumerator otherEnumerator = placed.GetEnumerator();
                while (otherEnumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func2 = null;
                    CAMShapeTool placedShape = otherEnumerator.Current;
                    ToolPath toolPath = camCanvas.ToolPath;
                    func2 = leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == placedShape.UniqueID;
                    if (!toolPath.Any(func2))
                    {
                        continue;
                    }
                    IPartInfo? partInfo = commonCutParts.FirstOrDefault(partInfo => partInfo.RequirePart().Id == placedShape.Id);
                    if (partInfo == null || partInfo.ParentParts == null)
                    {
                        continue;
                    }
                    foreach (IPartInfo parentPart in partInfo.ParentParts.Keys.ToList())
                    {
                        if (parentPart.RequirePart().Id == camShape.Id)
                        {
                            quantity += partInfo.ParentParts[parentPart];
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
            double length = 0.0;
            switch (drawObject)
            {
                default:
                    {
                        UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                        for (int i = 1; i < polylinePoints.Length; i++)
                        {
                            length += PointHelper.Distance(polylinePoints[i - 1], polylinePoints[i]);
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        length = Math.Abs(curveTool.CurveParam.SweepAngle) / 360.0 * 2.0 * Math.PI * curveTool.CurveParam.Radius;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    length = PointHelper.Distance(drawObject.ShapeParam.Points[0], drawObject.ShapeParam.Points[1]);
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    length = Math.PI * 2.0 * circle.CircleParam.Radius;
                    break;
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    length = ArcHelper.GetArcLenght(arc.ArcParam);
                    break;
            }
            if (double.IsNaN(length))
            {
                length = 0.0;
            }
            return length;
        }

        public static double CalculatePerimeter(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EOperationMode mode)
        {
            double perimeter = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.OperationMode.Mode != mode)
                    {
                        continue;
                    }
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<IDrawObject> loop = [];
                        for (int j = i; j < drawObjects.Count && drawObjects[j].OperationMode.Mode == CommonEnums.EOperationMode.Loop; j++)
                        {
                            loop.Add(drawObjects[j]);
                            i = j;
                        }
                        if (loop.Count == 5)
                        {
                            _ = loop.Remove(loop.Last());
                            _ = loop.Remove(loop.First());
                        }
                        loop.ForEach(drawObject =>
                        {
                            perimeter += CalculatePerimeter(drawObject);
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
            double perimeter = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        perimeter += CalculatePerimeter(drawObject);
                    }
                }
                return perimeter;
            }
            return perimeter;
        }

        public static double CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeMode, CommonEnums.EOperationMode operationMode, IReadOnlyList<IDrawObject> drawObjects)
        {
            double perimeter = 0.0;
            if (drawObjects != null && drawObjects.Count != 0)
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == cutEdgeMode && drawObject.OperationMode.Mode == operationMode)
                    {
                        perimeter += CalculatePerimeter(drawObject);
                    }
                }
                return perimeter;
            }
            return perimeter;
        }

        [return: NotNullIfNotNull(nameof(text))]
        public static string? WrapLargeWord(string? text, int wrapLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            StringBuilder wrapped = new();
            if (wrapLength < 1)
            {
                return text;
            }
            int i = 0;
            while (i < text.Length)
            {
                int lineEnd = text.IndexOf(Environment.NewLine, i, StringComparison.Ordinal);
                int nextStart = (lineEnd != -1) ? (lineEnd + Environment.NewLine.Length) : (lineEnd = text.Length);
                if (lineEnd > i)
                {
                    do
                    {
                        int length = lineEnd - i;
                        if (length > wrapLength)
                        {
                            length = GetWrapLength(text, i, wrapLength);
                        }
                        _ = wrapped.Append(text, i, length);
                        _ = wrapped.Append(Environment.NewLine);
                        for (i += length; i < lineEnd && char.IsWhiteSpace(text[i]); i++)
                        {
                        }
                    }
                    while (lineEnd > i);
                }
                else
                {
                    _ = wrapped.Append(Environment.NewLine);
                }
                i = nextStart;
            }
            return wrapped.ToString();
        }

        private static int GetWrapLength(string text, int start, int wrapLength)
        {
            int length = wrapLength;
            while (length >= 0 && !char.IsWhiteSpace(text[start + length]))
            {
                length--;
            }
            if (length < 0)
            {
                return wrapLength;
            }
            while (length >= 0 && char.IsWhiteSpace(text[start + length]))
            {
                length--;
            }
            return length + 1;
        }

        public static bool IsStringASCII([NotNullWhen(true)] string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            int i = 0;
            while (true)
            {
                if (i < text.Length)
                {
                    if (text[i] > '\u007f')
                    {
                        break;
                    }
                    i++;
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
