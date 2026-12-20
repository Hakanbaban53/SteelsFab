using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class BevelCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(3, AsReference = true)]
        private List<NestedList<IDrawObject>> Proto_LeadPointsObjectsCollection;

        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public List<BevelLeadPoint> BevelLeadPoints { get; private set; }

        public List<List<IDrawObject>> LeadPointsObjectsCollection { get; private set; }

        private static BevelCloseShapeLeadPoint mOldLeadPoint { get; set; }

        public BevelCloseShapeLeadPoint()
        {
            BevelLeadPoints = new List<BevelLeadPoint>();
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
        }

        public BevelCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
            BevelLeadPoints = new List<BevelLeadPoint>();
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
        }

        public BevelCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
            : base(leadSettings_0, bool_0)
        {
            BevelLeadPoints = new List<BevelLeadPoint>();
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
            IsOuterLead = !bool_0;
            IsLiloPointOnShapeDifferent = false;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            if (bool_0)
            {
                CuttingDirection = CommonEnums.eRotationDirection.CCW;
            }
            else
            {
                CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
        }

        public BevelCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1 = true)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            IsOuterLead = !bool_0;
            Type = newLeadPointInput_0.BevelType;
            CamShape = targetCamShape;
            bool_1 = newLeadPointInput_0.BevelCutProcess.IsOnePiercing();
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput_0.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput_0.OriginalSideCloseShape, newLeadPointInput_0.BevelType);
            }
            if (flag)
            {
                if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput_0.OriginalSideCloseShape, newLeadPointInput_0.BevelType))
                {
                    flag = false;
                    DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                }
                else if (bool_1 && newLeadPointInput_0.OriginalSideCloseShape.IsOuterShape && LeadHelper.smethod_43(newLeadPointInput_0.OriginalSideCloseShape))
                {
                    DrawObjects = GetApplicableBevelObjectsForLeadGeneration(newLeadPointInput_0.OriginalSideCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId());
                }
                else
                {
                    DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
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
                    DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
                }
                else
                {
                    DrawObjects = ShapeHelper.ArrangeShapesInOrderAsPerReference(newLeadPointInput_0.OriginalSideCloseShape, DrawObjects);
                    if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
                    {
                        newLeadPointInput_0.OriginalSideCloseShape.UpdateParameterAsPerSide(DrawObjects);
                    }
                }
                newLeadPointInput_0.IsValid = method_7(this, newLeadPointInput_0, bool_0, nestedShapes, flag);
                newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
                if (!newLeadPointInput_0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            newLeadPointInput_0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0 = 0.0)
        {
            BevelLeadPoints = new List<BevelLeadPoint>();
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = updateLeadPointInput_0.OldLeadPoint as BevelCloseShapeLeadPoint;
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
            bool isAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
            bool bool_ = false;
            UnitPoint unitPoint_ = updateLeadPointInput_0.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput_0.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
                DrawObjects = method_9(double_0, ref unitPoint_, ref bool_);
                updateLeadPointInput_0.MousePoint = unitPoint_;
                updateLeadPointInput_0.IsValid = method_8(this, updateLeadPointInput_0, nestedShapes, bool_);
                updateLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput_0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput_0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        public BevelCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0)
        {
            BevelLeadPoints = new List<BevelLeadPoint>();
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = updateLeadPointInput_0.OldLeadPoint as BevelCloseShapeLeadPoint;
            OriginalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
            bool isAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
            bool bool_ = false;
            UnitPoint unitPoint_ = updateLeadPointInput_0.MousePoint;
            IsOuterLead = bevelCloseShapeLeadPoint.IsOuterLead;
            Type = updateLeadPointInput_0.BevelType;
            CamShape = targetCamShape;
            if (BevelShapeHelper.IsBevelAppliedOnEdges(OriginalSideCloseShape))
            {
                throw new LeadPointFailedException();
            }
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (DrawObjects != null && DrawObjects.Count != 0)
            {
                OriginalDrawObject = closeShapeTool;
                DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, (!IsOuterLead) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
                DrawObjects = method_9(0.0, ref unitPoint_, ref bool_);
                updateLeadPointInput_0.MousePoint = unitPoint_;
                updateLeadPointInput_0.IsValid = method_8(this, updateLeadPointInput_0, nestedShapes, bool_);
                updateLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
                if (!updateLeadPointInput_0.IsValid.Value)
                {
                    throw new LeadPointFailedException();
                }
                return;
            }
            updateLeadPointInput_0.AllBevelObjectsAreOccupiedForTransit = true;
            throw new LeadPointFailedException();
        }

        [ProtoBeforeSerialization]
        private void method_5()
        {
            if (LeadPointsObjectsCollection == null || LeadPointsObjectsCollection.Count <= 0)
            {
                return;
            }
            Proto_LeadPointsObjectsCollection = new List<NestedList<IDrawObject>>();
            foreach (List<IDrawObject> item in LeadPointsObjectsCollection)
            {
                Proto_LeadPointsObjectsCollection.Add(new NestedList<IDrawObject>
                {
                    List = item
                });
            }
        }

        [ProtoAfterDeserialization]
        private void method_6()
        {
            LeadPointsObjectsCollection = new List<List<IDrawObject>>();
            if (Proto_LeadPointsObjectsCollection == null || Proto_LeadPointsObjectsCollection.Count <= 0)
            {
                return;
            }
            foreach (NestedList<IDrawObject> item in Proto_LeadPointsObjectsCollection)
            {
                LeadPointsObjectsCollection.Add(item.List);
            }
        }

        private bool method_7(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0, List<CAMShapeTool> list_1, bool bool_1)
        {
            List<CloseShapeTool> list = BevelShapeHelper.smethod_14(DrawObjects);
            if (bool_1)
            {
                List<CloseShapeTool> splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(DrawObjects, OriginalSideCloseShape, newLeadPointInput_0.BevelType, bool_0, CuttingDirection);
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
                    LeadPointsObjectsCollection.Add(closeShapeTool.CloseShapeParam.DrawingObjects.ToList());
                    closeShapeTool.IsOuterShape = !bool_0;
                    NewLeadPointInput newLeadPointInput = new(closeShapeTool, newLeadPointInput_0.TargetCamShape, list_1, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                    newLeadPointInput.BevelType = newLeadPointInput_0.BevelType;
                    newLeadPointInput.LeadLocationStrategy = newLeadPointInput_0.LeadLocationStrategy;
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (!(LeadPointFactory.smethod_30(newLeadPointInput_1, closeShapeTool) is BevelLeadPoint bevelLeadPoint))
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

        private bool method_8(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, List<CAMShapeTool> list_1, bool bool_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects.ToList());
            LeadPointsObjectsCollection.Add(closeShapeTool.CloseShapeParam.DrawingObjects.ToList());
            closeShapeTool.IsOuterShape = IsOuterLead ? true : false;
            UpdateLeadPointInput updateLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, list_1, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, null, updateLeadPointInput_0.MousePoint, updateLeadPointInput_0.Configuration);
            updateLeadPointInput.OriginalSideCloseShape = updateLeadPointInput_0.OriginalSideCloseShape;
            updateLeadPointInput.BevelType = updateLeadPointInput_0.BevelType;
            UpdateLeadPointInput updateLeadPointInput_1 = updateLeadPointInput;
            if (!(LeadPointFactory.smethod_31(updateLeadPointInput_1, closeShapeTool, bool_0) is BevelLeadPoint bevelLeadPoint))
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

        private List<IDrawObject> method_9(double double_0, ref UnitPoint unitPoint_0, ref bool bool_0)
        {
            List<IDrawObject> list = DrawObjects.ToList();
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list, unitPoint_0, double_0);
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
            UnitPoint unitPoint = ShapeHelper.smethod_92(item2, unitPoint_0, double_0);
            if (unitPoint.IsEmpty)
            {
                return list;
            }
            List<IDrawObject> list2 = method_10(unitPoint, item2);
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

        private List<IDrawObject> method_10(UnitPoint unitPoint_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null && !unitPoint_0.IsEmpty)
            {
                List<IDrawObject> list = new();
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool idrawObject_3 = idrawObject_0 as CurveTool;
                            CurveTool curveTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_3) as CurveTool;
                            CurveTool curveTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_3) as CurveTool;
                            curveTool.CurveParam.EndPoint = unitPoint_0;
                            curveTool2.CurveParam.StartPoint = unitPoint_0;
                            list.Add(curveTool);
                            list.Add(curveTool2);
                            break;
                        }
                    case CommonEnums.eShape.Arc3:
                        {
                            Arc3Tool idrawObject_2 = idrawObject_0 as Arc3Tool;
                            Arc3Tool arc3Tool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_2) as Arc3Tool;
                            Arc3Tool arc3Tool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_2) as Arc3Tool;
                            arc3Tool.Arc3Param.P1 = unitPoint_0;
                            arc3Tool2.Arc3Param.P3 = unitPoint_0;
                            list.Add(arc3Tool);
                            list.Add(arc3Tool2);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool idrawObject_4 = idrawObject_0 as LineTool;
                            LineTool lineTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_4) as LineTool;
                            LineTool lineTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_4) as LineTool;
                            lineTool.LineParam.EndPoint = unitPoint_0;
                            lineTool2.LineParam.StartPoint = unitPoint_0;
                            list.Add(lineTool);
                            list.Add(lineTool2);
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleTool circleTool = idrawObject_0 as CircleTool;
                            double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint_0);
                            List<IDrawObject> list4 = CircleHelper.ConvertCircleToCurves(circleTool, IsOuterLead, 2, double_2);
                            if (list4 != null && list4.Count > 0)
                            {
                                list4.Reverse();
                                list.AddRange(list4);
                            }
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Arc2:
                        {
                            ArcTool idrawObject_1 = idrawObject_0 as ArcTool;
                            ArcTool arcTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1) as ArcTool;
                            ArcTool arcTool2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1) as ArcTool;
                            arcTool.ArcParam.EndPoint = unitPoint_0;
                            arcTool2.ArcParam.StartPoint = unitPoint_0;
                            list.Add(arcTool);
                            list.Add(arcTool2);
                            break;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            EllipseTool ellipseTool = idrawObject_0 as EllipseTool;
                            EllipseParameter ellipseParam = ellipseTool.EllipseParam;
                            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, unitPoint_0);
                            double double_ = num + 180.0;
                            EllipseParameter ellipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(num), ConversionHelper.DegressToRadians(double_));
                            ellipseParameter.IsGenerated = ellipseParam.IsGenerated;
                            ellipseParameter.IsConvertedToNormal = ellipseParam.IsConvertedToNormal;
                            ellipseParameter.Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel);
                            ellipseParameter.IsLastCut = ellipseParam.IsLastCut;
                            ellipseParameter.CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone();
                            EllipseTool ellipse = EllipseTool.GetEllipse(ellipseParameter);
                            EllipseParameter ellipseParameter2 = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle, ConversionHelper.DegressToRadians(double_), ConversionHelper.DegressToRadians(num));
                            ellipseParameter2.IsGenerated = ellipseParam.IsGenerated;
                            ellipseParameter2.IsConvertedToNormal = ellipseParam.IsConvertedToNormal;
                            ellipseParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(ellipseParam.Bevel);
                            ellipseParameter2.IsLastCut = ellipseParam.IsLastCut;
                            ellipseParameter2.CutEdgeNotCutEdgeInfo = ellipseParam.CutEdgeNotCutEdgeInfo.Clone();
                            EllipseTool ellipse2 = EllipseTool.GetEllipse(ellipseParameter2);
                            List<IDrawObject> list2 = new();
                            list2.Add(ellipse);
                            list2.Add(ellipse2);
                            List<IDrawObject> list3 = list2;
                            list3.Reverse();
                            list.AddRange(list3);
                            break;
                        }
                }
                return list;
            }
            return null;
        }

        protected override LeadPoint CloneMember()
        {
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0 = new(this);
            bevelCloseShapeLeadPoint_0.OriginalSideCloseShape = OriginalSideCloseShape;
            BevelLeadPoints.ForEach((BevelLeadPoint bevelLeadPoint_0) =>
            {
                if (bevelLeadPoint_0 != null)
                {
                    bevelCloseShapeLeadPoint_0.BevelLeadPoints.Add(bevelLeadPoint_0.Clone() as BevelLeadPoint);
                }
            });
            if (bevelCloseShapeLeadPoint_0.LeadPointsObjectsCollection != null)
            {
                LeadPointsObjectsCollection.ForEach((List<IDrawObject> list_0) =>
                {
                    bevelCloseShapeLeadPoint_0.LeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            return bevelCloseShapeLeadPoint_0;
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return method_11(LeadPointsObjectsCollection.ToList(), BevelLeadPoints.OfType<LeadPoint>().ToList());
        }

        private List<IDrawObject> method_11(List<List<IDrawObject>> list_0, List<LeadPoint> list_1)
        {
            List<IDrawObject> list_2 = new();
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == list_1.Count)
                {
                    list_1.ForEach((LeadPoint leadPoint_0) =>
                    {
                        list_2.AddRange(leadPoint_0.DrawObjects.ToList());
                    });
                    return list_2;
                }
                List<List<IDrawObject>> list = list_0.ToList();
                for (int num = 0; num < list.Count; num++)
                {
                    List<IDrawObject> list2 = list[num];
                    if (list2 != null && list2.Count != 0)
                    {
                        IDrawObject drawObject = list2.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting);
                        if (drawObject == null)
                        {
                            drawObject = list2.FirstOrDefault();
                        }
                        LeadPoint leadPoint = LeadHelper.smethod_102(drawObject, list_1);
                        if (leadPoint != null)
                        {
                            list_2.AddRange(leadPoint.DrawObjects.ToList());
                            list_1.Remove(leadPoint);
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
            list_1.ForEach((LeadPoint leadPoint_0) =>
            {
                list_2.AddRange(leadPoint_0.DrawObjects.ToList());
            });
            return list_2;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint leadPoint = null;
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, bevelLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.eDrawingColorType> leadPointIDrawObj in bevelLeadPoint.GetLeadPointIDrawObjs())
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

        public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            UnitPoint liPointOnShape = LiPointOnShape;
            LiPointOnShape = LoPointOnShape;
            LoPointOnShape = liPointOnShape;
            foreach (BevelLeadPoint bevelLeadPoint in BevelLeadPoints)
            {
                if (!bevelLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        public static LeadPoint MirrorBevelLeadPoints(BevelCuttingType bevelCuttingType_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.BevelType = bevelCuttingType_0;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_0;
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_1;
            newLeadPointInput.NestedShapes = list_0;
            NewLeadPointInput newLeadPointInput2 = newLeadPointInput;
            newLeadPointInput2.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            bool flag = false;
            if (!bool_0 && smethod_3(closeShapeTool_0))
            {
                flag = true;
            }
            try
            {
                mOldLeadPoint = bevelCloseShapeLeadPoint_0;
                if (flag)
                {
                    newLeadPointInput2.BevelCutProcess = BevelCutProcessType.OnePiercing;
                }
                BevelCloseShapeLeadPoint result = new(newLeadPointInput2, bool_0, flag);
                mOldLeadPoint = null;
                return result;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                mOldLeadPoint = null;
                return null;
            }
        }

        public static LeadPoint RotateBevelLeadPoints(BevelCuttingType bevelCuttingType_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.BevelType = bevelCuttingType_0;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_0;
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_1;
            newLeadPointInput.NestedShapes = list_0;
            NewLeadPointInput newLeadPointInput2 = newLeadPointInput;
            newLeadPointInput2.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            bool flag = false;
            if (!bool_0 && smethod_3(closeShapeTool_0))
            {
                flag = true;
            }
            try
            {
                mOldLeadPoint = bevelCloseShapeLeadPoint_0;
                if (flag)
                {
                    newLeadPointInput2.BevelCutProcess = BevelCutProcessType.OnePiercing;
                }
                BevelCloseShapeLeadPoint result = new(newLeadPointInput2, bool_0, flag);
                mOldLeadPoint = null;
                return result;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                mOldLeadPoint = null;
                return null;
            }
        }

        internal static BevelCloseShapeLeadPoint smethod_25()
        {
            return mOldLeadPoint;
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            int int_ = toolPath.IndexOf(this);
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            BevelLeadPoint leadPoint_ = bevelCloseShapeLeadPoint.BevelLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (BevelLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = bevelCloseShapeLeadPoint.BevelLeadPoints.Cast<LeadPoint>().ToList();
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        bevelCloseShapeLeadPoint.BevelLeadPoints = list.Cast<BevelLeadPoint>().ToList();
                        LeadHelper.smethod_91(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.smethod_91(camCanvas, toolPath, this, bevelCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return BevelLeadPoints.Cast<LeadPoint>().ToList();
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return BevelLeadPoints.Any((BevelLeadPoint bevelLeadPoint_0) => bevelLeadPoint_0.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
        }

    }
}
