using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class OperationInfo
    {
        [ProtoMember(1)]
        private CommonEnums.eOperationMode mMode;

        [ProtoMember(2)]
        private CommonEnums.eOperationMode mPreviousMode;

        public CommonEnums.eOperationMode Mode
        {
            get
            {
                if (mMode == CommonEnums.eOperationMode.Cutting)
                {
                    mMode = CommonEnums.eOperationMode.Cutting;
                }
                return mMode;
            }
            set
            {
                if (mPreviousMode != mMode)
                {
                    mPreviousMode = mMode;
                }
                mMode = value;
            }
        }

        public CommonEnums.eOperationMode PreviousMode => mPreviousMode;

        public OperationInfo(CommonEnums.eOperationMode eOperationMode_0)
        {
            Mode = eOperationMode_0;
        }

        public OperationInfo Clone()
        {
            OperationInfo operationInfo = new(Mode);
            operationInfo.mPreviousMode = PreviousMode;
            return operationInfo;
        }

        public short ToColorCode()
        {
            switch (Mode)
            {
                default:
                    return 93;
                case CommonEnums.eOperationMode.Marking:
                    return 100;
                case CommonEnums.eOperationMode.OpenShape:
                    return 40;
                case CommonEnums.eOperationMode.Cutting:
                case CommonEnums.eOperationMode.Loop:
                case CommonEnums.eOperationMode.MicroJoint:
                    return 93;
            }
        }

        public CommonEnums.eOperationMode ToOperationMode(short short_0)
        {
            switch (short_0)
            {
                case 1:
                case 100:
                    return CommonEnums.eOperationMode.Marking;
                default:
                    return CommonEnums.eOperationMode.Cutting;
                case 4:
                case 40:
                    return CommonEnums.eOperationMode.OpenShape;
            }
        }

        public override string ToString()
        {
            return Mode.ToString();
        }

        public bool IsApplicableForCutting()
        {
            if (mMode != CommonEnums.eOperationMode.CommoncutIgnore)
            {
                return mMode != CommonEnums.eOperationMode.MicroJoint;
            }
            return false;
        }
    }
}
