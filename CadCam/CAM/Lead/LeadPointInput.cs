using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal abstract class LeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1)
    {
        public BevelCutProcessType BevelCutProcess { get; set; }

        public BevelCuttingType BevelType { get; set; }

        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        public bool AllBevelObjectsAreOccupiedForTransit { get; set; }

        public bool IsAllowedToValidate
        {
            get => Validity.IsCheckIntersectionWithOtherShapes; set => Validity.IsCheckIntersectionWithOtherShapes = value;
        }

        public bool? IsValid
        {
            get => Validity.IsValid; set => Validity.IsValid = value;
        }

        public LeadPointValidityInput Validity { get; set; } = leadPointValidityInput1;

        public Func<bool>? WarnIntersectionAction { get; set; } = func1;

        public List<CAMShapeTool>? NestedShapes { get; set; } = camShapeTools;

        public CAMShapeTool? TargetCamShape { get; set; } = camshapeTool1;

        public IDrawObject? TargetShape { get; set; } = idrawObject1;

        public List<CAMShapeTool> NestedShapesOrEmpty => NestedShapes ?? [];

        internal CAMShapeTool RequireTargetCamShape()
        {
            return TargetCamShape ?? throw new InvalidOperationException("The lead input has no target CAM shape.");
        }

        internal IDrawObject RequireTargetShape()
        {
            return TargetShape ?? throw new InvalidOperationException("The lead input has no target drawing object.");
        }

        internal CloseShapeTool RequireTargetCloseShape()
        {
            return TargetShape as CloseShapeTool
                ?? throw new InvalidOperationException("The lead input target is not a closed shape.");
        }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead input has no original side shape.");
        }

        public CommonEnums.TryLeadAt TryLeadAt { get; set; } = CommonEnums.TryLeadAt.PointAt315Angle;

        public bool ForceChangeCuttingDirection { get; set; }

        public CommonEnums.ERotationDirection ManualCuttingDirection { get; set; }

        public LeadObjectCuttingDirection? LeadObjectCuttingDirection { get; set; }
    }
}
