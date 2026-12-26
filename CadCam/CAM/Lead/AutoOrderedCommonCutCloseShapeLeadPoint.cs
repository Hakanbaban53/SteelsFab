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

        internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
            AutoOrderedCommonCutLeadPoints = [];
            PartQtyDetails = [];
            ParticipatedCamShapesUniqueIds = [];
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadSettings leadSettings, bool isInner)
            : base(leadSettings, isInner)
        {
            AutoOrderedCommonCutLeadPoints = [];
            PartQtyDetails = [];
            ParticipatedCamShapesUniqueIds = [];
            IsLiloPointOnShapeDifferent = true;
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner)
            : this(newLeadPointInput.GetLeadSettings(), isInner)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            _ = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            IsOuterLead = true;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            newLeadPointInput.IsValid = TryCreateLead(this, newLeadPointInput);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput, bool isInner)
            : this(newLeadPointManuallyInput.GetLeadSettings(), isInner)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput.RequireTargetCloseShape();
            _ = newLeadPointManuallyInput.MousePoint;
            _ = newLeadPointManuallyInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointManuallyInput.IsAllowedToValidate;
            IsOuterLead = true;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            closeShapeTool.LeadPoint = this;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            newLeadPointManuallyInput.IsValid = TryCreateLead(this, newLeadPointManuallyInput);
            newLeadPointManuallyInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointManuallyInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner, UnitPoint point)
            : this(newLeadPointInput.GetLeadSettings(), isInner)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            _ = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            newLeadPointInput.IsValid = TryMoveLead(this, newLeadPointInput, point);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private static List<CloseShapeTool> GroupConnectedShapes(List<IDrawObject> drawingObjects)
        {
            List<IDrawObject> list = [.. drawingObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.MicroJoint)];
            if (list.Count == 0)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawingObjects], isSilent: true)
                    ?? throw new InvalidOperationException("A non-empty common-cut shape list must produce a close shape.");
                List<CloseShapeTool> closeShapes = [item];
                return closeShapes;
            }
            List<IDrawObject> drawObjects = [.. drawingObjects];
            for (int num = 0; num < list.Count; num++)
            {
                int startIndex = drawObjects.IndexOf(list[num]);
                List<IDrawObject> otherDrawObjects = [.. drawObjects.Skip(startIndex + 1)];
                otherDrawObjects.AddRange([.. drawObjects.Take(startIndex)]);
                drawObjects = otherDrawObjects;
            }
            drawingObjects = drawObjects;
            if (drawingObjects.Count == 0)
            {
                return [];
            }
            if (drawingObjects.Count == 1)
            {
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. drawingObjects], isSilent: true)
                    ?? throw new InvalidOperationException("A non-empty common-cut shape list must produce a close shape.");
                List<CloseShapeTool> otherCloseShapes = [closeShape];
                return otherCloseShapes;
            }
            List<CloseShapeTool> thirdCloseShapes = [];
            List<IDrawObject> thirdDrawObjects = [];
            double meetTolerance = CommonConstants.MeetTolerance;
            for (int index = 0; index < drawingObjects.Count - 1; index++)
            {
                IDrawObject drawObject = drawingObjects[index];
                IDrawObject otherDrawObject = drawingObjects[index + 1];
                thirdDrawObjects.Add(drawObject);
                List<UnitPoint> source = [.. drawObject.ShapeParam.Points];
                List<UnitPoint> otherSource = [.. otherDrawObject.ShapeParam.Points];
                if (!source.First().EqualsInPrecision(otherSource.First(), meetTolerance) && !source.First().EqualsInPrecision(otherSource.Last(), meetTolerance) && !source.Last().EqualsInPrecision(otherSource.First(), meetTolerance) && !source.Last().EqualsInPrecision(otherSource.Last(), meetTolerance))
                {
                    CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    thirdCloseShapes.Add(otherCloseShape);
                    thirdDrawObjects.Clear();
                    if (index + 1 == drawingObjects.Count - 1)
                    {
                        thirdDrawObjects.Add(otherDrawObject);
                        CloseShapeTool thirdCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                            ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                        thirdCloseShapes.Add(thirdCloseShape);
                        thirdDrawObjects.Clear();
                        break;
                    }
                }
                else if (index + 1 == drawingObjects.Count - 1)
                {
                    thirdDrawObjects.Add(otherDrawObject);
                    CloseShapeTool fourthCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    thirdCloseShapes.Add(fourthCloseShape);
                    thirdDrawObjects.Clear();
                    break;
                }
            }
            _ = new List<double>();
            return [.. thirdCloseShapes];
        }

        private static List<CloseShapeTool> GroupCommonCutShapes(List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count == 0)
            {
                return [];
            }
            List<IDrawObject> list = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            if (list.Count == 0)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects], isSilent: true)
                    ?? throw new InvalidOperationException("A common-cut group must not be empty.");
                List<CloseShapeTool> closeShapes = [item];
                return closeShapes;
            }
            List<IDrawObject> otherDrawObjects = [.. drawObjects.Where(thirdDrawObject => thirdDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)];
            drawObjects = otherDrawObjects;
            if (drawObjects.Count == 0)
            {
                return [];
            }
            List<CloseShapeTool> otherCloseShapes = [];
            List<IDrawObject> thirdDrawObjects = [];
            double meetTolerance = CommonConstants.MeetTolerance;
            for (int num = 0; num < drawObjects.Count - 1; num++)
            {
                IDrawObject drawObject = drawObjects[num];
                IDrawObject otherDrawObject = drawObjects[num + 1];
                thirdDrawObjects.Add(drawObject);
                List<UnitPoint> source = [.. drawObject.ShapeParam.Points];
                List<UnitPoint> otherSource = [.. otherDrawObject.ShapeParam.Points];
                if (!source.First().EqualsInPrecision(otherSource.First(), meetTolerance) && !source.First().EqualsInPrecision(otherSource.Last(), meetTolerance) && !source.Last().EqualsInPrecision(otherSource.First(), meetTolerance) && !source.Last().EqualsInPrecision(otherSource.Last(), meetTolerance))
                {
                    CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    otherCloseShapes.Add(closeShape);
                    thirdDrawObjects.Clear();
                    if (num + 1 == drawObjects.Count - 1)
                    {
                        thirdDrawObjects.Add(otherDrawObject);
                        CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                            ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                        otherCloseShapes.Add(otherCloseShape);
                        thirdDrawObjects.Clear();
                        break;
                    }
                }
                else if (num + 1 == drawObjects.Count - 1)
                {
                    thirdDrawObjects.Add(otherDrawObject);
                    CloseShapeTool thirdCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. thirdDrawObjects], isSilent: true)
                        ?? throw new InvalidOperationException("A common-cut segment must not be empty.");
                    otherCloseShapes.Add(thirdCloseShape);
                    thirdDrawObjects.Clear();
                    break;
                }
            }
            return otherCloseShapes;
        }

        private bool TryCreateLead(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput secondNewLeadPointInput)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, isSilent: true)
                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
            autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(shapesToLinesAndCurves);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves);
            List<CloseShapeTool> list = GroupConnectedShapes(closeShapeTool.CloseShapeParam.DrawingObjects);
            List<CloseShapeTool> closeShapes = [.. from contour in list
                                          orderby contour.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].X, contour.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].Y descending
                                          select contour];
            for (int num = 0; num < closeShapes.Count; num++)
            {
                CloseShapeTool closeShape = list[num];
                List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects, keepArcIds: true);
                drawObjects = GetOrderedShapeForCommoncutCutting(drawObjects);
                closeShape = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, isSilent: true)
                    ?? throw new InvalidOperationException("Ordered common-cut shapes must not be empty.");
                NewLeadPointInput newLeadPointInput = new(closeShape, secondNewLeadPointInput.TargetCamShape, [], secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = OriginalDrawObject as CloseShapeTool
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                List<CloseShapeTool> otherCloseShapes = [closeShapeTool];
                List<CloseShapeTool> thirdCloseShapes = otherCloseShapes;
                List<IDrawObject>? commonCutShapes = GetCommonCutShapes(thirdCloseShapes);
                if (LeadPointFactory.CreateAutoOrderedCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, otherNewLeadPointInput, this, closeShape, commonCutShapes) is AutoOrderedCommonCutLeadPoint item)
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

        private bool TryMoveLead(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, UnitPoint point)
        {
            CamCanvas currentCanvas = CurrentCanvas
                ?? throw new InvalidOperationException("A CAM canvas must be active to update an automatic common cut.");
            bool flag = DrawObjects.Any(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, isSilent: true)
                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves);
            IDrawObject? drawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = [];
            for (int num = 0; num < shapesToLinesAndCurves.Count; num++)
            {
                IDrawObject otherDrawObject = shapesToLinesAndCurves[num];
                if (otherDrawObject == null)
                {
                    continue;
                }
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (curve.PointInObject(currentCanvas, point))
                        {
                            drawObject = otherDrawObject;
                            _ = otherDrawObject.ShapeParam.Points[0];
                            _ = otherDrawObject.ShapeParam.Points[1];
                            CurveTool? curveTool = curve;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, point, 0.0001);
                        }
                        break;
                    case LineTool lineTool when lineTool.PointInObject(currentCanvas, point):
                        if (lineTool.PointInObject(currentCanvas, point))
                        {
                            drawObject = otherDrawObject;
                            UnitPoint start = otherDrawObject.ShapeParam.Points[0];
                            UnitPoint end = otherDrawObject.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, isUnbounded: false);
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
                List<LoopDetails> otherLoopDetails = [];
                if (flag)
                {
                    otherLoopDetails = LeadHelper.GetLoopDetails(closeShape);
                    LeadHelper.RemoveLoops(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(otherLoopDetails, shapesToLinesAndCurves);
                }
                LoopDetails? loopDetails = null;
                loopDetails = (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop) ? LeadHelper.FindLoopBasedOnPoint(point, otherLoopDetails, currentCanvas.CoOrdinateSys.GetHitWidth()) : LeadHelper.FindLoopBasedOnLoopObject(drawObject, otherLoopDetails);
                LeadHelper.AddLoops(otherLoopDetails, loopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.AddLoops(otherLoopDetails, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.AddLoops(otherLoopDetails, loopDetails, shapesToLinesAndCurves);
                if (loopDetails != null && shapesToLinesAndCurves.Count > loopDetails.Index)
                {
                    drawObject = shapesToLinesAndCurves[loopDetails.Index];
                    unitPoint = loopDetails.MeetPoint;
                }
                DrawObjects.Clear();
                DrawObjects.AddRange(shapesToLinesAndCurves);
                bool leadMoved = false;
                bool isAtStart = false;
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
                            leadMoved = true;
                            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
                            shape.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(shape);
                            IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
                            otherShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(otherShape);
                        }
                        else
                        {
                            isAtStart = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool otherCurve = (CurveTool)drawObject;
                        if (!otherCurve.CurveParam.StartPoint.EqualsInPrecision4(unitPoint) && !otherCurve.CurveParam.EndPoint.EqualsInPrecision4(unitPoint))
                        {
                            leadMoved = true;
                            CurveParameter shapeParam = new(otherCurve.CurveParam.CenterPoint, otherCurve.CurveParam.Radius, otherCurve.CurveParam.StartPoint, unitPoint, otherCurve.CurveParam.Direction);
                            IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                            thirdShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(thirdShape);
                            CurveParameter otherShapeParam = new(otherCurve.CurveParam.CenterPoint, otherCurve.CurveParam.Radius, unitPoint, otherCurve.CurveParam.EndPoint, otherCurve.CurveParam.Direction);
                            IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                            fourthShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                            list.Add(fourthShape);
                        }
                        else
                        {
                            isAtStart = otherCurve.CurveParam.StartPoint.EqualsInPrecision4(unitPoint);
                        }
                    }
                }
                int drawObjectIndex = DrawObjects.IndexOf(drawObject);
                List<IDrawObject> drawObjects = [];
                if (leadMoved)
                {
                    drawObjects.Add(list.Last());
                    if (drawObjectIndex != DrawObjects.Count - 1)
                    {
                        drawObjects.AddRange(DrawObjects.Skip(drawObjectIndex + 1));
                    }
                    if (drawObjectIndex > 0)
                    {
                        drawObjects.AddRange(DrawObjects.Take(drawObjectIndex));
                    }
                    drawObjects.Add(list.First());
                }
                else
                {
                    if (!isAtStart)
                    {
                        while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            drawObjectIndex = (drawObjectIndex != DrawObjects.Count - 1) ? (drawObjectIndex + 1) : 0;
                            drawObject = DrawObjects[drawObjectIndex];
                        }
                    }
                    drawObjects.Add(drawObject);
                    if (drawObjectIndex != DrawObjects.Count - 1)
                    {
                        drawObjects.AddRange(DrawObjects.Skip(drawObjectIndex + 1));
                    }
                    if (drawObjectIndex > 0)
                    {
                        drawObjects.AddRange(DrawObjects.Take(drawObjectIndex));
                    }
                }
                DrawObjects = drawObjects;
                List<CloseShapeTool> closeShapes = GroupCommonCutShapes(DrawObjects);
                int shapeIndex = 0;
                while (true)
                {
                    if (shapeIndex < closeShapes.Count)
                    {
                        CloseShapeTool thirdDrawObject = closeShapes[shapeIndex];
                        List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(thirdDrawObject.CloseShapeParam.DrawingObjects, keepArcIds: true);
                        otherDrawObjects = GetOrderedShapeForCommoncutCutting(otherDrawObjects);
                        thirdDrawObject = CloseShapeTool.CreateCloseShapeFromShapes(otherDrawObjects, isSilent: true)
                            ?? throw new InvalidOperationException("Ordered common-cut shapes must not be empty.");
                        NewLeadPointInput otherNewLeadPointInput = new(thirdDrawObject, newLeadPointInput.TargetCamShape, [], newLeadPointInput.Validity, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.Configuration);
                        if (LeadPointFactory.CreateAutoOrderedCommonCutChildLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, otherNewLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, thirdDrawObject) is not AutoOrderedCommonCutLeadPoint item)
                        {
                            break;
                        }
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Add(item);
                        shapeIndex++;
                        continue;
                    }
                    autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                    autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                    autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                    autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                    base.SetLeadObject();
                    return true;
                }
                LeadHelper.AddLoops(otherLoopDetails, null, DrawObjects);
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
                autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails = PartQtyDetails.ToDictionary(entry => entry.Key, otherEntry => otherEntry.Value);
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

        public static List<IDrawObject> GetOrderedShapeForCommoncutCutting(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [.. drawObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            List<IDrawObject> otherDrawObjects = [.. drawObjects];
            for (int num = 0; num < list.Count; num++)
            {
                int startIndex = otherDrawObjects.IndexOf(list[num]);
                List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Skip(startIndex + 1)];
                thirdDrawObjects.AddRange([.. otherDrawObjects.Take(startIndex)]);
                otherDrawObjects = thirdDrawObjects;
            }
            return otherDrawObjects;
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

        internal static bool TryCreateLeadOnCanvas(CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, NewLeadPointInput otherNewLeadPointInput, List<CloseShapeTool> closeShapes, UnitPoint unitPoint)
        {
            List<CloseShapeTool>? list = SplitOverlappingContours(closeShapes);
            if (list != null && list.Count != 0)
            {
                List<IDrawObject>? commonCutShapes = GetCommonCutShapes(closeShapes);
                CloseShapeTool closeShapeTool = list.Last();
                List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, keepArcIds: true);
                ShapeHelper.ConnectShapes(ref drawObjects);
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects, [CommonEnums.EOperationMode.Loop]);
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref drawObjects);
                }
                autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut = true;
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Clear();
                autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.AddRange(drawObjects);
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                list[^1] = closeShapeTool;
                List<CloseShapeTool> otherCloseShapes = [];
                List<Tuple<CloseShapeTool, List<CloseShapeTool>>> tuples = [];
                int num = 0;
                while (true)
                {
                    if (num < list.Count)
                    {
                        CloseShapeTool closeShape = list[num];
                        List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects, keepArcIds: true);
                        if (num == list.Count - 1)
                        {
                            if (!unitPoint.IsEmpty && camCanvas != null)
                            {
                                IDrawObject? drawObject = otherDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.PointInObject(camCanvas, unitPoint));
                                if (drawObject == null)
                                {
                                    break;
                                }
                                UnitPoint otherUnitPoint = unitPoint;
                                switch (drawObject.ObjectType)
                                {
                                    case CommonEnums.EShape.Curve:
                                        {
                                            if (drawObject.ShapeParam is not CurveParameter curveParameter)
                                            {
                                                break;
                                            }
                                            otherUnitPoint = CircleHelper.NearestPointOnCircle(curveParameter.CenterPoint, curveParameter.Radius, unitPoint, 0.0);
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
                                            otherUnitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref otherUnitPoint, isUnbounded: false);
                                            break;
                                        }
                                    case CommonEnums.EShape.Circle:
                                        {
                                            if (drawObject.ShapeParam is not CircleParameter circleParameter)
                                            {
                                                break;
                                            }
                                            otherUnitPoint = CircleHelper.NearestPointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint, 0.0);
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
                                List<IDrawObject> thirdDrawObjects = ShapeHelper.SplitObject(otherUnitPoint, drawObject);
                                int count = otherDrawObjects.IndexOf(drawObject);
                                IEnumerable<IDrawObject> collection = otherDrawObjects.Take(count);
                                List<IDrawObject> fourthDrawObjects = [.. otherDrawObjects.Skip(count)];
                                fourthDrawObjects.AddRange(collection);
                                fourthDrawObjects.RemoveAt(0);
                                fourthDrawObjects.Insert(0, thirdDrawObjects.Last());
                                thirdDrawObjects.RemoveAt(thirdDrawObjects.Count - 1);
                                if (thirdDrawObjects.Count > 0)
                                {
                                    fourthDrawObjects.AddRange(thirdDrawObjects);
                                }
                                otherDrawObjects.Clear();
                                otherDrawObjects.AddRange(fourthDrawObjects);
                            }
                            else
                            {
                                List<IDrawObject> rightBottomObjects = CuttingOrderHelper.GetRightBottomObjects(otherDrawObjects);
                                rightBottomObjects = [.. from thirdDrawObject in rightBottomObjects
                                                      orderby ShapeHelper.GetStartPoint(thirdDrawObject).XWhole descending, ShapeHelper.GetStartPoint(thirdDrawObject).YWhole
                                                      select thirdDrawObject];
                                if (rightBottomObjects != null && rightBottomObjects.Count > 0)
                                {
                                    int startIndex = otherDrawObjects.IndexOf(rightBottomObjects[0]);
                                    if (startIndex > -1)
                                    {
                                        List<IDrawObject> reorderedObjects = [.. otherDrawObjects.Skip(startIndex)];
                                        List<IDrawObject> otherCollection = [.. otherDrawObjects.Take(startIndex)];
                                        otherDrawObjects = reorderedObjects;
                                        otherDrawObjects.AddRange(otherCollection);
                                    }
                                }
                            }
                        }
                        List<List<IDrawObject>> splitParts = MicroJointHelper.SplitAtMicroJoints(otherDrawObjects);
                        List<CloseShapeTool> thirdCloseShapes = [];
                        for (int index = 0; index < splitParts.Count; index++)
                        {
                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. splitParts[index].Cast<IDrawObject>()], isSilent: true);
                            if (closeShapeFromShapes is null)
                            {
                                continue;
                            }
                            closeShapeFromShapes.IsOuterShape = closeShape.IsOuterShape;
                            thirdCloseShapes.Add(closeShapeFromShapes);
                            otherCloseShapes.Add(closeShapeFromShapes);
                        }
                        if (!tuples.Exists(pair => pair.Item1 == closeShape))
                        {
                            tuples.Add(Tuple.Create(closeShape, thirdCloseShapes));
                        }
                        num++;
                        continue;
                    }
                    list = otherCloseShapes;
                    List<CloseShapeTool> fourthCloseShapes = [];
                    for (int shapeIndex = 0; shapeIndex < list.Count; shapeIndex++)
                    {
                        CloseShapeTool otherCloseShape = list[shapeIndex];
                        if (otherCloseShape != null && !otherCloseShape.IsOuterShape)
                        {
                            fourthCloseShapes.Add(otherCloseShape);
                            list.RemoveAt(shapeIndex);
                            shapeIndex--;
                        }
                    }
                    if (fourthCloseShapes != null && fourthCloseShapes.Count > 0)
                    {
                        list.InsertRange(0, fourthCloseShapes);
                    }
                    for (int otherIndex = 0; otherIndex < list.Count; otherIndex++)
                    {
                        CloseShapeTool otherDrawObject = list[otherIndex];
                        NewLeadPointInput newLeadPointInput = new(otherDrawObject, otherNewLeadPointInput.TargetCamShape, otherNewLeadPointInput.NestedShapesOrEmpty, otherNewLeadPointInput.Validity, otherNewLeadPointInput.WarnIntersectionAction, otherNewLeadPointInput.Configuration);
                        if (otherDrawObject.IsOuterShape)
                        {
                            newLeadPointInput.OriginalSideCloseShape = closeShapeTool;
                        }
                        else if (tuples != null)
                        {
                            Tuple<CloseShapeTool, List<CloseShapeTool>>? tuple = tuples.FirstOrDefault(otherPair => otherPair.Item2.FirstOrDefault(otherCloseShapeTool => otherCloseShapeTool == otherDrawObject) != null);
                            if (tuple != null)
                            {
                                newLeadPointInput.OriginalSideCloseShape = tuple.Item1;
                            }
                        }
                        if (LeadPointFactory.CreateAutoOrderedCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, otherDrawObject, commonCutShapes) is AutoOrderedCommonCutLeadPoint item)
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

        private static List<CloseShapeTool>? SplitOverlappingContours(List<CloseShapeTool> closeShapes)
        {
            List<IDrawObject> drawObjects = [];
            closeShapes.ForEach(closeShape =>
            {
                drawObjects.AddRange(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId());
            });
            List<LineTool> source = [.. drawObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<LineTool> firstLines = [.. source.Where(lineTool => lineTool.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider)];
            List<LineTool> list = [.. source.Where(otherLineTool => otherLineTool.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
            SplitAtOverlapsByRoundedAngle(firstLines, list);
            IEnumerable<LineTool> otherSource = drawObjects.Where(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Line && otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).Cast<LineTool>();
            List<LineTool> secondSource = [.. otherSource.Where(secondLineTool => WasChangedFrom(secondLineTool, CommonEnums.EOperationMode.CommonCutConsider))];
            List<LineTool> secondLines = [.. otherSource.Where(thirdLineTool => WasChangedFrom(thirdLineTool, CommonEnums.EOperationMode.CommoncutIgnore))];
            List<LineTool> otherFirstLines = [.. secondSource];
            SplitAtOverlaps(otherFirstLines, secondLines);
            otherFirstLines.ForEach(fourthLineTool =>
            {
                fourthLineTool.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            secondLines.AddRange(list);
            AddNonOverlappingLines(otherFirstLines, secondLines, CommonEnums.EOperationMode.MicroJoint);
            List<LineTool> lines = [.. otherFirstLines.Where(fifthLineTool => fifthLineTool.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)];
            lines.ForEach(sixthLineTool =>
            {
                _ = otherFirstLines.Remove(sixthLineTool);
            });
            List<LineTool> collection = [.. drawObjects.Where(secondDrawObject => secondDrawObject is LineTool && secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).Cast<LineTool>()];
            List<LineTool> otherSecondLines = [.. list];
            otherSecondLines.AddRange(collection);
            _ = drawObjects.RemoveAll(thirdDrawObject => thirdDrawObject.ObjectType == CommonEnums.EShape.Line && (thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider || WasChangedFrom(thirdDrawObject, CommonEnums.EOperationMode.CommonCutConsider) || thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore || WasChangedFrom(thirdDrawObject, CommonEnums.EOperationMode.CommoncutIgnore)));
            AddNonOverlappingLines(firstLines, otherSecondLines);
            List<LineTool> otherLines = [.. firstLines.Where(seventhLineTool => seventhLineTool.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)];
            otherLines.ForEach(eighthLineTool =>
            {
                _ = firstLines.Remove(eighthLineTool);
            });
            drawObjects.AddRange(otherLines);
            drawObjects.AddRange(otherFirstLines);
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
                        closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCCW, keepIds: true);
                    }
                }
                List<CloseShapeTool> otherCloseShapes = [];
                List<List<LineTool>> thirdLines = ChainConnectedLines(firstLines);
                thirdLines.ForEach(thirdSource =>
                {
                    otherCloseShapes.Add(CloseShapeTool.CreateCloseShapeFromShapes([.. thirdSource.Cast<IDrawObject>()], isSilent: true)
                        ?? throw new InvalidOperationException("A connected common-cut segment must not be empty."));
                });
                otherCloseShapes = OrderByConnection(otherCloseShapes);
                ArrangeLoopShapes(closedShapeOuterLayer);
                otherCloseShapes.AddRange(closedShapeInnerObjects);
                otherCloseShapes.Add(closedShapeOuterLayer);
                return otherCloseShapes;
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
            List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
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
                IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(item.First(), list, skipLoops: false);
                if (drawObject == null)
                {
                    continue;
                }
                IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(item.Last(), list, skipLoops: false);
                if (nextNonLoopShape == null || !LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShape, item))
                {
                    continue;
                }
                list = closeShape.CloseShapeParam.DrawingObjects;
                IDrawObject? otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, list, skipLoops: false);
                if (otherNextNonLoopShape != null)
                {
                    int num = (nextNonLoopShape != otherNextNonLoopShape) ? list.IndexOf(otherNextNonLoopShape) : list.IndexOf(drawObject);
                    if (num != -1)
                    {
                        _ = LoopHelper.CreateLoopsManually(BevelCuttingType.Side, closeShape, loopSetting, num, null);
                    }
                }
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, keepIds: true);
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

        private static void SplitAtOverlapsByRoundedAngle(List<LineTool> firstLines, List<LineTool> secondLines)
        {
            for (int i = 0; i < firstLines.Count; i++)
            {
                LineTool line = firstLines[i];
                List<LineTool> list = [.. secondLines.Where(otherLineTool => LineHelper.IsLinesOverlapping(line.LineParam, otherLineTool.LineParam) != CommonEnums.LineOverLapType.NoOverlap)];
                for (int num = 0; num < list.Count; num++)
                {
                    LineTool lineTool = list[num];
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(line.LineParam, lineTool.LineParam);
                    if (lineOverLapType is CommonEnums.LineOverLapType.NoOverlap or CommonEnums.LineOverLapType.FullOverlap or CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        continue;
                    }
                    List<UnitPoint> unitPoints = [];
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
                    {
                        unitPoints.Add(line.LineParam.StartPoint);
                        if (line.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                        }
                        else
                        {
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                        }
                        unitPoints.Add(line.LineParam.EndPoint);
                    }
                    else
                    {
                        unitPoints.Add(line.LineParam.StartPoint);
                        if (line.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            double angle = LineHelper.LineAngle(line.LineParam.StartPoint, lineTool.LineParam.StartPoint);
                            if (angle.Round() == line.LineParam.Angle.Round())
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
                            double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            if (lineAngle.Round() == line.LineParam.Angle.Round())
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                        }
                        unitPoints.Add(line.LineParam.EndPoint);
                    }
                    List<LineTool> lines = [];
                    int pointIndex;
                    for (pointIndex = 0; pointIndex < unitPoints.Count - 1; pointIndex++)
                    {
                        int searchIndex = pointIndex + 1;
                        for (int index = searchIndex; index < unitPoints.Count; index++)
                        {
                            searchIndex = index;
                            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[pointIndex], unitPoints[index]));
                            if (shape.LineParam.Length != 0.0)
                            {
                                shape.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                                lines.Add(shape);
                                break;
                            }
                        }
                        pointIndex = searchIndex - 1;
                    }
                    firstLines.RemoveAt(i);
                    if (firstLines.Count == i)
                    {
                        firstLines.AddRange(lines);
                    }
                    else
                    {
                        firstLines.InsertRange(i, lines);
                    }
                    i--;
                    break;
                }
            }
        }

        private static void SplitAtOverlaps(List<LineTool> firstLines, List<LineTool> secondLines)
        {
            for (int i = 0; i < firstLines.Count; i++)
            {
                LineTool line = firstLines[i];
                List<LineTool> list = [.. secondLines.Where(otherLineTool => LineHelper.IsLinesOverlapping(line.LineParam, otherLineTool.LineParam) != CommonEnums.LineOverLapType.NoOverlap)];
                for (int num = 0; num < list.Count; num++)
                {
                    LineTool lineTool = list[num];
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(line.LineParam, lineTool.LineParam);
                    if (lineOverLapType is CommonEnums.LineOverLapType.NoOverlap or CommonEnums.LineOverLapType.FullOverlap or CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        continue;
                    }
                    List<UnitPoint> unitPoints = [];
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
                    {
                        unitPoints.Add(line.LineParam.StartPoint);
                        if (line.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
                        {
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                        }
                        else
                        {
                            unitPoints.Add(lineTool.LineParam.EndPoint);
                            unitPoints.Add(lineTool.LineParam.StartPoint);
                        }
                        unitPoints.Add(line.LineParam.EndPoint);
                    }
                    else
                    {
                        unitPoints.Add(line.LineParam.StartPoint);
                        if (IsSameDirection(line.LineParam.Angle, lineTool.LineParam.Angle))
                        {
                            double angle = LineHelper.LineAngle(line.LineParam.StartPoint, lineTool.LineParam.StartPoint);
                            if (IsSameDirection(angle, line.LineParam.Angle))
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
                            double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            if (IsSameDirection(lineAngle, line.LineParam.Angle))
                            {
                                unitPoints.Add(lineTool.LineParam.EndPoint);
                            }
                            else
                            {
                                unitPoints.Add(lineTool.LineParam.StartPoint);
                            }
                        }
                        unitPoints.Add(line.LineParam.EndPoint);
                    }
                    List<LineTool> lines = [];
                    int pointIndex;
                    for (pointIndex = 0; pointIndex < unitPoints.Count - 1; pointIndex++)
                    {
                        int searchIndex = pointIndex + 1;
                        for (int index = searchIndex; index < unitPoints.Count; index++)
                        {
                            searchIndex = index;
                            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[pointIndex], unitPoints[index]));
                            if (shape.LineParam.Length != 0.0)
                            {
                                shape.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                                lines.Add(shape);
                                break;
                            }
                        }
                        pointIndex = searchIndex - 1;
                    }
                    firstLines.RemoveAt(i);
                    if (firstLines.Count == i)
                    {
                        firstLines.AddRange(lines);
                    }
                    else
                    {
                        firstLines.InsertRange(i, lines);
                    }
                    i--;
                    break;
                }
            }
        }

        private static bool IsSameDirection(double angleToCompare, double angle)
        {
            return angleToCompare.Round() % 360.0 == angle.Round() % 360.0;
        }

        private static List<List<LineTool>> ChainConnectedLines(List<LineTool> firstLines)
        {
            List<List<LineTool>> list = [];
            int num;
            for (num = 0; num < firstLines.Count; num++)
            {
                LineTool line = firstLines[num];
                List<UnitPoint> unitPoints = [line.LineParam.StartPoint, line.LineParam.EndPoint];
                List<LineTool> lines = [line];
                List<LineTool> otherLines = [.. from otherLineTool in firstLines.Skip(1).ToList()
                                        where IsParallel(otherLineTool.LineParam.Angle, line.LineParam.Angle)
                                        select otherLineTool];
                UnitPoint unitPoint = line.LineParam.EndPoint;
                for (int index = 0; index < otherLines.Count; index++)
                {
                    LineTool lineTool = otherLines[index];
                    if (unitPoint.IsEqual(lineTool.LineParam.StartPoint))
                    {
                        unitPoint = lineTool.LineParam.EndPoint;
                        unitPoints.Add(lineTool.LineParam.EndPoint);
                        lines.Add(lineTool);
                        otherLines.RemoveAt(index);
                        index = -1;
                    }
                    else if (unitPoint.IsEqual(lineTool.LineParam.EndPoint))
                    {
                        unitPoint = lineTool.LineParam.StartPoint;
                        unitPoints.Add(lineTool.LineParam.StartPoint);
                        lines.Add(lineTool);
                        otherLines.RemoveAt(index);
                        index = -1;
                    }
                }
                UnitPoint otherUnitPoint = line.LineParam.StartPoint;
                for (int lineIndex = 0; lineIndex < otherLines.Count; lineIndex++)
                {
                    LineTool otherLine = otherLines[lineIndex];
                    if (otherUnitPoint.IsEqual(otherLine.LineParam.StartPoint))
                    {
                        otherUnitPoint = otherLine.LineParam.EndPoint;
                        lines.Add(otherLine);
                        unitPoints.Insert(0, otherLine.LineParam.EndPoint);
                        otherLines.RemoveAt(lineIndex);
                        lineIndex = -1;
                    }
                    else if (otherUnitPoint.IsEqual(otherLine.LineParam.EndPoint))
                    {
                        otherUnitPoint = otherLine.LineParam.StartPoint;
                        lines.Add(otherLine);
                        unitPoints.Insert(0, otherLine.LineParam.StartPoint);
                        otherLines.RemoveAt(lineIndex);
                        lineIndex = -1;
                    }
                }
                List<LineTool> thirdLines = [.. PolyLineTool.GetLines(unitPoints).Cast<LineTool>()];
                thirdLines.ForEach(otherLineTool =>
                {
                    otherLineTool.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                });
                list.Add(thirdLines);
                lines.ForEach(usedLine =>
                {
                    _ = firstLines.Remove(usedLine);
                });
                num--;
            }
            for (int groupIndex = 0; groupIndex < list.Count; groupIndex++)
            {
                List<LineTool> fourthLines = list[groupIndex];
                UnitPoint startPoint = fourthLines.First().LineParam.StartPoint;
                UnitPoint endPoint = fourthLines.Last().LineParam.EndPoint;
                for (int otherGroupIndex = 0; otherGroupIndex < list.Count; otherGroupIndex++)
                {
                    if (groupIndex == otherGroupIndex)
                    {
                        continue;
                    }
                    List<LineTool> lineTools = list[otherGroupIndex];
                    UnitPoint otherStartPoint = lineTools.First().LineParam.StartPoint;
                    UnitPoint otherEndPoint = lineTools.Last().LineParam.EndPoint;
                    bool flag = false;
                    if (endPoint.IsEqual(otherStartPoint))
                    {
                        fourthLines.AddRange(lineTools);
                        flag = true;
                    }
                    else if (startPoint.IsEqual(otherEndPoint))
                    {
                        fourthLines.InsertRange(0, lineTools);
                        flag = true;
                    }
                    else if (endPoint.IsEqual(otherEndPoint))
                    {
                        lineTools.ForEach(otherLineTool =>
                        {
                            otherLineTool.LineParam.ChangeParameterOrder();
                        });
                        lineTools.Reverse();
                        fourthLines.AddRange(lineTools);
                        flag = true;
                    }
                    else if (startPoint.IsEqual(otherStartPoint))
                    {
                        lineTools.ForEach(otherLineTool =>
                        {
                            otherLineTool.LineParam.ChangeParameterOrder();
                        });
                        lineTools.Reverse();
                        fourthLines.InsertRange(0, lineTools);
                        flag = true;
                    }
                    if (flag)
                    {
                        list.RemoveAt(otherGroupIndex);
                        otherGroupIndex--;
                        groupIndex--;
                        break;
                    }
                }
            }
            List<List<LineTool>> chains = [list[0]];
            list.RemoveAt(0);
            for (int count = list.Count; count > 0; count = list.Count)
            {
                List<LineTool> source = chains.Last();
                UnitPoint secondUnitPoint = source.Last().LineParam.EndPoint;
                List<LineTool> byStartDistance = list.OrderBy(group => PointHelper.Distance(group[0].LineParam.StartPoint, secondUnitPoint)).First();
                List<LineTool> byEndDistance = list.OrderBy(otherSource => PointHelper.Distance(otherSource.Last().LineParam.EndPoint, secondUnitPoint)).Last();
                double startDistance = PointHelper.Distance(byStartDistance.First().LineParam.StartPoint, secondUnitPoint).RoundToThreePrecision();
                double endDistance = PointHelper.Distance(byEndDistance.Last().LineParam.EndPoint, secondUnitPoint).RoundToThreePrecision();
                if (endDistance > startDistance)
                {
                    List<LineTool> item = byStartDistance;
                    _ = list.Remove(item);
                    chains.Add(item);
                }
                else
                {
                    List<LineTool> nextChain = byEndDistance;
                    _ = list.Remove(nextChain);
                    nextChain.ForEach(otherLineTool =>
                    {
                        otherLineTool.LineParam.ChangeParameterOrder();
                    });
                    nextChain.Reverse();
                    chains.Add(nextChain);
                }
            }
            return chains;
        }

        private static bool IsParallel(double firstAngle, double secondAngle)
        {
            return WrapAngle(firstAngle).Round() % 180.0 == WrapAngle(secondAngle).Round() % 180.0;
        }

        private static double WrapAngle(double angle)
        {
            return (360.0 + angle) % 360.0;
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
            if (Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                return;
            }
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (AutoOrderedCommonCutLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, autoOrderedCommonCutLeadPoint))
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints = [.. list.Cast<AutoOrderedCommonCutLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, leadIndex);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(autoOrderedCommonCutLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, leadIndex);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
        }

    }
}
