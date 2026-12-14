using System;

namespace SteelsCAM.Printing.Utils;

[Serializable]
public class PrinterPreferences
{
	public string PrinterName { get; set; }

	public bool IsMarkPageNumbers { get; set; }
}
