using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public abstract class LeadPointInput
    {
        public BevelCutProcessType BevelCutProcess;

        [field: CompilerGenerated]
        public BevelCuttingType BevelType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeTool OriginalSideCloseShape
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
        }

        [field: CompilerGenerated]
        public Func<bool> WarnIntersectionAction
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<CAMShapeTool> NestedShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool TargetCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public IDrawObject TargetShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.TryLeadAt TryLeadAt
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
        public LeadObjectCuttingDirection LeadObjectCuttingDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public LeadPointInput(IDrawObject idrawObject_1, CAMShapeTool camshapeTool_1, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_1, Func<bool> func_1)
        {
            TargetShape = idrawObject_1;
            TargetCamShape = camshapeTool_1;
            NestedShapes = list_1;
            Validity = leadPointValidityInput_1;
            WarnIntersectionAction = func_1;
            TryLeadAt = CommonEnums.TryLeadAt.PointAt315Angle;
        }
    }
}
