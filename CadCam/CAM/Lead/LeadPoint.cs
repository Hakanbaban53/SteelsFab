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

        protected LeadPoint(LeadSettings leadSettings0, bool bool0)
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
            IsOuterLead = !bool0;
            if (bool0)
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

        public virtual void MoveLeadPointsObjectsCollection(List<List<IDrawObject>> list0, UnitPoint unitPoint0)
        {
            if (list0 == null || list0.Count == 0)
            {
                return;
            }
            foreach (List<IDrawObject> item in list0)
            {
                item.ForEach(drawObject =>
                {
                    drawObject.Move(unitPoint0);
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

        public virtual bool IsMatching(IDrawObject idrawObject0, UnitPoint unitPoint0)
        {
            bool flag = OriginalDrawObject == idrawObject0;
            return !unitPoint0.IsNullOrEmpty() && flag ? IsPointOnLeadPointDrawingObjects(unitPoint0) : flag;
        }

        public virtual bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return DrawObjects.Any(drawObject => ShapeHelper.IsPointOnGeometry(drawObject, point, halfLineWidth));
        }

        public virtual List<IDrawObject>? GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(currentLeadPoint);
            List<IDrawObject> list_ = currentLeadPoint.DrawObjects.CloneWithSameId();
            if (list_ != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
            {
                if (HasSideAndBevelTransition(OriginalDrawObject as CloseShapeTool))
                {
                    List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(currentLeadPoint.DrawObjects, currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection, isOuterShape: true, bool3: false);
                    return list;
                }
                ShapeHelper.ReverseShapes(ref list_);
            }
            return list_;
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
                    UnitPoint[] array2 = [curveParameter.StartPoint, curveParameter.CenterPoint, curveParameter.EndPoint];
                    UnitPoint[] array3 = new UnitPoint[array2.Length];
                    for (int j = 0; j < array2.Length; j++)
                    {
                        UnitPoint unitPoint2 = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(array2[j].X, axisForFlip) : new UnitPoint(axisForFlip, array2[j].Y);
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
                        UnitPoint unitPoint3 = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points2[k].X, axisForFlip) : new UnitPoint(axisForFlip, points2[k].Y);
                        ref UnitPoint reference3 = ref array4[k];
                        reference3 = PointHelper.GetRotatedPoint(points2[k], unitPoint3, 180.0);
                    }
                    item.ShapeParam.Points = array4;
                }
            }
        }

        internal static double NormalizeAngle(double double_0)
        {
            for (double_0 %= 180.0; double_0 < 0.0; double_0 += 360.0)
            {
            }
            return double_0;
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
            IDrawObject drawObject2 = DrawObjects.Last();
            if (drawObject2 == null)
            {
                return;
            }
            if (Type == BevelCuttingType.Side)
            {
                bool flag = IsSideAndBevelTransitionApplicable(drawObject);
                bool isSideAndBevelTransitionApplicable = IsSideAndBevelTransitionApplicable(drawObject2);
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
            leadOutObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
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
                double num2 = 0.0;
                if (leadOutObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    num2 = ((ArcTool)leadOutObject).ArcParam.SweepAngle;
                }
                else if (leadOutObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    num2 = ((CurveTool)leadOutObject).CurveParam.SweepAngle;
                }
                leadOutObject.ShapeParam.Bevel.CAxisEndAngle = cAxisEndAngle + num2;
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
            IDrawObject drawObject2 = drawObjects.Last();
            if (drawObject2 == null)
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
            IDrawObject drawObject2 = drawObjects.First().Clone();
            if (drawObject2 == null)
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

        public static void GetValidPrevAndNextObjectsIndex(IReadOnlyList<IDrawObject> drawObjects, int int0, bool isOuterShape, out int previous, out int next, out IDrawObject? firstDrawObject, out IDrawObject? secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (int0 < 0 || int0 >= drawObjects.Count)
            {
                previous = -1;
                next = -1;
                firstDrawObject = null;
                secondDrawObject = null;
                return;
            }
            previous = int0 - 1;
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
                    firstDrawObject = drawObjects.Take(int0).LastOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    if (firstDrawObject == null && isOuterShape)
                    {
                        firstDrawObject = drawObjects.LastOrDefault(drawObject => !drawObject.ShapeParam.IsGeneratedOrReplacementObject());
                    }
                }
            }
            next = int0 + 1;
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

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject drawObject, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return !LeadHelper.HasMicroJoint(drawObject) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop
                && drawObject.ShapeParam.Bevel is { IsTemp: false, SideHeight: 0.0 } bevel
                && (bool0 ? bevel.TopHeight != 0.0 && bevel.BottomHeight == 0.0
                    : bevel.TopHeight == 0.0 && bevel.BottomHeight != 0.0);
        }

        public static void IsAnyNonTransitBevelFound(CloseShapeTool? closeShape, out bool bool0, out bool bool1)
        {
            bool1 = false;
            bool0 = false;
            if (closeShape == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                _ = IsAnyNonTransitBevelFound(drawingObject, ref bool0, ref bool1);
            }
        }

        public static bool IsAnyNonTransitBevelFound(IDrawObject drawObject, ref bool bool0, ref bool bool1)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (!LeadHelper.HasMicroJoint(drawObject) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop
                && drawObject.ShapeParam.Bevel is { IsTemp: false, SideHeight: 0.0 } bevel)
            {
                if (bevel.TopHeight == 0.0)
                {
                    if (bevel.BottomHeight != 0.0)
                    {
                        bool1 = true;
                        return true;
                    }
                    return false;
                }
                bool0 = true;
                if (bevel.BottomHeight != 0.0)
                {
                    bool1 = true;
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

        protected List<IDrawObject> MergeBevelToSideWhileSideIsZero(List<IDrawObject> list0, CloseShapeTool closeShape)
        {
            try
            {
                if (!HasSideAndBevelTransition(list0))
                {
                    return list0;
                }
                List<IDrawObject> list = [];
                List<IDrawObject> list2 = [];
                List<int> list3 = [];
                List<TransitLoopDetail> transitLoopDetails = [];
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(list0);
                ArgumentNullException.ThrowIfNull(closeShape);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape.TopBevelCloseShape);
                List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShape.BottomBevelCloseShape);
                bool isOuterShape = closeShape.IsOuterShape;
                ArgumentNullException.ThrowIfNull(list0);
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject idrawObject_0 = list0[i];
                    if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                    {
                        if (idrawObject_0.ShapeParam.Bevel is { TopHeight: > 0.0, BottomHeight: 0.0 } && closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                        {
                            IDrawObject? drawObject = topBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == idrawObject_0.FamilyId);
                            if (drawObject == null)
                            {
                                continue;
                            }
                            drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                            int int_ = -1;
                            int int_2 = -1;
                            GetValidPrevAndNextObjectsIndex(list0, i, isOuterShape, out int_, out int_2, out IDrawObject? idrawObject_1, out IDrawObject? idrawObject_2);
                            if (idrawObject_1 == null && idrawObject_2 == null)
                            {
                                list.Add(idrawObject_0);
                                continue;
                            }
                            if (idrawObject_1 != null && (list0[int_].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[int_].ShapeParam.IsGeneratedOrReplacementObject()) && int_ > -1 && !list3.Contains(int_))
                            {
                                list3.Add(int_);
                                int previousIndex = ShapeHelper.GetPreviousIndex(int_, list0.Count);
                                while (list0[previousIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[previousIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(previousIndex))
                                    {
                                        list3.Add(previousIndex);
                                    }
                                    previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, list0.Count);
                                }
                            }
                            if (idrawObject_2 != null && (list0[int_2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[int_2].ShapeParam.IsGeneratedOrReplacementObject()) && int_2 > -1 && int_2 < list0.Count && !list3.Contains(int_2))
                            {
                                list3.Add(int_2);
                                int nextIndex = ShapeHelper.GetNextIndex(int_2, list0.Count);
                                while (list0[nextIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[nextIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(nextIndex))
                                    {
                                        list3.Add(nextIndex);
                                    }
                                    nextIndex = ShapeHelper.GetNextIndex(nextIndex, list0.Count);
                                }
                            }
                            if (drawObject is LineTool && idrawObject_0 is LineTool && drawObject.ShapeParam is LineParameter drawLine && idrawObject_0.ShapeParam is LineParameter sourceLine && drawLine.Angle.Round() != sourceLine.Angle.Round())
                            {
                                (drawLine.EndPoint, drawLine.StartPoint) = (drawLine.StartPoint, drawLine.EndPoint);
                            }
                            else if (drawObject is ArcTool drawArc && idrawObject_0 is CurveTool sourceCurveForArc)
                            {
                                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(drawArc);
                                if (curveTool2.CurveParam.Direction != sourceCurveForArc.CurveParam.Direction)
                                {
                                    curveTool2.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = curveTool2;
                            }
                            else if (drawObject is CurveTool targetCurve && idrawObject_0 is CurveTool sourceCurve)
                            {
                                if (targetCurve.CurveParam.Direction != sourceCurve.CurveParam.Direction)
                                {
                                    targetCurve.CurveParam.ChangeParameterOrder();
                                }
                                drawObject = targetCurve;
                            }
                            list.Add(drawObject);
                            list2.Add(drawObject);
                        }
                        else if (idrawObject_0.ShapeParam.Bevel is { TopHeight: 0.0, BottomHeight: > 0.0 } && closeShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
                        {
                            IDrawObject? drawObject2 = bottomBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject8 => drawObject8.FamilyId == idrawObject_0.FamilyId);
                            if (drawObject2 == null)
                            {
                                continue;
                            }
                            drawObject2.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                            int previous = -1;
                            int int_4 = -1;
                            GetValidPrevAndNextObjectsIndex(list0, i, isOuterShape, out previous, out int_4, out IDrawObject? idrawObject_3, out IDrawObject? idrawObject_4);
                            if (idrawObject_3 == null && idrawObject_4 == null)
                            {
                                list.Add(idrawObject_0);
                                continue;
                            }
                            if (idrawObject_3 != null && (list0[previous].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[previous].ShapeParam.IsGeneratedOrReplacementObject()) && previous > -1 && !list3.Contains(previous))
                            {
                                list3.Add(previous);
                                int previousIndex2 = ShapeHelper.GetPreviousIndex(previous, list0.Count);
                                while (list0[previousIndex2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[previousIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(previousIndex2))
                                    {
                                        list3.Add(previousIndex2);
                                    }
                                    previousIndex2 = ShapeHelper.GetPreviousIndex(previousIndex2, list0.Count);
                                }
                            }
                            if (idrawObject_4 != null && (list0[int_4].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[int_4].ShapeParam.IsGeneratedOrReplacementObject()) && int_4 > -1 && int_4 < list0.Count && !list3.Contains(int_4))
                            {
                                list3.Add(int_4);
                                int nextIndex2 = ShapeHelper.GetNextIndex(int_4, list0.Count);
                                while (list0[nextIndex2].OperationMode.Mode == CommonEnums.EOperationMode.Loop || list0[nextIndex2].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!list3.Contains(nextIndex2))
                                    {
                                        list3.Add(nextIndex2);
                                    }
                                    nextIndex2 = ShapeHelper.GetNextIndex(nextIndex2, list0.Count);
                                }
                            }
                            if (drawObject2 is LineTool && idrawObject_0 is LineTool && drawObject2.ShapeParam is LineParameter drawLine2 && idrawObject_0.ShapeParam is LineParameter sourceLine2 && drawLine2.Angle.Round() != sourceLine2.Angle.Round())
                            {
                                (drawLine2.EndPoint, drawLine2.StartPoint) = (drawLine2.StartPoint, drawLine2.EndPoint);
                            }
                            else if (drawObject2 is ArcTool drawArc2 && idrawObject_0 is CurveTool sourceCurve2)
                            {
                                CurveTool curveTool6 = ArcHelper.ConvertArcToCurve(drawArc2);
                                if (curveTool6.CurveParam.Direction != sourceCurve2.CurveParam.Direction)
                                {
                                    curveTool6.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = curveTool6;
                            }
                            else if (drawObject2 is CurveTool targetCurve2 && idrawObject_0 is CurveTool sourceCurve3)
                            {
                                if (targetCurve2.CurveParam.Direction != sourceCurve3.CurveParam.Direction)
                                {
                                    targetCurve2.CurveParam.ChangeParameterOrder();
                                }
                                drawObject2 = targetCurve2;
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
                List<int> list5 = [.. from result in list3.Distinct()
                                   orderby result descending
                                   select result];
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
                        else if (drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            list.RemoveAt(num2);
                        }
                    }
                }
                if (list2.Count == 0)
                {
                    return list0;
                }
                for (int index = 0; index < list.Count; index++)
                {
                    IDrawObject drawObject4 = list[index];
                    if (drawObject4.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                    {
                        continue;
                    }
                    int int_6 = index - 1;
                    if (int_6 == -1)
                    {
                        int_6 = list.Count - 1;
                    }
                    int int_7 = index + 1;
                    if (int_7 == list.Count)
                    {
                        int_7 = 0;
                    }
                    bool flag = true;
                    List<IDrawObject> list_2 = [.. list];
                    IDrawObject? drawObject5 = list0.FirstOrDefault(drawObject8 => drawObject8.FamilyId == list_2[index].FamilyId);
                    drawObject5 ??= list_2[index];
                    if (int_6 > -1)
                    {
                        IDrawObject? firstDrawObject = list0.FirstOrDefault(drawObject8 => drawObject8.FamilyId == list_2[int_6].FamilyId);
                        if (firstDrawObject == null)
                        {
                            firstDrawObject = list_2[int_6];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint_ = DecideMeetingPoints(firstDrawObject, drawObject5);
                        if (flag = PerformTransition(ref list_2, list_2[int_6], list_2[index], meetingPoint_))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, list_2, firstDrawObject, drawObject5, list_2[int_6], list_2[index]);
                        }
                        if (!flag)
                        {
                            LineTool? lineTool = TransitWithSingleLine(list_2[int_6], list_2[index], meetingPoint_);
                            if (lineTool != null)
                            {
                                if (lineTool.LineParam.Length.RoundToThreePrecision() > 0.0)
                                {
                                    SetMicroJointOperationMode(list_2[int_6], list_2[index], lineTool);
                                    MarkCutEdgeAround(list_2[int_6], list_2[index], lineTool);
                                    list_2.Insert(index, lineTool);
                                    index++;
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
                        drawObject5 = list0.FirstOrDefault(drawObject8 => drawObject8.FamilyId == list_2[index].FamilyId);
                        drawObject5 ??= list_2[index];
                        IDrawObject? secondDrawObject = list0.FirstOrDefault(drawObject8 => drawObject8.FamilyId == list_2[int_7].FamilyId);
                        if (secondDrawObject == null)
                        {
                            secondDrawObject = list_2[int_7];
                            drawObject5 = drawObject4;
                        }
                        MeetingPoint meetingPoint = DecideMeetingPoints(drawObject5, secondDrawObject);
                        if (flag = PerformTransition(ref list_2, list_2[index], list_2[int_7], meetingPoint))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, list_2, drawObject5, secondDrawObject, list_2[index], list_2[int_7]);
                        }
                        if (!flag)
                        {
                            LineTool? line = TransitWithSingleLine(list_2[index], list_2[int_7], meetingPoint);
                            if (line != null && line.LineParam.Length.RoundToThreePrecision() > 0.0)
                            {
                                SetMicroJointOperationMode(list_2[index], list_2[int_7], line);
                                MarkCutEdgeAround(list_2[index], list_2[int_7], line);
                                list_2.Insert(int_7, line);
                                index++;
                                if (int_7 > 0)
                                {
                                    int_7++;
                                }
                            }
                        }
                    }
                    list = list_2;
                }
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, bool0: true);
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
                    foreach (LoopDetails item2 in loopDetails2)
                    {
                        LeadHelper.AddLoop(item2, list);
                    }
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, bool0: true);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("MergeBevelToSideWhileSideIsZero_New", exception_);
                return list0;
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

        public static bool PerformTransition(ref List<IDrawObject> drawObjects, IDrawObject idrawObject0, IDrawObject idrawObject1, MeetingPoint meetingPoint0)
        {
            IDrawObject idrawObject_2;
            ArgumentNullException.ThrowIfNull(idrawObject0);
            if (idrawObject0.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)idrawObject0);
                idrawObject_2 = curveTool;
            }
            else
            {
                idrawObject_2 = idrawObject0.Clone();
            }
            IDrawObject idrawObject_3;
            ArgumentNullException.ThrowIfNull(idrawObject1);
            if (idrawObject1.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve((ArcTool)idrawObject1);
                idrawObject_3 = curveTool2;
            }
            else
            {
                idrawObject_3 = idrawObject1.Clone();
            }
            idrawObject_2.Id = idrawObject0.Id;
            idrawObject_3.Id = idrawObject1.Id;
            if (idrawObject_2.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel || idrawObject_3.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
            {
            }
            try
            {
                UnitPoint unitPoint_ = UnitPoint.Empty;
                if (idrawObject_2 is LineTool lineTool3 && idrawObject_3 is LineTool lineTool)
                {
                    LineParameter lineParam = lineTool3.LineParam;
                    LineParameter lineParam2 = lineTool.LineParam;
                    unitPoint_ = LineHelper.LinesIntersectPoint(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, bool0: true, bool1: true);
                    if (unitPoint_.IsNaN)
                    {
                        if (LineHelper.LineAngle(lineParam.StartPoint, lineParam2.StartPoint).Round() == lineParam.Angle.Round())
                        {
                            unitPoint_ = lineParam2.StartPoint;
                        }
                        else
                        {
                            unitPoint_ = GetSharedEndpoint(meetingPoint0, idrawObject_2, idrawObject_3);
                            if (unitPoint_.IsEmpty)
                            {
                                return false;
                            }
                        }
                    }
                    if (!IsPointNearMeetingEnds(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is LineTool lineTool4 && idrawObject_3 is CurveTool curveTool3)
                {
                    LineParameter lineParam3 = lineTool4.LineParam;
                    CurveParameter curveParam = curveTool3.CurveParam;
                    double double_ = 0.0;
                    double double_2 = 0.0;
                    double double_3 = 0.0;
                    double double_4 = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam3.StartPoint.XWhole, lineParam3.StartPoint.YWhole, lineParam3.EndPoint.XWhole, lineParam3.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
                    {
                        unitPoint_ = GetSharedEndpoint(meetingPoint0, idrawObject_2, idrawObject_3);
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
                        if (IsPointOnShape(idrawObject_2, unitPoint2) && IsPointOnShape(idrawObject_3, unitPoint2))
                        {
                            unitPoint_ = unitPoint2;
                        }
                        else if (num > num2 && (!IsPointOnShape(idrawObject_2, unitPoint) || !IsPointOnShape(idrawObject_3, unitPoint)))
                        {
                            unitPoint_ = unitPoint2;
                        }
                    }
                    if (!IsPointNearMeetingEnds(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is CurveTool curveTool5 && idrawObject_3 is LineTool lineTool2)
                {
                    CurveParameter curveParam2 = curveTool5.CurveParam;
                    LineParameter lineParam4 = lineTool2.LineParam;
                    double double_5 = 0.0;
                    double double_6 = 0.0;
                    double double_7 = 0.0;
                    double double_8 = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam2.CenterPoint.XWhole, curveParam2.CenterPoint.YWhole, curveParam2.Radius, lineParam4.StartPoint.XWhole, lineParam4.StartPoint.YWhole, lineParam4.EndPoint.XWhole, lineParam4.EndPoint.YWhole, ref double_5, ref double_6, ref double_7, ref double_8) == 0)
                    {
                        unitPoint_ = GetSharedEndpoint(meetingPoint0, idrawObject_2, idrawObject_3);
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
                        if (IsPointOnShape(idrawObject_2, unitPoint4) && IsPointOnShape(idrawObject_3, unitPoint4))
                        {
                            unitPoint_ = unitPoint4;
                        }
                        else if (num3 > num4 && (!IsPointOnShape(idrawObject_2, unitPoint3) || !IsPointOnShape(idrawObject_3, unitPoint3)))
                        {
                            unitPoint_ = unitPoint4;
                        }
                    }
                    if (!IsPointNearMeetingEnds(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint0))
                    {
                        return false;
                    }
                }
                else if (idrawObject_2 is CurveTool curveTool6 && idrawObject_3 is CurveTool curveTool4)
                {
                    CurveParameter curveParam3 = curveTool6.CurveParam;
                    CurveParameter curveParam4 = curveTool4.CurveParam;
                    double double_9 = 0.0;
                    double double_10 = 0.0;
                    double double_11 = 0.0;
                    double double_12 = 0.0;
                    if (CircleHelper.CircleCirlceIntersection(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, curveParam4.CenterPoint.XWhole, curveParam4.CenterPoint.YWhole, curveParam4.Radius, ref double_9, ref double_10, ref double_11, ref double_12) == 0)
                    {
                        unitPoint_ = GetSharedEndpoint(meetingPoint0, idrawObject_2, idrawObject_3);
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
                        if (IsPointOnShape(idrawObject_2, unitPoint6) && IsPointOnShape(idrawObject_3, unitPoint6))
                        {
                            unitPoint_ = unitPoint6;
                        }
                        else if (num5 > num6 && (!IsPointOnShape(idrawObject_2, unitPoint5) || !IsPointOnShape(idrawObject_3, unitPoint5)))
                        {
                            unitPoint_ = unitPoint6;
                        }
                    }
                    if (!IsPointNearMeetingEnds(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint0))
                    {
                        return false;
                    }
                }
                if (unitPoint_.IsEmpty)
                {
                    return false;
                }
                MoveMeetingEndpoints(idrawObject_2, idrawObject_3, unitPoint_, meetingPoint0);
                ArgumentNullException.ThrowIfNull(drawObjects);
                int index = drawObjects.FindIndex(drawObject => drawObject.Id == idrawObject_2.Id);
                if (index > -1)
                {
                    drawObjects[index] = idrawObject_2;
                }
                index = drawObjects.FindIndex(drawObject => drawObject.Id == idrawObject_3.Id);
                if (index > -1)
                {
                    drawObjects[index] = idrawObject_3;
                }
                return true;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception_);
            }
            return false;
        }

        private static UnitPoint GetSharedEndpoint(MeetingPoint meetingPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            switch (meetingPoint)
            {
                case MeetingPoint.StartStart:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, bool0: true, bool1: true))
                    {
                        return ShapeHelper.GetStartPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.StartEnd:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, bool0: true, bool1: false))
                    {
                        return ShapeHelper.GetStartPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndStart:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, bool0: false, bool1: true))
                    {
                        return ShapeHelper.GetEndPoint(firstDrawObject);
                    }
                    return UnitPoint.Empty;
                case MeetingPoint.EndEnd:
                    if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, bool0: false, bool1: false))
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
                else if (firstDrawObject is CurveTool && secondDrawObject is LineTool && firstDrawObject.ShapeParam is CurveParameter curveParameter2 && secondDrawObject.ShapeParam is LineParameter lineParameter2)
                {
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            curveParameter2.StartPoint = unitPoint;
                            lineParameter2.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            curveParameter2.StartPoint = unitPoint;
                            lineParameter2.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            curveParameter2.EndPoint = unitPoint;
                            lineParameter2.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            curveParameter2.EndPoint = unitPoint;
                            lineParameter2.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
                else if (firstDrawObject is CurveTool && secondDrawObject is CurveTool && firstDrawObject.ShapeParam is CurveParameter curveParameter3 && secondDrawObject.ShapeParam is CurveParameter curveParameter4)
                {
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            curveParameter3.StartPoint = unitPoint;
                            curveParameter4.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            curveParameter3.StartPoint = unitPoint;
                            curveParameter4.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            curveParameter3.EndPoint = unitPoint;
                            curveParameter4.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            curveParameter3.EndPoint = unitPoint;
                            curveParameter4.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.DoesNotMeet:
                        default:
                            break;
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
            }
        }

        public static LineTool? TransitWithSingleLine(IDrawObject idrawObject0, IDrawObject idrawObject1, MeetingPoint meetingPoint0)
        {
            IDrawObject drawObject;
            ArgumentNullException.ThrowIfNull(idrawObject0);
            if (idrawObject0.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)idrawObject0);
                drawObject = curveTool;
            }
            else
            {
                drawObject = idrawObject0.Clone();
            }
            IDrawObject drawObject2;
            ArgumentNullException.ThrowIfNull(idrawObject1);
            if (idrawObject1.ObjectType == CommonEnums.EShape.Arc)
            {
                CurveTool curveTool2 = ArcHelper.ConvertArcToCurve((ArcTool)idrawObject1);
                drawObject2 = curveTool2;
            }
            else
            {
                drawObject2 = idrawObject1.Clone();
            }
            drawObject.Id = idrawObject0.Id;
            drawObject2.Id = idrawObject1.Id;
            LineTool? lineTool = null;
            try
            {
                UnitPoint unitPoint_ = UnitPoint.Empty;
                UnitPoint unitPoint = UnitPoint.Empty;
                if (drawObject is LineTool lineTool4 && drawObject2 is LineTool lineTool2)
                {
                    LineParameter lineParam = lineTool4.LineParam;
                    LineParameter lineParam2 = lineTool2.LineParam;
                    unitPoint_ = lineParam.EndPoint;
                    unitPoint = lineParam2.StartPoint;
                    SelectMeetingEndpoints(lineParam.StartPoint, lineParam.EndPoint, lineParam2.StartPoint, lineParam2.EndPoint, ref unitPoint_, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is LineTool lineTool5 && drawObject2 is CurveTool curveTool3)
                {
                    LineParameter lineParam3 = lineTool5.LineParam;
                    CurveParameter curveParam = curveTool3.CurveParam;
                    unitPoint_ = lineParam3.EndPoint;
                    unitPoint = curveParam.StartPoint;
                    SelectMeetingEndpoints(lineParam3.StartPoint, lineParam3.EndPoint, curveParam.StartPoint, curveParam.EndPoint, ref unitPoint_, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is CurveTool curveTool5 && drawObject2 is LineTool lineTool3)
                {
                    CurveParameter curveParam2 = curveTool5.CurveParam;
                    LineParameter lineParam4 = lineTool3.LineParam;
                    unitPoint_ = curveParam2.EndPoint;
                    unitPoint = lineParam4.StartPoint;
                    SelectMeetingEndpoints(curveParam2.StartPoint, curveParam2.EndPoint, lineParam4.StartPoint, lineParam4.EndPoint, ref unitPoint_, ref unitPoint, meetingPoint0);
                }
                else if (drawObject is CurveTool curveTool6 && drawObject2 is CurveTool curveTool4)
                {
                    CurveParameter curveParam3 = curveTool6.CurveParam;
                    CurveParameter curveParam4 = curveTool4.CurveParam;
                    unitPoint_ = curveParam3.EndPoint;
                    unitPoint = curveParam4.StartPoint;
                    SelectMeetingEndpoints(curveParam3.StartPoint, curveParam3.EndPoint, curveParam4.StartPoint, curveParam4.EndPoint, ref unitPoint_, ref unitPoint, meetingPoint0);
                }
                if (!unitPoint_.IsEmpty && !unitPoint.IsEmpty)
                {
                    LineParameter lineParameter_ = new(unitPoint_, unitPoint);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Create Transition Close Shape Exception", exception_);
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
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            switch (meetingPoint)
            {
                case MeetingPoint.StartStart:
                    unitPoint_1 = ShapeHelper.GetStartPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                    break;
                case MeetingPoint.StartEnd:
                    unitPoint_1 = ShapeHelper.GetStartPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                    break;
                case MeetingPoint.EndStart:
                    unitPoint_1 = ShapeHelper.GetEndPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                    break;
                case MeetingPoint.EndEnd:
                    unitPoint_1 = ShapeHelper.GetEndPoint(firstDrawObject);
                    secondUnitPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                    break;
                case MeetingPoint.DoesNotMeet:
                default:
                    break;
            }
            UnitPoint unitPoint_3 = LineHelper.LineMidpointWhole(unitPoint_1, secondUnitPoint);
            double num = PointHelper.Distance(unitPoint_1, secondUnitPoint);
            double distance = PointHelper.Distance(unitPoint_3, unitPoint);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Update Points To Traversion Objects", exception_);
            }
            return result;
        }

        public static void PreparePossibleTransitLoopsData(List<List<IDrawObject>> loops, IList<TransitLoopDetail> transitLoopDetails, IList<IDrawObject> list2, IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject currentObject, IDrawObject nextObject)
        {
            if (loops == null || list2 == null || firstDrawObject == null || secondDrawObject == null || currentObject == null || nextObject == null || currentObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop || nextObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop || !ShapeHelper.IsObjectsConnected(currentObject, nextObject))
            {
                return;
            }
            int num = list2.IndexOf(currentObject);
            if (num == -1)
            {
                return;
            }
            IDrawObject drawObject = ShapeHelper.CloneDrawingObjectWithSameId(firstDrawObject);
            if (drawObject is ArcTool drawArc)
            {
                drawObject = ArcHelper.ConvertArcToCurve(drawArc, bool0: true);
            }
            IDrawObject drawObject2 = ShapeHelper.CloneDrawingObjectWithSameId(secondDrawObject);
            if (drawObject2 is ArcTool drawArc2)
            {
                drawObject2 = ArcHelper.ConvertArcToCurve(drawArc2, bool0: true);
            }
            List<List<IDrawObject>>? connectedLoops = LoopHelper.GetConnectedLoops(loops, drawObject);
            if (connectedLoops == null || connectedLoops.Count == 0)
            {
                return;
            }
            List<IDrawObject>? list = null;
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
            IDrawObject? middleLoopObject = LoopHelper.GetMiddleLoopObject(list);
            if (middleLoopObject == null)
            {
                return;
            }
            LoopSetting loopSetting = LoopSetting.DefaultSetting();
            if (middleLoopObject.ObjectType == CommonEnums.EShape.Line)
            {
                IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(middleLoopObject, list, bool_0: false);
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
                IDrawObject idrawObject_0 = transitLoopDetail.CurrentObject;
                IDrawObject idrawObject_1 = transitLoopDetail.NextObject;
                LoopSetting loopSetting = transitLoopDetail.LoopSetting;
                IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject_0.FamilyId);
                IDrawObject? secondDrawObject = drawObjects.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject_1.FamilyId);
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
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, bool0: true);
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
