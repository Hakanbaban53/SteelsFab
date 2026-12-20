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
    public abstract class LeadPoint : ICloneable
    {
        public enum MeetingPoint
        {
            StartStart,
            StartEnd,
            EndStart,
            EndEnd,
            DoesNotMeet
        }

        public const double ZeroLeadinArcRadius = 0.0001;

        [ProtoMember(1, AsReference = true)]
        private IDrawObject _LeadInObject;

        [ProtoMember(2, AsReference = true)]
        private IDrawObject _LeadOutObject;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject> _drawObjects;

        private List<IDrawObject> _cuttingDrawingObjects;

        [ProtoMember(4)]
        public bool IsGeneratedBasedOnNewStrategy;

        [ProtoMember(5)]
        public UnitPoint LineStartPoint;

        [ProtoMember(6)]
        public UnitPoint LineEndPoint;

        [ProtoMember(7)]
        public UnitPoint LeadInPoint;

        [ProtoMember(8)]
        public UnitPoint LiloPointOnShape;

        [ProtoMember(9)]
        public UnitPoint LiPointOnShape;

        [ProtoMember(10)]
        public UnitPoint LoPointOnShape;

        [ProtoMember(11)]
        public bool IsLiloPointOnShapeDifferent;

        [ProtoMember(12)]
        public UnitPoint LeadOutPoint;

        [ProtoMember(13, AsReference = true)]
        public CAMShapeTool CamShape;

        [ProtoMember(14)]
        public CommonEnums.eRotationDirection CuttingDirection;

        [ProtoMember(15)]
        public CommonEnums.eOperationMode OperationMode;

        [ProtoMember(16)]
        public UnitPoint LeadInArcCenterPoint;

        [ProtoMember(17)]
        public UnitPoint LeadOutArcCenterPoint;

        [ProtoMember(18)]
        public bool IsLeadInAsArcSelected;

        [ProtoMember(19)]
        public bool IsLeadOutAsArcSelected;

        [ProtoMember(20)]
        public double LeadInAngle;

        [ProtoMember(21)]
        public double LeadOutAngle;

        [ProtoMember(22)]
        public double LeadInRadius;

        [ProtoMember(23)]
        public double LeadOutRadius;

        [ProtoMember(24)]
        public double LeadInLength;

        [ProtoMember(25)]
        public double LeadOutLength;

        [ProtoMember(26)]
        public int CommonCutGroupIndex = -1;

        [ProtoMember(27)]
        public double PreviousLeadInObjectAngle = -1.0;

        [ProtoMember(28)]
        public UnitPoint PiercingHoleCenterPoint = UnitPoint.Empty;

        [ProtoMember(29)]
        public double PiercingHoleRadius = -1.0;

        [ProtoMember(31)]
        public BevelCuttingType Type;

        [ProtoMember(41, AsReference = true)]
        private LeadObjectCuttingDirection m_LeadObjectCuttingDirection;

        [ProtoMember(42, AsReference = true)]
        private FlyCutData m_LeadObjectFlyCut;

        [ProtoMember(30)]
        public CommonEnums.LeadPointType LeadPointType { get; set; }

        [ProtoMember(32, AsReference = true)]
        public IDrawObject LastCutEdge { get; private set; }

        [ProtoMember(33)]
        public bool IsBevelPiercing { get; private set; }

        [ProtoMember(34)]
        public bool IsOuterLead { get; set; }

        [ProtoMember(35)]
        public double LeadInCAxisStartAngle { get; set; }

        [ProtoMember(36)]
        public double LeadInCAxisEndAngle { get; set; }

        [ProtoMember(37)]
        public double LeadOutCAxisStartAngle { get; set; }

        [ProtoMember(38)]
        public double LeadOutCAxisEndAngle { get; set; }

        [ProtoMember(39, AsReference = true)]
        public IDrawObject OriginalDrawObject { get; set; }

        [ProtoMember(40)]
        public bool IsModified { get; set; }

        public IDrawObject LeadInObject
        {
            get
            {
                return _LeadInObject;
            }
            set
            {
                _LeadInObject = value;
                if (_LeadInObject != null)
                {
                    if (_LeadInObject is LineTool)
                    {
                        LineParameter lineParam = (_LeadInObject as LineTool).LineParam;
                        LeadInPoint = lineParam.StartPoint;
                        LiloPointOnShape = lineParam.EndPoint;
                    }
                    else
                    {
                        ArcParameter arcParam = (_LeadInObject as ArcTool).ArcParam;
                        LeadInArcCenterPoint = arcParam.CenterPoint;
                        LeadInPoint = arcParam.StartPoint;
                        LiloPointOnShape = arcParam.EndPoint;
                    }
                }
            }
        }

        public IDrawObject LeadOutObject
        {
            get
            {
                return _LeadOutObject;
            }
            set
            {
                _LeadOutObject = value;
                if (_LeadOutObject != null)
                {
                    if (_LeadOutObject is LineTool)
                    {
                        LineParameter lineParam = (_LeadOutObject as LineTool).LineParam;
                        LiloPointOnShape = lineParam.StartPoint;
                        LeadOutPoint = lineParam.EndPoint;
                    }
                    else
                    {
                        ArcParameter arcParam = (_LeadOutObject as ArcTool).ArcParam;
                        LeadOutArcCenterPoint = arcParam.CenterPoint;
                        LiloPointOnShape = arcParam.StartPoint;
                        LeadOutPoint = arcParam.EndPoint;
                    }
                }
            }
        }

        public List<IDrawObject> DrawObjects
        {
            get
            {
                return _drawObjects;
            }
            set
            {
                _drawObjects = value;
            }
        }

        public List<IDrawObject> CuttingDrawingObjects
        {
            get
            {
                return _cuttingDrawingObjects;
            }
            set
            {
                _cuttingDrawingObjects = value;
            }
        }

        public LeadObjectCuttingDirection LeadCuttingDirection
        {
            get
            {
                return m_LeadObjectCuttingDirection ?? (m_LeadObjectCuttingDirection = new LeadObjectCuttingDirection(CuttingDirection));
            }
            set
            {
                m_LeadObjectCuttingDirection = value;
            }
        }

        public FlyCutData FlyCutData
        {
            get
            {
                return m_LeadObjectFlyCut;
            }
            set
            {
                m_LeadObjectFlyCut = value;
            }
        }

        public void UpdateLeadObjectLength(LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0)
        {
            if (idrawObject_0 is LineTool)
            {
                if (bool_0)
                {
                    leadPoint_0.LeadOutLength = (idrawObject_0 as LineTool).LineParam.Length;
                }
                else
                {
                    leadPoint_0.LeadInLength = (idrawObject_0 as LineTool).LineParam.Length;
                }
            }
            if (idrawObject_0 is ArcTool)
            {
                if (bool_0)
                {
                    leadPoint_0.LeadOutLength = ArcHelper.GetArcLenght((idrawObject_0 as ArcTool).ArcParam);
                }
                else
                {
                    leadPoint_0.LeadInLength = ArcHelper.GetArcLenght((idrawObject_0 as ArcTool).ArcParam);
                }
            }
        }

        public LeadPoint()
        {
        }

        public LeadPoint(LeadSettings leadSettings_0, bool bool_0)
        {
            LiloPointOnShape = UnitPoint.Empty;
            LeadInPoint = UnitPoint.Empty;
            LeadOutPoint = UnitPoint.Empty;
            CamShape = null;
            DrawObjects = new List<IDrawObject>();
            OriginalDrawObject = null;
            CuttingDirection = leadSettings_0.DefaultDirectionEnum;
            LineStartPoint = UnitPoint.Null;
            LineEndPoint = UnitPoint.Null;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            LeadInArcCenterPoint = new UnitPoint(0.0, 0.0);
            LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
            _LeadInObject = null;
            _LeadOutObject = null;
            LiPointOnShape = new UnitPoint(0.0, 0.0);
            LoPointOnShape = new UnitPoint(0.0, 0.0);
            LeadCuttingDirection = new LeadObjectCuttingDirection(CuttingDirection);
            IsLiloPointOnShapeDifferent = false;
            IsModified = false;
            IsOuterLead = !bool_0;
            CuttingDrawingObjects = new List<IDrawObject>();
            if (bool_0)
            {
                LeadInAngle = smethod_2(leadSettings_0.InnerLeadInAngle);
                LeadOutAngle = smethod_2(leadSettings_0.InnerLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings_0.InnerLeadInArcRadius) ? leadSettings_0.InnerLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings_0.InnerLeadOutArcRadius) ? leadSettings_0.InnerLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings_0.InnerLeadInLength;
                LeadOutLength = leadSettings_0.InnerLeadOutLength;
                IsLeadInAsArcSelected = leadSettings_0.IsInnerLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings_0.IsInnerLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings_0.InnerLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings_0.InnerLeadOutArcLength;
                }
            }
            else
            {
                LeadInAngle = smethod_2(leadSettings_0.OuterLeadInAngle);
                LeadOutAngle = smethod_2(leadSettings_0.OuterLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings_0.OuterLeadInArcRadius) ? leadSettings_0.OuterLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings_0.OuterLeadOutArcRadius) ? leadSettings_0.OuterLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings_0.OuterLeadInLength;
                LeadOutLength = leadSettings_0.OuterLeadOutLength;
                IsLeadInAsArcSelected = leadSettings_0.IsOuterLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings_0.IsOuterLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings_0.OuterLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings_0.OuterLeadOutArcLength;
                }
            }
            if (Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        public LeadPoint(LeadPoint leadPoint_0)
        {
            Type = leadPoint_0.Type;
            LiloPointOnShape = leadPoint_0.LiloPointOnShape;
            LeadInPoint = leadPoint_0.LeadInPoint;
            LeadOutPoint = leadPoint_0.LeadOutPoint;
            CamShape = leadPoint_0.CamShape;
            if (leadPoint_0.DrawObjects != null)
            {
                DrawObjects = leadPoint_0.DrawObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
            }
            OriginalDrawObject = leadPoint_0.OriginalDrawObject;
            CuttingDirection = leadPoint_0.CuttingDirection;
            CuttingDrawingObjects = new List<IDrawObject>();
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint_0.LeadCuttingDirection.ManualCuttingDirection);
            LineStartPoint = leadPoint_0.LineStartPoint;
            LineEndPoint = leadPoint_0.LineEndPoint;
            OperationMode = leadPoint_0.OperationMode;
            LeadInArcCenterPoint = leadPoint_0.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint_0.LeadOutArcCenterPoint;
            if (leadPoint_0._LeadInObject != null)
            {
                _LeadInObject = leadPoint_0._LeadInObject.Clone();
            }
            if (leadPoint_0._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint_0._LeadOutObject.Clone();
            }
            LiPointOnShape = leadPoint_0.LiPointOnShape;
            LoPointOnShape = leadPoint_0.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint_0.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint_0.LeadInAngle;
            LeadOutAngle = leadPoint_0.LeadOutAngle;
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint_0.LeadInRadius) ? leadPoint_0.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint_0.LeadOutRadius) ? leadPoint_0.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint_0.LeadInLength;
            LeadOutLength = leadPoint_0.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            IsModified = leadPoint_0.IsModified;
            IsOuterLead = leadPoint_0.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint_0.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint_0.PiercingHoleRadius;
            if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        public LeadPoint(LeadPoint leadPoint_0, bool bool_0)
        {
            Type = leadPoint_0.Type;
            LiloPointOnShape = leadPoint_0.LiloPointOnShape;
            LeadInPoint = leadPoint_0.LeadInPoint;
            LeadOutPoint = leadPoint_0.LeadOutPoint;
            CamShape = leadPoint_0.CamShape;
            if (leadPoint_0.DrawObjects != null)
            {
                DrawObjects = leadPoint_0.DrawObjects.CloneWithSameId();
            }
            OriginalDrawObject = leadPoint_0.OriginalDrawObject;
            CuttingDirection = leadPoint_0.CuttingDirection;
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint_0.LeadCuttingDirection.ManualCuttingDirection);
            CuttingDrawingObjects = new List<IDrawObject>();
            LineStartPoint = leadPoint_0.LineStartPoint;
            LineEndPoint = leadPoint_0.LineEndPoint;
            OperationMode = leadPoint_0.OperationMode;
            LeadInArcCenterPoint = leadPoint_0.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint_0.LeadOutArcCenterPoint;
            if (leadPoint_0._LeadInObject != null)
            {
                _LeadInObject = leadPoint_0._LeadInObject.CloneDrawingObjectWithSameId();
            }
            if (leadPoint_0._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint_0._LeadOutObject.CloneDrawingObjectWithSameId();
            }
            LiPointOnShape = leadPoint_0.LiPointOnShape;
            LoPointOnShape = leadPoint_0.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint_0.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint_0.LeadInAngle;
            LeadOutAngle = leadPoint_0.LeadOutAngle;
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint_0.LeadInRadius) ? leadPoint_0.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint_0.LeadOutRadius) ? leadPoint_0.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint_0.LeadInLength;
            LeadOutLength = leadPoint_0.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            IsModified = leadPoint_0.IsModified;
            IsOuterLead = leadPoint_0.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint_0.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint_0.PiercingHoleRadius;
            if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        public object Clone()
        {
            LeadPoint leadPoint = CloneMember();
            leadPoint.IsOuterLead = IsOuterLead;
            leadPoint.IsGeneratedBasedOnNewStrategy = IsGeneratedBasedOnNewStrategy;
            leadPoint.IsBevelPiercing = IsBevelPiercing;
            leadPoint.LeadInCAxisStartAngle = LeadInCAxisStartAngle;
            leadPoint.LeadInCAxisEndAngle = LeadInCAxisEndAngle;
            leadPoint.LeadOutCAxisStartAngle = LeadOutCAxisStartAngle;
            leadPoint.LeadOutCAxisEndAngle = LeadOutCAxisEndAngle;
            leadPoint.PreviousLeadInObjectAngle = PreviousLeadInObjectAngle;
            leadPoint.FlyCutData = FlyCutData;
            return leadPoint;
        }

        protected abstract LeadPoint CloneMember();

        public virtual bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            if (!LiloPointOnShape.IsEmpty)
            {
                LiloPointOnShape = GetMirroredPoint(LiloPointOnShape, axisForFlip, flipType);
            }
            if (!LiPointOnShape.IsEmpty)
            {
                LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            }
            if (!LoPointOnShape.IsEmpty)
            {
                LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            }
            LeadInPoint = GetMirroredPoint(LeadInPoint, axisForFlip, flipType);
            LeadOutPoint = GetMirroredPoint(LeadOutPoint, axisForFlip, flipType);
            if (IsLeadInAsArcSelected)
            {
                LeadInArcCenterPoint = GetMirroredPoint(LeadInArcCenterPoint, axisForFlip, flipType);
            }
            if (IsLeadOutAsArcSelected)
            {
                LeadOutArcCenterPoint = GetMirroredPoint(LeadOutArcCenterPoint, axisForFlip, flipType);
            }
            UnitPoint leadInPoint = LeadInPoint;
            LeadInPoint = LeadOutPoint;
            LeadOutPoint = leadInPoint;
            smethod_1(axisForFlip, DrawObjects, flipType);
            ShapeHelper.ReverseShapes(ref _drawObjects);
            SetLeadObject();
            return true;
        }

        public virtual bool Rotate(double degree, UnitPoint refPoint)
        {
            if (!LiloPointOnShape.IsEmpty)
            {
                LiloPointOnShape = PointHelper.GetRotatedPoint(LiloPointOnShape, refPoint, degree);
            }
            if (!LiPointOnShape.IsEmpty)
            {
                LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            }
            if (!LoPointOnShape.IsEmpty)
            {
                LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            }
            LeadInPoint = PointHelper.GetRotatedPoint(LeadInPoint, refPoint, degree);
            LeadOutPoint = PointHelper.GetRotatedPoint(LeadOutPoint, refPoint, degree);
            if (!PiercingHoleCenterPoint.IsEmpty)
            {
                PiercingHoleCenterPoint = PointHelper.GetRotatedPoint(PiercingHoleCenterPoint, refPoint, degree);
            }
            if (IsLeadInAsArcSelected)
            {
                LeadInArcCenterPoint = PointHelper.GetRotatedPoint(LeadInArcCenterPoint, refPoint, degree);
            }
            if (IsLeadOutAsArcSelected)
            {
                LeadOutArcCenterPoint = PointHelper.GetRotatedPoint(LeadOutArcCenterPoint, refPoint, degree);
            }
            if (!DrawObjects.IsNullOrEmpty())
            {
                DrawObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.RotateShape(degree, refPoint);
                });
            }
            if (LeadInObject != null)
            {
                LeadInObject.RotateShape(degree, refPoint);
            }
            if (LeadOutObject != null)
            {
                LeadOutObject.RotateShape(degree, refPoint);
            }
            return true;
        }

        public virtual bool Rotate(double degree, UnitPoint refPoint, bool validateCAxis)
        {
            return Rotate(degree, refPoint);
        }

        public virtual bool Move(UnitPoint offset)
        {
            LiloPointOnShape += offset;
            LeadInPoint += offset;
            LeadOutPoint += offset;
            if (PiercingHoleCenterPoint != UnitPoint.Empty)
            {
                PiercingHoleCenterPoint += offset;
            }
            if (IsLeadInAsArcSelected)
            {
                LeadInArcCenterPoint += offset;
            }
            if (IsLeadOutAsArcSelected)
            {
                LeadOutArcCenterPoint += offset;
            }
            if (!DrawObjects.IsNullOrEmpty())
            {
                DrawObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.Move(offset);
                });
            }
            if (LeadInObject != null)
            {
                LeadInObject.Move(offset);
            }
            if (LeadOutObject != null)
            {
                LeadOutObject.Move(offset);
            }
            return true;
        }

        public virtual void MoveLeadPointsObjectsCollection(List<List<IDrawObject>> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            foreach (List<IDrawObject> item in list_0)
            {
                item.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.Move(unitPoint_0);
                });
            }
        }

        public virtual void SetLeadObject()
        {
            bool isLeadInAsArcSelected = IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected2 = IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected2 = IsLeadOutAsArcSelected;
            UnitPoint unitPoint = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint unitPoint2 = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            CommonEnums.eRotationDirection manualCuttingDirection = LeadCuttingDirection.ManualCuttingDirection;
            if (DrawObjects == null)
            {
                return;
            }
            if (CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (isLeadInAsArcSelected)
                {
                    double r = PointHelper.Distance(LeadInArcCenterPoint, unitPoint);
                    ArcParameter shapeParam = new(LeadInArcCenterPoint, r, LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    _LeadInObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam);
                }
                else
                {
                    LineParameter shapeParam2 = new(LeadInPoint, unitPoint);
                    _LeadInObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
                }
                if (isLeadOutAsArcSelected)
                {
                    double r2 = PointHelper.Distance(LeadOutArcCenterPoint, unitPoint2);
                    ArcParameter shapeParam3 = new(LeadOutArcCenterPoint, r2, unitPoint2, LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam3);
                }
                else
                {
                    LineParameter shapeParam4 = new(unitPoint2, LeadOutPoint);
                    _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam4);
                }
            }
            else
            {
                if (isLeadInAsArcSelected2)
                {
                    double r3 = PointHelper.Distance(LeadInArcCenterPoint, unitPoint);
                    ArcParameter shapeParam5 = new(LeadInArcCenterPoint, r3, LeadInPoint, unitPoint, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    _LeadInObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam5);
                }
                else
                {
                    LineParameter shapeParam6 = new(LeadInPoint, unitPoint);
                    _LeadInObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam6);
                }
                if (isLeadOutAsArcSelected2)
                {
                    double r4 = PointHelper.Distance(LeadOutArcCenterPoint, unitPoint2);
                    ArcParameter shapeParam7 = new(LeadOutArcCenterPoint, r4, unitPoint2, LeadOutPoint, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam7);
                }
                else
                {
                    LineParameter shapeParam8 = new(unitPoint2, LeadOutPoint);
                    _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam8);
                }
            }
            method_2();
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
        {
            if (this is RemnantLeadPoint)
            {
                LineTool line = LineTool.GetLine(new LineParameter(LeadInPoint, LiPointOnShape));
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.LeadInColor);
                RemnantTool remnantTool = DrawObjects.First() as RemnantTool;
                LineTool line2 = LineTool.GetLine(new LineParameter(remnantTool.RemnantParam.Points.Last(), LeadOutPoint));
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line2, CommonEnums.eDrawingColorType.LeadOutColor);
            }
            UnitPoint p = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint p2 = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            if (CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
                {
                    ArcParameter arcPara = LeadInObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara), CommonEnums.eDrawingColorType.LeadInColor);
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
                }
                if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
                {
                    if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                    {
                        ArcParameter arcPara2 = LeadOutObject.ShapeParam as ArcParameter;
                        yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara2), CommonEnums.eDrawingColorType.LeadOutColor);
                    }
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
                }
                yield break;
            }
            if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
            {
                ArcParameter arcPara3 = LeadInObject.ShapeParam as ArcParameter;
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara3), CommonEnums.eDrawingColorType.LeadInColor);
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
            }
            if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
            {
                if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                {
                    ArcParameter arcPara4 = LeadOutObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara4), CommonEnums.eDrawingColorType.LeadOutColor);
                }
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointPiercingIDrawObjs()
        {
            if (OperationMode == CommonEnums.eOperationMode.Marking)
            {
                yield break;
            }
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
                yield break;
            }
            if (this is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = this as MicroJointCloseShapeLeadPoint;
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    if (microJointLeadPoint.PiercingHoleCenterPoint != UnitPoint.Empty && microJointLeadPoint.PiercingHoleRadius != -1.0)
                    {
                        CircleParameter circlePara2 = new(microJointLeadPoint.PiercingHoleCenterPoint, microJointLeadPoint.PiercingHoleRadius);
                        yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara2), microJointLeadPoint.IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
                    }
                }
            }
            if (!(this is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                yield break;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = this as AutoOrderedCommonCutCloseShapeLeadPoint;
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
            {
                if (autoOrderedCommonCutLeadPoint.PiercingHoleCenterPoint != UnitPoint.Empty && autoOrderedCommonCutLeadPoint.PiercingHoleRadius != -1.0)
                {
                    CircleParameter circlePara3 = new(autoOrderedCommonCutLeadPoint.PiercingHoleCenterPoint, autoOrderedCommonCutLeadPoint.PiercingHoleRadius);
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara3), autoOrderedCommonCutLeadPoint.IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
                }
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetBevelLeadPointIDrawObjs()
        {
            UnitPoint p = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint p2 = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            if (CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
                {
                    ArcParameter arcPara = LeadInObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara), CommonEnums.eDrawingColorType.LeadInColor);
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
                }
                if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
                {
                    if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                    {
                        ArcParameter arcPara2 = LeadOutObject.ShapeParam as ArcParameter;
                        yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara2), CommonEnums.eDrawingColorType.LeadOutColor);
                    }
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
                }
                yield break;
            }
            if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
            {
                ArcParameter arcPara3 = LeadInObject.ShapeParam as ArcParameter;
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara3), CommonEnums.eDrawingColorType.LeadInColor);
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
            }
            if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
            {
                if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                {
                    ArcParameter arcPara4 = LeadOutObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara4), CommonEnums.eDrawingColorType.LeadOutColor);
                }
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetBevelLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLastCutEdgeLeadPointIDrawObjs()
        {
            UnitPoint p = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint p2 = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            if (CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
                {
                    ArcParameter arcPara = LeadInObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara), CommonEnums.eDrawingColorType.LeadInColor);
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
                }
                if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
                {
                    if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                    {
                        ArcParameter arcPara2 = LeadOutObject.ShapeParam as ArcParameter;
                        yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara2), CommonEnums.eDrawingColorType.LeadOutColor);
                    }
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
                }
                yield break;
            }
            if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
            {
                ArcParameter arcPara3 = LeadInObject.ShapeParam as ArcParameter;
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara3), CommonEnums.eDrawingColorType.LeadInColor);
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
            }
            if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
            {
                if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                {
                    ArcParameter arcPara4 = LeadOutObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara4), CommonEnums.eDrawingColorType.LeadOutColor);
                }
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLastcutEdgeLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetCutEdgeNotCutEdgeLeadPointIDrawObjs()
        {
            UnitPoint p = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint p2 = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            if (CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
                {
                    ArcParameter arcPara = LeadInObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara), CommonEnums.eDrawingColorType.LeadInColor);
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
                }
                if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
                {
                    if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                    {
                        ArcParameter arcPara2 = LeadOutObject.ShapeParam as ArcParameter;
                        yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara2), CommonEnums.eDrawingColorType.LeadOutColor);
                    }
                }
                else
                {
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
                }
                yield break;
            }
            if (IsLeadInAsArcSelected && LeadInObject.ShapeParam is ArcParameter)
            {
                ArcParameter arcPara3 = LeadInObject.ShapeParam as ArcParameter;
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara3), CommonEnums.eDrawingColorType.LeadInColor);
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(LeadInPoint, p)), CommonEnums.eDrawingColorType.LeadInColor);
            }
            if (IsLeadOutAsArcSelected && LeadOutObject.ShapeParam is ArcParameter)
            {
                if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                {
                    ArcParameter arcPara4 = LeadOutObject.ShapeParam as ArcParameter;
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(ArcTool.GetArc(arcPara4), CommonEnums.eDrawingColorType.LeadOutColor);
                }
            }
            else
            {
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(LineTool.GetLine(new LineParameter(p2, LeadOutPoint)), CommonEnums.eDrawingColorType.LeadOutColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.eDrawingColorType.ZeroPiercingHoleColor : CommonEnums.eDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual bool IsZeroLeadIn()
        {
            double num = ShapeHelper.smethod_86(LeadInObject);
            if (num < 0.0)
            {
                return false;
            }
            if (num.EqualsInPrecision4(0.0))
            {
                return true;
            }
            return false;
        }

        public virtual bool IsMatching(IDrawObject idrawObject_0)
        {
            return OriginalDrawObject == idrawObject_0;
        }

        public virtual bool IsMatching(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            bool flag = OriginalDrawObject == idrawObject_0;
            if (!unitPoint_0.IsNullOrEmpty() && flag)
            {
                return IsPointOnLeadPointDrawingObjects(unitPoint_0);
            }
            return flag;
        }

        public virtual bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return DrawObjects.Any((IDrawObject idrawObject_0) => ShapeHelper.smethod_105(idrawObject_0, point, halfLineWidth));
        }

        public virtual List<IDrawObject> GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
        {
            List<IDrawObject> list_ = currentLeadPoint.DrawObjects.CloneWithSameId();
            if (list_ != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
            {
                if (smethod_3(OriginalDrawObject as CloseShapeTool))
                {
                    List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(currentLeadPoint.DrawObjects, currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection, bool_2: true, bool_3: false);
                    if (list == null)
                    {
                        return null;
                    }
                    return list;
                }
                ShapeHelper.ReverseShapes(ref list_);
            }
            return list_;
        }

        protected static UnitPoint GetMirroredPoint(UnitPoint unitPoint_0, double double_0, CommonEnums.eFlipType eFlipType_0)
        {
            return PointHelper.GetRotatedPoint(unitPoint_1: (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint_0.XWhole, double_0) : new UnitPoint(double_0, unitPoint_0.YWhole), unitPoint_0: unitPoint_0, double_0: 180.0);
        }

        private static void smethod_1(double double_0, List<IDrawObject> list_0, CommonEnums.eFlipType eFlipType_0)
        {
            foreach (IDrawObject item in list_0)
            {
                if (item is ArcTool)
                {
                    UnitPoint[] points = item.ShapeParam.Points;
                    UnitPoint[] array = new UnitPoint[points.Length];
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[i].X, double_0) : new UnitPoint(double_0, points[i].Y);
                        ref UnitPoint reference = ref array[points.Length - i - 1];
                        reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
                    }
                    item.ShapeParam.Points = array;
                }
                else if (item is CurveTool)
                {
                    CurveParameter curveParameter = item.ShapeParam as CurveParameter;
                    UnitPoint[] array2 = new UnitPoint[3] { curveParameter.StartPoint, curveParameter.CenterPoint, curveParameter.EndPoint };
                    UnitPoint[] array3 = new UnitPoint[array2.Length];
                    for (int j = 0; j < array2.Length; j++)
                    {
                        UnitPoint unitPoint2 = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(array2[j].X, double_0) : new UnitPoint(double_0, array2[j].Y);
                        ref UnitPoint reference2 = ref array3[array2.Length - j - 1];
                        reference2 = PointHelper.GetRotatedPoint(array2[j], unitPoint2, 180.0);
                    }
                    curveParameter.StartPoint = array3[0];
                    curveParameter.CenterPoint = array3[1];
                    curveParameter.EndPoint = array3[2];
                }
                else
                {
                    UnitPoint[] points2 = item.ShapeParam.Points;
                    UnitPoint[] array4 = new UnitPoint[points2.Length];
                    for (int k = 0; k < points2.Length; k++)
                    {
                        UnitPoint unitPoint3 = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points2[k].X, double_0) : new UnitPoint(double_0, points2[k].Y);
                        ref UnitPoint reference3 = ref array4[k];
                        reference3 = PointHelper.GetRotatedPoint(points2[k], unitPoint3, 180.0);
                    }
                    item.ShapeParam.Points = array4;
                }
            }
        }

        internal static double smethod_2(double double_0)
        {
            for (double_0 %= 180.0; double_0 < 0.0; double_0 += 360.0)
            {
            }
            return double_0;
        }

        internal void method_1()
        {
            if (DrawObjects == null || DrawObjects.Count == 0)
            {
                return;
            }
            IDrawObject drawObject = DrawObjects.First();
            if (drawObject == null)
            {
                return;
            }
            IDrawObject drawObject2 = DrawObjects.Last();
            if (drawObject2 == null)
            {
                return;
            }
            if (Type == BevelCuttingType.Side)
            {
                bool flag = IsSideAndBevelTransitionApplicable(drawObject);
                bool flag2 = IsSideAndBevelTransitionApplicable(drawObject2);
                if (!flag && !flag2)
                {
                    return;
                }
            }
            IDrawObject leadInObject = LeadInObject;
            if (leadInObject == null)
            {
                return;
            }
            IDrawObject leadOutObject = LeadOutObject;
            if (leadOutObject == null)
            {
                return;
            }
            leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
            leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
            if (leadInObject.ShapeParam.Bevel != null && leadInObject.ObjectType != CommonEnums.eShape.Line)
            {
                double cAxisStartAngle = leadInObject.ShapeParam.Bevel.CAxisStartAngle;
                leadInObject.ShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                double num = 0.0;
                if (leadInObject.ObjectType == CommonEnums.eShape.Arc)
                {
                    num = (leadInObject as ArcTool).ArcParam.SweepAngle;
                }
                else if (leadInObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    num = (leadInObject as CurveTool).CurveParam.SweepAngle;
                }
                leadInObject.ShapeParam.Bevel.CAxisStartAngle = cAxisStartAngle - num;
            }
            if (leadOutObject.ShapeParam.Bevel != null && leadOutObject.ObjectType != CommonEnums.eShape.Line)
            {
                double cAxisEndAngle = leadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                leadOutObject.ShapeParam.Bevel.CAxisStartAngle = cAxisEndAngle;
                double num2 = 0.0;
                if (leadOutObject.ObjectType == CommonEnums.eShape.Arc)
                {
                    num2 = (leadOutObject as ArcTool).ArcParam.SweepAngle;
                }
                else if (leadOutObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    num2 = (leadOutObject as CurveTool).CurveParam.SweepAngle;
                }
                leadOutObject.ShapeParam.Bevel.CAxisEndAngle = cAxisEndAngle + num2;
            }
        }

        internal void method_2()
        {
            if (CuttingDirection != LeadCuttingDirection.ManualCuttingDirection)
            {
                method_3();
                return;
            }
            List<IDrawObject> drawObjects = DrawObjects;
            if (drawObjects == null || drawObjects.Count == 0)
            {
                return;
            }
            IDrawObject drawObject = drawObjects.First();
            if (drawObject == null)
            {
                return;
            }
            IDrawObject drawObject2 = drawObjects.Last();
            if (drawObject2 == null)
            {
                return;
            }
            IDrawObject leadInObject = LeadInObject;
            if (leadInObject == null)
            {
                return;
            }
            IDrawObject leadOutObject = LeadOutObject;
            if (leadOutObject != null)
            {
                leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
                leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                if (leadInObject.ShapeParam.Bevel != null)
                {
                    leadInObject.ShapeParam.Bevel.CAxisStartAngle = LeadInCAxisStartAngle;
                    leadInObject.ShapeParam.Bevel.CAxisEndAngle = LeadInCAxisEndAngle;
                }
                if (leadOutObject.ShapeParam.Bevel != null)
                {
                    leadOutObject.ShapeParam.Bevel.CAxisStartAngle = LeadOutCAxisStartAngle;
                    leadOutObject.ShapeParam.Bevel.CAxisEndAngle = LeadOutCAxisEndAngle;
                }
                CuttingDrawingObjects = null;
            }
        }

        internal void method_3()
        {
            List<IDrawObject> drawObjects = DrawObjects;
            if (drawObjects == null || drawObjects.Count == 0)
            {
                return;
            }
            IDrawObject drawObject = drawObjects.Last().Clone();
            if (drawObject == null)
            {
                return;
            }
            IDrawObject drawObject2 = drawObjects.First().Clone();
            if (drawObject2 == null)
            {
                return;
            }
            IDrawObject leadInObject = LeadInObject;
            if (leadInObject == null)
            {
                return;
            }
            IDrawObject leadOutObject = LeadOutObject;
            if (leadOutObject != null)
            {
                leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
                leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                if (leadInObject.ShapeParam.Bevel != null)
                {
                    leadInObject.ShapeParam.Bevel.CAxisStartAngle = LeadOutCAxisStartAngle;
                    leadInObject.ShapeParam.Bevel.CAxisEndAngle = LeadOutCAxisEndAngle;
                }
                if (leadOutObject.ShapeParam.Bevel != null)
                {
                    leadOutObject.ShapeParam.Bevel.CAxisStartAngle = LeadInCAxisStartAngle;
                    leadOutObject.ShapeParam.Bevel.CAxisEndAngle = LeadInCAxisEndAngle;
                }
                CuttingDrawingObjects = null;
            }
        }

        public static List<IDrawObject> GetApplicableBevelObjectsForLeadGeneration(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            return GetApplicableBevelObjectsForLeadGeneration_New(list_0, list_1);
        }

        public static List<IDrawObject> GetApplicableBevelObjectsForLeadGeneration_New(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            List<IDrawObject> list = list_0.Where((IDrawObject drawObject) => drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.SideHeight == 0.0 && (drawObject.ShapeParam.Bevel.TopHeight == 0.0 || drawObject.ShapeParam.Bevel.BottomHeight == 0.0)).ToList();
            int num;
            for (num = 0; num < list.Count; num++)
            {
                IDrawObject idrawObject_0 = list[num];
                int num2 = list_0.IndexOf(idrawObject_0);
                int num3 = num2 - 1;
                if (num3 == -1)
                {
                    num3 = list_0.Count - 1;
                }
                int num4 = num2 + 1;
                if (num4 == list_0.Count)
                {
                    num4 = 0;
                }
                int num5 = -1;
                if (idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0 && idrawObject_0.BevelObjects.TopBevelObject != null)
                {
                    num5 = list_1.FindIndex((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.BevelObjects.TopBevelObject.FamilyId);
                }
                else if (idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0 && idrawObject_0.BevelObjects.BottomBevelObject != null)
                {
                    num5 = list_1.FindIndex((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.BevelObjects.BottomBevelObject.FamilyId);
                }
                if (num5 > -1)
                {
                    list_1.RemoveAt(num5);
                }
                list.RemoveAt(num);
                num--;
            }
            return list_1;
        }

        protected List<IDrawObject> MergeBevelToSideWhileSideIsZero(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            return MergeBevelToSideWhileSideIsZero(list_1, closeShapeTool_0);
        }

        public static void GetValidPrevAndNextObjectsIndex(List<IDrawObject> list_0, int int_0, bool bool_0, out int int_1, out int int_2, out IDrawObject idrawObject_0, out IDrawObject idrawObject_1)
        {
            int_1 = int_0 - 1;
            idrawObject_0 = null;
            if (int_1 == -1 && bool_0)
            {
                int_1 = list_0.Count - 1;
            }
            if (int_1 > -1)
            {
                idrawObject_0 = list_0[int_1];
                if (idrawObject_0.ShapeParam.IsGeneratedOrReplacementObject())
                {
                    idrawObject_0 = list_0.Take(int_0).LastOrDefault((IDrawObject drawObject) => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    if (idrawObject_0 == null && bool_0)
                    {
                        idrawObject_0 = list_0.Last((IDrawObject drawObject) => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    }
                }
            }
            int_2 = int_0 + 1;
            idrawObject_1 = null;
            if (int_2 == list_0.Count)
            {
                int_2 = 0;
            }
            if (int_2 < list_0.Count)
            {
                idrawObject_1 = list_0[int_2];
                if (idrawObject_1.ShapeParam.IsGeneratedOrReplacementObject())
                {
                    idrawObject_1 = list_0.Skip(int_2).FirstOrDefault((IDrawObject drawObject) => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    if (idrawObject_1 == null && bool_0)
                    {
                        idrawObject_1 = list_0.First((IDrawObject drawObject) => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    }
                }
            }
            else
            {
                int_2 = -1;
            }
            if (idrawObject_0 == null)
            {
                int_1 = -1;
            }
            if (idrawObject_1 == null)
            {
                int_2 = -1;
            }
        }

        internal static bool smethod_3(CloseShapeTool closeShapeTool_0)
        {
            return smethod_5(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool smethod_4(LeadPoint leadPoint_0)
        {
            if (!(leadPoint_0 is OuterCloseShapeLeadPoint) && !(leadPoint_0 is MicroJointCloseShapeLeadPoint))
            {
                return false;
            }
            return smethod_5(leadPoint_0.DrawObjects);
        }

        internal static bool smethod_5(List<IDrawObject> list_0)
        {
            return list_0.Any(IsSideAndBevelTransitionApplicable);
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject idrawObject_0)
        {
            if (!LeadHelper.HasMicroJoint(idrawObject_0) && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
            {
                if (idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
                {
                    if (idrawObject_0.ShapeParam.Bevel.TopHeight != 0.0)
                    {
                        return idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0;
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject idrawObject_0, bool bool_0)
        {
            if (!LeadHelper.HasMicroJoint(idrawObject_0) && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop && idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
            {
                if (bool_0)
                {
                    if (idrawObject_0.ShapeParam.Bevel.TopHeight != 0.0)
                    {
                        return idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0;
                    }
                    return false;
                }
                if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0)
                {
                    return idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0;
                }
                return false;
            }
            return false;
        }

        public static void IsAnyNonTransitBevelFound(CloseShapeTool closeShapeTool_0, out bool bool_0, out bool bool_1)
        {
            bool_1 = false;
            bool_0 = false;
            if (closeShapeTool_0 == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                IsAnyNonTransitBevelFound(drawingObject, ref bool_0, ref bool_1);
            }
        }

        public static bool IsAnyNonTransitBevelFound(IDrawObject idrawObject_0, ref bool bool_0, ref bool bool_1)
        {
            if (!LeadHelper.HasMicroJoint(idrawObject_0) && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop && idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
            {
                if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0)
                {
                    if (idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0)
                    {
                        bool_1 = true;
                        return true;
                    }
                    return false;
                }
                bool_0 = true;
                if (idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0)
                {
                    bool_1 = true;
                }
                return true;
            }
            return false;
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
        {
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    if (idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
                    {
                        if (idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0)
                        {
                            return idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0;
                        }
                        return false;
                    }
                    return false;
                case BevelCuttingType.Bottom:
                    if (idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
                    {
                        if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0)
                        {
                            return idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0;
                        }
                        return false;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public static BevelCuttingType GetTransitType(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.SideHeight <= 0.0)
            {
                if (idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                {
                    return BevelCuttingType.Top;
                }
                if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0)
                {
                    return BevelCuttingType.Bottom;
                }
                return BevelCuttingType.Side;
            }
            return BevelCuttingType.Side;
        }

        public static BevelCuttingType GetTransitType(IBevel ibevel_0)
        {
            if (ibevel_0 != null && ibevel_0.SideHeight <= 0.0)
            {
                if (ibevel_0.TopHeight > 0.0 && ibevel_0.BottomHeight == 0.0)
                {
                    return BevelCuttingType.Top;
                }
                if (ibevel_0.TopHeight == 0.0 && ibevel_0.BottomHeight > 0.0)
                {
                    return BevelCuttingType.Bottom;
                }
                return BevelCuttingType.Side;
            }
            return BevelCuttingType.Side;
        }

        private static bool smethod_6(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            double num = 0.1;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                return LineHelper.IsFloatingPointInLine(idrawObject_0.ShapeParam as LineParameter, unitPoint_0, num);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
            {
                return ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, unitPoint_0, num);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                return ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, unitPoint_0, num);
            }
            return false;
        }

        protected List<IDrawObject> MergeBevelToSideWhileSideIsZero(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
        {
            try
            {
                if (!smethod_5(list_0))
                {
                    return list_0;
                }
                List<IDrawObject> list = new();
                List<IDrawObject> list2 = new();
                List<int> list3 = new();
                List<TransitLoopDetail> list4 = new();
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool_0.TopBevelCloseShape);
                List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool_0.BottomBevelCloseShape);
                bool isOuterShape = closeShapeTool_0.IsOuterShape;
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject idrawObject_0 = list_0[i];
                    if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                    {
                        if (idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                        {
                            IDrawObject drawObject = closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == idrawObject_0.FamilyId);
                            if (drawObject == null)
                            {
                                continue;
                            }
                            drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                            int int_ = -1;
                            int int_2 = -1;
                            GetValidPrevAndNextObjectsIndex(list_0, i, isOuterShape, out int_, out int_2, out IDrawObject idrawObject_1, out IDrawObject idrawObject_2);
                            if (idrawObject_1 == null && idrawObject_2 == null)
                            {
                                list.Add(idrawObject_0);
                                continue;
                            }
                            if (idrawObject_1 != null && (list_0[int_].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_].ShapeParam.IsGeneratedOrReplacementObject()) && int_ > -1 && !list3.Contains(int_))
                            {
                                list3.Add(int_);
                                int previousIndex = ShapeHelper.GetPreviousIndex(int_, list_0.Count);
                                while (list_0[previousIndex].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[previousIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(previousIndex))
                                    {
                                        list3.Add(previousIndex);
                                    }
                                    previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, list_0.Count);
                                }
                            }
                            if (idrawObject_2 != null && (list_0[int_2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_2].ShapeParam.IsGeneratedOrReplacementObject()) && int_2 > -1 && int_2 < list_0.Count && !list3.Contains(int_2))
                            {
                                list3.Add(int_2);
                                int nextIndex = ShapeHelper.GetNextIndex(int_2, list_0.Count);
                                while (list_0[nextIndex].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[nextIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(nextIndex))
                                    {
                                        list3.Add(nextIndex);
                                    }
                                    nextIndex = ShapeHelper.GetNextIndex(nextIndex, list_0.Count);
                                }
                            }
                            if (drawObject is LineTool && idrawObject_0 is LineTool && (drawObject.ShapeParam as LineParameter).Angle.Round() != (idrawObject_0.ShapeParam as LineParameter).Angle.Round())
                            {
                                LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                                UnitPoint startPoint = lineParameter.StartPoint;
                                lineParameter.StartPoint = lineParameter.EndPoint;
                                lineParameter.EndPoint = startPoint;
                            }
                            else if (drawObject is ArcTool && idrawObject_0 is CurveTool)
                            {
                                CurveTool curveTool = idrawObject_0 as CurveTool;
                                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
                                if (curveTool2.CurveParam.Direction != curveTool.CurveParam.Direction)
                                {
                                    curveTool2.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = curveTool2;
                            }
                            else if (drawObject is CurveTool && idrawObject_0 is CurveTool)
                            {
                                CurveTool curveTool3 = idrawObject_0 as CurveTool;
                                CurveTool curveTool4 = drawObject as CurveTool;
                                if (curveTool4.CurveParam.Direction != curveTool3.CurveParam.Direction)
                                {
                                    curveTool4.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = curveTool4;
                            }
                            list.Add(drawObject);
                            list2.Add(drawObject);
                        }
                        else if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0)
                        {
                            IDrawObject drawObject2 = closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == idrawObject_0.FamilyId);
                            if (drawObject2 == null)
                            {
                                continue;
                            }
                            drawObject2.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                            int int_3 = -1;
                            int int_4 = -1;
                            GetValidPrevAndNextObjectsIndex(list_0, i, isOuterShape, out int_3, out int_4, out IDrawObject idrawObject_3, out IDrawObject idrawObject_4);
                            if (idrawObject_3 == null && idrawObject_4 == null)
                            {
                                list.Add(idrawObject_0);
                                continue;
                            }
                            if (idrawObject_3 != null && (list_0[int_3].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_3].ShapeParam.IsGeneratedOrReplacementObject()) && int_3 > -1 && !list3.Contains(int_3))
                            {
                                list3.Add(int_3);
                                int previousIndex2 = ShapeHelper.GetPreviousIndex(int_3, list_0.Count);
                                while (list_0[previousIndex2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[previousIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(previousIndex2))
                                    {
                                        list3.Add(previousIndex2);
                                    }
                                    previousIndex2 = ShapeHelper.GetPreviousIndex(previousIndex2, list_0.Count);
                                }
                            }
                            if (idrawObject_4 != null && (list_0[int_4].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_4].ShapeParam.IsGeneratedOrReplacementObject()) && int_4 > -1 && int_4 < list_0.Count && !list3.Contains(int_4))
                            {
                                list3.Add(int_4);
                                int nextIndex2 = ShapeHelper.GetNextIndex(int_4, list_0.Count);
                                while (list_0[nextIndex2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[nextIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(nextIndex2))
                                    {
                                        list3.Add(nextIndex2);
                                    }
                                    nextIndex2 = ShapeHelper.GetNextIndex(nextIndex2, list_0.Count);
                                }
                            }
                            if (drawObject2 is LineTool && idrawObject_0 is LineTool && (drawObject2.ShapeParam as LineParameter).Angle.Round() != (idrawObject_0.ShapeParam as LineParameter).Angle.Round())
                            {
                                LineParameter lineParameter2 = drawObject2.ShapeParam as LineParameter;
                                UnitPoint startPoint2 = lineParameter2.StartPoint;
                                lineParameter2.StartPoint = lineParameter2.EndPoint;
                                lineParameter2.EndPoint = startPoint2;
                            }
                            else if (drawObject2 is ArcTool && idrawObject_0 is CurveTool)
                            {
                                CurveTool curveTool5 = idrawObject_0 as CurveTool;
                                CurveTool curveTool6 = ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool);
                                if (curveTool6.CurveParam.Direction != curveTool5.CurveParam.Direction)
                                {
                                    curveTool6.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = curveTool6;
                            }
                            else if (drawObject2 is CurveTool && idrawObject_0 is CurveTool)
                            {
                                CurveTool curveTool7 = idrawObject_0 as CurveTool;
                                CurveTool curveTool8 = drawObject2 as CurveTool;
                                if (curveTool8.CurveParam.Direction != curveTool7.CurveParam.Direction)
                                {
                                    curveTool8.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = curveTool8;
                            }
                            list.Add(drawObject2);
                            list2.Add(drawObject2);
                        }
                        else
                        {
                            list.Add(idrawObject_0);
                        }
                    }
                    else
                    {
                        list.Add(idrawObject_0);
                    }
                }
                List<int> list5 = (from result in list3.Distinct()
                                   orderby result descending
                                   select result).ToList();
                for (int num = 0; num < list5.Count; num++)
                {
                    int num2 = list5[num];
                    if (num2 <= list.Count - 1)
                    {
                        IDrawObject drawObject3 = list[num2];
                        if (!drawObject3.ShapeParam.HasBevel() && drawObject3.ShapeParam.IsGeneratedOrReplacementObject())
                        {
                            list.RemoveAt(num2);
                        }
                        else if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                        {
                            list.RemoveAt(num2);
                        }
                    }
                }
                if (list2.Count == 0)
                {
                    return list_0;
                }
                for (int int_5 = 0; int_5 < list.Count; int_5++)
                {
                    IDrawObject drawObject4 = list[int_5];
                    if (drawObject4.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                    {
                        continue;
                    }
                    int int_6 = int_5 - 1;
                    if (int_6 == -1)
                    {
                        int_6 = list.Count - 1;
                    }
                    int int_7 = int_5 + 1;
                    if (int_7 == list.Count)
                    {
                        int_7 = 0;
                    }
                    bool flag = true;
                    List<IDrawObject> list_2 = list.ToList();
                    IDrawObject drawObject5 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_5].FamilyId);
                    if (drawObject5 == null)
                    {
                        drawObject5 = list_2[int_5];
                    }
                    if (int_6 > -1)
                    {
                        IDrawObject drawObject6 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_6].FamilyId);
                        if (drawObject6 == null)
                        {
                            drawObject6 = list_2[int_6];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint_ = DecideMeetingPoints(drawObject6, drawObject5);
                        if (flag = PerformTransition(ref list_2, list_2[int_6], list_2[int_5], meetingPoint_))
                        {
                            PreparePossibleTransitLoopsData(loops, list4, list_2, drawObject6, drawObject5, list_2[int_6], list_2[int_5]);
                        }
                        if (!flag)
                        {
                            LineTool lineTool = TransitWithSingleLine(list_2[int_6], list_2[int_5], meetingPoint_);
                            if (lineTool != null)
                            {
                                if (lineTool.LineParam.Length.RoundToThreePrecision() > 0.0)
                                {
                                    SetMicroJointOperationMode(list_2[int_6], list_2[int_5], lineTool);
                                    method_4(list_2[int_6], list_2[int_5], lineTool);
                                    list_2.Insert(int_5, lineTool);
                                    int_5++;
                                    if (int_7 > 0)
                                    {
                                        int_7++;
                                    }
                                }
                                flag = true;
                            }
                        }
                    }
                    if (flag && int_7 < list_2.Count)
                    {
                        drawObject5 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_5].FamilyId);
                        if (drawObject5 == null)
                        {
                            drawObject5 = list_2[int_5];
                        }
                        IDrawObject drawObject7 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_7].FamilyId);
                        if (drawObject7 == null)
                        {
                            drawObject7 = list_2[int_7];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint_2 = DecideMeetingPoints(drawObject5, drawObject7);
                        if (flag = PerformTransition(ref list_2, list_2[int_5], list_2[int_7], meetingPoint_2))
                        {
                            PreparePossibleTransitLoopsData(loops, list4, list_2, drawObject5, drawObject7, list_2[int_5], list_2[int_7]);
                        }
                        if (!flag)
                        {
                            LineTool lineTool2 = TransitWithSingleLine(list_2[int_5], list_2[int_7], meetingPoint_2);
                            if (lineTool2 != null && lineTool2.LineParam.Length.RoundToThreePrecision() > 0.0)
                            {
                                SetMicroJointOperationMode(list_2[int_5], list_2[int_7], lineTool2);
                                method_4(list_2[int_5], list_2[int_7], lineTool2);
                                list_2.Insert(int_7, lineTool2);
                                int_5++;
                                if (int_7 > 0)
                                {
                                    int_7++;
                                }
                            }
                        }
                    }
                    list = list_2;
                }
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                GenerateTranistLoop(list4, ref list);
                if (this is MicroJointLeadPoint || this is MicroJointCloseShapeLeadPoint)
                {
                    list = ShapeHelper.ConvertShapesToLinesAndCurves(list);
                }
                if (!loopDetails.IsNullOrEmpty())
                {
                    foreach (LoopDetails item in loopDetails)
                    {
                        LeadHelper.AddLoop(item, list);
                    }
                }
                if (!loopDetails2.IsNullOrEmpty())
                {
                    foreach (LoopDetails item2 in loopDetails2)
                    {
                        LeadHelper.AddLoop(item2, list);
                    }
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool_0: true);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("MergeBevelToSideWhileSideIsZero_New", exception_);
                return list_0;
            }
        }

        public static void SetMicroJointOperationMode(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
        {
            if (LeadHelper.HasMicroJoint(idrawObject_0) || LeadHelper.HasMicroJoint(idrawObject_1))
            {
                idrawObject_2.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
            }
        }

        private void method_4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
        {
            if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge && idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
            {
                idrawObject_2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
            }
            else
            {
                idrawObject_2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
            }
        }

        public static bool PerformTransition(ref List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, MeetingPoint meetingPoint_0)
        {
            IDrawObject idrawObject_2;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool);
                idrawObject_2 = curveTool;
            }
            else
            {
                idrawObject_2 = idrawObject_0.Clone();
            }
            IDrawObject idrawObject_3;
            if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(idrawObject_1 as ArcTool);
                idrawObject_3 = curveTool2;
            }
            else
            {
                idrawObject_3 = idrawObject_1.Clone();
            }
            idrawObject_2.Id = idrawObject_0.Id;
            idrawObject_3.Id = idrawObject_1.Id;
            if (idrawObject_2.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel || idrawObject_3.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
            {
            }
            try
            {
                UnitPoint unitPoint_ = UnitPoint.Empty;
                if (idrawObject_2 is LineTool && idrawObject_3 is LineTool)
                {
                    LineParameter lineParam = (idrawObject_2 as LineTool).LineParam;
                    LineParameter lineParam2 = (idrawObject_3 as LineTool).LineParam;
                    unitPoint_ = LineHelper.LinesIntersectPoint(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint_.IsNaN)
                    {
                        if (LineHelper.LineAngle(lineParam.StartPoint, lineParam2.StartPoint).Round() == lineParam.Angle.Round())
                        {
                            unitPoint_ = lineParam2.StartPoint;
                        }
                        else
                        {
                            unitPoint_ = smethod_7(meetingPoint_0, idrawObject_2, idrawObject_3);
                            if (unitPoint_.IsEmpty)
                            {
                                return false;
                            }
                        }
                    }
                    if (!smethod_10(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint_0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is LineTool && idrawObject_3 is CurveTool)
                {
                    LineParameter lineParam3 = (idrawObject_2 as LineTool).LineParam;
                    CurveParameter curveParam = (idrawObject_3 as CurveTool).CurveParam;
                    double double_ = 0.0;
                    double double_2 = 0.0;
                    double double_3 = 0.0;
                    double double_4 = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam3.StartPoint.XWhole, lineParam3.StartPoint.YWhole, lineParam3.EndPoint.XWhole, lineParam3.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
                    {
                        unitPoint_ = smethod_7(meetingPoint_0, idrawObject_2, idrawObject_3);
                        if (unitPoint_.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint unitPoint = new(double_, double_2);
                        UnitPoint unitPoint2 = new(double_3, double_4);
                        double num = PointHelper.Distance(unitPoint, lineParam3.EndPoint);
                        double num2 = PointHelper.Distance(unitPoint2, lineParam3.EndPoint);
                        unitPoint_ = unitPoint;
                        if (smethod_6(idrawObject_2, unitPoint2) && smethod_6(idrawObject_3, unitPoint2))
                        {
                            unitPoint_ = unitPoint2;
                        }
                        else if (num > num2 && (!smethod_6(idrawObject_2, unitPoint) || !smethod_6(idrawObject_3, unitPoint)))
                        {
                            unitPoint_ = unitPoint2;
                        }
                    }
                    if (!smethod_10(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint_0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is CurveTool && idrawObject_3 is LineTool)
                {
                    CurveParameter curveParam2 = (idrawObject_2 as CurveTool).CurveParam;
                    LineParameter lineParam4 = (idrawObject_3 as LineTool).LineParam;
                    double double_5 = 0.0;
                    double double_6 = 0.0;
                    double double_7 = 0.0;
                    double double_8 = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam2.CenterPoint.XWhole, curveParam2.CenterPoint.YWhole, curveParam2.Radius, lineParam4.StartPoint.XWhole, lineParam4.StartPoint.YWhole, lineParam4.EndPoint.XWhole, lineParam4.EndPoint.YWhole, ref double_5, ref double_6, ref double_7, ref double_8) == 0)
                    {
                        unitPoint_ = smethod_7(meetingPoint_0, idrawObject_2, idrawObject_3);
                        if (unitPoint_.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint unitPoint3 = new(double_5, double_6);
                        UnitPoint unitPoint4 = new(double_7, double_8);
                        double num3 = PointHelper.Distance(unitPoint3, lineParam4.StartPoint);
                        double num4 = PointHelper.Distance(unitPoint4, lineParam4.StartPoint);
                        unitPoint_ = unitPoint3;
                        if (smethod_6(idrawObject_2, unitPoint4) && smethod_6(idrawObject_3, unitPoint4))
                        {
                            unitPoint_ = unitPoint4;
                        }
                        else if (num3 > num4 && (!smethod_6(idrawObject_2, unitPoint3) || !smethod_6(idrawObject_3, unitPoint3)))
                        {
                            unitPoint_ = unitPoint4;
                        }
                    }
                    if (!smethod_10(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint_0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is CurveTool && idrawObject_3 is CurveTool)
                {
                    CurveParameter curveParam3 = (idrawObject_2 as CurveTool).CurveParam;
                    CurveParameter curveParam4 = (idrawObject_3 as CurveTool).CurveParam;
                    double double_9 = 0.0;
                    double double_10 = 0.0;
                    double double_11 = 0.0;
                    double double_12 = 0.0;
                    if (CircleHelper.CircleCirlceIntersection(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, curveParam4.CenterPoint.XWhole, curveParam4.CenterPoint.YWhole, curveParam4.Radius, ref double_9, ref double_10, ref double_11, ref double_12) == 0)
                    {
                        unitPoint_ = smethod_7(meetingPoint_0, idrawObject_2, idrawObject_3);
                        if (unitPoint_.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint unitPoint5 = new(double_9, double_10);
                        UnitPoint unitPoint6 = new(double_11, double_12);
                        double num5 = PointHelper.Distance(unitPoint5, curveParam4.StartPoint);
                        double num6 = PointHelper.Distance(unitPoint6, curveParam4.StartPoint);
                        unitPoint_ = unitPoint5;
                        if (smethod_6(idrawObject_2, unitPoint6) && smethod_6(idrawObject_3, unitPoint6))
                        {
                            unitPoint_ = unitPoint6;
                        }
                        else if (num5 > num6 && (!smethod_6(idrawObject_2, unitPoint5) || !smethod_6(idrawObject_3, unitPoint5)))
                        {
                            unitPoint_ = unitPoint6;
                        }
                    }
                    if (!smethod_10(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint_0))
                    {
                        return false;
                    }
                }
                if (unitPoint_.IsEmpty)
                {
                    return false;
                }
                smethod_8(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint_0);
                int num7 = list_0.FindIndex((IDrawObject drawObject) => drawObject.Id == idrawObject_2.Id);
                if (num7 > -1)
                {
                    list_0[num7] = idrawObject_2;
                }
                num7 = list_0.FindIndex((IDrawObject drawObject) => drawObject.Id == idrawObject_3.Id);
                if (num7 > -1)
                {
                    list_0[num7] = idrawObject_3;
                }
                return true;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception_);
            }
            return false;
        }

        private static UnitPoint smethod_7(MeetingPoint meetingPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            switch (meetingPoint_0)
            {
                case MeetingPoint.StartStart:
                    if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: true, bool_1: true))
                    {
                        return ShapeHelper.GetStartPoint(idrawObject_0);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.StartEnd:
                    if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: true, bool_1: false))
                    {
                        return ShapeHelper.GetStartPoint(idrawObject_0);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndStart:
                    if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true))
                    {
                        return ShapeHelper.GetEndPoint(idrawObject_0);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndEnd:
                    if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: false, bool_1: false))
                    {
                        return ShapeHelper.GetEndPoint(idrawObject_0);
                    }
                    return UnitPoint.Empty;
                default:
                    return UnitPoint.Empty;
            }
        }

        private static void smethod_8(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, MeetingPoint meetingPoint_0)
        {
            try
            {
                if (meetingPoint_0 == MeetingPoint.DoesNotMeet)
                {
                    return;
                }
                if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
                {
                    LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
                    LineParameter lineParam2 = (idrawObject_1 as LineTool).LineParam;
                    switch (meetingPoint_0)
                    {
                        case MeetingPoint.StartStart:
                            lineParam.StartPoint = unitPoint_0;
                            lineParam2.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.StartEnd:
                            lineParam.StartPoint = unitPoint_0;
                            lineParam2.EndPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndStart:
                            lineParam.EndPoint = unitPoint_0;
                            lineParam2.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndEnd:
                            lineParam.EndPoint = unitPoint_0;
                            lineParam2.EndPoint = unitPoint_0;
                            break;
                    }
                }
                else if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
                {
                    LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                    CurveParameter curveParameter = idrawObject_1.ShapeParam as CurveParameter;
                    switch (meetingPoint_0)
                    {
                        case MeetingPoint.StartStart:
                            lineParameter.StartPoint = unitPoint_0;
                            curveParameter.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.StartEnd:
                            lineParameter.StartPoint = unitPoint_0;
                            curveParameter.EndPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndStart:
                            lineParameter.EndPoint = unitPoint_0;
                            curveParameter.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndEnd:
                            lineParameter.EndPoint = unitPoint_0;
                            curveParameter.EndPoint = unitPoint_0;
                            break;
                    }
                }
                else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
                {
                    CurveParameter curveParameter2 = idrawObject_0.ShapeParam as CurveParameter;
                    LineParameter lineParameter2 = idrawObject_1.ShapeParam as LineParameter;
                    switch (meetingPoint_0)
                    {
                        case MeetingPoint.StartStart:
                            curveParameter2.StartPoint = unitPoint_0;
                            lineParameter2.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.StartEnd:
                            curveParameter2.StartPoint = unitPoint_0;
                            lineParameter2.EndPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndStart:
                            curveParameter2.EndPoint = unitPoint_0;
                            lineParameter2.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndEnd:
                            curveParameter2.EndPoint = unitPoint_0;
                            lineParameter2.EndPoint = unitPoint_0;
                            break;
                    }
                }
                else if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
                {
                    CurveParameter curveParameter3 = idrawObject_0.ShapeParam as CurveParameter;
                    CurveParameter curveParameter4 = idrawObject_1.ShapeParam as CurveParameter;
                    switch (meetingPoint_0)
                    {
                        case MeetingPoint.StartStart:
                            curveParameter3.StartPoint = unitPoint_0;
                            curveParameter4.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.StartEnd:
                            curveParameter3.StartPoint = unitPoint_0;
                            curveParameter4.EndPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndStart:
                            curveParameter3.EndPoint = unitPoint_0;
                            curveParameter4.StartPoint = unitPoint_0;
                            break;
                        case MeetingPoint.EndEnd:
                            curveParameter3.EndPoint = unitPoint_0;
                            curveParameter4.EndPoint = unitPoint_0;
                            break;
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
            }
        }

        public static LineTool TransitWithSingleLine(IDrawObject idrawObject_0, IDrawObject idrawObject_1, MeetingPoint meetingPoint_0)
        {
            IDrawObject drawObject;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool);
                drawObject = curveTool;
            }
            else
            {
                drawObject = idrawObject_0.Clone();
            }
            IDrawObject drawObject2;
            if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(idrawObject_1 as ArcTool);
                drawObject2 = curveTool2;
            }
            else
            {
                drawObject2 = idrawObject_1.Clone();
            }
            drawObject.Id = idrawObject_0.Id;
            drawObject2.Id = idrawObject_1.Id;
            LineTool lineTool = null;
            try
            {
                UnitPoint unitPoint_ = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (drawObject is LineTool && drawObject2 is LineTool)
                {
                    LineParameter lineParam = (drawObject as LineTool).LineParam;
                    LineParameter lineParam2 = (drawObject2 as LineTool).LineParam;
                    unitPoint_ = lineParam.EndPoint;
                    unitPoint_2 = lineParam2.StartPoint;
                    smethod_9(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, ref unitPoint_, ref unitPoint_2, meetingPoint_0);
                }
                else if (drawObject is LineTool && drawObject2 is CurveTool)
                {
                    LineParameter lineParam3 = (drawObject as LineTool).LineParam;
                    CurveParameter curveParam = (drawObject2 as CurveTool).CurveParam;
                    unitPoint_ = lineParam3.EndPoint;
                    unitPoint_2 = curveParam.StartPoint;
                    smethod_9(lineParam3.StartPoint, lineParam3.EndPoint, curveParam.StartPoint, curveParam.EndPoint, ref unitPoint_, ref unitPoint_2, meetingPoint_0);
                }
                else if (drawObject is CurveTool && drawObject2 is LineTool)
                {
                    CurveParameter curveParam2 = (drawObject as CurveTool).CurveParam;
                    LineParameter lineParam4 = (drawObject2 as LineTool).LineParam;
                    unitPoint_ = curveParam2.EndPoint;
                    unitPoint_2 = lineParam4.StartPoint;
                    smethod_9(curveParam2.StartPoint, curveParam2.EndPoint, lineParam4.StartPoint, lineParam4.EndPoint, ref unitPoint_, ref unitPoint_2, meetingPoint_0);
                }
                else if (drawObject is CurveTool && drawObject2 is CurveTool)
                {
                    CurveParameter curveParam3 = (drawObject as CurveTool).CurveParam;
                    CurveParameter curveParam4 = (drawObject2 as CurveTool).CurveParam;
                    unitPoint_ = curveParam3.EndPoint;
                    unitPoint_2 = curveParam4.StartPoint;
                    smethod_9(curveParam3.StartPoint, curveParam3.EndPoint, curveParam4.StartPoint, curveParam4.EndPoint, ref unitPoint_, ref unitPoint_2, meetingPoint_0);
                }
                if (!unitPoint_.IsEmpty && !unitPoint_2.IsEmpty)
                {
                    LineParameter lineParameter_ = new(unitPoint_, unitPoint_2);
                    lineTool = LineTool.GetLine(lineParameter_);
                    if (drawObject2.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                    {
                        lineTool.BevelOperationMode = drawObject2.BevelOperationMode;
                        lineTool.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                    }
                    else
                    {
                        lineTool.BevelOperationMode = drawObject.BevelOperationMode;
                        lineTool.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
                    }
                    return lineTool;
                }
                return lineTool;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception_);
                return lineTool;
            }
        }

        private static void smethod_9(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, ref UnitPoint unitPoint_4, ref UnitPoint unitPoint_5, MeetingPoint meetingPoint_0)
        {
            switch (meetingPoint_0)
            {
                case MeetingPoint.StartStart:
                    unitPoint_4 = unitPoint_0;
                    unitPoint_5 = unitPoint_2;
                    break;
                case MeetingPoint.StartEnd:
                    unitPoint_4 = unitPoint_0;
                    unitPoint_5 = unitPoint_3;
                    break;
                case MeetingPoint.EndStart:
                    unitPoint_4 = unitPoint_1;
                    unitPoint_5 = unitPoint_2;
                    break;
                case MeetingPoint.EndEnd:
                    unitPoint_4 = unitPoint_1;
                    unitPoint_5 = unitPoint_3;
                    break;
            }
        }

        private static bool smethod_10(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, MeetingPoint meetingPoint_0)
        {
            return smethod_11(idrawObject_0, idrawObject_1, unitPoint_0, meetingPoint_0);
        }

        private static bool smethod_11(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, MeetingPoint meetingPoint_0)
        {
            if (smethod_6(idrawObject_0, unitPoint_0) && smethod_6(idrawObject_1, unitPoint_0))
            {
                return true;
            }
            _ = idrawObject_0.BevelOperationMode;
            _ = idrawObject_1.BevelOperationMode;
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            switch (meetingPoint_0)
            {
                case MeetingPoint.StartStart:
                    unitPoint_1 = ShapeHelper.GetStartPoint(idrawObject_0);
                    unitPoint_2 = ShapeHelper.GetStartPoint(idrawObject_1);
                    break;
                case MeetingPoint.StartEnd:
                    unitPoint_1 = ShapeHelper.GetStartPoint(idrawObject_0);
                    unitPoint_2 = ShapeHelper.GetEndPoint(idrawObject_1);
                    break;
                case MeetingPoint.EndStart:
                    unitPoint_1 = ShapeHelper.GetEndPoint(idrawObject_0);
                    unitPoint_2 = ShapeHelper.GetStartPoint(idrawObject_1);
                    break;
                case MeetingPoint.EndEnd:
                    unitPoint_1 = ShapeHelper.GetEndPoint(idrawObject_0);
                    unitPoint_2 = ShapeHelper.GetEndPoint(idrawObject_1);
                    break;
            }
            UnitPoint unitPoint_3 = LineHelper.LineMidpointWhole(unitPoint_1, unitPoint_2);
            double num = PointHelper.Distance(unitPoint_1, unitPoint_2);
            double num2 = PointHelper.Distance(unitPoint_3, unitPoint_0);
            if (num < num2)
            {
                return false;
            }
            return true;
        }

        public static MeetingPoint DecideMeetingPoints(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            MeetingPoint result = MeetingPoint.DoesNotMeet;
            try
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
                UnitPoint endPoint2 = ShapeHelper.GetEndPoint(idrawObject_1);
                result = DecideMeetingPoints(startPoint, endPoint, startPoint2, endPoint2);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
            }
            return result;
        }

        public static MeetingPoint DecideMeetingPoints(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            MeetingPoint result = MeetingPoint.DoesNotMeet;
            try
            {
                double num = PointHelper.Distance(unitPoint_1, unitPoint_2);
                result = MeetingPoint.EndStart;
                double num2 = PointHelper.Distance(unitPoint_0, unitPoint_2);
                if (num > num2)
                {
                    num = num2;
                    result = MeetingPoint.StartStart;
                }
                num2 = PointHelper.Distance(unitPoint_0, unitPoint_3);
                if (num > num2)
                {
                    num = num2;
                    result = MeetingPoint.StartEnd;
                }
                num2 = PointHelper.Distance(unitPoint_1, unitPoint_3);
                if (num > num2)
                {
                    num = num2;
                    result = MeetingPoint.EndEnd;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
            }
            return result;
        }

        public static void PreparePossibleTransitLoopsData(List<List<IDrawObject>> list_0, List<TransitLoopDetail> list_1, List<IDrawObject> list_2, IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, IDrawObject idrawObject_3)
        {
            if (list_0 == null || list_2 == null || idrawObject_0 == null || idrawObject_1 == null || idrawObject_2 == null || idrawObject_3 == null || idrawObject_2.OperationMode.Mode == CommonEnums.eOperationMode.Loop || idrawObject_3.OperationMode.Mode == CommonEnums.eOperationMode.Loop || !ShapeHelper.IsObjectsConnected(idrawObject_2, idrawObject_3))
            {
                return;
            }
            int num = list_2.IndexOf(idrawObject_2);
            if (num == -1)
            {
                return;
            }
            IDrawObject drawObject = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_0);
            if (drawObject.ObjectType == CommonEnums.eShape.Arc)
            {
                drawObject = ArcHelper.ConvertArcToCurve(drawObject as ArcTool, bool_0: true);
            }
            IDrawObject drawObject2 = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1);
            if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
            {
                drawObject2 = ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool, bool_0: true);
            }
            List<List<IDrawObject>> connectedLoops = LoopHelper.GetConnectedLoops(list_0, drawObject);
            if (connectedLoops == null || connectedLoops.Count == 0)
            {
                return;
            }
            List<IDrawObject> list = null;
            foreach (List<IDrawObject> item2 in connectedLoops)
            {
                bool flag;
                if (!(flag = ShapeHelper.IsObjectsConnected(drawObject2, item2.First(), CommonConstants.MeetTolerance)))
                {
                    flag = ShapeHelper.IsObjectsConnected(drawObject2, item2.Last(), CommonConstants.MeetTolerance);
                }
                if (flag)
                {
                    list = item2;
                    break;
                }
            }
            if (list == null || list.Count < 3)
            {
                return;
            }
            IDrawObject middleLoopObject = LoopHelper.GetMiddleLoopObject(list);
            if (middleLoopObject == null)
            {
                return;
            }
            LoopSetting loopSetting = LoopSetting.DefaultSetting();
            if (middleLoopObject.ObjectType == CommonEnums.eShape.Line)
            {
                IDrawObject drawObject3 = ShapeHelper.smethod_64(middleLoopObject, list, bool_0: false);
                if (drawObject3 == null || drawObject3.ObjectType != CommonEnums.eShape.Line)
                {
                    return;
                }
                loopSetting.Radius = (drawObject3 as LineTool).LineParam.Length;
            }
            else if (middleLoopObject.ObjectType == CommonEnums.eShape.Arc)
            {
                loopSetting.IsArc = true;
                loopSetting.Radius = (middleLoopObject as ArcTool).ArcParam.Radius;
            }
            else if (middleLoopObject.ObjectType == CommonEnums.eShape.Curve)
            {
                loopSetting.IsArc = true;
                loopSetting.Radius = (middleLoopObject as CurveTool).CurveParam.Radius;
            }
            TransitLoopDetail transitLoopDetail = new();
            transitLoopDetail.CurrentObject = idrawObject_2;
            transitLoopDetail.NextObject = idrawObject_3;
            transitLoopDetail.LoopSetting = loopSetting;
            TransitLoopDetail item = transitLoopDetail;
            list_1.Add(item);
        }

        public static void GenerateTranistLoop(List<TransitLoopDetail> list_0, ref List<IDrawObject> list_1)
        {
            if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
            {
                return;
            }
            List<TransitLoopDetail> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                TransitLoopDetail transitLoopDetail = list_0[i];
                if (transitLoopDetail == null)
                {
                    continue;
                }
                bool flag = false;
                for (int j = 0; j < list.Count; j++)
                {
                    TransitLoopDetail transitLoopDetail2 = list[j];
                    if (transitLoopDetail2 != null && transitLoopDetail.CurrentObject.FamilyId == transitLoopDetail2.CurrentObject.FamilyId && transitLoopDetail.NextObject.FamilyId == transitLoopDetail2.NextObject.FamilyId)
                    {
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    continue;
                }
                IDrawObject idrawObject_0 = transitLoopDetail.CurrentObject;
                IDrawObject idrawObject_1 = transitLoopDetail.NextObject;
                LoopSetting loopSetting = transitLoopDetail.LoopSetting;
                IDrawObject drawObject = list_1.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId);
                IDrawObject drawObject2 = list_1.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_1.FamilyId);
                if (drawObject == null || drawObject2 == null)
                {
                    continue;
                }
                int num = list_1.IndexOf(drawObject);
                if (num == -1)
                {
                    continue;
                }
                int num2 = list_1.IndexOf(drawObject2);
                if (num2 == -1)
                {
                    continue;
                }
                int nextIndex = ShapeHelper.GetNextIndex(num, list_1.Count);
                if (nextIndex != num2)
                {
                    IDrawObject drawObject3 = drawObject2;
                    drawObject2 = drawObject;
                    drawObject = drawObject3;
                    num2 = num;
                }
                ShapeHelper.ArrangeConnectedShapesInStartEndFormat(drawObject, drawObject2);
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1, bool_0: true);
                if (closeShapeTool != null)
                {
                    closeShapeTool.IsOuterShape = true;
                    if (LoopHelper.CreateLoopsManuallyForTransit(BevelCuttingType.Side, drawObject, drawObject2, closeShapeTool, loopSetting, num2, null))
                    {
                        list_1.Clear();
                        list_1.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                        list.Add(transitLoopDetail);
                    }
                }
            }
        }

        public void SetLastCutEdge(IDrawObject idrawObject_0)
        {
            LastCutEdge = idrawObject_0;
        }

        public void ToggleBevelPiercing()
        {
            IsBevelPiercing = !IsBevelPiercing;
        }

        public virtual void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn = true, int childLeadPointIndex = -1)
        {
        }

        public virtual List<LeadPoint> Export()
        {
            List<LeadPoint> list = new();
            list.Add(this);
            return list;
        }

        public virtual List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            if (DrawObjects == null)
            {
                return null;
            }
            return DrawObjects.ToList();
        }

        public void CopyValuesFromLeadPoint(LeadPoint leadPoint_0)
        {
            Type = leadPoint_0.Type;
            LiloPointOnShape = leadPoint_0.LiloPointOnShape;
            LeadInPoint = leadPoint_0.LeadInPoint;
            LeadOutPoint = leadPoint_0.LeadOutPoint;
            CamShape = leadPoint_0.CamShape;
            OriginalDrawObject = leadPoint_0.OriginalDrawObject;
            CuttingDirection = leadPoint_0.CuttingDirection;
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint_0.LeadCuttingDirection.ManualCuttingDirection);
            LineStartPoint = leadPoint_0.LineStartPoint;
            LineEndPoint = leadPoint_0.LineEndPoint;
            OperationMode = leadPoint_0.OperationMode;
            LeadInArcCenterPoint = leadPoint_0.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint_0.LeadOutArcCenterPoint;
            if (leadPoint_0._LeadInObject != null)
            {
                _LeadInObject = leadPoint_0._LeadInObject.Clone();
            }
            if (leadPoint_0._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint_0._LeadOutObject.Clone();
            }
            LiPointOnShape = leadPoint_0.LiPointOnShape;
            LoPointOnShape = leadPoint_0.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint_0.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint_0.LeadInAngle;
            LeadOutAngle = leadPoint_0.LeadOutAngle;
            LeadInRadius = leadPoint_0.LeadInRadius;
            LeadOutRadius = leadPoint_0.LeadOutRadius;
            LeadInLength = leadPoint_0.LeadInLength;
            LeadOutLength = leadPoint_0.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            IsModified = leadPoint_0.IsModified;
            IsOuterLead = leadPoint_0.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint_0.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint_0.PiercingHoleRadius;
        }

        protected void SetManualCuttingDirectionSettings(LeadPointInput leadPointInput_0)
        {
            LeadCuttingDirection = leadPointInput_0.LeadObjectCuttingDirection;
        }

        public List<BevelCuttingType> GetCuttingSequence()
        {
            CloseShapeTool sideCloseShape = GetSideCloseShape();
            if (sideCloseShape == null)
            {
                return CloseShapeCuttingSequence.GetDefaultBevelCuttingSequence();
            }
            return CloseShapeCuttingSequence.GetBevelCuttingSequence(sideCloseShape.CloseShapeCuttingSequence);
        }

        protected virtual CloseShapeTool GetSideCloseShape()
        {
            return OriginalDrawObject as CloseShapeTool;
        }

    }
}
