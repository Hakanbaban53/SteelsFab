using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public abstract class LeadPointInput
    {
        public BevelCutProcessType BevelCutProcess;

        [CompilerGenerated]
        private BevelCuttingType bevelCuttingType_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private LeadPointValidityInput leadPointValidityInput_0;

        [CompilerGenerated]
        private Func<bool> func_0;

        [CompilerGenerated]
        private List<CAMShapeTool> list_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private CommonEnums.TryLeadAt tryLeadAt_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private CommonEnums.eRotationDirection eRotationDirection_0;

        [CompilerGenerated]
        private LeadObjectCuttingDirection leadObjectCuttingDirection_0;

        public BevelCuttingType BevelType
        {
            [CompilerGenerated]
            get
            {
                return bevelCuttingType_0;
            }
            [CompilerGenerated]
            set
            {
                bevelCuttingType_0 = value;
            }
        }

        public CloseShapeTool OriginalSideCloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        public bool AllBevelObjectsAreOccupiedForTransit
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsAllowedToValidate
        {
            get
            {
                return Validity.IsCheckIntersectionWithOtherShapes;
            }
            set
            {
                Validity.IsCheckIntersectionWithOtherShapes = value;
            }
        }

        public bool? IsValid
        {
            get
            {
                return Validity.IsValid;
            }
            set
            {
                Validity.IsValid = value;
            }
        }

        public LeadPointValidityInput Validity
        {
            [CompilerGenerated]
            get
            {
                return leadPointValidityInput_0;
            }
            [CompilerGenerated]
            set
            {
                leadPointValidityInput_0 = value;
            }
        }

        public Func<bool> WarnIntersectionAction
        {
            [CompilerGenerated]
            get
            {
                return func_0;
            }
            [CompilerGenerated]
            set
            {
                func_0 = value;
            }
        }

        public List<CAMShapeTool> NestedShapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public CAMShapeTool TargetCamShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public IDrawObject TargetShape
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public CommonEnums.TryLeadAt TryLeadAt
        {
            [CompilerGenerated]
            get
            {
                return tryLeadAt_0;
            }
            [CompilerGenerated]
            set
            {
                tryLeadAt_0 = value;
            }
        }

        public bool ForceChangeCuttingDirection
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public CommonEnums.eRotationDirection ManualCuttingDirection
        {
            [CompilerGenerated]
            get
            {
                return eRotationDirection_0;
            }
            [CompilerGenerated]
            set
            {
                eRotationDirection_0 = value;
            }
        }

        public LeadObjectCuttingDirection LeadObjectCuttingDirection
        {
            [CompilerGenerated]
            get
            {
                return leadObjectCuttingDirection_0;
            }
            [CompilerGenerated]
            set
            {
                leadObjectCuttingDirection_0 = value;
            }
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
