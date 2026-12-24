using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    [Serializable]
    [ProtoContract]
    internal class NestedList<T>
    {
        [ProtoMember(1, AsReference = true)]
        public List<T>? List;

        public NestedList()
        {
        }

        public NestedList(List<T> list0)
        {
            List = list0;
        }
    }
}
