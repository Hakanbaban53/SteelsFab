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

        public BevelCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
        }

        public BevelCloseShapeLeadPoint(LeadSettings leadSettings0, bool bool0)
            : base(leadSettings0, bool0)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            IsOuterLead = !bool0;
            IsLiloPointOnShapeDifferent = false;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = bool0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public BevelCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0)
            : this((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0)
        {
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            IsOuterLead = !bool0;
            Type = newLeadPointInput0.BevelType;
            CamShape = targetCamShape;
            bool bool1 = newLeadPointInput0.BevelCutProcess.IsOnePiercing();
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput0.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType);
            }
            if (flag)
            {
                if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType))
                {
                    flag = false;
                    DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                }
                else
                {
                    List<IDrawObject>? sideEdges = bool1 && newLeadPointInput0.RequireOriginalSideCloseShape().IsOuterShape && LeadHelper.HasVaryingBevelSideHeight(newLeadPointInput0.OriginalSideCloseShape)
                        ? (newLeadPointInput0.OriginalSideCloseShape ?? throw new UnreachableException("OriginalSideCloseShape has no value.")).CloseShapeParam.DrawingObjects.CloneWithSameId()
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
                    DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
                }
                else
                {
                    DrawObjects = ShapeHelper.ArrangeShapesInOrderAsPerReference(newLeadPointInput0.OriginalSideCloseShape, DrawObjects);
                    if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                    {
                        newLeadPointInput0.OriginalSideCloseShape.UpdateParameterAsPerSide(DrawObjects);
                    }
                }
                newLeadPointInput0.IsValid = TryBuildNew(this, newLeadPointInput0, bool0, nestedShapes, flag);
                newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
                if (!newLeadPointInput0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            newLeadPointInput0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double double0 = 0.0)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = (BevelCloseShapeLeadPoint?)updateLeadPointInput0.OldLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.");
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            bool bool_ = false;
            UnitPoint unitPoint_ = updateLeadPointInput0.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput0.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
                DrawObjects = StartShapesAtPoint(double0, ref unitPoint_, ref bool_);
                updateLeadPointInput0.MousePoint = unitPoint_;
                updateLeadPointInput0.IsValid = TryBuildUpdated(this, updateLeadPointInput0, nestedShapes, bool_);
                updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0)
        {
            BevelLeadPoints = [];
            LeadPointsObjectsCollection = [];
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = (BevelCloseShapeLeadPoint?)updateLeadPointInput0.OldLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.");
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            bool bool_ = false;
            UnitPoint unitPoint_ = updateLeadPointInput0.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput0.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
                DrawObjects = StartShapesAtPoint(0.0, ref unitPoint_, ref bool_);
                updateLeadPointInput0.MousePoint = unitPoint_;
                updateLeadPointInput0.IsValid = TryBuildUpdated(this, updateLeadPointInput0, nestedShapes, bool_);
                updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        private bool TryBuildNew(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0, List<CAMShapeTool> list_1, bool bool_1)
        {
            List<CloseShapeTool> list = BevelShapeHelper.Smethod14(DrawObjects);
            if (bool_1)
            {
                List<CloseShapeTool>? splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(DrawObjects, OriginalSideCloseShape, newLeadPointInput_0.BevelType, bool_0, CuttingDirection);
                if (splittedCloseShapesAccordingToCAxis == null)
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(bevelCloseShapeLeadPoint_0.CamShape);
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
                    closeShapeTool.IsOuterShape = !bool_0;
                    NewLeadPointInput newLeadPointInput = new(closeShapeTool, newLeadPointInput_0.TargetCamShape, list_1, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                    {
                        OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                        BevelType = newLeadPointInput_0.BevelType,
                        LeadLocationStrategy = newLeadPointInput_0.LeadLocationStrategy
                    };
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (LeadPointFactory.CreateBevelLead(newLeadPointInput_1, closeShapeTool) is not BevelLeadPoint bevelLeadPoint)
                    {
                        break;
                    }
                    bevelLeadPoint.SetLeadObject();
                    bevelCloseShapeLeadPoint_0.BevelLeadPoints.Add(bevelLeadPoint);
                    num++;
                    continue;
                }
                bevelCloseShapeLeadPoint_0.LeadInPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints.First().LeadInPoint;
                bevelCloseShapeLeadPoint_0.LiPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.First().LiPointOnShape;
                bevelCloseShapeLeadPoint_0.LeadOutPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LeadOutPoint;
                bevelCloseShapeLeadPoint_0.LoPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LoPointOnShape;
                bevelCloseShapeLeadPoint_0.LiloPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LiloPointOnShape;
                return true;
            }
            return false;
        }

        private bool TryBuildUpdated(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, List<CAMShapeTool> list_1, bool bool_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. DrawObjects])
                ?? throw new LeadPointFailedException();
            LeadPointsObjectsCollection.Add([.. closeShapeTool.CloseShapeParam.DrawingObjects]);
            closeShapeTool.IsOuterShape = IsOuterLead;
            UpdateLeadPointInput updateLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, list_1, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, null, updateLeadPointInput_0.MousePoint, updateLeadPointInput_0.Configuration)
            {
                OriginalSideCloseShape = updateLeadPointInput_0.OriginalSideCloseShape,
                BevelType = updateLeadPointInput_0.BevelType
            };
            UpdateLeadPointInput updateLeadPointInput_1 = updateLeadPointInput;
            if (LeadPointFactory.RecreateBevelLead(updateLeadPointInput_1, closeShapeTool, bool_0) is not BevelLeadPoint bevelLeadPoint)
            {
                return false;
            }
            bevelLeadPoint.SetLeadObject();
            bevelCloseShapeLeadPoint_0.BevelLeadPoints.Add(bevelLeadPoint);
            bevelCloseShapeLeadPoint_0.LeadInPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints.First().LeadInPoint;
            bevelCloseShapeLeadPoint_0.LiPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.First().LiPointOnShape;
            bevelCloseShapeLeadPoint_0.LeadOutPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LeadOutPoint;
            bevelCloseShapeLeadPoint_0.LoPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LoPointOnShape;
            bevelCloseShapeLeadPoint_0.LiloPointOnShape = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Last().LiloPointOnShape;
            return true;
        }

        private List<IDrawObject> StartShapesAtPoint(double double_0, ref UnitPoint unitPoint_0, ref bool bool_0)
        {
            List<IDrawObject> list = [.. DrawObjects];
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list, unitPoint_0, double_0);
            if (tuple == null)
            {
                return list;
            }
            int item = tuple.Item1;
            IDrawObject item2 = tuple.Item2;
            if (item2.ShapeParam.IsGeneratedObject())
            {
                return list;
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(item2);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(item2);
            if (unitPoint_0.IsConnected(startPoint, double_0))
            {
                return ShapeHelper.ReOrderShapes(item, list);
            }
            if (unitPoint_0.IsConnected(endPoint, double_0))
            {
                item = ShapeHelper.GetNextIndex(item, list.Count);
                return ShapeHelper.ReOrderShapes(item, list);
            }
            UnitPoint unitPoint = ShapeHelper.ProjectPointOntoShape(item2, unitPoint_0);
            if (unitPoint.IsEmpty)
            {
                return list;
            }
            List<IDrawObject>? list2 = SplitShapeAtPoint(unitPoint, item2);
            if (list2 != null && list2.Count != 0)
            {
                unitPoint_0 = unitPoint;
                bool_0 = true;
                if (!IsOuterLead)
                {
                    return ShapeHelper.ReOrderShapes(item, list);
                }
                item2 = list2.Last();
                list.RemoveAt(item);
                list.InsertRange(item, list2);
                item = list.IndexOf(item2);
                return ShapeHelper.ReOrderShapes(item, list);
            }
            return list;
        }

        private List<IDrawObject>? SplitShapeAtPoint(UnitPoint unitPoint_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null && !unitPoint_0.IsEmpty)
            {
                List<IDrawObject> list = [];
                switch (idrawObject_0)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool idrawObject_3 = curve;
                            CurveTool? curveTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_3) as CurveTool;
                            CurveTool? curveTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_3) as CurveTool;
                            (curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam.EndPoint = unitPoint_0;
                            (curveTool2 ?? throw new UnreachableException("curveTool2 has no value.")).CurveParam.StartPoint = unitPoint_0;
                            list.Add(curveTool);
                            list.Add(curveTool2);
                            break;
                        }
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            Arc3Tool idrawObject_2 = arc3;
                            Arc3Tool? arc3Tool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_2) as Arc3Tool;
                            Arc3Tool? arc3Tool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_2) as Arc3Tool;
                            (arc3Tool ?? throw new UnreachableException("arc3Tool has no value.")).Arc3Param.P1 = unitPoint_0;
                            (arc3Tool2 ?? throw new UnreachableException("arc3Tool2 has no value.")).Arc3Param.P3 = unitPoint_0;
                            list.Add(arc3Tool);
                            list.Add(arc3Tool2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool? idrawObject_4 = idrawObject_0 as LineTool;
                            LineTool? lineTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_4) as LineTool;
                            LineTool? lineTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_4) as LineTool;
                            (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.EndPoint = unitPoint_0;
                            (lineTool2 ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint = unitPoint_0;
                            list.Add(lineTool);
                            list.Add(lineTool2);
                            break;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint_0);
                            List<IDrawObject>? list4 = CircleHelper.ConvertCircleToCurves(circleTool, IsOuterLead, 2, double_2);
                            if (list4 != null && list4.Count > 0)
                            {
                                list4.Reverse();
                                list.AddRange(list4);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Arc2 }:
                        {
                            ArcTool? idrawObject_1 = idrawObject_0 as ArcTool;
                            ArcTool? arcTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1) as ArcTool;
                            ArcTool? arcTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1) as ArcTool;
                            (arcTool ?? throw new UnreachableException("arcTool has no value.")).ArcParam.EndPoint = unitPoint_0;
                            (arcTool2 ?? throw new UnreachableException("arcTool2 has no value.")).ArcParam.StartPoint = unitPoint_0;
                            list.Add(arcTool);
                            list.Add(arcTool2);
                            break;
                        }
                    case EllipseTool ellipse3 when ellipse3.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = ellipse3;
                            EllipseParameter ellipseParam = ellipseTool.EllipseParam;
                            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, unitPoint_0);
                            double double_ = num + 180.0;
                            EllipseParameter ellipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(num), ConversionHelper.DegressToRadians(double_))
                            {
                                IsGenerated = ellipseParam.IsGenerated,
                                IsConvertedToNormal = ellipseParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel),
                                IsLastCut = ellipseParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            EllipseTool ellipse = EllipseTool.GetEllipse(ellipseParameter);
                            EllipseParameter ellipseParameter2 = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(double_), ConversionHelper.DegressToRadians(num))
                            {
                                IsGenerated = ellipseParam.IsGenerated,
                                IsConvertedToNormal = ellipseParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel),
                                IsLastCut = ellipseParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            EllipseTool ellipse2 = EllipseTool.GetEllipse(ellipseParameter2);
                            List<IDrawObject> list2 = [ellipse, ellipse2];
                            List<IDrawObject> list3 = list2;
                            list3.Reverse();
                            list.AddRange(list3);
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
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0 = new(this)
            {
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            BevelLeadPoints.ForEach(bevelLeadPoint_0 =>
            {
                if (bevelLeadPoint_0 != null)
                {
                    bevelCloseShapeLeadPoint_0.BevelLeadPoints.Add((BevelLeadPoint)bevelLeadPoint_0.Clone());
                }
            });
            if (bevelCloseShapeLeadPoint_0.LeadPointsObjectsCollection != null)
            {
                LeadPointsObjectsCollection.ForEach(list_0 =>
                {
                    bevelCloseShapeLeadPoint_0.LeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            return bevelCloseShapeLeadPoint_0;
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return CollectDrawObjects([.. LeadPointsObjectsCollection], [.. BevelLeadPoints.OfType<LeadPoint>()]);
        }

        private static List<IDrawObject> CollectDrawObjects(List<List<IDrawObject>> list_0, List<LeadPoint> list_1)
        {
            List<IDrawObject> list_2 = [];
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == list_1.Count)
                {
                    list_1.ForEach(leadPoint_0 =>
                    {
                        list_2.AddRange([.. leadPoint_0.DrawObjects]);
                    });
                    return list_2;
                }
                List<List<IDrawObject>> list = [.. list_0];
                for (int num = 0; num < list.Count; num++)
                {
                    List<IDrawObject> list2 = list[num];
                    if (list2 != null && list2.Count != 0)
                    {
                        IDrawObject? drawObject = list2.FirstOrDefault(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting);
                        drawObject ??= list2.FirstOrDefault();
                        LeadPoint? leadPoint = LeadHelper.FindLeadPointOfShape(drawObject, list_1);
                        if (leadPoint != null)
                        {
                            list_2.AddRange([.. leadPoint.DrawObjects]);
                            _ = list_1.Remove(leadPoint);
                        }
                        else
                        {
                            list_2.AddRange(list2);
                        }
                        list.RemoveAt(num);
                        num--;
                    }
                }
                return list_2;
            }
            list_1.ForEach(leadPoint_0 =>
            {
                list_2.AddRange([.. leadPoint_0.DrawObjects]);
            });
            return list_2;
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

        public static LeadPoint? MirrorBevelLeadPoints(BevelCuttingType bevelCuttingType0, CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, Configuration configuration0, bool bool0, List<CAMShapeTool> list0, BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool1, camshapeTool0, list0, leadPointValidityInput_, null, configuration0)
            {
                BevelType = bevelCuttingType0,
                OriginalSideCloseShape = closeShapeTool0,
                IsAllowedToValidate = true
            };
            NewLeadPointInput newLeadPointInput2 = newLeadPointInput;
            newLeadPointInput2.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            bool flag = false;
            if (!bool0 && HasSideAndBevelTransition(closeShapeTool0))
            {
                flag = true;
            }
            try
            {
                MOldLeadPoint = bevelCloseShapeLeadPoint0;
                if (flag)
                {
                    newLeadPointInput2.BevelCutProcess = BevelCutProcessType.OnePiercing;
                }
                BevelCloseShapeLeadPoint result = new(newLeadPointInput2, bool0);
                MOldLeadPoint = null;
                return result;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool0);
                }
                MOldLeadPoint = null;
                return null;
            }
        }

        public static LeadPoint? RotateBevelLeadPoints(BevelCuttingType bevelCuttingType0, CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, Configuration configuration0, bool bool0, List<CAMShapeTool> list0, BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool1, camshapeTool0, list0, leadPointValidityInput_, null, configuration0)
            {
                BevelType = bevelCuttingType0,
                OriginalSideCloseShape = closeShapeTool0,
                IsAllowedToValidate = true
            };
            NewLeadPointInput newLeadPointInput2 = newLeadPointInput;
            newLeadPointInput2.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            bool flag = false;
            if (!bool0 && HasSideAndBevelTransition(closeShapeTool0))
            {
                flag = true;
            }
            try
            {
                MOldLeadPoint = bevelCloseShapeLeadPoint0;
                if (flag)
                {
                    newLeadPointInput2.BevelCutProcess = BevelCutProcessType.OnePiercing;
                }
                BevelCloseShapeLeadPoint result = new(newLeadPointInput2, bool0);
                MOldLeadPoint = null;
                return result;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool0);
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
            int int_ = toolPath.IndexOf(this);
            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            BevelLeadPoint leadPoint_ = (bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).BevelLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (BevelLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. bevelCloseShapeLeadPoint.BevelLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        bevelCloseShapeLeadPoint.BevelLeadPoints = [.. list.Cast<BevelLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. BevelLeadPoints.Cast<LeadPoint>()];
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return BevelLeadPoints.Any(bevelLeadPoint_0 => bevelLeadPoint_0.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
        }

    }
}
