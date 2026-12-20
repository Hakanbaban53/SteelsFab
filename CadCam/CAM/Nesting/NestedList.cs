using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class NestedList<T>
    {
        [ProtoMember(1, AsReference = true)]
        public List<T> List;

        public NestedList()
        {
        }

        public NestedList(List<T> list_0)
        {
            List = list_0;
        }
    }
}
