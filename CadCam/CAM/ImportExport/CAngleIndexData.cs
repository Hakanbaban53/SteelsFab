using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ImportExport
{
    public class CAngleIndexData
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private Dictionary<int, CAngleData> dictionary_0;

        public Dictionary<int, CAngleData> IndexedCAnglePair
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            set
            {
                dictionary_0 = value;
            }
        }

        public CAngleIndexData()
        {
            IndexedCAnglePair = new Dictionary<int, CAngleData>();
        }

        internal void method_0(int int_0, CAngleData cangleData_0)
        {
            if (!IndexedCAnglePair.ContainsKey(int_0))
            {
                IndexedCAnglePair.Add(int_0, cangleData_0);
            }
        }
    }
}
