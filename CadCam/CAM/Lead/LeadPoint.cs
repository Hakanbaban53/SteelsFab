using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal abstract class LeadPoint : ICloneable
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
        private IDrawObject? _LeadInObject;

        [ProtoMember(2, AsReference = true)]
        private IDrawObject? _LeadOutObject;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject> _drawObjects = [];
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
        public CAMShapeTool? CamShape;

        [ProtoMember(14)]
        public CommonEnums.ERotationDirection CuttingDirection;

        [ProtoMember(15)]
        public CommonEnums.EOperationMode OperationMode;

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
        private LeadObjectCuttingDirection? m_LeadObjectCuttingDirection;

        [ProtoMember(30)]
        public CommonEnums.LeadPointType LeadPointType { get; set; }

        [ProtoMember(32, AsReference = true)]
        public IDrawObject? LastCutEdge { get; private set; }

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
        public IDrawObject? OriginalDrawObject { get; set; }

        [ProtoMember(40)]
        public bool IsModified { get; set; }

        public IDrawObject? LeadInObject
        {
            get => _LeadInObject;
            set
            {
                switch (value)
                {
                    case LineTool line:
                        LeadInPoint = line.LineParam.StartPoint;
                        LiloPointOnShape = line.LineParam.EndPoint;
                        break;
                    case ArcTool arc:
                        LeadInArcCenterPoint = arc.ArcParam.CenterPoint;
                        LeadInPoint = arc.ArcParam.StartPoint;
                        LiloPointOnShape = arc.ArcParam.EndPoint;
                        break;
                    case null:
                        break;
                    default:
                        throw new ArgumentException(null, nameof(value));
                }
                _LeadInObject = value;
            }
        }

        public IDrawObject? LeadOutObject
        {
            get => _LeadOutObject;
            set
            {
                switch (value)
                {
                    case LineTool line:
                        LiloPointOnShape = line.LineParam.StartPoint;
                        LeadOutPoint = line.LineParam.EndPoint;
                        break;
                    case ArcTool arc:
                        LeadOutArcCenterPoint = arc.ArcParam.CenterPoint;
                        LiloPointOnShape = arc.ArcParam.StartPoint;
                        LeadOutPoint = arc.ArcParam.EndPoint;
                        break;
                    case null:
                        break;
                    default:
                        throw new ArgumentException(null, nameof(value));
                }
                _LeadOutObject = value;
            }
        }

        internal IDrawObject RequireLeadInObject()
        {
            return LeadInObject ?? throw new InvalidOperationException("The lead point has no lead-in object.");
        }

        internal IDrawObject RequireLeadOutObject()
        {
            return LeadOutObject ?? throw new InvalidOperationException("The lead point has no lead-out object.");
        }

        internal CAMShapeTool RequireCamShape()
        {
            return CamShape ?? throw new InvalidOperationException("The lead point is not associated with a CAM shape.");
        }

        internal IDrawObject RequireOriginalDrawObject()
        {
            return OriginalDrawObject ?? throw new InvalidOperationException("The lead point has no original drawing object.");
        }

        public List<IDrawObject> DrawObjects
        {
            get => _drawObjects; set => _drawObjects = value;
        }

        [LegacyName("_cuttingDrawingObjects")]
        public List<IDrawObject>? CuttingDrawingObjects { get; set; } = [];

        public LeadObjectCuttingDirection LeadCuttingDirection
        {
            get => m_LeadObjectCuttingDirection ??= new LeadObjectCuttingDirection(CuttingDirection); set => m_LeadObjectCuttingDirection = value;
        }

        [field: ProtoMember(42, AsReference = true)]
        [LegacyName("m_LeadObjectFlyCut")]
        public FlyCutData? FlyCutData { get; set; }

        public static void UpdateLeadObjectLength(LeadPoint leadPoint, IDrawObject? drawObject, bool isLeadOutSelected)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            double? length = GetLeadObjectLength(drawObject);
            if (length is not double measuredLength)
            {
                return;
            }
            if (isLeadOutSelected)
            {
                leadPoint.LeadOutLength = measuredLength;
            }
            else
            {
                leadPoint.LeadInLength = measuredLength;
            }
        }

        private static double? GetLeadObjectLength(IDrawObject? geometry)
        {
            return geometry switch
            {
                LineTool line => line.LineParam.Length,
                ArcTool arc => ArcHelper.GetArcLenght(arc.ArcParam),
                _ => null
            };
        }

        internal double MeasureLeadLength(bool leadOut)
        {
            return leadOut
                ? GetLeadObjectLength(_LeadOutObject) ?? LeadOutLength
                : GetLeadObjectLength(_LeadInObject) ?? LeadInLength;
        }

        internal double MeasureLeadArcRadius(bool leadOut)
        {
            return leadOut
                ? (_LeadOutObject as ArcTool)?.ArcParam.Radius ?? LeadOutRadius
                : (_LeadInObject as ArcTool)?.ArcParam.Radius ?? LeadInRadius;
        }

        protected LeadPoint()
        {
        }

        protected LeadPoint(LeadSettings leadSettings0, bool isInner)
        {
            LiloPointOnShape = UnitPoint.Empty;
            LeadInPoint = UnitPoint.Empty;
            LeadOutPoint = UnitPoint.Empty;
            CamShape = null;
            OriginalDrawObject = null;
            ArgumentNullException.ThrowIfNull(leadSettings0);
            CuttingDirection = leadSettings0.DefaultDirectionEnum;
            LineStartPoint = UnitPoint.Null;
            LineEndPoint = UnitPoint.Null;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            LeadInArcCenterPoint = new UnitPoint(0.0, 0.0);
            LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
            _LeadInObject = null;
            _LeadOutObject = null;
            LiPointOnShape = new UnitPoint(0.0, 0.0);
            LoPointOnShape = new UnitPoint(0.0, 0.0);
            LeadCuttingDirection = new LeadObjectCuttingDirection(CuttingDirection);
            IsLiloPointOnShapeDifferent = false;
            IsModified = false;
            IsOuterLead = !isInner;
            if (isInner)
            {
                LeadInAngle = NormalizeAngle(leadSettings0.InnerLeadInAngle);
                LeadOutAngle = NormalizeAngle(leadSettings0.InnerLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings0.InnerLeadInArcRadius) ? leadSettings0.InnerLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings0.InnerLeadOutArcRadius) ? leadSettings0.InnerLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings0.InnerLeadInLength;
                LeadOutLength = leadSettings0.InnerLeadOutLength;
                IsLeadInAsArcSelected = leadSettings0.IsInnerLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings0.IsInnerLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings0.InnerLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings0.InnerLeadOutArcLength;
                }
            }
            else
            {
                LeadInAngle = NormalizeAngle(leadSettings0.OuterLeadInAngle);
                LeadOutAngle = NormalizeAngle(leadSettings0.OuterLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings0.OuterLeadInArcRadius) ? leadSettings0.OuterLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings0.OuterLeadOutArcRadius) ? leadSettings0.OuterLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings0.OuterLeadInLength;
                LeadOutLength = leadSettings0.OuterLeadOutLength;
                IsLeadInAsArcSelected = leadSettings0.IsOuterLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings0.IsOuterLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings0.OuterLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings0.OuterLeadOutArcLength;
                }
            }
            if (Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        protected LeadPoint(LeadPoint leadPoint0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            Type = leadPoint0.Type;
            LiloPointOnShape = leadPoint0.LiloPointOnShape;
            LeadInPoint = leadPoint0.LeadInPoint;
            LeadOutPoint = leadPoint0.LeadOutPoint;
            CamShape = leadPoint0.CamShape;
            if (leadPoint0.DrawObjects != null)
            {
                DrawObjects = [.. leadPoint0.DrawObjects.Select(drawObject => drawObject.Clone())];
            }
            OriginalDrawObject = leadPoint0.OriginalDrawObject;
            CuttingDirection = leadPoint0.CuttingDirection;
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint0.LeadCuttingDirection.ManualCuttingDirection);
            LineStartPoint = leadPoint0.LineStartPoint;
            LineEndPoint = leadPoint0.LineEndPoint;
            OperationMode = leadPoint0.OperationMode;
            LeadInArcCenterPoint = leadPoint0.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint0.LeadOutArcCenterPoint;
            if (leadPoint0._LeadInObject != null)
            {
                _LeadInObject = leadPoint0._LeadInObject.Clone();
            }
            if (leadPoint0._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint0._LeadOutObject.Clone();
            }
            LiPointOnShape = leadPoint0.LiPointOnShape;
            LoPointOnShape = leadPoint0.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint0.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint0.LeadInAngle;
            LeadOutAngle = leadPoint0.LeadOutAngle;
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint0.LeadInRadius) ? leadPoint0.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint0.LeadOutRadius) ? leadPoint0.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint0.LeadInLength;
            LeadOutLength = leadPoint0.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint0.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint0.IsLeadOutAsArcSelected;
            IsModified = leadPoint0.IsModified;
            IsOuterLead = leadPoint0.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint0.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint0.PiercingHoleRadius;
            if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        protected LeadPoint(LeadPoint leadPoint0, bool _)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            Type = leadPoint0.Type;
            LiloPointOnShape = leadPoint0.LiloPointOnShape;
            LeadInPoint = leadPoint0.LeadInPoint;
            LeadOutPoint = leadPoint0.LeadOutPoint;
            CamShape = leadPoint0.CamShape;
            if (leadPoint0.DrawObjects != null)
            {
                DrawObjects = leadPoint0.DrawObjects.CloneWithSameId();
            }
            OriginalDrawObject = leadPoint0.OriginalDrawObject;
            CuttingDirection = leadPoint0.CuttingDirection;
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint0.LeadCuttingDirection.ManualCuttingDirection);
            LineStartPoint = leadPoint0.LineStartPoint;
            LineEndPoint = leadPoint0.LineEndPoint;
            OperationMode = leadPoint0.OperationMode;
            LeadInArcCenterPoint = leadPoint0.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint0.LeadOutArcCenterPoint;
            if (leadPoint0._LeadInObject != null)
            {
                _LeadInObject = leadPoint0._LeadInObject.CloneDrawingObjectWithSameId();
            }
            if (leadPoint0._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint0._LeadOutObject.CloneDrawingObjectWithSameId();
            }
            LiPointOnShape = leadPoint0.LiPointOnShape;
            LoPointOnShape = leadPoint0.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint0.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint0.LeadInAngle;
            LeadOutAngle = leadPoint0.LeadOutAngle;
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint0.LeadInRadius) ? leadPoint0.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint0.LeadOutRadius) ? leadPoint0.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint0.LeadInLength;
            LeadOutLength = leadPoint0.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint0.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint0.IsLeadOutAsArcSelected;
            IsModified = leadPoint0.IsModified;
            IsOuterLead = leadPoint0.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint0.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint0.PiercingHoleRadius;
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

        public virtual bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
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
            (LeadOutPoint, LeadInPoint) = (LeadInPoint, LeadOutPoint);
            FlipShapes(axisForFlip, DrawObjects, flipType);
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
                DrawObjects.ForEach(drawObject =>
                {
                    drawObject.RotateShape(degree, refPoint);
                });
            }
            LeadInObject?.RotateShape(degree, refPoint);
            LeadOutObject?.RotateShape(degree, refPoint);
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
                DrawObjects.ForEach(drawObject =>
                {
                    drawObject.Move(offset);
                });
            }
            LeadInObject?.Move(offset);
            LeadOutObject?.Move(offset);
            return true;
        }

        public virtual void MoveLeadPointsObjectsCollection(List<List<IDrawObject>> objectGroups, UnitPoint offSet)
        {
            if (objectGroups == null || objectGroups.Count == 0)
            {
                return;
            }
            foreach (List<IDrawObject> item in objectGroups)
            {
                item.ForEach(drawObject =>
                {
                    drawObject.Move(offSet);
                });
            }
        }

        public virtual void SetLeadObject()
        {
            if (_drawObjects == null)
            {
                return;
            }
            UnitPoint leadInConnection = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint leadOutConnection = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            bool cuttingClockwise = CuttingDirection == CommonEnums.ERotationDirection.CW;
            bool manualClockwise = LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW;
            CommonEnums.EArc3PDirection arcDirection = cuttingClockwise == manualClockwise
                ? CommonEnums.EArc3PDirection.kCCW
                : CommonEnums.EArc3PDirection.kCW;
            if (IsLeadInAsArcSelected)
            {
                double radius = PointHelper.Distance(LeadInArcCenterPoint, leadInConnection);
                _LeadInObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc,
                    new ArcParameter(LeadInArcCenterPoint, radius, LeadInPoint, leadInConnection, arcDirection));
            }
            else
            {
                _LeadInObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(LeadInPoint, leadInConnection));
            }
            if (IsLeadOutAsArcSelected)
            {
                double radius = PointHelper.Distance(LeadOutArcCenterPoint, leadOutConnection);
                _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc,
                    new ArcParameter(LeadOutArcCenterPoint, radius, leadOutConnection, LeadOutPoint, arcDirection));
            }
            else
            {
                _LeadOutObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(leadOutConnection, LeadOutPoint));
            }
            ApplyLeadBevels();
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            if (this is RemnantLeadPoint && _drawObjects?.FirstOrDefault() is RemnantTool remnant
                && remnant.RemnantParam.Points is { Length: > 0 } points)
            {
                LineTool leadIn = LineTool.GetLine(new LineParameter(LeadInPoint, LiPointOnShape));
                yield return Tuple.Create<IDrawObject, CommonEnums.EDrawingColorType>(leadIn, CommonEnums.EDrawingColorType.LeadInColor);
                LineTool leadOut = LineTool.GetLine(new LineParameter(points[^1], LeadOutPoint));
                yield return Tuple.Create<IDrawObject, CommonEnums.EDrawingColorType>(leadOut, CommonEnums.EDrawingColorType.LeadOutColor);
            }
            foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> edge in GetLeadDrawingObjects())
            {
                yield return edge;
            }
        }

        private IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadDrawingObjects()
        {
            UnitPoint leadInConnection = IsLiloPointOnShapeDifferent ? LiPointOnShape : LiloPointOnShape;
            UnitPoint leadOutConnection = IsLiloPointOnShapeDifferent ? LoPointOnShape : LiloPointOnShape;
            IDrawObject leadIn = IsLeadInAsArcSelected && _LeadInObject?.ShapeParam is ArcParameter leadInArc
                ? ArcTool.GetArc(leadInArc)
                : LineTool.GetLine(new LineParameter(LeadInPoint, leadInConnection));
            yield return Tuple.Create(leadIn, CommonEnums.EDrawingColorType.LeadInColor);

            if (IsLeadOutAsArcSelected && _LeadOutObject?.ShapeParam is ArcParameter leadOutArc)
            {
                if (LeadOutRadius > 0.0 && LeadOutLength > 0.0)
                {
                    yield return Tuple.Create<IDrawObject, CommonEnums.EDrawingColorType>(ArcTool.GetArc(leadOutArc), CommonEnums.EDrawingColorType.LeadOutColor);
                }
            }
            else
            {
                LineTool leadOut = LineTool.GetLine(new LineParameter(leadOutConnection, LeadOutPoint));
                yield return Tuple.Create<IDrawObject, CommonEnums.EDrawingColorType>(leadOut, CommonEnums.EDrawingColorType.LeadOutColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointPiercingIDrawObjs()
        {
            if (OperationMode == CommonEnums.EOperationMode.Marking)
            {
                yield break;
            }
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
                yield break;
            }
            if (this is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    if (microJointLeadPoint.PiercingHoleCenterPoint != UnitPoint.Empty && microJointLeadPoint.PiercingHoleRadius != -1.0)
                    {
                        CircleParameter circlePara2 = new(microJointLeadPoint.PiercingHoleCenterPoint, microJointLeadPoint.PiercingHoleRadius);
                        yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara2), microJointLeadPoint.IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
                    }
                }
            }
            if (this is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                yield break;
            }
            foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
            {
                if (autoOrderedCommonCutLeadPoint.PiercingHoleCenterPoint != UnitPoint.Empty && autoOrderedCommonCutLeadPoint.PiercingHoleRadius != -1.0)
                {
                    CircleParameter circlePara3 = new(autoOrderedCommonCutLeadPoint.PiercingHoleCenterPoint, autoOrderedCommonCutLeadPoint.PiercingHoleRadius);
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara3), autoOrderedCommonCutLeadPoint.IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
                }
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetBevelLeadPointIDrawObjs()
        {
            return GetLeadDrawingObjects();
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetBevelLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLastCutEdgeLeadPointIDrawObjs()
        {
            return GetLeadDrawingObjects();
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLastcutEdgeLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetCutEdgeNotCutEdgeLeadPointIDrawObjs()
        {
            return GetLeadDrawingObjects();
        }

        public virtual IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()
        {
            if (PiercingHoleCenterPoint != UnitPoint.Empty && PiercingHoleRadius != -1.0)
            {
                CircleParameter circlePara = new(PiercingHoleCenterPoint, PiercingHoleRadius);
                yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(circlePara), IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
            }
        }

        public virtual bool IsZeroLeadIn()
        {
            double num = ShapeHelper.GetShapeLength(LeadInObject);
            return num >= 0.0 && num.EqualsInPrecision4(0.0);
        }

        public virtual bool IsMatching(IDrawObject? idrawObject0)
        {
            return OriginalDrawObject == idrawObject0;
        }

        public virtual bool IsMatching(IDrawObject idrawObject0, UnitPoint point)
        {
            bool flag = OriginalDrawObject == idrawObject0;
            return !point.IsNullOrEmpty() && flag ? IsPointOnLeadPointDrawingObjects(point) : flag;
        }

        public virtual bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return DrawObjects.Any(drawObject => ShapeHelper.IsPointOnGeometry(drawObject, point, halfLineWidth));
        }

        public virtual List<IDrawObject>? GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(currentLeadPoint);
            List<IDrawObject> drawObjects = currentLeadPoint.DrawObjects.CloneWithSameId();
            if (drawObjects != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
            {
                if (HasSideAndBevelTransition(OriginalDrawObject as CloseShapeTool))
                {
                    List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(currentLeadPoint.DrawObjects, currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection, isOuterShape: true, isPreview: false);
                    return list;
                }
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            return drawObjects;
        }

        protected static UnitPoint GetMirroredPoint(UnitPoint unitPoint, double axisForFlip, CommonEnums.EFlipType eFlipType0)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
        }

        private static void FlipShapes(double axisForFlip, List<IDrawObject> drawObjects, CommonEnums.EFlipType eFlipType)
        {
            foreach (IDrawObject item in drawObjects)
            {
                if (item is ArcTool)
                {
                    UnitPoint[] points = item.ShapeParam.Points;
                    UnitPoint[] array = new UnitPoint[points.Length];
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points[i].X, axisForFlip) : new UnitPoint(axisForFlip, points[i].Y);
                        ref UnitPoint reference = ref array[points.Length - i - 1];
                        reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
                    }
                    item.ShapeParam.Points = array;
                }
                else if (item is CurveTool && item.ShapeParam is CurveParameter curveParameter)
                {
                    UnitPoint[] unitPoints = [curveParameter.StartPoint, curveParameter.CenterPoint, curveParameter.EndPoint];
                    UnitPoint[] otherUnitPoints = new UnitPoint[unitPoints.Length];
                    for (int j = 0; j < unitPoints.Length; j++)
                    {
                        UnitPoint secondUnitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoints[j].X, axisForFlip) : new UnitPoint(axisForFlip, unitPoints[j].Y);
                        ref UnitPoint reference2 = ref otherUnitPoints[unitPoints.Length - j - 1];
                        reference2 = PointHelper.GetRotatedPoint(unitPoints[j], secondUnitPoint, 180.0);
                    }
                    curveParameter.StartPoint = otherUnitPoints[0];
                    curveParameter.CenterPoint = otherUnitPoints[1];
                    curveParameter.EndPoint = otherUnitPoints[2];
                }
                else
                {
                    UnitPoint[] points2 = item.ShapeParam.Points;
                    UnitPoint[] otherPoints = new UnitPoint[points2.Length];
                    for (int k = 0; k < points2.Length; k++)
                    {
                        UnitPoint otherSecondUnitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points2[k].X, axisForFlip) : new UnitPoint(axisForFlip, points2[k].Y);
                        ref UnitPoint reference3 = ref otherPoints[k];
                        reference3 = PointHelper.GetRotatedPoint(points2[k], otherSecondUnitPoint, 180.0);
                    }
                    item.ShapeParam.Points = otherPoints;
                }
            }
        }

        internal static double NormalizeAngle(double angle)
        {
            for (angle %= 180.0; angle < 0.0; angle += 360.0)
            {
            }
            return angle;
        }

        internal void ApplySideTransitionBevels()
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
            IDrawObject otherDrawObject = DrawObjects.Last();
            if (otherDrawObject == null)
            {
                return;
            }
            if (Type == BevelCuttingType.Side)
            {
                bool flag = IsSideAndBevelTransitionApplicable(drawObject);
                bool isSideAndBevelTransitionApplicable = IsSideAndBevelTransitionApplicable(otherDrawObject);
                if (!flag && !isSideAndBevelTransitionApplicable)
                {
                    return;
                }
            }
            if (LeadInObject is not { } leadInObject)
            {
                return;
            }
            if (LeadOutObject is not { } leadOutObject)
            {
                return;
            }
            leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
            leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
            if (leadInObject.ShapeParam.Bevel != null && leadInObject.ObjectType != CommonEnums.EShape.Line)
            {
                double cAxisStartAngle = leadInObject.ShapeParam.Bevel.CAxisStartAngle;
                leadInObject.ShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                double num = 0.0;
                if (leadInObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    num = ((ArcTool)leadInObject).ArcParam.SweepAngle;
                }
                else if (leadInObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    num = ((CurveTool)leadInObject).CurveParam.SweepAngle;
                }
                leadInObject.ShapeParam.Bevel.CAxisStartAngle = cAxisStartAngle - num;
            }
            if (leadOutObject.ShapeParam.Bevel != null && leadOutObject.ObjectType != CommonEnums.EShape.Line)
            {
                double cAxisEndAngle = leadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                leadOutObject.ShapeParam.Bevel.CAxisStartAngle = cAxisEndAngle;
                double sweepAngle = 0.0;
                if (leadOutObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    sweepAngle = ((ArcTool)leadOutObject).ArcParam.SweepAngle;
                }
                else if (leadOutObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    sweepAngle = ((CurveTool)leadOutObject).CurveParam.SweepAngle;
                }
                leadOutObject.ShapeParam.Bevel.CAxisEndAngle = cAxisEndAngle + sweepAngle;
            }
        }

        internal void ApplyLeadBevels()
        {
            if (CuttingDirection != LeadCuttingDirection.ManualCuttingDirection)
            {
                ApplyReversedLeadBevels();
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
            IDrawObject otherDrawObject = drawObjects.Last();
            if (otherDrawObject == null)
            {
                return;
            }
            if (LeadInObject is not { } leadInObject)
            {
                return;
            }
            if (LeadOutObject is { } leadOutObject)
            {
                leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
                leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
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

        internal void ApplyReversedLeadBevels()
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
            IDrawObject otherDrawObject = drawObjects.First().Clone();
            if (otherDrawObject == null)
            {
                return;
            }
            if (LeadInObject is not { } leadInObject)
            {
                return;
            }
            if (LeadOutObject is { } leadOutObject)
            {
                leadInObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
                leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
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

        internal static void FilterBevelEdgesForLeadGeneration(IEnumerable<IDrawObject> sideEdges, IList<IDrawObject> bevelEdges)
        {
            ArgumentNullException.ThrowIfNull(sideEdges);
            ArgumentNullException.ThrowIfNull(bevelEdges);
            IDrawObject[] candidates = [.. sideEdges.Where(drawObject =>
                drawObject.ShapeParam.Bevel is { SideHeight: 0.0 } and ({ TopHeight: 0.0 } or { BottomHeight: 0.0 }))];
            foreach (IDrawObject candidate in candidates)
            {
                IDrawObject? edge = GetTransitType(candidate) switch
                {
                    BevelCuttingType.Top => candidate.BevelObjects.TopBevelObject,
                    BevelCuttingType.Bottom => candidate.BevelObjects.BottomBevelObject,
                    BevelCuttingType.Side => null,
                    _ => null
                };
                if (edge == null)
                {
                    continue;
                }
                for (int index = 0; index < bevelEdges.Count; index++)
                {
                    if (bevelEdges[index].FamilyId == edge.FamilyId)
                    {
                        bevelEdges.RemoveAt(index);
                        break;
                    }
                }
            }
        }

        protected List<IDrawObject> MergeBevelToSideWhileSideIsZero(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            return MergeBevelToSideWhileSideIsZero(drawObjects, closeShape);
        }

        public static void GetValidPrevAndNextObjectsIndex(IReadOnlyList<IDrawObject> drawObjects, int index, bool isOuterShape, out int previous, out int next, out IDrawObject? firstDrawObject, out IDrawObject? secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (index < 0 || index >= drawObjects.Count)
            {
                previous = -1;
                next = -1;
                firstDrawObject = null;
                secondDrawObject = null;
                return;
            }
            previous = index - 1;
            firstDrawObject = null;
            if (previous == -1 && isOuterShape)
            {
                previous = drawObjects.Count - 1;
            }
            if (previous > -1)
            {
                firstDrawObject = drawObjects[previous];
                if (firstDrawObject.ShapeParam.IsGeneratedOrReplacementObject())
                {
                    firstDrawObject = drawObjects.Take(index).LastOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    if (firstDrawObject == null && isOuterShape)
                    {
                        firstDrawObject = drawObjects.LastOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    }
                }
            }
            next = index + 1;
            secondDrawObject = null;
            if (next == drawObjects.Count)
            {
                next = 0;
            }
            if (next < drawObjects.Count)
            {
                secondDrawObject = drawObjects[next];
                if (secondDrawObject.ShapeParam.IsGeneratedOrReplacementObject())
                {
                    secondDrawObject = drawObjects.Skip(next).FirstOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    if (secondDrawObject == null && isOuterShape)
                    {
                        secondDrawObject = drawObjects.FirstOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    }
                }
            }
            else
            {
                next = -1;
            }
            if (firstDrawObject == null)
            {
                previous = -1;
            }
            if (secondDrawObject == null)
            {
                next = -1;
            }
        }

        internal static bool HasSideAndBevelTransition(CloseShapeTool? closeShape)
        {
            return closeShape != null && HasSideAndBevelTransition(closeShape.CloseShapeParam.DrawingObjects);
        }

        internal static bool IsOuterLeadWithSideBevelTransition(LeadPoint leadPoint)
        {
            return leadPoint is OuterCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint && HasSideAndBevelTransition(leadPoint.DrawObjects);
        }

        internal static bool HasSideAndBevelTransition(List<IDrawObject> drawObjects)
        {
            return drawObjects.Any(IsSideAndBevelTransitionApplicable);
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return !LeadHelper.HasMicroJoint(drawObject) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop
                && drawObject.ShapeParam.Bevel is { IsTemp: false, SideHeight: 0.0 }
                    and ({ TopHeight: 0.0 } or { BottomHeight: 0.0 });
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject drawObject, bool isTop)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return !LeadHelper.HasMicroJoint(drawObject) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop
                && drawObject.ShapeParam.Bevel is { IsTemp: false, SideHeight: 0.0 } bevel
                && (isTop ? bevel.TopHeight != 0.0 && bevel.BottomHeight == 0.0
                    : bevel.TopHeight == 0.0 && bevel.BottomHeight != 0.0);
        }

        public static void IsAnyNonTransitBevelFound(CloseShapeTool? closeShape, out bool hasTopTransition, out bool hasBottomTransition)
        {
            hasBottomTransition = false;
            hasTopTransition = false;
            if (closeShape == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                _ = IsAnyNonTransitBevelFound(drawingObject, ref hasTopTransition, ref hasBottomTransition);
            }
        }

        public static bool IsAnyNonTransitBevelFound(IDrawObject drawObject, ref bool hasTopBevel, ref bool hasBottomBevel)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (!LeadHelper.HasMicroJoint(drawObject) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop
                && drawObject.ShapeParam.Bevel is { IsTemp: false, SideHeight: 0.0 } bevel)
            {
                if (bevel.TopHeight == 0.0)
                {
                    if (bevel.BottomHeight != 0.0)
                    {
                        hasBottomBevel = true;
                        return true;
                    }
                    return false;
                }
                hasTopBevel = true;
                if (bevel.BottomHeight != 0.0)
                {
                    hasBottomBevel = true;
                }
                return true;
            }
            return false;
        }

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject drawObject, BevelCuttingType bevelCuttingType0)
        {
            switch (bevelCuttingType0)
            {
                case BevelCuttingType.Top:
                    ArgumentNullException.ThrowIfNull(drawObject);
                    return drawObject.ShapeParam.Bevel is { SideHeight: 0.0, TopHeight: > 0.0, BottomHeight: 0.0 };
                case BevelCuttingType.Bottom:
                    ArgumentNullException.ThrowIfNull(drawObject);
                    return drawObject.ShapeParam.Bevel is { SideHeight: 0.0, TopHeight: 0.0, BottomHeight: > 0.0 };
                case BevelCuttingType.Side:
                default:
                    return false;
            }
        }

        public static BevelCuttingType GetTransitType(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return GetTransitType(drawObject.ShapeParam.Bevel);
        }

        public static BevelCuttingType GetTransitType(IBevel? ibevel0)
        {
            return ibevel0 switch
            {
                { SideHeight: <= 0.0, TopHeight: > 0.0, BottomHeight: 0.0 } => BevelCuttingType.Top,
                { SideHeight: <= 0.0, TopHeight: 0.0, BottomHeight: > 0.0 } => BevelCuttingType.Bottom,
                _ => BevelCuttingType.Side
            };
        }

        private static bool IsPointOnShape(IDrawObject drawObject, UnitPoint unitPoint)
        {
            double num = 0.1;
            return drawObject.ShapeParam switch
            {
                LineParameter line when drawObject.ObjectType == CommonEnums.EShape.Line => LineHelper.IsFloatingPointInLine(line, unitPoint, num),
                ArcParameter arc when drawObject.ObjectType == CommonEnums.EShape.Arc => ArcHelper.IsPointOnArc(arc, unitPoint, num),
                CurveParameter curve when drawObject.ObjectType == CommonEnums.EShape.Curve => ArcHelper.IsPointOnCurve(curve, unitPoint, num),
                _ => false
            };
        }

        protected List<IDrawObject> MergeBevelToSideWhileSideIsZero(List<IDrawObject> drawObjects, CloseShapeTool closeShape)
        {
            try
            {
                if (!HasSideAndBevelTransition(drawObjects))
                {
                    return drawObjects;
                }
                List<IDrawObject> list = [];
                List<IDrawObject> otherDrawObjects = [];
                List<int> zeroSideIndexes = [];
                List<TransitLoopDetail> transitLoopDetails = [];
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
                ArgumentNullException.ThrowIfNull(closeShape);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape.TopBevelCloseShape);
                List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShape.BottomBevelCloseShape);
                bool isOuterShape = closeShape.IsOuterShape;
                ArgumentNullException.ThrowIfNull(drawObjects);
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject otherDrawObject = drawObjects[i];
                    if (IsSideAndBevelTransitionApplicable(otherDrawObject))
                    {
                        if (otherDrawObject.ShapeParam.Bevel is { TopHeight: > 0.0, BottomHeight: 0.0 } && closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                        {
                            IDrawObject? drawObject = topBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == otherDrawObject.FamilyId);
                            if (drawObject == null)
                            {
                                continue;
                            }
                            drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                            int previous2 = -1;
                            int next = -1;
                            GetValidPrevAndNextObjectsIndex(drawObjects, i, isOuterShape, out previous2, out next, out IDrawObject? thirdDrawObject, out IDrawObject? fourthDrawObject);
                            if (thirdDrawObject == null && fourthDrawObject == null)
                            {
                                list.Add(otherDrawObject);
                                continue;
                            }
                            if (thirdDrawObject != null && (drawObjects[previous2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[previous2].ShapeParam.IsGeneratedOrReplacementObject()) && previous2 > -1 && !zeroSideIndexes.Contains(previous2))
                            {
                                zeroSideIndexes.Add(previous2);
                                int previousIndex = ShapeHelper.GetPreviousIndex(previous2, drawObjects.Count);
                                while (drawObjects[previousIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[previousIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(previousIndex))
                                    {
                                        zeroSideIndexes.Add(previousIndex);
                                    }
                                    previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, drawObjects.Count);
                                }
                            }
                            if (fourthDrawObject != null && (drawObjects[next].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[next].ShapeParam.IsGeneratedOrReplacementObject()) && next > -1 && next < drawObjects.Count && !zeroSideIndexes.Contains(next))
                            {
                                zeroSideIndexes.Add(next);
                                int nextIndex = ShapeHelper.GetNextIndex(next, drawObjects.Count);
                                while (drawObjects[nextIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[nextIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(nextIndex))
                                    {
                                        zeroSideIndexes.Add(nextIndex);
                                    }
                                    nextIndex = ShapeHelper.GetNextIndex(nextIndex, drawObjects.Count);
                                }
                            }
                            if (drawObject is LineTool && otherDrawObject is LineTool && drawObject.ShapeParam is LineParameter drawLine && otherDrawObject.ShapeParam is LineParameter sourceLine && drawLine.Angle.Round() != sourceLine.Angle.Round())
                            {
                                (drawLine.EndPoint, drawLine.StartPoint) = (drawLine.StartPoint, drawLine.EndPoint);
                            }
                            else if (drawObject is ArcTool drawArc && otherDrawObject is CurveTool sourceCurveForArc)
                            {
                                CurveTool curve = ArcHelper.ConvertArcToCurve(drawArc);
                                if (curve.CurveParam.Direction != sourceCurveForArc.CurveParam.Direction)
                                {
                                    curve.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = curve;
                            }
                            else if (drawObject is CurveTool targetCurve && otherDrawObject is CurveTool sourceCurve)
                            {
                                if (targetCurve.CurveParam.Direction != sourceCurve.CurveParam.Direction)
                                {
                                    targetCurve.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = targetCurve;
                            }
                            list.Add(drawObject);
                            otherDrawObjects.Add(drawObject);
                        }
                        else if (otherDrawObject.ShapeParam.Bevel is { TopHeight: 0.0, BottomHeight: > 0.0 } && closeShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
                        {
                            IDrawObject? drawObject2 = bottomBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == otherDrawObject.FamilyId);
                            if (drawObject2 == null)
                            {
                                continue;
                            }
                            drawObject2.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                            int previous = -1;
                            int next2 = -1;
                            GetValidPrevAndNextObjectsIndex(drawObjects, i, isOuterShape, out previous, out next2, out IDrawObject? drawObject6, out IDrawObject? drawObject7);
                            if (drawObject6 == null && drawObject7 == null)
                            {
                                list.Add(otherDrawObject);
                                continue;
                            }
                            if (drawObject6 != null && (drawObjects[previous].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[previous].ShapeParam.IsGeneratedOrReplacementObject()) && previous > -1 && !zeroSideIndexes.Contains(previous))
                            {
                                zeroSideIndexes.Add(previous);
                                int previousIndex2 = ShapeHelper.GetPreviousIndex(previous, drawObjects.Count);
                                while (drawObjects[previousIndex2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[previousIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(previousIndex2))
                                    {
                                        zeroSideIndexes.Add(previousIndex2);
                                    }
                                    previousIndex2 = ShapeHelper.GetPreviousIndex(previousIndex2, drawObjects.Count);
                                }
                            }
                            if (drawObject7 != null && (drawObjects[next2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[next2].ShapeParam.IsGeneratedOrReplacementObject()) && next2 > -1 && next2 < drawObjects.Count && !zeroSideIndexes.Contains(next2))
                            {
                                zeroSideIndexes.Add(next2);
                                int nextIndex2 = ShapeHelper.GetNextIndex(next2, drawObjects.Count);
                                while (drawObjects[nextIndex2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[nextIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(nextIndex2))
                                    {
                                        zeroSideIndexes.Add(nextIndex2);
                                    }
                                    nextIndex2 = ShapeHelper.GetNextIndex(nextIndex2, drawObjects.Count);
                                }
                            }
                            if (drawObject2 is LineTool && otherDrawObject is LineTool && drawObject2.ShapeParam is LineParameter drawLine2 && otherDrawObject.ShapeParam is LineParameter sourceLine2 && drawLine2.Angle.Round() != sourceLine2.Angle.Round())
                            {
                                (drawLine2.EndPoint, drawLine2.StartPoint) = (drawLine2.StartPoint, drawLine2.EndPoint);
                            }
                            else if (drawObject2 is ArcTool drawArc2 && otherDrawObject is CurveTool sourceCurve2)
                            {
                                CurveTool otherCurve = ArcHelper.ConvertArcToCurve(drawArc2);
                                if (otherCurve.CurveParam.Direction != sourceCurve2.CurveParam.Direction)
                                {
                                    otherCurve.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = otherCurve;
                            }
                            else if (drawObject2 is CurveTool targetCurve2 && otherDrawObject is CurveTool sourceCurve3)
                            {
                                if (targetCurve2.CurveParam.Direction != sourceCurve3.CurveParam.Direction)
                                {
                                    targetCurve2.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = targetCurve2;
                            }
                            list.Add(drawObject2);
                            otherDrawObjects.Add(drawObject2);
                        }
                        else
                        {
                            list.Add(otherDrawObject);
                        }
                    }
                    else
                    {
                        list.Add(otherDrawObject);
                    }
                }
                List<int> orderedIndexes = [.. from result in zeroSideIndexes.Distinct()
                                   orderby result descending
                                   select result];
                for (int num = 0; num < orderedIndexes.Count; num++)
                {
                    int objectIndex = orderedIndexes[num];
                    if (objectIndex <= list.Count - 1)
                    {
                        IDrawObject drawObject3 = list[objectIndex];
                        if (!drawObject3.ShapeParam.HasBevel() && drawObject3.ShapeParam.IsGeneratedOrReplacementObject())
                        {
                            list.RemoveAt(objectIndex);
                        }
                        else if (drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            list.RemoveAt(objectIndex);
                        }
                    }
                }
                if (otherDrawObjects.Count == 0)
                {
                    return drawObjects;
                }
                for (int index = 0; index < list.Count; index++)
                {
                    IDrawObject drawObject4 = list[index];
                    if (drawObject4.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                    {
                        continue;
                    }
                    int index3 = index - 1;
                    if (index3 == -1)
                    {
                        index3 = list.Count - 1;
                    }
                    int index4 = index + 1;
                    if (index4 == list.Count)
                    {
                        index4 = 0;
                    }
                    bool flag = true;
                    List<IDrawObject> thirdDrawObjects = [.. list];
                    IDrawObject? drawObject5 = drawObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == thirdDrawObjects[index].FamilyId);
                    drawObject5 ??= thirdDrawObjects[index];
                    if (index3 > -1)
                    {
                        IDrawObject? firstDrawObject = drawObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == thirdDrawObjects[index3].FamilyId);
                        if (firstDrawObject == null)
                        {
                            firstDrawObject = thirdDrawObjects[index3];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint2 = DecideMeetingPoints(firstDrawObject, drawObject5);
                        if (flag = PerformTransition(ref thirdDrawObjects, thirdDrawObjects[index3], thirdDrawObjects[index], meetingPoint2))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, thirdDrawObjects, firstDrawObject, drawObject5, thirdDrawObjects[index3], thirdDrawObjects[index]);
                        }
                        if (!flag)
                        {
                            LineTool? lineTool = TransitWithSingleLine(thirdDrawObjects[index3], thirdDrawObjects[index], meetingPoint2);
                            if (lineTool != null)
                            {
                                if (lineTool.LineParam.Length.RoundToThreePrecision() > 0.0)
                                {
                                    SetMicroJointOperationMode(thirdDrawObjects[index3], thirdDrawObjects[index], lineTool);
                                    MarkCutEdgeAround(thirdDrawObjects[index3], thirdDrawObjects[index], lineTool);
                                    thirdDrawObjects.Insert(index, lineTool);
                                    index++;
                                    if (index4 > 0)
                                    {
                                        index4++;
                                    }
                                }
                                flag = true;
                            }
                        }
                    }
                    if (flag && index4 < thirdDrawObjects.Count)
                    {
                        drawObject5 = drawObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == thirdDrawObjects[index].FamilyId);
                        drawObject5 ??= thirdDrawObjects[index];
                        IDrawObject? secondDrawObject = drawObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == thirdDrawObjects[index4].FamilyId);
                        if (secondDrawObject == null)
                        {
                            secondDrawObject = thirdDrawObjects[index4];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint = DecideMeetingPoints(drawObject5, secondDrawObject);
                        if (flag = PerformTransition(ref thirdDrawObjects, thirdDrawObjects[index], thirdDrawObjects[index4], meetingPoint))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, thirdDrawObjects, drawObject5, secondDrawObject, thirdDrawObjects[index], thirdDrawObjects[index4]);
                        }
                        if (!flag)
                        {
                            LineTool? line = TransitWithSingleLine(thirdDrawObjects[index], thirdDrawObjects[index4], meetingPoint);
                            if (line != null && line.LineParam.Length.RoundToThreePrecision() > 0.0)
                            {
                                SetMicroJointOperationMode(thirdDrawObjects[index], thirdDrawObjects[index4], line);
                                MarkCutEdgeAround(thirdDrawObjects[index], thirdDrawObjects[index4], line);
                                thirdDrawObjects.Insert(index4, line);
                                index++;
                                if (index4 > 0)
                                {
                                    index4++;
                                }
                            }
                        }
                    }
                    list = thirdDrawObjects;
                }
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                GenerateTranistLoop(transitLoopDetails, ref list);
                if (this is MicroJointLeadPoint or MicroJointCloseShapeLeadPoint)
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
                    foreach (LoopDetails otherLoopDetails in loopDetails2)
                    {
                        LeadHelper.AddLoop(otherLoopDetails, list);
                    }
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("MergeBevelToSideWhileSideIsZero_New", exception);
                return drawObjects;
            }
        }

        public static void SetMicroJointOperationMode(IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject thirdDrawObject)
        {
            if (LeadHelper.HasMicroJoint(firstDrawObject) || LeadHelper.HasMicroJoint(secondDrawObject))
            {
                ArgumentNullException.ThrowIfNull(thirdDrawObject);
                thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
            }
        }

        private static void MarkCutEdgeAround(IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject thirdDrawObject)
        {
            if (firstDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge && secondDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
            {
                thirdDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
            }
            else
            {
                thirdDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
            }
        }

        public static bool PerformTransition(ref List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, MeetingPoint meetingPoint0)
        {
            IDrawObject otherDrawObject;
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)firstDrawObject);
                otherDrawObject = curveTool;
            }
            else
            {
                otherDrawObject = firstDrawObject.Clone();
            }
            IDrawObject thirdDrawObject;
            ArgumentNullException.ThrowIfNull(secondDrawObject);
            if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curve = ArcHelper.ConvertArcToCurve((ArcTool)secondDrawObject);
                thirdDrawObject = curve;
            }
            else
            {
                thirdDrawObject = secondDrawObject.Clone();
            }
            otherDrawObject.Id = firstDrawObject.Id;
            thirdDrawObject.Id = secondDrawObject.Id;
            if (otherDrawObject.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel || thirdDrawObject.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
            {
            }
            try
            {
                UnitPoint meetPoint = UnitPoint.Empty;
                if (otherDrawObject is LineTool line && thirdDrawObject is LineTool lineTool)
                {
                    LineParameter lineParam = line.LineParam;
                    LineParameter lineParam2 = lineTool.LineParam;
                    meetPoint = LineHelper.LinesIntersectPoint(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                    if (meetPoint.IsNaN)
                    {
                        if (LineHelper.LineAngle(lineParam.StartPoint, lineParam2.StartPoint).Round() == lineParam.Angle.Round())
                        {
                            meetPoint = lineParam2.StartPoint;
                        }
                        else
                        {
                            meetPoint = GetSharedEndpoint(meetingPoint0, otherDrawObject, thirdDrawObject);
                            if (meetPoint.IsEmpty)
                            {
                                return false;
                            }
                        }
                    }
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is LineTool otherLine && thirdDrawObject is CurveTool otherCurve)
                {
                    LineParameter lineParam3 = otherLine.LineParam;
                    CurveParameter curveParam = otherCurve.CurveParam;
                    double firstX = 0.0;
                    double firstY = 0.0;
                    double secondX = 0.0;
                    double secondY = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam3.StartPoint.XWhole, lineParam3.StartPoint.YWhole, lineParam3.EndPoint.XWhole, lineParam3.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint0, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint unitPoint = new(firstX, firstY);
                        UnitPoint otherUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, lineParam3.EndPoint);
                        double endDistance = PointHelper.Distance(otherUnitPoint, lineParam3.EndPoint);
                        meetPoint = unitPoint;
                        if (IsPointOnShape(otherDrawObject, otherUnitPoint) && IsPointOnShape(thirdDrawObject, otherUnitPoint))
                        {
                            meetPoint = otherUnitPoint;
                        }
                        else if (num > endDistance && (!IsPointOnShape(otherDrawObject, unitPoint) || !IsPointOnShape(thirdDrawObject, unitPoint)))
                        {
                            meetPoint = otherUnitPoint;
                        }
                    }
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is CurveTool thirdCurve && thirdDrawObject is LineTool thirdLine)
                {
                    CurveParameter curveParam2 = thirdCurve.CurveParam;
                    LineParameter lineParam4 = thirdLine.LineParam;
                    double lineCircleX = 0.0;
                    double firstY2 = 0.0;
                    double secondX2 = 0.0;
                    double secondY2 = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam2.CenterPoint.XWhole, curveParam2.CenterPoint.YWhole, curveParam2.Radius, lineParam4.StartPoint.XWhole, lineParam4.StartPoint.YWhole, lineParam4.EndPoint.XWhole, lineParam4.EndPoint.YWhole, ref lineCircleX, ref firstY2, ref secondX2, ref secondY2) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint0, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint thirdUnitPoint = new(lineCircleX, firstY2);
                        UnitPoint fourthUnitPoint = new(secondX2, secondY2);
                        double firstStartDistance = PointHelper.Distance(thirdUnitPoint, lineParam4.StartPoint);
                        double secondStartDistance = PointHelper.Distance(fourthUnitPoint, lineParam4.StartPoint);
                        meetPoint = thirdUnitPoint;
                        if (IsPointOnShape(otherDrawObject, fourthUnitPoint) && IsPointOnShape(thirdDrawObject, fourthUnitPoint))
                        {
                            meetPoint = fourthUnitPoint;
                        }
                        else if (firstStartDistance > secondStartDistance && (!IsPointOnShape(otherDrawObject, thirdUnitPoint) || !IsPointOnShape(thirdDrawObject, thirdUnitPoint)))
                        {
                            meetPoint = fourthUnitPoint;
                        }
                    }
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is CurveTool fourthCurve && thirdDrawObject is CurveTool curveTool4)
                {
                    CurveParameter curveParam3 = fourthCurve.CurveParam;
                    CurveParameter curveParam4 = curveTool4.CurveParam;
                    double firstCircleX = 0.0;
                    double firstCircleY = 0.0;
                    double secondCircleX = 0.0;
                    double secondCircleY = 0.0;
                    if (CircleHelper.CircleCirlceIntersection(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, curveParam4.CenterPoint.XWhole, curveParam4.CenterPoint.YWhole, curveParam4.Radius, ref firstCircleX, ref firstCircleY, ref secondCircleX, ref secondCircleY) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint0, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint firstUnitPoint = new(firstCircleX, firstCircleY);
                        UnitPoint secondCirclePoint = new(secondCircleX, secondCircleY);
                        double firstCircleDistance = PointHelper.Distance(firstUnitPoint, curveParam4.StartPoint);
                        double secondCircleDistance = PointHelper.Distance(secondCirclePoint, curveParam4.StartPoint);
                        meetPoint = firstUnitPoint;
                        if (IsPointOnShape(otherDrawObject, secondCirclePoint) && IsPointOnShape(thirdDrawObject, secondCirclePoint))
                        {
                            meetPoint = secondCirclePoint;
                        }
                        else if (firstCircleDistance > secondCircleDistance && (!IsPointOnShape(otherDrawObject, firstUnitPoint) || !IsPointOnShape(thirdDrawObject, firstUnitPoint)))
                        {
                            meetPoint = secondCirclePoint;
                        }
                    }
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint0))
                    {
                        return false;
                    }
                }
                if (meetPoint.IsEmpty)
                {
                    return false;
                }
                MoveMeetingEndpoints(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint0);
                ArgumentNullException.ThrowIfNull(drawObjects);
                int index = drawObjects.FindIndex(drawObject => drawObject.Id == otherDrawObject.Id);
                if (index > -1)
                {
                    drawObjects[index] = otherDrawObject;
                }
                index = drawObjects.FindIndex(drawObject => drawObject.Id == thirdDrawObject.Id);
                if (index > -1)
                {
                    drawObjects[index] = thirdDrawObject;
                }
                return true;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception);
            }
            return false;
        }

        private static UnitPoint GetSharedEndpoint(MeetingPoint meetingPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            switch (meetingPoint)
            {
                case MeetingPoint.StartStart:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: true, useSecondStart: true))
                    {
                        return ShapeHelper.GetStartPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.StartEnd:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: true, useSecondStart: false))
                    {
                        return ShapeHelper.GetStartPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndStart:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                    {
                        return ShapeHelper.GetEndPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndEnd:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: false))
                    {
                        return ShapeHelper.GetEndPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.DoesNotMeet:
                default:
                    return UnitPoint.Empty;
            }
        }

        private static void MoveMeetingEndpoints(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint unitPoint, MeetingPoint meetingPoint)
        {
            try
            {
                if (meetingPoint == MeetingPoint.DoesNotMeet)
                {
                    return;
                }
                if (firstDrawObject is LineTool line && secondDrawObject is LineTool lineTool)
                {
                    LineParameter lineParam = line.LineParam;
                    LineParameter lineParam2 = lineTool.LineParam;
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            lineParam.StartPoint = unitPoint;
                            lineParam2.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            lineParam.StartPoint = unitPoint;
                            lineParam2.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            lineParam.EndPoint = unitPoint;
                            lineParam2.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            lineParam.EndPoint = unitPoint;
                            lineParam2.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
                else if (firstDrawObject is LineTool && secondDrawObject is CurveTool && firstDrawObject.ShapeParam is LineParameter lineParameter && secondDrawObject.ShapeParam is CurveParameter curveParameter)
                {
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            lineParameter.StartPoint = unitPoint;
                            curveParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            lineParameter.StartPoint = unitPoint;
                            curveParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            lineParameter.EndPoint = unitPoint;
                            curveParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            lineParameter.EndPoint = unitPoint;
                            curveParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
                else if (firstDrawObject is CurveTool && secondDrawObject is LineTool && firstDrawObject.ShapeParam is CurveParameter otherCurveParameter && secondDrawObject.ShapeParam is LineParameter otherLineParameter)
                {
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            otherCurveParameter.StartPoint = unitPoint;
                            otherLineParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            otherCurveParameter.StartPoint = unitPoint;
                            otherLineParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            otherCurveParameter.EndPoint = unitPoint;
                            otherLineParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            otherCurveParameter.EndPoint = unitPoint;
                            otherLineParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
                else if (firstDrawObject is CurveTool && secondDrawObject is CurveTool && firstDrawObject.ShapeParam is CurveParameter thirdCurveParameter && secondDrawObject.ShapeParam is CurveParameter fourthCurveParameter)
                {
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            thirdCurveParameter.StartPoint = unitPoint;
                            fourthCurveParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            thirdCurveParameter.StartPoint = unitPoint;
                            fourthCurveParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            thirdCurveParameter.EndPoint = unitPoint;
                            fourthCurveParameter.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            thirdCurveParameter.EndPoint = unitPoint;
                            fourthCurveParameter.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception);
            }
        }

        public static LineTool? TransitWithSingleLine(IDrawObject firstDrawObject, IDrawObject secondDrawObject, MeetingPoint meetingPoint0)
        {
            IDrawObject drawObject;
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)firstDrawObject);
                drawObject = curveTool;
            }
            else
            {
                drawObject = firstDrawObject.Clone();
            }
            IDrawObject otherDrawObject;
            ArgumentNullException.ThrowIfNull(secondDrawObject);
            if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curve = ArcHelper.ConvertArcToCurve((ArcTool)secondDrawObject);
                otherDrawObject = curve;
            }
            else
            {
                otherDrawObject = secondDrawObject.Clone();
            }
            drawObject.Id = firstDrawObject.Id;
            otherDrawObject.Id = secondDrawObject.Id;
            LineTool? lineTool = null;
            try
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint unitPoint = UnitPoint.Empty;
                if (drawObject is LineTool line && otherDrawObject is LineTool otherLine)
                {
                    LineParameter lineParam = line.LineParam;
                    LineParameter lineParam2 = otherLine.LineParam;
                    firstUnitPoint = lineParam.EndPoint;
                    unitPoint = lineParam2.StartPoint;
                    SelectMeetingEndpoints(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is LineTool thirdLine && otherDrawObject is CurveTool otherCurve)
                {
                    LineParameter lineParam3 = thirdLine.LineParam;
                    CurveParameter curveParam = otherCurve.CurveParam;
                    firstUnitPoint = lineParam3.EndPoint;
                    unitPoint = curveParam.StartPoint;
                    SelectMeetingEndpoints(lineParam3.StartPoint, lineParam3.EndPoint, curveParam.StartPoint, curveParam.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is CurveTool thirdCurve && otherDrawObject is LineTool fourthLine)
                {
                    CurveParameter curveParam2 = thirdCurve.CurveParam;
                    LineParameter lineParam4 = fourthLine.LineParam;
                    firstUnitPoint = curveParam2.EndPoint;
                    unitPoint = lineParam4.StartPoint;
                    SelectMeetingEndpoints(curveParam2.StartPoint, curveParam2.EndPoint, lineParam4.StartPoint, lineParam4.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is CurveTool fourthCurve && otherDrawObject is CurveTool curveTool4)
                {
                    CurveParameter curveParam3 = fourthCurve.CurveParam;
                    CurveParameter curveParam4 = curveTool4.CurveParam;
                    firstUnitPoint = curveParam3.EndPoint;
                    unitPoint = curveParam4.StartPoint;
                    SelectMeetingEndpoints(curveParam3.StartPoint, curveParam3.EndPoint, curveParam4.StartPoint, curveParam4.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint0);
                }
                if (!firstUnitPoint.IsEmpty && !unitPoint.IsEmpty)
                {
                    LineParameter lineParameter = new(firstUnitPoint, unitPoint);
                    lineTool = LineTool.GetLine(lineParameter);
                    if (otherDrawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                    {
                        lineTool.BevelOperationMode = otherDrawObject.BevelOperationMode;
                        lineTool.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception);
                return lineTool;
            }
        }

        private static void SelectMeetingEndpoints(UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondStartPoint, UnitPoint secondEndPoint, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, MeetingPoint meetingPoint)
        {
            switch (meetingPoint)
            {
                case MeetingPoint.StartStart:
                    firstUnitPoint = firstStartPoint;
                    secondUnitPoint = secondStartPoint;
                    break;
                case MeetingPoint.StartEnd:
                    firstUnitPoint = firstStartPoint;
                    secondUnitPoint = secondEndPoint;
                    break;
                case MeetingPoint.EndStart:
                    firstUnitPoint = firstEndPoint;
                    secondUnitPoint = secondStartPoint;
                    break;
                case MeetingPoint.EndEnd:
                    firstUnitPoint = firstEndPoint;
                    secondUnitPoint = secondEndPoint;
                    break;
                case MeetingPoint.DoesNotMeet:
                default:
                    break;
            }
        }

        private static bool IsPointNearMeetingEnds(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint unitPoint, MeetingPoint meetingPoint)
        {
            if (IsPointOnShape(firstDrawObject, unitPoint) && IsPointOnShape(secondDrawObject, unitPoint))
            {
                return true;
            }
            _ = firstDrawObject.BevelOperationMode;
            _ = secondDrawObject.BevelOperationMode;
            UnitPoint firstUnitPoint = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            switch (meetingPoint)
            {
                case MeetingPoint.StartStart:
                    firstUnitPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                    break;
                case MeetingPoint.StartEnd:
                    firstUnitPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                    break;
                case MeetingPoint.EndStart:
                    firstUnitPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                    break;
                case MeetingPoint.EndEnd:
                    firstUnitPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                    break;
                case MeetingPoint.DoesNotMeet:
                default:
                    break;
            }
            UnitPoint otherFirstUnitPoint = LineHelper.LineMidpointWhole(firstUnitPoint, secondUnitPoint);
            double num = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            double distance = PointHelper.Distance(otherFirstUnitPoint, unitPoint);
            return num >= distance;
        }

        public static MeetingPoint DecideMeetingPoints(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            MeetingPoint result = MeetingPoint.DoesNotMeet;
            try
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint endPoint2 = ShapeHelper.GetEndPoint(secondDrawObject);
                result = DecideMeetingPoints(startPoint, endPoint, startPoint2, endPoint2);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception);
            }
            return result;
        }

        public static MeetingPoint DecideMeetingPoints(UnitPoint startPoint, UnitPoint endPoint, UnitPoint firstSecondUnitPoint, UnitPoint secondSecondUnitPoint)
        {
            MeetingPoint result = MeetingPoint.DoesNotMeet;
            try
            {
                double num = PointHelper.Distance(endPoint, firstSecondUnitPoint);
                result = MeetingPoint.EndStart;
                double distance = PointHelper.Distance(startPoint, firstSecondUnitPoint);
                if (num > distance)
                {
                    num = distance;
                    result = MeetingPoint.StartStart;
                }
                distance = PointHelper.Distance(startPoint, secondSecondUnitPoint);
                if (num > distance)
                {
                    num = distance;
                    result = MeetingPoint.StartEnd;
                }
                distance = PointHelper.Distance(endPoint, secondSecondUnitPoint);
                if (num > distance)
                {
                    num = distance;
                    result = MeetingPoint.EndEnd;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception);
            }
            return result;
        }

        public static void PreparePossibleTransitLoopsData(List<List<IDrawObject>> loops, IList<TransitLoopDetail> transitLoopDetails, IList<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject currentObject, IDrawObject nextObject)
        {
            if (loops == null || drawObjects == null || firstDrawObject == null || secondDrawObject == null || currentObject == null || nextObject == null || currentObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop || nextObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop || !ShapeHelper.IsObjectsConnected(currentObject, nextObject))
            {
                return;
            }
            int num = drawObjects.IndexOf(currentObject);
            if (num == -1)
            {
                return;
            }
            IDrawObject drawObject = ShapeHelper.CloneDrawingObjectWithSameId(firstDrawObject);
            if (drawObject is ArcTool drawArc)
            {
                drawObject = ArcHelper.ConvertArcToCurve(drawArc, keepId: true);
            }
            IDrawObject otherFirstDrawObject = ShapeHelper.CloneDrawingObjectWithSameId(secondDrawObject);
            if (otherFirstDrawObject is ArcTool drawArc2)
            {
                otherFirstDrawObject = ArcHelper.ConvertArcToCurve(drawArc2, keepId: true);
            }
            List<List<IDrawObject>>? connectedLoops = LoopHelper.GetConnectedLoops(loops, drawObject);
            if (connectedLoops == null || connectedLoops.Count == 0)
            {
                return;
            }
            List<IDrawObject>? list = null;
            foreach (List<IDrawObject> otherDrawObjects in connectedLoops)
            {
                bool flag;
                if (!(flag = ShapeHelper.IsObjectsConnected(otherFirstDrawObject, otherDrawObjects.First(), CommonConstants.MeetTolerance)))
                {
                    flag = ShapeHelper.IsObjectsConnected(otherFirstDrawObject, otherDrawObjects.Last(), CommonConstants.MeetTolerance);
                }
                if (flag)
                {
                    list = otherDrawObjects;
                    break;
                }
            }
            if (list == null || list.Count < 3)
            {
                return;
            }
            IDrawObject? middleLoopObject = LoopHelper.GetMiddleLoopObject(list);
            if (middleLoopObject == null)
            {
                return;
            }
            LoopSetting loopSetting = LoopSetting.DefaultSetting();
            if (middleLoopObject.ObjectType == CommonEnums.EShape.Line)
            {
                IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(middleLoopObject, list, skipLoops: false);
                if (previousNonLoopShape == null || previousNonLoopShape.ObjectType != CommonEnums.EShape.Line)
                {
                    return;
                }
                if (previousNonLoopShape is not LineTool lineTool)
                {
                    return;
                }
                loopSetting.Radius = lineTool.LineParam.Length;
            }
            else if (middleLoopObject.ObjectType == CommonEnums.EShape.Arc)
            {
                loopSetting.IsArc = true;
                loopSetting.Radius = ((ArcTool)middleLoopObject).ArcParam.Radius;
            }
            else if (middleLoopObject.ObjectType == CommonEnums.EShape.Curve)
            {
                loopSetting.IsArc = true;
                loopSetting.Radius = ((CurveTool)middleLoopObject).CurveParam.Radius;
            }
            TransitLoopDetail transitLoopDetail = new()
            {
                CurrentObject = currentObject,
                NextObject = nextObject,
                LoopSetting = loopSetting
            };
            TransitLoopDetail item = transitLoopDetail;
            ArgumentNullException.ThrowIfNull(transitLoopDetails);
            transitLoopDetails.Add(item);
        }

        public static void GenerateTranistLoop(IReadOnlyList<TransitLoopDetail> transitLoopDetails, ref List<IDrawObject> drawObjects)
        {
            if (transitLoopDetails == null || transitLoopDetails.Count == 0 || drawObjects == null || drawObjects.Count == 0)
            {
                return;
            }
            List<TransitLoopDetail> list = [];
            for (int i = 0; i < transitLoopDetails.Count; i++)
            {
                TransitLoopDetail transitLoopDetail = transitLoopDetails[i];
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
                IDrawObject otherDrawObject = transitLoopDetail.CurrentObject;
                IDrawObject thirdDrawObject = transitLoopDetail.NextObject;
                LoopSetting loopSetting = transitLoopDetail.LoopSetting;
                IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject4 => drawObject4.FamilyId == otherDrawObject.FamilyId);
                IDrawObject? secondDrawObject = drawObjects.FirstOrDefault(drawObject4 => drawObject4.FamilyId == thirdDrawObject.FamilyId);
                if (drawObject == null || secondDrawObject == null)
                {
                    continue;
                }
                int num = drawObjects.IndexOf(drawObject);
                if (num == -1)
                {
                    continue;
                }
                int secondDrawObjectIndex = drawObjects.IndexOf(secondDrawObject);
                if (secondDrawObjectIndex == -1)
                {
                    continue;
                }
                int nextIndex = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                if (nextIndex != secondDrawObjectIndex)
                {
                    (drawObject, secondDrawObject) = (secondDrawObject, drawObject);
                    secondDrawObjectIndex = num;
                }
                ShapeHelper.ArrangeConnectedShapesInStartEndFormat(drawObject, secondDrawObject);
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, isSilent: true);
                if (closeShapeTool != null)
                {
                    closeShapeTool.IsOuterShape = true;
                    if (LoopHelper.CreateLoopsManuallyForTransit(BevelCuttingType.Side, drawObject, secondDrawObject, closeShapeTool, loopSetting, secondDrawObjectIndex, null))
                    {
                        drawObjects.Clear();
                        drawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                        list.Add(transitLoopDetail);
                    }
                }
            }
        }

        public void SetLastCutEdge(IDrawObject? lastCutEdge)
        {
            LastCutEdge = lastCutEdge;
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
            List<LeadPoint> list = [this];
            return list;
        }

        public virtual List<IDrawObject>? GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return DrawObjects == null ? null : [.. DrawObjects];
        }

        public void CopyValuesFromLeadPoint(LeadPoint leadPoint)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            Type = leadPoint.Type;
            LiloPointOnShape = leadPoint.LiloPointOnShape;
            LeadInPoint = leadPoint.LeadInPoint;
            LeadOutPoint = leadPoint.LeadOutPoint;
            CamShape = leadPoint.CamShape;
            OriginalDrawObject = leadPoint.OriginalDrawObject;
            CuttingDirection = leadPoint.CuttingDirection;
            LeadCuttingDirection = new LeadObjectCuttingDirection(leadPoint.LeadCuttingDirection.ManualCuttingDirection);
            LineStartPoint = leadPoint.LineStartPoint;
            LineEndPoint = leadPoint.LineEndPoint;
            OperationMode = leadPoint.OperationMode;
            LeadInArcCenterPoint = leadPoint.LeadInArcCenterPoint;
            LeadOutArcCenterPoint = leadPoint.LeadOutArcCenterPoint;
            if (leadPoint._LeadInObject != null)
            {
                _LeadInObject = leadPoint._LeadInObject.Clone();
            }
            if (leadPoint._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint._LeadOutObject.Clone();
            }
            LiPointOnShape = leadPoint.LiPointOnShape;
            LoPointOnShape = leadPoint.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint.LeadInAngle;
            LeadOutAngle = leadPoint.LeadOutAngle;
            LeadInRadius = leadPoint.LeadInRadius;
            LeadOutRadius = leadPoint.LeadOutRadius;
            LeadInLength = leadPoint.LeadInLength;
            LeadOutLength = leadPoint.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            IsModified = leadPoint.IsModified;
            IsOuterLead = leadPoint.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint.PiercingHoleRadius;
        }

        protected void SetManualCuttingDirectionSettings(LeadPointInput leadPointInput0)
        {
            ArgumentNullException.ThrowIfNull(leadPointInput0);
            SetLeadCuttingDirection(leadPointInput0.LeadObjectCuttingDirection);
        }

        protected void SetLeadCuttingDirection(LeadObjectCuttingDirection? leadCuttingDirection)
        {
            m_LeadObjectCuttingDirection = leadCuttingDirection;
        }

        public List<BevelCuttingType> GetCuttingSequence()
        {
            CloseShapeTool? sideCloseShape = GetSideCloseShape();
            return sideCloseShape == null
                ? CloseShapeCuttingSequence.GetDefaultBevelCuttingSequence()
                : CloseShapeCuttingSequence.GetBevelCuttingSequence(sideCloseShape.CloseShapeCuttingSequence);
        }

        protected virtual CloseShapeTool? GetSideCloseShape()
        {
            return OriginalDrawObject as CloseShapeTool;
        }

    }
}
