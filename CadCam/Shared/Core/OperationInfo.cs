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

        public OperationInfo(CommonEnums.eOperationMode eOperationMode0)
        {
            Mode = eOperationMode0;
        }

        public OperationInfo Clone()
        {
            OperationInfo operationInfo = new(Mode)
            {
                mPreviousMode = PreviousMode
            };
            return operationInfo;
        }

        public short ToColorCode()
        {
            return Mode switch
            {
                CommonEnums.eOperationMode.Marking => 100,
                CommonEnums.eOperationMode.OpenShape => 40,
                CommonEnums.eOperationMode.Cutting or CommonEnums.eOperationMode.Loop or CommonEnums.eOperationMode.MicroJoint => 93,
                CommonEnums.eOperationMode.CommonCutConsider => throw new NotImplementedException(),
                CommonEnums.eOperationMode.CommoncutIgnore => throw new NotImplementedException(),
                _ => 93,
            };
        }

        public static CommonEnums.eOperationMode ToOperationMode(short short0)
        {
            return short0 switch
            {
                1 or 100 => CommonEnums.eOperationMode.Marking,
                4 or 40 => CommonEnums.eOperationMode.OpenShape,
                _ => CommonEnums.eOperationMode.Cutting,
            };
        }

        public override string ToString()
        {
            return Mode.ToString();
        }

        public bool IsApplicableForCutting()
        {
            return mMode is not CommonEnums.eOperationMode.CommoncutIgnore and not CommonEnums.eOperationMode.MicroJoint;
        }
    }
}
