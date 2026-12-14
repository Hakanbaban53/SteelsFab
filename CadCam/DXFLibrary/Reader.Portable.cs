using System;
using System.Diagnostics;
using System.IO;

namespace DXFLibrary;

public partial class Reader
{
	partial void ReportInvalidFormat() => throw new InvalidDataException("The file is not a supported DXF drawing.");

	partial void ReportReadError(Exception error) => Trace.TraceWarning(error.ToString());
}
