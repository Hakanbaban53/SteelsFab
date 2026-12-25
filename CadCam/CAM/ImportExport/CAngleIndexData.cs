using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class CAngleIndexData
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

        internal void Method_0(int int_0, CAngleData cangleData_0)
        {
            _ = IndexedCAnglePair.TryAdd(int_0, cangleData_0);
        }
    }
}
