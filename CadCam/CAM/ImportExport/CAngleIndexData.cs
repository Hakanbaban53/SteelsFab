using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ImportExport
{
    public class CAngleIndexData
    {
        [field: CompilerGenerated]
        public Dictionary<int, CAngleData> IndexedCAnglePair
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CAngleIndexData()
        {
            IndexedCAnglePair = [];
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
