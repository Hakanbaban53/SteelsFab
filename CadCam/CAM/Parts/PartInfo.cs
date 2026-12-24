using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Parts
{
    internal class PartInfo : ICloneable
    {
        [field: CompilerGenerated]
        public string? Name
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int Quantity
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double NetWeight
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan CuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Perimeter
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? StrCirlceDiameters
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? Note
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? Note1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<PartInfo>? BevelParts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? ShapesImgFilePath
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public object Clone()
        {
            PartInfo partInfo = new()
            {
                Name = Name,
                Height = Height,
                Width = Width,
                Quantity = Quantity,
                NetWeight = NetWeight,
                CuttingTime = CuttingTime,
                Perimeter = Perimeter,
                StrCirlceDiameters = StrCirlceDiameters
            };
            return partInfo;
        }
    }
}
