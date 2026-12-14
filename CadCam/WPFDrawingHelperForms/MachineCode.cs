using System;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class MachineCode : IEquatable<MachineCode>
{
	public int LineNumber { get; set; }
	public string MachineCodeLine { get; set; }

	public bool Equals(MachineCode other) => LineNumber.Equals(other.LineNumber);
}
