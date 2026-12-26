using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class BevelCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(2, AsReference = true)]
        public List<BevelLeadPoint> BevelLeadPoints { get; private set; }

        public List<List<IDrawObject>> LeadPointsObjectsCollection { get; private set; }

        [NonSerialized]
        [ProtoMember(3, AsReference = true)]
        private List<NestedList<IDrawObject>>? storedContours;

        [ProtoBeforeSerialization]
        internal void CaptureContours()
        {
            storedContours = LeadPointsObjectsCollection?.Select(contour => new NestedList<IDrawObject>(contour)).ToList();
        }

        [ProtoAfterDeserialization]
        internal void RestoreContours()
        {
            LeadPointsObjectsCollection = storedContours?.ConvertAll(contour => contour.List ?? []) ?? [];
            storedContours = null;
        }

        private static BevelCloseShapeLeadPoint? MOldLeadPoint { get; set; }

        public BevelCloseShapeLeadPoint()
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
        }

        public BevelCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
        }

        public BevelCloseShapeLeadPoint(LeadSettings leadSettings, bool isInner)
            : base(leadSettings, isInner)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            IsOuterLead = !isInner;
            IsLiloPointOnShapeDifferent = false;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public BevelCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner)
            : this((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner)
        {
            OriginalSideCloseShape = newLeadPointInput.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            IsOuterLead = !isInner;
            Type = newLeadPointInput.BevelType;
            CamShape = targetCamShape;
            bool isOnePiercing = newLeadPointInput.BevelCutProcess.IsOnePiercing();
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput.OriginalSideCloseShape, newLeadPointInput.BevelType);
            }
            if (flag)
            {
                if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput.OriginalSideCloseShape, newLeadPointInput.BevelType))
                {
                    flag = false;
                    DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                }
                else
                {
                    List<IDrawObject>? sideEdges = isOnePiercing && newLeadPointInput.RequireOriginalSideCloseShape().IsOuterShape && LeadHelper.HasVaryingBevelSideHeight(newLeadPointInput.OriginalSideCloseShape)
                        ? (newLeadPointInput.OriginalSideCloseShape ?? throw new UnreachableException("OriginalSideCloseShape has no value.")).CloseShapeParam.DrawingObjects.CloneWithSameId()
                        : null;
                    List<IDrawObject> bevelEdges = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                    if (sideEdges != null)
                    {
                        FilterBevelEdgesForLeadGeneration(sideEdges, bevelEdges);
                    }
                    DrawObjects = bevelEdges;
                }
            }
            else
            {
                DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                if (!flag)
                {
                    DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
                }
                else
                {
                    DrawObjects = ShapeHelper.ArrangeShapesInOrderAsPerReference(newLeadPointInput.OriginalSideCloseShape, DrawObjects);
                    if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                    {
                        newLeadPointInput.OriginalSideCloseShape.UpdateParameterAsPerSide(DrawObjects);
                    }
                }
                newLeadPointInput.IsValid = TryBuildNew(this, newLeadPointInput, isInner, nestedShapes, flag);
                newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
                if (!newLeadPointInput.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            newLeadPointInput.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, double hitWidth = 0.0)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = (BevelCloseShapeLeadPoint?)updateLeadPointInput.OldLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.");
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            bool needsCAxisSplit = false;
            UnitPoint mousePoint = updateLeadPointInput.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
                DrawObjects = StartShapesAtPoint(hitWidth, ref mousePoint, ref needsCAxisSplit);
                updateLeadPointInput.MousePoint = mousePoint;
                updateLeadPointInput.IsValid = TryBuildUpdated(this, updateLeadPointInput, nestedShapes, needsCAxisSplit);
                updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = (BevelCloseShapeLeadPoint?)updateLeadPointInput.OldLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.");
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            bool needsCAxisSplit = false;
            UnitPoint mousePoint = updateLeadPointInput.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
                DrawObjects = StartShapesAtPoint(0.0, ref mousePoint, ref needsCAxisSplit);
                updateLeadPointInput.MousePoint = mousePoint;
                updateLeadPointInput.IsValid = TryBuildUpdated(this, updateLeadPointInput, nestedShapes, needsCAxisSplit);
                updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        private bool TryBuildNew(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, NewLeadPointInput secondNewLeadPointInput, bool isInner, List<CAMShapeTool> camShapes, bool splitByCAxis)
        {
            List<CloseShapeTool> list = BevelShapeHelper.GroupIntoCloseShapes(DrawObjects);
            if (splitByCAxis)
            {
                List<CloseShapeTool>? splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(DrawObjects, OriginalSideCloseShape, secondNewLeadPointInput.BevelType, isInner, CuttingDirection);
                if (splittedCloseShapesAccordingToCAxis == null)
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(bevelCloseShapeLeadPoint.CamShape);
                    return false;
                }
                list = splittedCloseShapesAccordingToCAxis;
            }
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    CloseShapeTool closeShapeTool = list[num];
                    LeadPointsObjectsCollection.Add([.. closeShapeTool.CloseShapeParam.DrawingObjects]);
                    closeShapeTool.IsOuterShape = !isInner;
                    NewLeadPointInput newLeadPointInput = new(closeShapeTool, secondNewLeadPointInput.TargetCamShape, camShapes, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                    {
                        OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                        BevelType = secondNewLeadPointInput.BevelType,
                        LeadLocationStrategy = secondNewLeadPointInput.LeadLocationStrategy
                    };
                    NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                    if (LeadPointFactory.CreateBevelLead(otherNewLeadPointInput, closeShapeTool) is not BevelLeadPoint bevelLeadPoint)
                    {
                        break;
                    }
                    bevelLeadPoint.SetLeadObject();
                    bevelCloseShapeLeadPoint.BevelLeadPoints.Add(bevelLeadPoint);
                    num++;
                    continue;
                }
                bevelCloseShapeLeadPoint.LeadInPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint;
                bevelCloseShapeLeadPoint.LiPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LiPointOnShape;
                bevelCloseShapeLeadPoint.LeadOutPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint;
                bevelCloseShapeLeadPoint.LoPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LoPointOnShape;
                bevelCloseShapeLeadPoint.LiloPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LiloPointOnShape;
                return true;
            }
            return false;
        }

        private bool TryBuildUpdated(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, UpdateLeadPointInput secondUpdateLeadPointInput, List<CAMShapeTool> camShapes, bool needsCAxisSplit)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. DrawObjects])
                ?? throw new LeadPointFailedException();
            LeadPointsObjectsCollection.Add([.. closeShapeTool.CloseShapeParam.DrawingObjects]);
            closeShapeTool.IsOuterShape = IsOuterLead;
            UpdateLeadPointInput updateLeadPointInput = new(closeShapeTool, secondUpdateLeadPointInput.TargetCamShape, camShapes, secondUpdateLeadPointInput.Validity, secondUpdateLeadPointInput.WarnIntersectionAction, null, secondUpdateLeadPointInput.MousePoint, secondUpdateLeadPointInput.Configuration)
            {
                OriginalSideCloseShape = secondUpdateLeadPointInput.OriginalSideCloseShape,
                BevelType = secondUpdateLeadPointInput.BevelType
            };
            UpdateLeadPointInput otherUpdateLeadPointInput = updateLeadPointInput;
            if (LeadPointFactory.RecreateBevelLead(otherUpdateLeadPointInput, closeShapeTool, needsCAxisSplit) is not BevelLeadPoint bevelLeadPoint)
            {
                return false;
            }
            bevelLeadPoint.SetLeadObject();
            bevelCloseShapeLeadPoint.BevelLeadPoints.Add(bevelLeadPoint);
            bevelCloseShapeLeadPoint.LeadInPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint;
            bevelCloseShapeLeadPoint.LiPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LiPointOnShape;
            bevelCloseShapeLeadPoint.LeadOutPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint;
            bevelCloseShapeLeadPoint.LoPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LoPointOnShape;
            bevelCloseShapeLeadPoint.LiloPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LiloPointOnShape;
            return true;
        }

        private List<IDrawObject> StartShapesAtPoint(double hitWidth, ref UnitPoint point, ref bool wasSplit)
        {
            List<IDrawObject> list = [.. DrawObjects];
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list, point, hitWidth);
            if (tuple == null)
            {
                return list;
            }
            int item = tuple.Item1;
            IDrawObject drawObject = tuple.Item2;
            if (drawObject.ShapeParam.IsGeneratedObject())
            {
                return list;
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
            if (point.IsConnected(startPoint, hitWidth))
            {
                return ShapeHelper.ReOrderShapes(item, list);
            }
            if (point.IsConnected(endPoint, hitWidth))
            {
                item = ShapeHelper.GetNextIndex(item, list.Count);
                return ShapeHelper.ReOrderShapes(item, list);
            }
            UnitPoint unitPoint = ShapeHelper.ProjectPointOntoShape(drawObject, point);
            if (unitPoint.IsEmpty)
            {
                return list;
            }
            List<IDrawObject>? drawObjects = SplitShapeAtPoint(unitPoint, drawObject);
            if (drawObjects != null && drawObjects.Count != 0)
            {
                point = unitPoint;
                wasSplit = true;
                if (!IsOuterLead)
                {
                    return ShapeHelper.ReOrderShapes(item, list);
                }
                drawObject = drawObjects.Last();
                list.RemoveAt(item);
                list.InsertRange(item, drawObjects);
                item = list.IndexOf(drawObject);
                return ShapeHelper.ReOrderShapes(item, list);
            }
            return list;
        }

        private List<IDrawObject>? SplitShapeAtPoint(UnitPoint unitPoint, IDrawObject drawObject)
        {
            if (drawObject != null && !unitPoint.IsEmpty)
            {
                List<IDrawObject> list = [];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool otherDrawObject = curve;
                            CurveTool? curveTool = ShapeHelper.CloneDrawingObjectWithSameId(otherDrawObject) as CurveTool;
                            CurveTool? otherCurve = ShapeHelper.CloneDrawingObjectWithSameId(otherDrawObject) as CurveTool;
                            (curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam.EndPoint = unitPoint;
                            (otherCurve ?? throw new UnreachableException("curveTool2 has no value.")).CurveParam.StartPoint = unitPoint;
                            list.Add(curveTool);
                            list.Add(otherCurve);
                            break;
                        }
                    case Arc3Tool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            Arc3Tool thirdDrawObject = otherArc;
                            Arc3Tool? arc3Tool = ShapeHelper.CloneDrawingObjectWithSameId(thirdDrawObject) as Arc3Tool;
                            Arc3Tool? arc3Tool2 = ShapeHelper.CloneDrawingObjectWithSameId(thirdDrawObject) as Arc3Tool;
                            (arc3Tool ?? throw new UnreachableException("arc3Tool has no value.")).Arc3Param.P1 = unitPoint;
                            (arc3Tool2 ?? throw new UnreachableException("arc3Tool2 has no value.")).Arc3Param.P3 = unitPoint;
                            list.Add(arc3Tool);
                            list.Add(arc3Tool2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool? fourthDrawObject = drawObject as LineTool;
                            LineTool? lineTool = ShapeHelper.CloneDrawingObjectWithSameId(fourthDrawObject) as LineTool;
                            LineTool? line = ShapeHelper.CloneDrawingObjectWithSameId(fourthDrawObject) as LineTool;
                            (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.EndPoint = unitPoint;
                            (line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint = unitPoint;
                            list.Add(lineTool);
                            list.Add(line);
                            break;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            double lineAngle = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                            List<IDrawObject>? drawObjects = CircleHelper.ConvertCircleToCurves(circleTool, IsOuterLead, 2, lineAngle);
                            if (drawObjects != null && drawObjects.Count > 0)
                            {
                                drawObjects.Reverse();
                                list.AddRange(drawObjects);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Arc2 }:
                        {
                            ArcTool? arc = drawObject as ArcTool;
                            ArcTool? arcTool = ShapeHelper.CloneDrawingObjectWithSameId(arc) as ArcTool;
                            ArcTool? otherArcTool = ShapeHelper.CloneDrawingObjectWithSameId(arc) as ArcTool;
                            (arcTool ?? throw new UnreachableException("arcTool has no value.")).ArcParam.EndPoint = unitPoint;
                            (otherArcTool ?? throw new UnreachableException("arcTool2 has no value.")).ArcParam.StartPoint = unitPoint;
                            list.Add(arcTool);
                            list.Add(otherArcTool);
                            break;
                        }
                    case EllipseTool otherEllipse when otherEllipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = otherEllipse;
                            EllipseParameter ellipseParam = ellipseTool.EllipseParam;
                            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, unitPoint);
                            double splitAngle = num + 180.0;
                            EllipseParameter ellipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(num), ConversionHelper.DegressToRadians(splitAngle))
                            {
                                IsGenerated = ellipseParam.IsGenerated,
                                IsConvertedToNormal = ellipseParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel),
                                IsLastCut = ellipseParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            EllipseTool ellipse = EllipseTool.GetEllipse(ellipseParameter);
                            EllipseParameter otherEllipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(splitAngle), ConversionHelper.DegressToRadians(num))
                            {
                                IsGenerated = ellipseParam.IsGenerated,
                                IsConvertedToNormal = ellipseParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel),
                                IsLastCut = ellipseParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            EllipseTool secondEllipse = EllipseTool.GetEllipse(otherEllipseParameter);
                            List<IDrawObject> otherDrawObjects = [ellipse, secondEllipse];
                            List<IDrawObject> thirdDrawObjects = otherDrawObjects;
                            thirdDrawObjects.Reverse();
                            list.AddRange(thirdDrawObjects);
                            break;
                        }
                    default:
                        break;
                }
                return list;
            }
            return null;
        }

        protected override LeadPoint CloneMember()
        {
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(this)
            {
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            BevelLeadPoints.ForEach(bevelLeadPoint =>
            {
                if (bevelLeadPoint != null)
                {
                    bevelCloseShapeLeadPoint.BevelLeadPoints.Add((BevelLeadPoint)bevelLeadPoint.Clone());
                }
            });
            if (bevelCloseShapeLeadPoint.LeadPointsObjectsCollection != null)
            {
                LeadPointsObjectsCollection.ForEach(drawObjects =>
                {
                    bevelCloseShapeLeadPoint.LeadPointsObjectsCollection.Add(drawObjects.CloneWithSameId());
                });
            }
            return bevelCloseShapeLeadPoint;
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return CollectDrawObjects([.. LeadPointsObjectsCollection], [.. BevelLeadPoints.OfType<LeadPoint>()]);
        }

        private static List<IDrawObject> CollectDrawObjects(List<List<IDrawObject>> drawObjects, List<LeadPoint> leadPoints)
        {
            List<IDrawObject> otherDrawObjects = [];
            if (drawObjects != null && drawObjects.Count != 0)
            {
                if (drawObjects.Count == leadPoints.Count)
                {
                    leadPoints.ForEach(otherLeadPoint =>
                    {
                        otherDrawObjects.AddRange([.. otherLeadPoint.DrawObjects]);
                    });
                    return otherDrawObjects;
                }
                List<List<IDrawObject>> list = [.. drawObjects];
                for (int num = 0; num < list.Count; num++)
                {
                    List<IDrawObject> thirdDrawObjects = list[num];
                    if (thirdDrawObjects != null && thirdDrawObjects.Count != 0)
                    {
                        IDrawObject? drawObject = thirdDrawObjects.FirstOrDefault(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting);
                        drawObject ??= thirdDrawObjects.FirstOrDefault();
                        LeadPoint? leadPoint = LeadHelper.FindLeadPointOfShape(drawObject, leadPoints);
                        if (leadPoint != null)
                        {
                            otherDrawObjects.AddRange([.. leadPoint.DrawObjects]);
                            _ = leadPoints.Remove(leadPoint);
                        }
                        else
                        {
                            otherDrawObjects.AddRange(thirdDrawObjects);
                        }
                        list.RemoveAt(num);
                        num--;
                    }
                }
                return otherDrawObjects;
            }
            leadPoints.ForEach(secondLeadPoint =>
            {
                otherDrawObjects.AddRange([.. secondLeadPoint.DrawObjects]);
            });
            return otherDrawObjects;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint? leadPoint = null;
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, bevelLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(line, CommonEnums.EDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> leadPointIDrawObj in bevelLeadPoint.GetLeadPointIDrawObjs())
                {
                    yield return leadPointIDrawObj;
                }
                leadPoint = bevelLeadPoint;
            }
        }

        public override void SetLeadObject()
        {
            base.SetLeadObject();
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                bevelLeadPoint.SetLeadObject();
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (!bevelLeadPoint.Move(offset))
                {
                    return false;
                }
            }
            MoveLeadPointsObjectsCollection(LeadPointsObjectsCollection, offset);
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (!bevelLeadPoint.Rotate(degree, refPoint))
                {
                    return false;
                }
            }
            return base.Rotate(degree, refPoint);
        }

        public override bool Rotate(double degree, UnitPoint refPoint, bool validateCAxis)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (!bevelLeadPoint.Rotate(degree, refPoint, validateCAxis))
                {
                    return false;
                }
            }
            return base.Rotate(degree, refPoint);
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            (LoPointOnShape, LiPointOnShape) = (LiPointOnShape, LoPointOnShape);
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (!bevelLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        /// <summary>Creates the lead of a mirrored or rotated contour.</summary>
        public static LeadPoint? CreateTransformedBevelLead(BevelCuttingType bevelCuttingType, CAMShapeTool camShapeTool, CloseShapeTool originalSideCloseShape, CloseShapeTool closeShape, Configuration configuration, bool isInner, List<CAMShapeTool> camShapes, BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = null)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShape, camShapeTool, camShapes, leadPointValidityInput, null, configuration)
            {
                BevelType = bevelCuttingType,
                OriginalSideCloseShape = originalSideCloseShape,
                IsAllowedToValidate = true
            };
            NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
            otherNewLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !isInner;
            bool flag = false;
            if (!isInner && HasSideAndBevelTransition(originalSideCloseShape))
            {
                flag = true;
            }
            try
            {
                MOldLeadPoint = bevelCloseShapeLeadPoint;
                if (flag)
                {
                    otherNewLeadPointInput.BevelCutProcess = BevelCutProcessType.OnePiercing;
                }
                BevelCloseShapeLeadPoint result = new(otherNewLeadPointInput, isInner);
                MOldLeadPoint = null;
                return result;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camShapeTool);
                }
                MOldLeadPoint = null;
                return null;
            }
        }

        internal static BevelCloseShapeLeadPoint? GetOldLeadPoint()
        {
            return MOldLeadPoint;
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            int leadIndex = toolPath.IndexOf(this);
            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            BevelLeadPoint bevelLeadPoint = (bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).BevelLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (BevelLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. bevelCloseShapeLeadPoint.BevelLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, bevelLeadPoint))
                    {
                        bevelCloseShapeLeadPoint.BevelLeadPoints = [.. list.Cast<BevelLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, leadIndex);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(bevelLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, leadIndex);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. BevelLeadPoints.Cast<LeadPoint>()];
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return BevelLeadPoints.Any(bevelLeadPoint => bevelLeadPoint.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
        }

    }
}
