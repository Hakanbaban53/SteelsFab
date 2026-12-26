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

        protected LeadPoint(LeadSettings leadSettings, bool isInner)
        {
            LiloPointOnShape = UnitPoint.Empty;
            LeadInPoint = UnitPoint.Empty;
            LeadOutPoint = UnitPoint.Empty;
            CamShape = null;
            OriginalDrawObject = null;
            ArgumentNullException.ThrowIfNull(leadSettings);
            CuttingDirection = leadSettings.DefaultDirectionEnum;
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
                LeadInAngle = NormalizeAngle(leadSettings.InnerLeadInAngle);
                LeadOutAngle = NormalizeAngle(leadSettings.InnerLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings.InnerLeadInArcRadius) ? leadSettings.InnerLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings.InnerLeadOutArcRadius) ? leadSettings.InnerLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings.InnerLeadInLength;
                LeadOutLength = leadSettings.InnerLeadOutLength;
                IsLeadInAsArcSelected = leadSettings.IsInnerLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings.IsInnerLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings.InnerLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings.InnerLeadOutArcLength;
                }
            }
            else
            {
                LeadInAngle = NormalizeAngle(leadSettings.OuterLeadInAngle);
                LeadOutAngle = NormalizeAngle(leadSettings.OuterLeadOutAngle);
                LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings.OuterLeadInArcRadius) ? leadSettings.OuterLeadInArcRadius : 0.0001;
                LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadSettings.OuterLeadOutArcRadius) ? leadSettings.OuterLeadOutArcRadius : 0.0001;
                LeadInLength = leadSettings.OuterLeadInLength;
                LeadOutLength = leadSettings.OuterLeadOutLength;
                IsLeadInAsArcSelected = leadSettings.IsOuterLeadInAsArcSelected;
                IsLeadOutAsArcSelected = leadSettings.IsOuterLeadOutAsArcSelected;
                if (IsLeadInAsArcSelected)
                {
                    LeadInLength = leadSettings.OuterLeadInArcLength;
                }
                if (IsLeadOutAsArcSelected)
                {
                    LeadOutLength = leadSettings.OuterLeadOutArcLength;
                }
            }
            if (Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        protected LeadPoint(LeadPoint leadPoint)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            Type = leadPoint.Type;
            LiloPointOnShape = leadPoint.LiloPointOnShape;
            LeadInPoint = leadPoint.LeadInPoint;
            LeadOutPoint = leadPoint.LeadOutPoint;
            CamShape = leadPoint.CamShape;
            if (leadPoint.DrawObjects != null)
            {
                DrawObjects = [.. leadPoint.DrawObjects.Select(drawObject => drawObject.Clone())];
            }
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
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint.LeadInRadius) ? leadPoint.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint.LeadOutRadius) ? leadPoint.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint.LeadInLength;
            LeadOutLength = leadPoint.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            IsModified = leadPoint.IsModified;
            IsOuterLead = leadPoint.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint.PiercingHoleRadius;
            if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
            {
                double leadInLength = 0.0;
                LeadOutLength = 0.0;
                LeadInLength = leadInLength;
            }
        }

        protected LeadPoint(LeadPoint leadPoint, bool _)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            Type = leadPoint.Type;
            LiloPointOnShape = leadPoint.LiloPointOnShape;
            LeadInPoint = leadPoint.LeadInPoint;
            LeadOutPoint = leadPoint.LeadOutPoint;
            CamShape = leadPoint.CamShape;
            if (leadPoint.DrawObjects != null)
            {
                DrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            }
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
                _LeadInObject = leadPoint._LeadInObject.CloneDrawingObjectWithSameId();
            }
            if (leadPoint._LeadOutObject != null)
            {
                _LeadOutObject = leadPoint._LeadOutObject.CloneDrawingObjectWithSameId();
            }
            LiPointOnShape = leadPoint.LiPointOnShape;
            LoPointOnShape = leadPoint.LoPointOnShape;
            IsLiloPointOnShapeDifferent = leadPoint.IsLiloPointOnShapeDifferent;
            LeadInAngle = leadPoint.LeadInAngle;
            LeadOutAngle = leadPoint.LeadOutAngle;
            LeadInRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint.LeadInRadius) ? leadPoint.LeadInRadius : 0.0001;
            LeadOutRadius = LeadValidationHelper.HasLeadInOutLength(leadPoint.LeadOutRadius) ? leadPoint.LeadOutRadius : 0.0001;
            LeadInLength = leadPoint.LeadInLength;
            LeadOutLength = leadPoint.LeadOutLength;
            IsLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            IsLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            IsModified = leadPoint.IsModified;
            IsOuterLead = leadPoint.IsOuterLead;
            PiercingHoleCenterPoint = leadPoint.PiercingHoleCenterPoint;
            PiercingHoleRadius = leadPoint.PiercingHoleRadius;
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
                        CircleParameter otherCirclePara = new(microJointLeadPoint.PiercingHoleCenterPoint, microJointLeadPoint.PiercingHoleRadius);
                        yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(otherCirclePara), microJointLeadPoint.IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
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
                    CircleParameter secondCirclePara = new(autoOrderedCommonCutLeadPoint.PiercingHoleCenterPoint, autoOrderedCommonCutLeadPoint.PiercingHoleRadius);
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(CircleTool.GetCircle(secondCirclePara), autoOrderedCommonCutLeadPoint.IsZeroLeadIn() ? CommonEnums.EDrawingColorType.ZeroPiercingHoleColor : CommonEnums.EDrawingColorType.PiercingHoleColor);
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

        public virtual bool IsMatching(IDrawObject? drawObject)
        {
            return OriginalDrawObject == drawObject;
        }

        public virtual bool IsMatching(IDrawObject drawObject, UnitPoint point)
        {
            bool flag = OriginalDrawObject == drawObject;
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

        protected static UnitPoint GetMirroredPoint(UnitPoint unitPoint, double axisForFlip, CommonEnums.EFlipType flipType)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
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
                        ref UnitPoint otherReference = ref otherUnitPoints[unitPoints.Length - j - 1];
                        otherReference = PointHelper.GetRotatedPoint(unitPoints[j], secondUnitPoint, 180.0);
                    }
                    curveParameter.StartPoint = otherUnitPoints[0];
                    curveParameter.CenterPoint = otherUnitPoints[1];
                    curveParameter.EndPoint = otherUnitPoints[2];
                }
                else
                {
                    UnitPoint[] secondPoints = item.ShapeParam.Points;
                    UnitPoint[] otherPoints = new UnitPoint[secondPoints.Length];
                    for (int k = 0; k < secondPoints.Length; k++)
                    {
                        UnitPoint otherSecondUnitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(secondPoints[k].X, axisForFlip) : new UnitPoint(axisForFlip, secondPoints[k].Y);
                        ref UnitPoint secondReference = ref otherPoints[k];
                        secondReference = PointHelper.GetRotatedPoint(secondPoints[k], otherSecondUnitPoint, 180.0);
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

        public static bool IsSideAndBevelTransitionApplicable(IDrawObject drawObject, BevelCuttingType bevelCuttingType)
        {
            switch (bevelCuttingType)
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

        public static BevelCuttingType GetTransitType(IBevel? bevel)
        {
            return bevel switch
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
                List<LoopDetails> secondLoopDetails = LeadHelper.GetLoopDetails(closeShape.BottomBevelCloseShape);
                bool isOuterShape = closeShape.IsOuterShape;
                ArgumentNullException.ThrowIfNull(drawObjects);
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject otherDrawObject = drawObjects[i];
                    if (IsSideAndBevelTransitionApplicable(otherDrawObject))
                    {
                        if (otherDrawObject.ShapeParam.Bevel is { TopHeight: > 0.0, BottomHeight: 0.0 } && closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                        {
                            IDrawObject? drawObject = topBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == otherDrawObject.FamilyId);
                            if (drawObject == null)
                            {
                                continue;
                            }
                            drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                            int otherPrevious = -1;
                            int next = -1;
                            GetValidPrevAndNextObjectsIndex(drawObjects, i, isOuterShape, out otherPrevious, out next, out IDrawObject? thirdDrawObject, out IDrawObject? fourthDrawObject);
                            if (thirdDrawObject == null && fourthDrawObject == null)
                            {
                                list.Add(otherDrawObject);
                                continue;
                            }
                            if (thirdDrawObject != null && (drawObjects[otherPrevious].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[otherPrevious].ShapeParam.IsGeneratedOrReplacementObject()) && otherPrevious > -1 && !zeroSideIndexes.Contains(otherPrevious))
                            {
                                zeroSideIndexes.Add(otherPrevious);
                                int previousIndex = ShapeHelper.GetPreviousIndex(otherPrevious, drawObjects.Count);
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
                            IDrawObject? sixthDrawObject = bottomBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == otherDrawObject.FamilyId);
                            if (sixthDrawObject == null)
                            {
                                continue;
                            }
                            sixthDrawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                            int previous = -1;
                            int otherNext = -1;
                            GetValidPrevAndNextObjectsIndex(drawObjects, i, isOuterShape, out previous, out otherNext, out IDrawObject? seventhDrawObject, out IDrawObject? eighthDrawObject);
                            if (seventhDrawObject == null && eighthDrawObject == null)
                            {
                                list.Add(otherDrawObject);
                                continue;
                            }
                            if (seventhDrawObject != null && (drawObjects[previous].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[previous].ShapeParam.IsGeneratedOrReplacementObject()) && previous > -1 && !zeroSideIndexes.Contains(previous))
                            {
                                zeroSideIndexes.Add(previous);
                                int otherPreviousIndex = ShapeHelper.GetPreviousIndex(previous, drawObjects.Count);
                                while (drawObjects[otherPreviousIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[otherPreviousIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(otherPreviousIndex))
                                    {
                                        zeroSideIndexes.Add(otherPreviousIndex);
                                    }
                                    otherPreviousIndex = ShapeHelper.GetPreviousIndex(otherPreviousIndex, drawObjects.Count);
                                }
                            }
                            if (eighthDrawObject != null && (drawObjects[otherNext].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[otherNext].ShapeParam.IsGeneratedOrReplacementObject()) && otherNext > -1 && otherNext < drawObjects.Count && !zeroSideIndexes.Contains(otherNext))
                            {
                                zeroSideIndexes.Add(otherNext);
                                int otherNextIndex = ShapeHelper.GetNextIndex(otherNext, drawObjects.Count);
                                while (drawObjects[otherNextIndex].OperationMode.Mode == CommonEnums.EOperationMode.Loop || drawObjects[otherNextIndex].ShapeParam.IsGeneratedOrReplacementObject())
                                {
                                    if (!zeroSideIndexes.Contains(otherNextIndex))
                                    {
                                        zeroSideIndexes.Add(otherNextIndex);
                                    }
                                    otherNextIndex = ShapeHelper.GetNextIndex(otherNextIndex, drawObjects.Count);
                                }
                            }
                            if (sixthDrawObject is LineTool && otherDrawObject is LineTool && sixthDrawObject.ShapeParam is LineParameter otherDrawLine && otherDrawObject.ShapeParam is LineParameter otherSourceLine && otherDrawLine.Angle.Round() != otherSourceLine.Angle.Round())
                            {
                                (otherDrawLine.EndPoint, otherDrawLine.StartPoint) = (otherDrawLine.StartPoint, otherDrawLine.EndPoint);
                            }
                            else if (sixthDrawObject is ArcTool otherDrawArc && otherDrawObject is CurveTool otherSourceCurve)
                            {
                                CurveTool otherCurve = ArcHelper.ConvertArcToCurve(otherDrawArc);
                                if (otherCurve.CurveParam.Direction != otherSourceCurve.CurveParam.Direction)
                                {
                                    otherCurve.CurveParam.ChangeParameterOrder();
                                }
                                sixthDrawObject = otherCurve;
                            }
                            else if (sixthDrawObject is CurveTool otherTargetCurve && otherDrawObject is CurveTool secondSourceCurve)
                            {
                                if (otherTargetCurve.CurveParam.Direction != secondSourceCurve.CurveParam.Direction)
                                {
                                    otherTargetCurve.CurveParam.ChangeParameterOrder();
                                }
                                sixthDrawObject = otherTargetCurve;
                            }
                            list.Add(sixthDrawObject);
                            otherDrawObjects.Add(sixthDrawObject);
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
                        IDrawObject ninthDrawObject = list[objectIndex];
                        if (!ninthDrawObject.ShapeParam.HasBevel() && ninthDrawObject.ShapeParam.IsGeneratedOrReplacementObject())
                        {
                            list.RemoveAt(objectIndex);
                        }
                        else if (ninthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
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
                    IDrawObject tenthDrawObject = list[index];
                    if (tenthDrawObject.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                    {
                        continue;
                    }
                    int otherIndex = index - 1;
                    if (otherIndex == -1)
                    {
                        otherIndex = list.Count - 1;
                    }
                    int secondIndex = index + 1;
                    if (secondIndex == list.Count)
                    {
                        secondIndex = 0;
                    }
                    bool flag = true;
                    List<IDrawObject> thirdDrawObjects = [.. list];
                    IDrawObject? eleventhDrawObject = drawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == thirdDrawObjects[index].FamilyId);
                    eleventhDrawObject ??= thirdDrawObjects[index];
                    if (otherIndex > -1)
                    {
                        IDrawObject? firstDrawObject = drawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == thirdDrawObjects[otherIndex].FamilyId);
                        if (firstDrawObject == null)
                        {
                            firstDrawObject = thirdDrawObjects[otherIndex];
                            eleventhDrawObject = tenthDrawObject;
                        }
                        MeetingPoint otherMeetingPoint = DecideMeetingPoints(firstDrawObject, eleventhDrawObject);
                        if (flag = PerformTransition(ref thirdDrawObjects, thirdDrawObjects[otherIndex], thirdDrawObjects[index], otherMeetingPoint))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, thirdDrawObjects, firstDrawObject, eleventhDrawObject, thirdDrawObjects[otherIndex], thirdDrawObjects[index]);
                        }
                        if (!flag)
                        {
                            LineTool? lineTool = TransitWithSingleLine(thirdDrawObjects[otherIndex], thirdDrawObjects[index], otherMeetingPoint);
                            if (lineTool != null)
                            {
                                if (lineTool.LineParam.Length.RoundToThreePrecision() > 0.0)
                                {
                                    SetMicroJointOperationMode(thirdDrawObjects[otherIndex], thirdDrawObjects[index], lineTool);
                                    MarkCutEdgeAround(thirdDrawObjects[otherIndex], thirdDrawObjects[index], lineTool);
                                    thirdDrawObjects.Insert(index, lineTool);
                                    index++;
                                    if (secondIndex > 0)
                                    {
                                        secondIndex++;
                                    }
                                }
                                flag = true;
                            }
                        }
                    }
                    if (flag && secondIndex < thirdDrawObjects.Count)
                    {
                        eleventhDrawObject = drawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == thirdDrawObjects[index].FamilyId);
                        eleventhDrawObject ??= thirdDrawObjects[index];
                        IDrawObject? secondDrawObject = drawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.FamilyId == thirdDrawObjects[secondIndex].FamilyId);
                        if (secondDrawObject == null)
                        {
                            secondDrawObject = thirdDrawObjects[secondIndex];
                            eleventhDrawObject = tenthDrawObject;
                        }
                        MeetingPoint meetingPoint = DecideMeetingPoints(eleventhDrawObject, secondDrawObject);
                        if (flag = PerformTransition(ref thirdDrawObjects, thirdDrawObjects[index], thirdDrawObjects[secondIndex], meetingPoint))
                        {
                            PreparePossibleTransitLoopsData(loops, transitLoopDetails, thirdDrawObjects, eleventhDrawObject, secondDrawObject, thirdDrawObjects[index], thirdDrawObjects[secondIndex]);
                        }
                        if (!flag)
                        {
                            LineTool? line = TransitWithSingleLine(thirdDrawObjects[index], thirdDrawObjects[secondIndex], meetingPoint);
                            if (line != null && line.LineParam.Length.RoundToThreePrecision() > 0.0)
                            {
                                SetMicroJointOperationMode(thirdDrawObjects[index], thirdDrawObjects[secondIndex], line);
                                MarkCutEdgeAround(thirdDrawObjects[index], thirdDrawObjects[secondIndex], line);
                                thirdDrawObjects.Insert(secondIndex, line);
                                index++;
                                if (secondIndex > 0)
                                {
                                    secondIndex++;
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
                if (!secondLoopDetails.IsNullOrEmpty())
                {
                    foreach (LoopDetails otherLoopDetails in secondLoopDetails)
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

        public static bool PerformTransition(ref List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, MeetingPoint meetingPoint)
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
                    LineParameter otherLineParam = lineTool.LineParam;
                    meetPoint = LineHelper.LinesIntersectPoint(lineParam.StartPoint, lineParam.EndPoint, otherLineParam.StartPoint, otherLineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                    if (meetPoint.IsNaN)
                    {
                        if (LineHelper.LineAngle(lineParam.StartPoint, otherLineParam.StartPoint).Round() == lineParam.Angle.Round())
                        {
                            meetPoint = otherLineParam.StartPoint;
                        }
                        else
                        {
                            meetPoint = GetSharedEndpoint(meetingPoint, otherDrawObject, thirdDrawObject);
                            if (meetPoint.IsEmpty)
                            {
                                return false;
                            }
                        }
                    }
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is LineTool otherLine && thirdDrawObject is CurveTool otherCurve)
                {
                    LineParameter secondLineParam = otherLine.LineParam;
                    CurveParameter curveParam = otherCurve.CurveParam;
                    double firstX = 0.0;
                    double firstY = 0.0;
                    double secondX = 0.0;
                    double secondY = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, secondLineParam.StartPoint.XWhole, secondLineParam.StartPoint.YWhole, secondLineParam.EndPoint.XWhole, secondLineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint unitPoint = new(firstX, firstY);
                        UnitPoint otherUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, secondLineParam.EndPoint);
                        double endDistance = PointHelper.Distance(otherUnitPoint, secondLineParam.EndPoint);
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
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is CurveTool thirdCurve && thirdDrawObject is LineTool thirdLine)
                {
                    CurveParameter otherCurveParam = thirdCurve.CurveParam;
                    LineParameter thirdLineParam = thirdLine.LineParam;
                    double lineCircleX = 0.0;
                    double otherFirstY = 0.0;
                    double otherSecondX = 0.0;
                    double otherSecondY = 0.0;
                    if (CircleHelper.FindLineCircleIntersections(otherCurveParam.CenterPoint.XWhole, otherCurveParam.CenterPoint.YWhole, otherCurveParam.Radius, thirdLineParam.StartPoint.XWhole, thirdLineParam.StartPoint.YWhole, thirdLineParam.EndPoint.XWhole, thirdLineParam.EndPoint.YWhole, ref lineCircleX, ref otherFirstY, ref otherSecondX, ref otherSecondY) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint thirdUnitPoint = new(lineCircleX, otherFirstY);
                        UnitPoint fourthUnitPoint = new(otherSecondX, otherSecondY);
                        double firstStartDistance = PointHelper.Distance(thirdUnitPoint, thirdLineParam.StartPoint);
                        double secondStartDistance = PointHelper.Distance(fourthUnitPoint, thirdLineParam.StartPoint);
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
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint))
                    {
                        return false;
                    }
                }
                else if (otherDrawObject is CurveTool fourthCurve && thirdDrawObject is CurveTool otherCurveTool)
                {
                    CurveParameter secondCurveParam = fourthCurve.CurveParam;
                    CurveParameter thirdCurveParam = otherCurveTool.CurveParam;
                    double firstCircleX = 0.0;
                    double firstCircleY = 0.0;
                    double secondCircleX = 0.0;
                    double secondCircleY = 0.0;
                    if (CircleHelper.CircleCirlceIntersection(secondCurveParam.CenterPoint.XWhole, secondCurveParam.CenterPoint.YWhole, secondCurveParam.Radius, thirdCurveParam.CenterPoint.XWhole, thirdCurveParam.CenterPoint.YWhole, thirdCurveParam.Radius, ref firstCircleX, ref firstCircleY, ref secondCircleX, ref secondCircleY) == 0)
                    {
                        meetPoint = GetSharedEndpoint(meetingPoint, otherDrawObject, thirdDrawObject);
                        if (meetPoint.IsEmpty)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        UnitPoint firstUnitPoint = new(firstCircleX, firstCircleY);
                        UnitPoint secondCirclePoint = new(secondCircleX, secondCircleY);
                        double firstCircleDistance = PointHelper.Distance(firstUnitPoint, thirdCurveParam.StartPoint);
                        double secondCircleDistance = PointHelper.Distance(secondCirclePoint, thirdCurveParam.StartPoint);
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
                    if (!IsPointNearMeetingEnds(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint))
                    {
                        return false;
                    }
                }
                if (meetPoint.IsEmpty)
                {
                    return false;
                }
                MoveMeetingEndpoints(otherDrawObject, thirdDrawObject, meetPoint, meetingPoint);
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
                    LineParameter otherLineParam = lineTool.LineParam;
                    switch (meetingPoint)
                    {
                        case MeetingPoint.StartStart:
                            lineParam.StartPoint = unitPoint;
                            otherLineParam.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.StartEnd:
                            lineParam.StartPoint = unitPoint;
                            otherLineParam.EndPoint = unitPoint;
                            break;
                        case MeetingPoint.EndStart:
                            lineParam.EndPoint = unitPoint;
                            otherLineParam.StartPoint = unitPoint;
                            break;
                        case MeetingPoint.EndEnd:
                            lineParam.EndPoint = unitPoint;
                            otherLineParam.EndPoint = unitPoint;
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

        public static LineTool? TransitWithSingleLine(IDrawObject firstDrawObject, IDrawObject secondDrawObject, MeetingPoint meetingPoint)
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
                    LineParameter otherLineParam = otherLine.LineParam;
                    firstUnitPoint = lineParam.EndPoint;
                    unitPoint = otherLineParam.StartPoint;
                    SelectMeetingEndpoints(lineParam.StartPoint, lineParam.EndPoint, otherLineParam.StartPoint, otherLineParam.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint);
                }
                else if (drawObject is LineTool thirdLine && otherDrawObject is CurveTool otherCurve)
                {
                    LineParameter secondLineParam = thirdLine.LineParam;
                    CurveParameter curveParam = otherCurve.CurveParam;
                    firstUnitPoint = secondLineParam.EndPoint;
                    unitPoint = curveParam.StartPoint;
                    SelectMeetingEndpoints(secondLineParam.StartPoint, secondLineParam.EndPoint, curveParam.StartPoint, curveParam.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint);
                }
                else if (drawObject is CurveTool thirdCurve && otherDrawObject is LineTool fourthLine)
                {
                    CurveParameter otherCurveParam = thirdCurve.CurveParam;
                    LineParameter thirdLineParam = fourthLine.LineParam;
                    firstUnitPoint = otherCurveParam.EndPoint;
                    unitPoint = thirdLineParam.StartPoint;
                    SelectMeetingEndpoints(otherCurveParam.StartPoint, otherCurveParam.EndPoint, thirdLineParam.StartPoint, thirdLineParam.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint);
                }
                else if (drawObject is CurveTool fourthCurve && otherDrawObject is CurveTool otherCurveTool)
                {
                    CurveParameter secondCurveParam = fourthCurve.CurveParam;
                    CurveParameter thirdCurveParam = otherCurveTool.CurveParam;
                    firstUnitPoint = secondCurveParam.EndPoint;
                    unitPoint = thirdCurveParam.StartPoint;
                    SelectMeetingEndpoints(secondCurveParam.StartPoint, secondCurveParam.EndPoint, thirdCurveParam.StartPoint, thirdCurveParam.EndPoint, ref firstUnitPoint, ref unitPoint, meetingPoint);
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
                UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                result = DecideMeetingPoints(startPoint, endPoint, otherStartPoint, otherEndPoint);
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
            if (otherFirstDrawObject is ArcTool otherDrawArc)
            {
                otherFirstDrawObject = ArcHelper.ConvertArcToCurve(otherDrawArc, keepId: true);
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
                    TransitLoopDetail otherTransitLoopDetail = list[j];
                    if (otherTransitLoopDetail != null && transitLoopDetail.CurrentObject.FamilyId == otherTransitLoopDetail.CurrentObject.FamilyId && transitLoopDetail.NextObject.FamilyId == otherTransitLoopDetail.NextObject.FamilyId)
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
                IDrawObject? drawObject = drawObjects.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == otherDrawObject.FamilyId);
                IDrawObject? secondDrawObject = drawObjects.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == thirdDrawObject.FamilyId);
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

        protected void SetManualCuttingDirectionSettings(LeadPointInput leadPointInput)
        {
            ArgumentNullException.ThrowIfNull(leadPointInput);
            SetLeadCuttingDirection(leadPointInput.LeadObjectCuttingDirection);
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
