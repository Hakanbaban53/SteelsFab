using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class OperationInfo
    {
        [ProtoMember(1)]
        private CommonEnums.EOperationMode mMode;

        [ProtoMember(2)]
        private CommonEnums.EOperationMode mPreviousMode;

        public CommonEnums.EOperationMode Mode
        {
            get
            {
                if (mMode == CommonEnums.EOperationMode.Cutting)
                {
                    mMode = CommonEnums.EOperationMode.Cutting;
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

        public CommonEnums.EOperationMode PreviousMode => mPreviousMode;

        public OperationInfo(CommonEnums.EOperationMode eOperationMode0)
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
                CommonEnums.EOperationMode.Marking => 100,
                CommonEnums.EOperationMode.OpenShape => 40,
                CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop or CommonEnums.EOperationMode.MicroJoint => 93,
                CommonEnums.EOperationMode.CommonCutConsider
                    or CommonEnums.EOperationMode.CommoncutIgnore => 93,
                _ => 93,
            };
        }

        public static CommonEnums.EOperationMode ToOperationMode(short short0)
        {
            return short0 switch
            {
                1 or 100 => CommonEnums.EOperationMode.Marking,
                4 or 40 => CommonEnums.EOperationMode.OpenShape,
                _ => CommonEnums.EOperationMode.Cutting,
            };
        }

        public override string ToString()
        {
            return Mode.ToString();
        }

        public bool IsApplicableForCutting()
        {
            return mMode is not CommonEnums.EOperationMode.CommoncutIgnore and not CommonEnums.EOperationMode.MicroJoint;
        }
    }
}
