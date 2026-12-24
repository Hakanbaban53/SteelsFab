using System;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal class MachineCode : IEquatable<MachineCode>
    {
        public int LineNumber { get; set; }
        public string MachineCodeLine { get; set; } = string.Empty;

        public bool Equals(MachineCode? other)
        {
            return other is not null && LineNumber == other.LineNumber;
        }

        public override bool Equals(object? obj)
        {
            return obj is MachineCode other && Equals(other);
        }

        public override int GetHashCode()
        {
            return LineNumber.GetHashCode();
        }
    }
}
