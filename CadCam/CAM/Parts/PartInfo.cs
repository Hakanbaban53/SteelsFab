using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal class PartInfo : ICloneable
    {
        public string? Name { get; set; }

        public double Height { get; set; }

        public double Width { get; set; }

        public int Quantity { get; set; }

        public double NetWeight { get; set; }

        public TimeSpan CuttingTime { get; set; }

        public double Perimeter { get; set; }

        public string? StrCirlceDiameters { get; set; }

        public string? Note { get; set; }

        public string? Note1 { get; set; }

        public List<PartInfo>? BevelParts { get; set; }

        public string? ShapesImgFilePath { get; set; }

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
