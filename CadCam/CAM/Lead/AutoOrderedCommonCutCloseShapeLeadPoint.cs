using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class AutoOrderedCommonCutCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(2, AsReference = true)]
        public List<AutoOrderedCommonCutLeadPoint> AutoOrderedCommonCutLeadPoints { get; private set; }

        [ProtoMember(3)]
        public Dictionary<string, int> PartQtyDetails { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<string> ParticipatedCamShapesUniqueIds { get; set; }

        [field: ProtoMember(1)]
        [LegacyName("mIsSliceCut")]
        public bool IsSliceCut { get; set; }

        public static CamCanvas? CurrentCanvas { get; set; }

        public AutoOrderedCommonCutCloseShapeLeadPoint()
        {
            AutoOrderedCommonCutLeadPoints = [];
            PartQtyDetails = [];
            ParticipatedCamShapesUniqueIds = [];
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
            AutoOrderedCommonCutLeadPoints = [];
            PartQtyDetails = [];
            ParticipatedCamShapesUniqueIds = [];
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
            : base(leadSettings_0, bool_0)
        {
            AutoOrderedCommonCutLeadPoints = [];
            PartQtyDetails = [];
            ParticipatedCamShapesUniqueIds = [];
            IsLiloPointOnShapeDifferent = true;
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = bool_0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            _ = newLeadPointInput_0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            IsOuterLead = true;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            newLeadPointInput_0.IsValid = TryCreateLead(this, newLeadPointInput_0);
            newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, bool bool_0)
            : this(newLeadPointManuallyInput_0.GetLeadSettings(), bool_0)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput_0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput_0.RequireTargetCloseShape();
            _ = newLeadPointManuallyInput_0.MousePoint;
            _ = newLeadPointManuallyInput_0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointManuallyInput_0.IsAllowedToValidate;
            IsOuterLead = true;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            closeShapeTool.LeadPoint = this;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            newLeadPointManuallyInput_0.IsValid = TryCreateLead(this, newLeadPointManuallyInput_0);
            newLeadPointManuallyInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointManuallyInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, UnitPoint unitPoint_0)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            _ = newLeadPointInput_0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            newLeadPointInput_0.IsValid = TryMoveLead(this, newLeadPointInput_0, unitPoint_0);
            newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private static List<CloseShapeTool> GroupConnectedShapes(List<IDrawObject> drawingObjects)
        {
            List<IDrawObject> list = [.. drawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.MicroJoint)];
            if (list.Count == 0)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawingObjects], bool0: true)
                    ?? throw new InvalidOperationException("A non-empty common-cut shape list must produce a close shape.");
                List<CloseShapeTool> list2 = [item];
                return list2;
            }
            List<IDrawObject> list3 = [.. drawingObjects];
            for (int num = 0; num < list.Count; num++)
            {
                int num2 = list3.IndexOf(list[num]);
                List<IDrawObject> list4 = [.. list3.Skip(num2 + 1)];
                list4.AddRange([.. list3.Take(num2)]);
                list3 = list4;
            }
            drawingObjects = list3;
            if (drawingObjects.Count == 0)
            {
                return [];
            }
            if (drawingObjects.Count == 1)
            {
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes([.. drawingObjects], bool0: true)
                    ?? throw new InvalidOperationException("A non-empty common-cut shape list must produce a close shape.");
                List<CloseShapeTool> list5 = [item2];
                return list5;
            }
            List<CloseShapeTool> list6 = [];
            List<IDrawObject> list7 = [];
            double meetTolerance = CommonConstants.MeetTolerance;
            for (int index = 0; index < drawingObjects.Count - 1; index++)
            {
                IDrawObject drawObject = drawingObjects[index];
                IDrawObject drawObject2 = drawingObjects[index + 1];
                list7.Add(drawObject);
                List<UnitPoint> source = [.. drawObject.ShapeParam.Points];
                List<UnitPoint> source2 = [.. drawObject2.ShapeParam.Points];
                if (!source.First().EqualsInPrecision(source2.First(), meetTolerance) && !source.First().EqualsInPrecision(source2.Last(), meetTolerance) && !source.Last().EqualsInPrecision(source2.First(), meetTolerance) && !source.Last().EqualsInPrecision(source2.Last(), meetTolerance))
                {
                    CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes([.. list7], bool0: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    list6.Add(item3);
                    list7.Clear();
                    if (index + 1 == drawingObjects.Count - 1)
                    {
                        list7.Add(drawObject2);
                        CloseShapeTool item4 = CloseShapeTool.CreateCloseShapeFromShapes([.. list7], bool0: true)
                            ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                        list6.Add(item4);
                        list7.Clear();
                        break;
                    }
                }
                else if (index + 1 == drawingObjects.Count - 1)
                {
                    list7.Add(drawObject2);
                    CloseShapeTool item5 = CloseShapeTool.CreateCloseShapeFromShapes([.. list7], bool0: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    list6.Add(item5);
                    list7.Clear();
                    break;
                }
            }
            _ = new List<double>();
            return [.. list6];
        }

        private static List<CloseShapeTool> GroupCommonCutShapes(List<IDrawObject> list_0)
        {
            if (list_0.Count == 0)
            {
                return [];
            }
            List<IDrawObject> list = [.. list_0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            if (list.Count == 0)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. list_0], bool0: true)
                    ?? throw new InvalidOperationException("A common-cut group must not be empty.");
                List<CloseShapeTool> list2 = [item];
                return list2;
            }
            List<IDrawObject> list3 = [.. list_0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)];
            list_0 = list3;
            if (list_0.Count == 0)
            {
                return [];
            }
            List<CloseShapeTool> list4 = [];
            List<IDrawObject> list5 = [];
            double meetTolerance = CommonConstants.MeetTolerance;
            for (int num = 0; num < list_0.Count - 1; num++)
            {
                IDrawObject drawObject = list_0[num];
                IDrawObject drawObject2 = list_0[num + 1];
                list5.Add(drawObject);
                List<UnitPoint> source = [.. drawObject.ShapeParam.Points];
                List<UnitPoint> source2 = [.. drawObject2.ShapeParam.Points];
                if (!source.First().EqualsInPrecision(source2.First(), meetTolerance) && !source.First().EqualsInPrecision(source2.Last(), meetTolerance) && !source.Last().EqualsInPrecision(source2.First(), meetTolerance) && !source.Last().EqualsInPrecision(source2.Last(), meetTolerance))
                {
                    CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes([.. list5], bool0: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    list4.Add(item2);
                    list5.Clear();
                    if (num + 1 == list_0.Count - 1)
                    {
                        list5.Add(drawObject2);
                        CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes([.. list5], bool0: true)
                            ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                        list4.Add(item3);
                        list5.Clear();
                        break;
                    }
                }
                else if (num + 1 == list_0.Count - 1)
                {
                    list5.Add(drawObject2);
                    CloseShapeTool item4 = CloseShapeTool.CreateCloseShapeFromShapes([.. list5], bool0: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    list4.Add(item4);
                    list5.Clear();
                    break;
                }
            }
            return list4;
        }

        private bool TryCreateLead(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, bool0: true)
                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
            autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(list_);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
            List<CloseShapeTool> list = GroupConnectedShapes(closeShapeTool.CloseShapeParam.DrawingObjects);
            List<CloseShapeTool> list2 = [.. from closeShapeTool_0 in list
                                          orderby closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].X, closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].Y descending
                                          select closeShapeTool_0];
            for (int num = 0; num < list2.Count; num++)
            {
                CloseShapeTool closeShape = list[num];
                List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects, bool0: true);
                drawObjects = GetOrderedShapeForCommoncutCutting(drawObjects);
                closeShape = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, bool0: true)
                    ?? throw new InvalidOperationException("Ordered common-cut shapes must not be empty.");
                NewLeadPointInput newLeadPointInput = new(closeShape, newLeadPointInput_0.TargetCamShape, [], newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = OriginalDrawObject as CloseShapeTool
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                List<CloseShapeTool> list3 = [closeShapeTool];
                List<CloseShapeTool> list_3 = list3;
                List<IDrawObject>? commonCutShapes = GetCommonCutShapes(list_3);
                if (LeadPointFactory.CreateAutoOrderedCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, newLeadPointInput_1, this, closeShape, commonCutShapes) is AutoOrderedCommonCutLeadPoint item)
                {
                    autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Add(item);
                }
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count != 0)
            {
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                base.SetLeadObject();
                return true;
            }
            return false;
        }

        private bool TryMoveLead(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput_0, UnitPoint point)
        {
            CamCanvas currentCanvas = CurrentCanvas
                ?? throw new InvalidOperationException("A CAM canvas must be active to update an automatic common cut.");
            bool flag = DrawObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, bool0: true)
                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(list_);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
            IDrawObject? drawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = [];
            for (int num = 0; num < list_.Count; num++)
            {
                IDrawObject drawObject2 = list_[num];
                if (drawObject2 == null)
                {
                    continue;
                }
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (curve.PointInObject(currentCanvas, point))
                        {
                            drawObject = drawObject2;
                            _ = drawObject2.ShapeParam.Points[0];
                            _ = drawObject2.ShapeParam.Points[1];
                            CurveTool? curveTool = curve;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, point, 0.0001);
                        }
                        break;
                    case LineTool lineTool when lineTool.PointInObject(currentCanvas, point):
                        if (lineTool.PointInObject(currentCanvas, point))
                        {
                            drawObject = drawObject2;
                            UnitPoint start = drawObject2.ShapeParam.Points[0];
                            UnitPoint end = drawObject2.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, bool0: false);
                        }
                        break;
                    default:
                        break;
                }
                if (drawObject != null)
                {
                    break;
                }
            }
            if (drawObject != null && !(unitPoint == UnitPoint.Empty))
            {
                List<LoopDetails> list_2 = [];
                if (flag)
                {
                    list_2 = LeadHelper.GetLoopDetails(closeShape);
                    LeadHelper.RemoveLoops(list_2, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, list_);
                }
                LoopDetails? loopDetails = null;
                loopDetails = (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop) ? LeadHelper.FindLoopBasedOnPoint(point, list_2, currentCanvas.CoOrdinateSys.GetHitWidth()) : LeadHelper.FindLoopBasedOnLoopObject(drawObject, list_2);
                LeadHelper.AddLoops(list_2, loopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.AddLoops(list_2, loopDetails, list_);
                if (loopDetails != null && list_.Count > loopDetails.Index)
                {
                    drawObject = list_[loopDetails.Index];
                    unitPoint = loopDetails.MeetPoint;
                }
                DrawObjects.Clear();
                DrawObjects.AddRange(list_);
                bool flag2 = false;
                bool flag3 = false;
                if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                {
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        if (drawObject is not LineTool lineTool)
                        {
                            return false;
                        }
                        if (!lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint) && !lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint))
                        {
                            flag2 = true;
                            IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
                            drawObject3.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(drawObject3);
                            IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
                            drawObject4.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(drawObject4);
                        }
                        else
                        {
                            flag3 = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool2 = (CurveTool)drawObject;
                        if (!curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint) && !curveTool2.CurveParam.EndPoint.EqualsInPrecision4(unitPoint))
                        {
                            flag2 = true;
                            CurveParameter shapeParam = new(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, curveTool2.CurveParam.StartPoint, unitPoint, curveTool2.CurveParam.Direction);
                            IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                            drawObject5.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(drawObject5);
                            CurveParameter shapeParam2 = new(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, unitPoint, curveTool2.CurveParam.EndPoint, curveTool2.CurveParam.Direction);
                            IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2);
                            drawObject6.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(drawObject6);
                        }
                        else
                        {
                            flag3 = curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint);
                        }
                    }
                }
                int drawObjectIndex = DrawObjects.IndexOf(drawObject);
                List<IDrawObject> list2 = [];
                if (flag2)
                {
                    list2.Add(list.Last());
                    if (drawObjectIndex != DrawObjects.Count - 1)
                    {
                        list2.AddRange(DrawObjects.Skip(drawObjectIndex + 1));
                    }
                    if (drawObjectIndex > 0)
                    {
                        list2.AddRange(DrawObjects.Take(drawObjectIndex));
                    }
                    list2.Add(list.First());
                }
                else
                {
                    if (!flag3)
                    {
                        while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            drawObjectIndex = (drawObjectIndex != DrawObjects.Count - 1) ? (drawObjectIndex + 1) : 0;
                            drawObject = DrawObjects[drawObjectIndex];
                        }
                    }
                    list2.Add(drawObject);
                    if (drawObjectIndex != DrawObjects.Count - 1)
                    {
                        list2.AddRange(DrawObjects.Skip(drawObjectIndex + 1));
                    }
                    if (drawObjectIndex > 0)
                    {
                        list2.AddRange(DrawObjects.Take(drawObjectIndex));
                    }
                }
                DrawObjects = list2;
                List<CloseShapeTool> closeShapes = GroupCommonCutShapes(DrawObjects);
                int num3 = 0;
                while (true)
                {
                    if (num3 < closeShapes.Count)
                    {
                        CloseShapeTool closeShapeTool3 = closeShapes[num3];
                        List<IDrawObject> list_3 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects, bool0: true);
                        list_3 = GetOrderedShapeForCommoncutCutting(list_3);
                        closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list_3, bool0: true)
                            ?? throw new InvalidOperationException("Ordered common-cut shapes must not be empty.");
                        NewLeadPointInput newLeadPointInput_1 = new(closeShapeTool3, newLeadPointInput_0.TargetCamShape, [], newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        if (LeadPointFactory.CreateAutoOrderedCommonCutChildLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint, closeShapeTool3) is not AutoOrderedCommonCutLeadPoint item)
                        {
                            break;
                        }
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Add(item);
                        num3++;
                        continue;
                    }
                    autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                    autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                    autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                    autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                    base.SetLeadObject();
                    return true;
                }
                LeadHelper.AddLoops(list_2, null, DrawObjects);
                return false;
            }
            return false;
        }

        protected override LeadPoint CloneMember()
        {
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(this)
            {
                IsSliceCut = IsSliceCut
            };
            AutoOrderedCommonCutLeadPoints.ForEach(autoOrderedCommonCutLeadPoint =>
            {
                if (autoOrderedCommonCutLeadPoint != null)
                {
                    if (autoOrderedCommonCutLeadPoint.Clone() is AutoOrderedCommonCutLeadPoint clone)
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Add(clone);
                    }
                }
            });
            if (PartQtyDetails != null)
            {
                autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails = PartQtyDetails.ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            }
            if (ParticipatedCamShapesUniqueIds != null)
            {
                autoOrderedCommonCutCloseShapeLeadPoint.ParticipatedCamShapesUniqueIds = [.. ParticipatedCamShapesUniqueIds];
            }
            return autoOrderedCommonCutCloseShapeLeadPoint;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint? leadPoint = null;
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, autoOrderedCommonCutLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(line, CommonEnums.EDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> leadPointIDrawObj in autoOrderedCommonCutLeadPoint.GetLeadPointIDrawObjs())
                {
                    yield return leadPointIDrawObj;
                }
                leadPoint = autoOrderedCommonCutLeadPoint;
            }
        }

        public override void SetLeadObject()
        {
            base.SetLeadObject();
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
            {
                autoOrderedCommonCutLeadPoint.SetLeadObject();
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
            {
                if (!autoOrderedCommonCutLeadPoint.Move(offset))
                {
                    return false;
                }
            }
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            int num = 0;
            while (true)
            {
                if (num < AutoOrderedCommonCutLeadPoints.Count)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = AutoOrderedCommonCutLeadPoints[num];
                    if (autoOrderedCommonCutLeadPoint != null && !autoOrderedCommonCutLeadPoint.Rotate(degree, refPoint))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return base.Rotate(degree, refPoint);
            }
            return false;
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            (LoPointOnShape, LiPointOnShape) = (LiPointOnShape, LoPointOnShape);
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
            {
                if (!autoOrderedCommonCutLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        public static List<IDrawObject> GetOrderedShapeForCommoncutCutting(IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [.. list0.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            List<IDrawObject> list2 = [.. list0];
            for (int num = 0; num < list.Count; num++)
            {
                int num2 = list2.IndexOf(list[num]);
                List<IDrawObject> list3 = [.. list2.Skip(num2 + 1)];
                list3.AddRange([.. list2.Take(num2)]);
                list2 = list3;
            }
            return list2;
        }

        private static List<IDrawObject>? GetCommonCutShapes(List<CloseShapeTool> closeShapes)
        {
            if (closeShapes != null && closeShapes.Count != 0)
            {
                List<IDrawObject> list = [];
                for (int i = 0; i < closeShapes.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closeShapes[i];
                    if (closeShapeTool != null)
                    {
                        list.AddRange([.. closeShapeTool.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)]);
                    }
                }
                return list;
            }
            return null;
        }

        internal static bool TryCreateLeadOnCanvas(CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0)
        {
            List<CloseShapeTool>? list = SplitOverlappingContours(list_0);
            if (list != null && list.Count != 0)
            {
                List<IDrawObject>? commonCutShapes = GetCommonCutShapes(list_0);
                CloseShapeTool closeShapeTool = list.Last();
                List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool0: true);
                ShapeHelper.ConnectShapes(ref list_2);
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_2, [CommonEnums.EOperationMode.Loop]);
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref list_2);
                }
                autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut = true;
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(list_2);
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_2);
                list[^1] = closeShapeTool;
                List<CloseShapeTool> list2 = [];
                List<Tuple<CloseShapeTool, List<CloseShapeTool>>> list3 = [];
                int num = 0;
                while (true)
                {
                    if (num < list.Count)
                    {
                        CloseShapeTool closeShapeTool_0 = list[num];
                        List<IDrawObject> list4 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: true);
                        if (num == list.Count - 1)
                        {
                            if (!unitPoint_0.IsEmpty && camCanvas != null)
                            {
                                IDrawObject? drawObject = list4.FirstOrDefault(idrawObject_0 => idrawObject_0.PointInObject(camCanvas, unitPoint_0));
                                if (drawObject == null)
                                {
                                    break;
                                }
                                UnitPoint unitPoint_1 = unitPoint_0;
                                switch (drawObject.ObjectType)
                                {
                                    case CommonEnums.EShape.Curve:
                                        {
                                            if (drawObject.ShapeParam is not CurveParameter curveParameter)
                                            {
                                                break;
                                            }
                                            unitPoint_1 = CircleHelper.NearestPointOnCircle(curveParameter.CenterPoint, curveParameter.Radius, unitPoint_0, 0.0);
                                            break;
                                        }
                                    case CommonEnums.EShape.Line:
                                        {
                                            if (drawObject.ShapeParam is not LineParameter lineParameter)
                                            {
                                                break;
                                            }
                                            UnitPoint start = lineParameter.StartPoint;
                                            UnitPoint end = lineParameter.EndPoint;
                                            unitPoint_1 = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref unitPoint_1, bool0: false);
                                            break;
                                        }
                                    case CommonEnums.EShape.Circle:
                                        {
                                            if (drawObject.ShapeParam is not CircleParameter circleParameter)
                                            {
                                                break;
                                            }
                                            unitPoint_1 = CircleHelper.NearestPointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint_0, 0.0);
                                            break;
                                        }
                                    case CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                        CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or
                                        CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                        CommonEnums.EShape.LineUsingInputDialog or
                                        CommonEnums.EShape.CircleUsingInputDialog or
                                        CommonEnums.EShape.PolygonUsingInputDialog or
                                        CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                        CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                        CommonEnums.EShape.CommonCutLeadGuide or
                                        CommonEnums.EShape.CommonCutLeadDirectionGuide or
                                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                        CommonEnums.EShape.TextMark:
                                    default:
                                        break;
                                }
                                List<IDrawObject> list5 = ShapeHelper.SplitObject(unitPoint_1, drawObject);
                                int count = list4.IndexOf(drawObject);
                                IEnumerable<IDrawObject> collection = list4.Take(count);
                                List<IDrawObject> list6 = [.. list4.Skip(count)];
                                list6.AddRange(collection);
                                list6.RemoveAt(0);
                                list6.Insert(0, list5.Last());
                                list5.RemoveAt(list5.Count - 1);
                                if (list5.Count > 0)
                                {
                                    list6.AddRange(list5);
                                }
                                list4.Clear();
                                list4.AddRange(list6);
                            }
                            else
                            {
                                List<IDrawObject> rightBottomObjects = CuttingOrderHelper.GetRightBottomObjects(list4);
                                rightBottomObjects = [.. from idrawObject_0 in rightBottomObjects
                                                      orderby ShapeHelper.GetStartPoint(idrawObject_0).XWhole descending, ShapeHelper.GetStartPoint(idrawObject_0).YWhole
                                                      select idrawObject_0];
                                if (rightBottomObjects != null && rightBottomObjects.Count > 0)
                                {
                                    int num2 = list4.IndexOf(rightBottomObjects[0]);
                                    if (num2 > -1)
                                    {
                                        List<IDrawObject> list7 = [.. list4.Skip(num2)];
                                        List<IDrawObject> collection2 = [.. list4.Take(num2)];
                                        list4 = list7;
                                        list4.AddRange(collection2);
                                    }
                                }
                            }
                        }
                        List<List<IDrawObject>> list8 = MicroJointHelper.Smethod13(list4);
                        List<CloseShapeTool> list9 = [];
                        for (int num3 = 0; num3 < list8.Count; num3++)
                        {
                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. list8[num3].Cast<IDrawObject>()], bool0: true);
                            if (closeShapeFromShapes is null)
                            {
                                continue;
                            }
                            closeShapeFromShapes.IsOuterShape = closeShapeTool_0.IsOuterShape;
                            list9.Add(closeShapeFromShapes);
                            list2.Add(closeShapeFromShapes);
                        }
                        if (!list3.Exists(tuple_0 => tuple_0.Item1 == closeShapeTool_0))
                        {
                            list3.Add(Tuple.Create(closeShapeTool_0, list9));
                        }
                        num++;
                        continue;
                    }
                    list = list2;
                    List<CloseShapeTool> list10 = [];
                    for (int num4 = 0; num4 < list.Count; num4++)
                    {
                        CloseShapeTool closeShapeTool3 = list[num4];
                        if (closeShapeTool3 != null && !closeShapeTool3.IsOuterShape)
                        {
                            list10.Add(closeShapeTool3);
                            list.RemoveAt(num4);
                            num4--;
                        }
                    }
                    if (list10 != null && list10.Count > 0)
                    {
                        list.InsertRange(0, list10);
                    }
                    for (int num5 = 0; num5 < list.Count; num5++)
                    {
                        CloseShapeTool closeShapeTool_1 = list[num5];
                        NewLeadPointInput newLeadPointInput = new(closeShapeTool_1, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        if (closeShapeTool_1.IsOuterShape)
                        {
                            newLeadPointInput.OriginalSideCloseShape = closeShapeTool;
                        }
                        else if (list3 != null)
                        {
                            Tuple<CloseShapeTool, List<CloseShapeTool>>? tuple = list3.FirstOrDefault(tuple_0 => tuple_0.Item2.FirstOrDefault(closeShapeTool4 => closeShapeTool4 == closeShapeTool_1) != null);
                            if (tuple != null)
                            {
                                newLeadPointInput.OriginalSideCloseShape = tuple.Item1;
                            }
                        }
                        if (LeadPointFactory.CreateAutoOrderedCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, closeShapeTool_1, commonCutShapes) is AutoOrderedCommonCutLeadPoint item)
                        {
                            autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Add(item);
                        }
                    }
                    if (autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count != 0)
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
                        autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                        autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                        autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                        autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                        autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                        autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                        return true;
                    }
                    return false;
                }
                return false;
            }
            return false;
        }

        private static List<CloseShapeTool> OrderByConnection(List<CloseShapeTool> closeShapes)
        {
            if (closeShapes.Count == 0)
            {
                return closeShapes;
            }
            CloseShapeTool closeShapeTool = closeShapes[0];
            List<CloseShapeTool> list = [closeShapeTool];
            closeShapes.RemoveAt(0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(closeShapeTool.CloseShapeParam.DrawingObjects.Last());
            while (closeShapes.Count > 0)
            {
                List<double> startDistances = closeShapes.ConvertAll(contour =>
                    PointHelper.Distance(ShapeHelper.GetStartPoint(contour.CloseShapeParam.DrawingObjects[0]), endPoint));
                List<double> endDistances = closeShapes.ConvertAll(contour =>
                    PointHelper.Distance(ShapeHelper.GetEndPoint(contour.CloseShapeParam.DrawingObjects[^1]), endPoint));
                int startIndex = startDistances.IndexOf(startDistances.Min());
                int endIndex = endDistances.IndexOf(endDistances.Min());
                int index = startIndex;
                CloseShapeTool closeShape = closeShapes[startIndex];
                if (endDistances[endIndex] < startDistances[startIndex])
                {
                    closeShape = closeShapes[endIndex];
                    List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
                    ShapeHelper.ReverseShapes(ref drawObjects);
                    index = endIndex;
                }
                list.Add(closeShape);
                closeShapes.RemoveAt(index);
                endPoint = ShapeHelper.GetEndPoint(closeShape.CloseShapeParam.DrawingObjects.Last());
            }
            return list;
        }

        private static List<CloseShapeTool>? SplitOverlappingContours(List<CloseShapeTool> list_0)
        {
            List<IDrawObject> drawObjects = [];
            list_0.ForEach(closeShape =>
            {
                drawObjects.AddRange(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId());
            });
            List<LineTool> source = [.. drawObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<LineTool> list_2 = [.. source.Where(lineTool_0 => lineTool_0.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider)];
            List<LineTool> list = [.. source.Where(lineTool_0 => lineTool_0.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            SplitAtOverlapsByRoundedAngle(list_2, list);
            IEnumerable<LineTool> source2 = drawObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).Cast<LineTool>();
            List<LineTool> source3 = [.. source2.Where(lineTool_0 => WasChangedFrom(lineTool_0, CommonEnums.EOperationMode.CommonCutConsider))];
            List<LineTool> list2 = [.. source2.Where(lineTool_0 => WasChangedFrom(lineTool_0, CommonEnums.EOperationMode.CommoncutIgnore))];
            List<LineTool> list_3 = [.. source3];
            SplitAtOverlaps(list_3, list2);
            list_3.ForEach(lineTool_0 =>
            {
                lineTool_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            list2.AddRange(list);
            AddNonOverlappingLines(list_3, list2, CommonEnums.EOperationMode.MicroJoint);
            List<LineTool> list3 = [.. list_3.Where(lineTool_0 => lineTool_0.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)];
            list3.ForEach(lineTool_0 =>
            {
                _ = list_3.Remove(lineTool_0);
            });
            List<LineTool> collection = [.. drawObjects.Where(idrawObject_0 => idrawObject_0 is LineTool && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).Cast<LineTool>()];
            List<LineTool> list4 = [.. list];
            list4.AddRange(collection);
            _ = drawObjects.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider || WasChangedFrom(idrawObject_0, CommonEnums.EOperationMode.CommonCutConsider) || idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore || WasChangedFrom(idrawObject_0, CommonEnums.EOperationMode.CommoncutIgnore)));
            AddNonOverlappingLines(list_2, list4);
            List<LineTool> list5 = [.. list_2.Where(lineTool_0 => lineTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)];
            list5.ForEach(lineTool_0 =>
            {
                _ = list_2.Remove(lineTool_0);
            });
            drawObjects.AddRange(list5);
            drawObjects.AddRange(list_3);
            foreach (IDrawObject item in drawObjects)
            {
                if (item.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore)
                {
                    item.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                }
            }
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(drawObjects);
            if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                for (int num = 0; num < closedShapeInnerObjects.Count; num++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num];
                    closeShapeTool.IsOuterShape = false;
                    if (ShapeHelper.GetDirection(closeShapeTool.CloseShapeParam.DrawingObjects) == CommonEnums.EArc3PDirection.kCW)
                    {
                        closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCCW, bool0: true);
                    }
                }
                List<CloseShapeTool> list_4 = [];
                List<List<LineTool>> list6 = ChainConnectedLines(list_2);
                list6.ForEach(source4 =>
                {
                    list_4.Add(CloseShapeTool.CreateCloseShapeFromShapes([.. source4.Cast<IDrawObject>()], bool0: true)
                        ?? throw new InvalidOperationException("A connected common-cut segment must not be empty."));
                });
                list_4 = OrderByConnection(list_4);
                ArrangeLoopShapes(closedShapeOuterLayer);
                list_4.AddRange(closedShapeInnerObjects);
                list_4.Add(closedShapeOuterLayer);
                return list_4;
            }
            return null;
        }

        private static bool WasChangedFrom(IDrawObject drawObject, CommonEnums.EOperationMode eOperationMode)
        {
            return drawObject.OperationMode.PreviousMode == eOperationMode && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint;
        }

        private static void ArrangeLoopShapes(CloseShapeTool closeShape)
        {
            if (closeShape == null || !LoopHelper.HasLoops(closeShape))
            {
                return;
            }
            List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (list == null)
            {
                return;
            }
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShape);
            if (loops == null || loops.Count == 0)
            {
                return;
            }
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Count < 3)
                {
                    continue;
                }
                LoopSetting? loopSetting = LoopHelper.GetLoopSetting(item);
                if (loopSetting == null)
                {
                    continue;
                }
                UnitPoint connectionPoint = LoopHelper.GetConnectionPoint(item);
                if (connectionPoint == UnitPoint.Empty)
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(item.First(), list, bool_0: false);
                if (drawObject == null)
                {
                    continue;
                }
                IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(item.Last(), list, bool_0: false);
                if (drawObject2 == null || !LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShape, item))
                {
                    continue;
                }
                list = closeShape.CloseShapeParam.DrawingObjects;
                IDrawObject? drawObject3 = ShapeHelper.GetNextNonLoopShape(drawObject, list, bool_0: false);
                if (drawObject3 != null)
                {
                    int num = (drawObject2 != drawObject3) ? list.IndexOf(drawObject3) : list.IndexOf(drawObject);
                    if (num != -1)
                    {
                        _ = LoopHelper.CreateLoopsManually(BevelCuttingType.Side, closeShape, loopSetting, num, null);
                    }
                }
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, bool0: true);
        }

        private static void AddNonOverlappingLines(List<LineTool> firstLines, List<LineTool> secondLines, CommonEnums.EOperationMode mode = CommonEnums.EOperationMode.Cutting)
        {
            for (int i = 0; i < firstLines.Count; i++)
            {
                LineTool line = firstLines[i];
                if (!secondLines.Any(lineTool => LineHelper.IsLinesOverlapping(line.LineParam, lineTool.LineParam) != CommonEnums.LineOverLapType.NoOverlap))
                {
                    line.OperationMode.Mode = mode;
                }
            }
        }

        private static void SplitAtOverlapsByRoundedAngle(List<LineTool> list_0, List<LineTool> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                LineTool lineTool_0 = list_0[i];
                List<LineTool> list = [.. list_1.Where(lineTool3 => LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool3.LineParam) != CommonEnums.LineOverLapType.NoOverlap)];
                for (int num = 0; num < list.Count; num++)
                {
                    LineTool lineTool = list[num];
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool.LineParam);
                    if (lineOverLapType is CommonEnums.LineOverLapType.NoOverlap or CommonEnums.LineOverLapType.FullOverlap or CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        continue;
                    }
                    List<UnitPoint> unitPoints = [];
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
                    {
                        unitPoints.Add(lineTool_0.LineParam.StartPoint);
                        if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                        }
                        else
                        {
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                        }
                        unitPoints.Add(lineTool_0.LineParam.EndPoint);
                    }
                    else
                    {
                        unitPoints.Add(lineTool_0.LineParam.StartPoint);
                        if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.StartPoint);
                            if (double_.Round() == lineTool_0.LineParam.Angle.Round())
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                        }
                        else
                        {
                            double lineAngle = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            if (lineAngle.Round() == lineTool_0.LineParam.Angle.Round())
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                        }
                        unitPoints.Add(lineTool_0.LineParam.EndPoint);
                    }
                    List<LineTool> list3 = [];
                    int num2;
                    for (num2 = 0; num2 < unitPoints.Count - 1; num2++)
                    {
                        int num3 = num2 + 1;
                        for (int index = num3; index < unitPoints.Count; index++)
                        {
                            num3 = index;
                            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[num2], unitPoints[index]));
                            if (shape.LineParam.Length != 0.0)
                            {
                                shape.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                                list3.Add(shape);
                                break;
                            }
                        }
                        num2 = num3 - 1;
                    }
                    list_0.RemoveAt(i);
                    if (list_0.Count == i)
                    {
                        list_0.AddRange(list3);
                    }
                    else
                    {
                        list_0.InsertRange(i, list3);
                    }
                    i--;
                    break;
                }
            }
        }

        private static void SplitAtOverlaps(List<LineTool> list_0, List<LineTool> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                LineTool lineTool_0 = list_0[i];
                List<LineTool> list = [.. list_1.Where(lineTool3 => LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool3.LineParam) != CommonEnums.LineOverLapType.NoOverlap)];
                for (int num = 0; num < list.Count; num++)
                {
                    LineTool lineTool = list[num];
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool.LineParam);
                    if (lineOverLapType is CommonEnums.LineOverLapType.NoOverlap or CommonEnums.LineOverLapType.FullOverlap or CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        continue;
                    }
                    List<UnitPoint> unitPoints = [];
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
                    {
                        unitPoints.Add(lineTool_0.LineParam.StartPoint);
                        if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                        }
                        else
                        {
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                        }
                        unitPoints.Add(lineTool_0.LineParam.EndPoint);
                    }
                    else
                    {
                        unitPoints.Add(lineTool_0.LineParam.StartPoint);
                        if (IsSameDirection(lineTool_0.LineParam.Angle, lineTool.LineParam.Angle))
                        {
                            double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.StartPoint);
                            if (IsSameDirection(double_, lineTool_0.LineParam.Angle))
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                        }
                        else
                        {
                            double lineAngle = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            if (IsSameDirection(lineAngle, lineTool_0.LineParam.Angle))
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                        }
                        unitPoints.Add(lineTool_0.LineParam.EndPoint);
                    }
                    List<LineTool> list3 = [];
                    int num2;
                    for (num2 = 0; num2 < unitPoints.Count - 1; num2++)
                    {
                        int num3 = num2 + 1;
                        for (int index = num3; index < unitPoints.Count; index++)
                        {
                            num3 = index;
                            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[num2], unitPoints[index]));
                            if (shape.LineParam.Length != 0.0)
                            {
                                shape.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                                list3.Add(shape);
                                break;
                            }
                        }
                        num2 = num3 - 1;
                    }
                    list_0.RemoveAt(i);
                    if (list_0.Count == i)
                    {
                        list_0.AddRange(list3);
                    }
                    else
                    {
                        list_0.InsertRange(i, list3);
                    }
                    i--;
                    break;
                }
            }
        }

        private static bool IsSameDirection(double double_0, double angle)
        {
            return double_0.Round() % 360.0 == angle.Round() % 360.0;
        }

        private static List<List<LineTool>> ChainConnectedLines(List<LineTool> list_0)
        {
            List<List<LineTool>> list = [];
            int num;
            for (num = 0; num < list_0.Count; num++)
            {
                LineTool lineTool_0 = list_0[num];
                List<UnitPoint> unitPoints = [lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint];
                List<LineTool> list3 = [lineTool_0];
                List<LineTool> list4 = [.. from lineTool3 in list_0.Skip(1).ToList()
                                        where IsParallel(lineTool3.LineParam.Angle, lineTool_0.LineParam.Angle)
                                        select lineTool3];
                UnitPoint unitPoint = lineTool_0.LineParam.EndPoint;
                for (int num2 = 0; num2 < list4.Count; num2++)
                {
                    LineTool lineTool = list4[num2];
                    if (unitPoint.IsEqual(lineTool.LineParam.StartPoint))
                    {
                        unitPoint = lineTool.LineParam.EndPoint;
                        unitPoints.Add(lineTool.LineParam.EndPoint);
                        list3.Add(lineTool);
                        list4.RemoveAt(num2);
                        num2 = -1;
                    }
                    else if (unitPoint.IsEqual(lineTool.LineParam.EndPoint))
                    {
                        unitPoint = lineTool.LineParam.StartPoint;
                        unitPoints.Add(lineTool.LineParam.StartPoint);
                        list3.Add(lineTool);
                        list4.RemoveAt(num2);
                        num2 = -1;
                    }
                }
                UnitPoint unitPoint2 = lineTool_0.LineParam.StartPoint;
                for (int num3 = 0; num3 < list4.Count; num3++)
                {
                    LineTool lineTool2 = list4[num3];
                    if (unitPoint2.IsEqual(lineTool2.LineParam.StartPoint))
                    {
                        unitPoint2 = lineTool2.LineParam.EndPoint;
                        list3.Add(lineTool2);
                        unitPoints.Insert(0, lineTool2.LineParam.EndPoint);
                        list4.RemoveAt(num3);
                        num3 = -1;
                    }
                    else if (unitPoint2.IsEqual(lineTool2.LineParam.EndPoint))
                    {
                        unitPoint2 = lineTool2.LineParam.StartPoint;
                        list3.Add(lineTool2);
                        unitPoints.Insert(0, lineTool2.LineParam.StartPoint);
                        list4.RemoveAt(num3);
                        num3 = -1;
                    }
                }
                List<LineTool> list5 = [.. PolyLineTool.GetLines(unitPoints).Cast<LineTool>()];
                list5.ForEach(lineTool3 =>
                {
                    lineTool3.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                });
                list.Add(list5);
                list3.ForEach(item2 =>
                {
                    _ = list_0.Remove(item2);
                });
                num--;
            }
            for (int num4 = 0; num4 < list.Count; num4++)
            {
                List<LineTool> list6 = list[num4];
                UnitPoint startPoint = list6.First().LineParam.StartPoint;
                UnitPoint endPoint = list6.Last().LineParam.EndPoint;
                for (int num5 = 0; num5 < list.Count; num5++)
                {
                    if (num4 == num5)
                    {
                        continue;
                    }
                    List<LineTool> list7 = list[num5];
                    UnitPoint startPoint2 = list7.First().LineParam.StartPoint;
                    UnitPoint endPoint2 = list7.Last().LineParam.EndPoint;
                    bool flag = false;
                    if (endPoint.IsEqual(startPoint2))
                    {
                        list6.AddRange(list7);
                        flag = true;
                    }
                    else if (startPoint.IsEqual(endPoint2))
                    {
                        list6.InsertRange(0, list7);
                        flag = true;
                    }
                    else if (endPoint.IsEqual(endPoint2))
                    {
                        list7.ForEach(lineTool3 =>
                        {
                            lineTool3.LineParam.ChangeParameterOrder();
                        });
                        list7.Reverse();
                        list6.AddRange(list7);
                        flag = true;
                    }
                    else if (startPoint.IsEqual(startPoint2))
                    {
                        list7.ForEach(lineTool3 =>
                        {
                            lineTool3.LineParam.ChangeParameterOrder();
                        });
                        list7.Reverse();
                        list6.InsertRange(0, list7);
                        flag = true;
                    }
                    if (flag)
                    {
                        list.RemoveAt(num5);
                        num5--;
                        num4--;
                        break;
                    }
                }
            }
            List<List<LineTool>> list8 = [list[0]];
            list.RemoveAt(0);
            for (int count = list.Count; count > 0; count = list.Count)
            {
                List<LineTool> source = list8.Last();
                UnitPoint secondUnitPoint = source.Last().LineParam.EndPoint;
                List<LineTool> list9 = list.OrderBy(list12 => PointHelper.Distance(list12[0].LineParam.StartPoint, secondUnitPoint)).First();
                List<LineTool> list10 = list.OrderBy(source2 => PointHelper.Distance(source2.Last().LineParam.EndPoint, secondUnitPoint)).Last();
                double num6 = PointHelper.Distance(list9.First().LineParam.StartPoint, secondUnitPoint).RoundToThreePrecision();
                double num7 = PointHelper.Distance(list10.Last().LineParam.EndPoint, secondUnitPoint).RoundToThreePrecision();
                if (num7 > num6)
                {
                    List<LineTool> item = list9;
                    _ = list.Remove(item);
                    list8.Add(item);
                }
                else
                {
                    List<LineTool> list11 = list10;
                    _ = list.Remove(list11);
                    list11.ForEach(lineTool3 =>
                    {
                        lineTool3.LineParam.ChangeParameterOrder();
                    });
                    list11.Reverse();
                    list8.Add(list11);
                }
            }
            return list8;
        }

        private static bool IsParallel(double firstAngle, double secondAngle)
        {
            return WrapAngle(firstAngle).Round() % 180.0 == WrapAngle(secondAngle).Round() % 180.0;
        }

        private static double WrapAngle(double double_0)
        {
            return (360.0 + double_0) % 360.0;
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
            if (Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                return;
            }
            AutoOrderedCommonCutLeadPoint leadPoint_ = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (AutoOrderedCommonCutLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints = [.. list.Cast<AutoOrderedCommonCutLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
        }

    }
}
