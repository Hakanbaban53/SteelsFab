using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CloseShapeData
    {
        [field: CompilerGenerated]
        public double Perimeter
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsAlreadyCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsLeftOverObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public StartPointEndPointPair? StartPointEndPointPair
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public IReadOnlyList<IShapeParameter> LightWeightShapeParameters { get; init; } = [];
    }
}
