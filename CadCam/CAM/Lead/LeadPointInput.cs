using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal abstract class LeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? list1, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1)
    {
        public BevelCutProcessType BevelCutProcess { get; set; }

        [field: CompilerGenerated]
        public BevelCuttingType BevelType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeTool? OriginalSideCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool AllBevelObjectsAreOccupiedForTransit
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsAllowedToValidate
        {
            get => Validity.IsCheckIntersectionWithOtherShapes; set => Validity.IsCheckIntersectionWithOtherShapes = value;
        }

        public bool? IsValid
        {
            get => Validity.IsValid; set => Validity.IsValid = value;
        }

        [field: CompilerGenerated]
        public LeadPointValidityInput Validity
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = leadPointValidityInput1;

        [field: CompilerGenerated]
        public Func<bool>? WarnIntersectionAction
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = func1;

        [field: CompilerGenerated]
        public List<CAMShapeTool>? NestedShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = list1;

        [field: CompilerGenerated]
        public CAMShapeTool? TargetCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = camshapeTool1;

        [field: CompilerGenerated]
        public IDrawObject? TargetShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = idrawObject1;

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

        [field: CompilerGenerated]
        public CommonEnums.TryLeadAt TryLeadAt
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = CommonEnums.TryLeadAt.PointAt315Angle;

        [field: CompilerGenerated]
        public bool ForceChangeCuttingDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.eRotationDirection ManualCuttingDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadObjectCuttingDirection? LeadObjectCuttingDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
