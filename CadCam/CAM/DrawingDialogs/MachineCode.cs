using System;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class MachineCode : IEquatable<MachineCode>
    {
        public int LineNumber { get; set; }
        public string MachineCodeLine { get; set; }

        public bool Equals(MachineCode other)
        {
            ArgumentNullException.ThrowIfNull(other);
            return LineNumber.Equals(other.LineNumber);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            {
                return false;
            }

            return Equals(obj as MachineCode);
        }
    }
}
