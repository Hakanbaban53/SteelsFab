using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace DXFLibrary;

public partial class Reader
{
	private const int HeaderProbeBytes = 64 * 1024;
	private static readonly Encoding LegacyEncoding = CodePagesEncodingProvider.Instance.GetEncoding(1252);

	private List<string> list_0 = new List<string>();
	// Retain the common groups even when an entity-specific reader has no use for them.
	private readonly Dictionary<int, EntityDisplayAttributes> entityAttributes = new();
	private EntityDisplayAttributes currentEntityAttributes;
	private int entityAttributeOffset;
	private bool readingProductionRole;

	public Document D = new Document();

	private bool bool_0;

	private int int_0 = 100000;

	private int int_1;

	private Stream stream_0;

	private TextReader streamReader_0;
	private bool leaveOpen;
	private CancellationToken readCancellation;

	[CompilerGenerated]
	private int int_2;


	public int FileLineNumber => (int_1 - 1) * int_0 + CurrentLineNumber;

	public int CurrentLineNumber
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			readCancellation.ThrowIfCancellationRequested();
			int_2 = value;
		}
	}

	public string CurrentLineString => CurrentLineStringWithoutTrim.Trim();

	public string CurrentLineStringWithoutTrim
	{
		get
		{
			if (CurrentLineNumber >= list_0.Count)
			{
				CurrentLineNumber -= list_0.Count;
				if (bool_0 || !ReadLines())
				{
					throw new InvalidDataException("The DXF file ended before its EOF marker.");
				}
			}
			return list_0[CurrentLineNumber];
		}
	}

	public string NextLineString
	{
		get
		{
			int num = CurrentLineNumber + 1;
			if (num >= list_0.Count)
			{
				CurrentLineNumber = list_0.Count - CurrentLineNumber - 1;
				string item = list_0[list_0.Count - 1];
				if (bool_0 || !ReadLines())
				{
					throw new InvalidDataException("The DXF file ended before its EOF marker.");
				}
				if (CurrentLineNumber == 0)
				{
					list_0.Insert(0, item);
					entityAttributeOffset = 1;
				}
			}
			if (CurrentLineNumber + 1 >= list_0.Count)
			{
				throw new InvalidDataException("The DXF file ended before its EOF marker.");
			}
			return list_0[CurrentLineNumber + 1];
		}
	}

	internal EntityDisplayAttributes CurrentEntityAttributes =>
		entityAttributes.GetValueOrDefault(CurrentLineNumber - entityAttributeOffset);

	public void Initialize(string path) => Initialize(path, default);

	internal void Initialize(string path, CancellationToken cancellationToken)
	{
		readCancellation = cancellationToken;
		readCancellation.ThrowIfCancellationRequested();
		stream_0 = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		ReadLines();
	}

	public static Document Read(Stream stream, CancellationToken cancellationToken = default)
	{
		if (stream == null)
			throw new ArgumentNullException(nameof(stream));
		var reader = new Reader { stream_0 = stream, leaveOpen = true, readCancellation = cancellationToken };
		try
		{
			reader.ReadLines();
			bool valid = reader.ReadDrawing();
			cancellationToken.ThrowIfCancellationRequested();
			if (!valid)
				throw new InvalidDataException("The file is not a supported DXF drawing.");
			return reader.D;
		}
		finally
		{
			reader.CloseFile();
		}
	}

	public bool ReadLines()
	{
		readCancellation.ThrowIfCancellationRequested();
		if (bool_0)
		{
			return false;
		}
		if (streamReader_0 == null)
		{
			streamReader_0 = OpenGroupReader(stream_0);
		}
		list_0.Clear();
		entityAttributes.Clear();
		entityAttributeOffset = 0;
		while (list_0.Count < int_0)
		{
			readCancellation.ThrowIfCancellationRequested();
			string code = streamReader_0.ReadLine();
			if (code == null)
				break;
			if (string.IsNullOrWhiteSpace(code))
				continue;
			readCancellation.ThrowIfCancellationRequested();
			string value = streamReader_0.ReadLine();
			if (value == null)
				break;
			CaptureEntityAttributes(code.AsSpan().Trim(), value.AsSpan().Trim());
			list_0.Add(code);
			list_0.Add(value);
		}
		if (list_0.Count < int_0)
			CloseFile();
		if (list_0.Count > 0)
		{
			int_1++;
		}
		return list_0.Count > 0;
	}

	private void CaptureEntityAttributes(ReadOnlySpan<char> code, ReadOnlySpan<char> value)
	{
		switch (code)
		{
		case "0":
			currentEntityAttributes = new EntityDisplayAttributes();
			entityAttributes.Add(list_0.Count, currentEntityAttributes);
			readingProductionRole = false;
			break;
		case "8" when currentEntityAttributes != null:
			currentEntityAttributes.Layer = value.ToString();
			break;
		case "6" when currentEntityAttributes != null:
			currentEntityAttributes.Linetype = value.ToString();
			break;
		case "48" when currentEntityAttributes != null:
			currentEntityAttributes.LinetypeScale = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture,
				out double scale) ? scale : double.NaN;
			break;
		case "60" when currentEntityAttributes != null:
			currentEntityAttributes.Invisible = IsNonzero(value);
			break;
		case "62" when currentEntityAttributes != null:
			if (short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short color))
			{
				currentEntityAttributes.LayerOff = color < 0;
				int index = Math.Abs((int)color);
				if (index <= DxfColor.ByLayer)
					currentEntityAttributes.ColorIndex = (short)index;
			}
			break;
		case "420" when currentEntityAttributes != null:
			if (TryReadTrueColor(value, out int rgb))
				currentEntityAttributes.TrueColor = rgb;
			break;
		case "67" when currentEntityAttributes != null:
			currentEntityAttributes.PaperSpace = IsNonzero(value);
			break;
		case "1001":
			readingProductionRole = value.SequenceEqual(EntityDisplayAttributes.ProductionRoleApplication);
			break;
		case "1070" when currentEntityAttributes != null && readingProductionRole:
			if (short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short role)
				&& Enum.IsDefined((ProductionRole)role))
				currentEntityAttributes.ProductionRole = (ProductionRole)role;
			else
				currentEntityAttributes.ProductionRole = ProductionRole.Excluded;
			readingProductionRole = false;
			break;
		}

		static bool IsNonzero(ReadOnlySpan<char> flag) =>
			short.TryParse(flag, NumberStyles.Integer, CultureInfo.InvariantCulture, out short number) && number != 0;
	}

	internal static bool TryReadTrueColor(ReadOnlySpan<char> value, out int rgb)
	{
		bool read = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out rgb);
		// Writers may use the high byte as a color flag. The low three bytes contain RGB.
		rgb &= 0xFFFFFF;
		return read;
	}

	private TextReader OpenGroupReader(Stream stream)
	{
		if (!stream.CanSeek)
			return new StreamReader(stream, LegacyEncoding, true, 1024, leaveOpen);

		var start = stream.Position;
		var bytes = new byte[HeaderProbeBytes];
		int length = 0;
		try
		{
			while (length < bytes.Length)
			{
				readCancellation.ThrowIfCancellationRequested();
				int count = stream.Read(bytes.AsSpan(length));
				if (count == 0)
					break;
				length += count;
			}
		}
		finally
		{
			stream.Position = start;
		}

		readCancellation.ThrowIfCancellationRequested();
		bool binary = bytes.AsSpan(0, length).StartsWith(BinaryDxfReader.Signature);
		using TextReader probe = binary
			? new BinaryDxfReader(new MemoryStream(bytes, 0, length), Encoding.Latin1, leaveOpen: false)
			: new StringReader(Encoding.Latin1.GetString(bytes, 0, length));
		var encoding = ReadDrawingEncoding(probe);
		return binary ? new BinaryDxfReader(stream, encoding, leaveOpen)
			: new StreamReader(stream, encoding, true, 1024, leaveOpen);
	}

	private static Encoding ReadDrawingEncoding(TextReader probe)
	{
		// Group codes and the two header declarations use ASCII even when drawing text uses a different code page.
		string variable = null;
		Encoding declared = null;
		bool legacySteelCam = false;
		while (probe.ReadLine() is string code)
		{
			if (string.IsNullOrWhiteSpace(code))
				continue;
			string value = probe.ReadLine()?.Trim();
			code = code.Trim();
			if (code == "0")
			{
				if (value == "SECTION" && probe.ReadLine()?.Trim() == "2" && probe.ReadLine()?.Trim() == "HEADER")
					continue;
				break;
			}
			switch (code)
			{
			case "999":
				legacySteelCam |= value?.StartsWith(Common.DXF_CREATED_BY, StringComparison.OrdinalIgnoreCase) == true;
				continue;
			case "9":
				variable = value;
				continue;
			case "1" when variable == "$ACADVER":
				if (value is { Length: 6 } && value.StartsWith("AC", StringComparison.Ordinal)
					&& int.TryParse(value.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out int version)
					&& version >= 1021)
					return Encoding.UTF8;
				break;
			case "3" when variable == "$DWGCODEPAGE":
				declared = ReadCodePage(value);
				break;
			}
			variable = null;
		}
		return declared ?? (legacySteelCam ? Encoding.UTF8 : LegacyEncoding);
	}

	private static Encoding ReadCodePage(string value)
	{
		if (value == null)
			return null;
		int prefixLength = value.StartsWith("ANSI_", StringComparison.OrdinalIgnoreCase) ? 5
			: value.StartsWith("DOS", StringComparison.OrdinalIgnoreCase) ? 3 : 0;
		return prefixLength > 0
			&& int.TryParse(value.AsSpan(prefixLength), NumberStyles.None, CultureInfo.InvariantCulture, out int codePage)
			&& codePage is > 0 and <= ushort.MaxValue
			? CodePagesEncodingProvider.Instance.GetEncoding(codePage) : null;
	}

	public void CloseFile()
	{
		if (streamReader_0 != null)
		{
			streamReader_0.Dispose();
			streamReader_0 = null;
		}
		if (stream_0 != null)
		{
			if (!leaveOpen)
				stream_0.Dispose();
			stream_0 = null;
		}
		bool_0 = true;
	}

	public void ReadDXF()
	{
		ReadDXF(default);
	}

	public void ReadDXF(CancellationToken cancellationToken)
	{
		readCancellation = cancellationToken;
		try
		{
			if (!ReadDxfContents())
				ReportInvalidFormat();
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			return;
		}
	}

	internal bool ReadDxfContents()
	{
		bool readable = ReadDrawing();
		readCancellation.ThrowIfCancellationRequested();
		return readable;
	}

	private bool ReadDrawing()
	{
		readCancellation.ThrowIfCancellationRequested();
		while (true)
		{
			if (IsStartElement())
			{
				if (IsSectionByNextLine(CommonEnums.eDXFSections.SECTION))
				{
					IncreaseCurrentLineNumberBy2();
					Element element = Section.ReadSection(this);
					if (element != null)
					{
						if (element.GetType() == typeof(Header))
						{
							D.SetHeader(Header.ReadHeader(this, (Header)element));
						}
						else if (element.GetType() == typeof(Tables))
						{
							D.SetTables(Tables.ReadTables(this, (Tables)element));
						}
						else if (element.GetType() == typeof(Blocks))
						{
							D.SetBlocks(Blocks.ReadBlocks(this, (Blocks)element));
						}
						else if (element.GetType() == typeof(Entities))
						{
							D.SetEntities(Entities.ReadEntities(this, (Entities)element));
						}
						else if (element.GetType() == typeof(Objects))
						{
							D.SetObjects(Objects.ReadObjects(this, (Objects)element));
						}
					}
				}
				else if (IsSectionByNextLine(CommonEnums.eDXFSections.EOF))
				{
					return true;
				}
				IncreaseCurrentLineNumberBy1();
			}
			else
			{
				if (!method_1())
				{
					break;
				}
				IncreaseCurrentLineNumberBy1();
				D.CreatedBy = CurrentLineString;
				IncreaseCurrentLineNumberBy1();
			}
		}
		return false;
	}

	partial void ReportInvalidFormat();
	partial void ReportReadError(Exception error);

	internal static float ReadSingle(string value) => float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
	internal static double ReadDouble(string value) => double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
	internal static bool TryReadSingle(string value, out float number) =>
		float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
	internal static bool TryReadDouble(string value, out double number) =>
		double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

	internal double ReadFiniteCoordinate(string entity, string value)
	{
		if (!TryReadDouble(value, out double coordinate) || !double.IsFinite(coordinate))
			throw InvalidCoordinate(entity, FileLineNumber, value);
		return coordinate;
	}

	internal static InvalidDataException InvalidCoordinate(string entity, int line, string value) =>
		new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.InvalidCoordinate"), entity, line, value));

	internal void RequireZeroDepth(string entity, string value)
	{
		if (ReadFiniteCoordinate(entity, value) != 0)
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
				LocalizedText.Get("DxfImport.EntityDepth"), entity, FileLineNumber));
	}

	internal void RequireZeroPolylineWidth(string entity, string value)
	{
		if (ReadFiniteCoordinate(entity, value) != 0)
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
				LocalizedText.Get("DxfImport.PolylineWidth"), entity, FileLineNumber));
	}

	internal static InvalidDataException InvalidPolyline(string entity, int line) =>
		new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.PolylineDefinition"), entity, line));

	private bool method_1()
	{
		return CurrentLineString == "999";
	}

	public bool IsSectionByNextLine(CommonEnums.eDXFSections eDXFSections_0)
	{
		return NextLineString == eDXFSections_0.ToString();
	}

	public bool IsSectionByCurrentLine(CommonEnums.eDXFSections eDXFSections_0)
	{
		string text = eDXFSections_0.ToString();
		if (CurrentLineString.Length == text.Length)
		{
			return CurrentLineString == text;
		}
		return false;
	}

	public bool IsElementNumberOnCurrentLine(CommonEnums.eDXFSections eDXFSections_0)
	{
		string currentLineString = CurrentLineString;
		int num = (int)eDXFSections_0;
		return currentLineString == num.ToString();
	}

	public bool IsStartElement()
	{
		return CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.START_ELEMENT_0));
	}

	public void ThrowExceptionIfEOFBeforeExpected()
	{
		if (IsSectionByCurrentLine(CommonEnums.eDXFSections.EOF))
		{
			throw new InvalidDataException("The DXF section ended before ENDSEC.");
		}
	}

	public bool IsEndSection()
	{
		return CurrentLineString == "ENDSEC";
	}

	public bool IsExtendedData()
	{
		if (Expressions.NumericRegex.IsMatch(CurrentLineString))
		{
			if (!int.TryParse(CurrentLineString, out var result))
			{
				return false;
			}
			if (result > 999 && result < 1072)
			{
				return true;
			}
		}
		return false;
	}

	public void IncreaseCurrentLineNumberBy2()
	{
		CurrentLineNumber += 2;
	}

	public void IncreaseCurrentLineNumberBy1()
	{
		CurrentLineNumber++;
	}

	public string GetLayerName()
	{
		string result = string.Empty;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.LAYER_8)))
		{
			IncreaseCurrentLineNumberBy1();
			result = Convert.ToString(CurrentLineString);
		}
		return result;
	}

	public PointF GetStartXY()
	{
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.X_10)))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy1();
			if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.Z_30)))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetEndXY()
	{
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.X_11)))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.Z_31)))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetEllipseParameter()
	{
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.START_PARAM)))
		{
			IncreaseCurrentLineNumberBy1();
			ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			ReadSingle(CurrentLineString);
			return PointF.Empty;
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetAngleXY()
	{
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.START_ANGLE_50)))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public double GetR()
	{
		double result = 0.0;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.RADIUS_40)))
		{
			IncreaseCurrentLineNumberBy1();
			result = ReadDouble(CurrentLineString);
		}
		return result;
	}

	public double GetExtrusionDirectionX()
	{
		double result = 0.0;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210)))
		{
			IncreaseCurrentLineNumberBy1();
			result = ReadSingle(CurrentLineString);
		}
		return result;
	}

	public double GetExtrusionDirectionY()
	{
		double result = 0.0;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220)))
		{
			IncreaseCurrentLineNumberBy1();
			result = ReadSingle(CurrentLineString);
		}
		return result;
	}

	public double GetExtrusionDirectionZ()
	{
		double result = 1.0;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230)))
		{
			IncreaseCurrentLineNumberBy1();
			result = ReadSingle(CurrentLineString);
		}
		return result;
	}

	public short GetColor()
	{
		short result = 0;
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.COLOR_62)))
		{
			IncreaseCurrentLineNumberBy1();
			result = Convert.ToInt16(CurrentLineString);
		}
		return result;
	}

	public PointF GetLineWidth()
	{
		if (CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.RADIUS_40)))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimentionStartXY_old()
	{
		if (CurrentLineString == Convert.ToString(13))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			if (CurrentLineString == Convert.ToString(33))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimensionStartXY()
	{
		if (CurrentLineString == Convert.ToString(13))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimentionEndXY_old()
	{
		if (CurrentLineString == Convert.ToString(14))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			if (CurrentLineString == Convert.ToString(34))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimensionEndXY()
	{
		if (CurrentLineString == Convert.ToString(14))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimentionLinePoint_old()
	{
		if (CurrentLineString == Convert.ToString(10))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			if (CurrentLineString == Convert.ToString(30))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimensionLinePoint()
	{
		if (CurrentLineString == Convert.ToString(10))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimentionTextMidPoint_old()
	{
		if (CurrentLineString == Convert.ToString(11))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			if (CurrentLineString == Convert.ToString(33))
			{
				IncreaseCurrentLineNumberBy2();
			}
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetDimensionTextMidPoint()
	{
		if (CurrentLineString == Convert.ToString(11))
		{
			IncreaseCurrentLineNumberBy1();
			double num = ReadSingle(CurrentLineString);
			IncreaseCurrentLineNumberBy2();
			double num2 = ReadSingle(CurrentLineString);
			return new PointF((float)num, (float)num2);
		}
		return new PointF(float.NaN, float.NaN);
	}

	public PointF GetXYPoint()
	{
		IncreaseCurrentLineNumberBy1();
		double num = ReadSingle(CurrentLineString);
		IncreaseCurrentLineNumberBy2();
		double num2 = ReadSingle(CurrentLineString);
		return new PointF((float)num, (float)num2);
	}

	public void GetPointsFromComment(string string_1, out PointF pointF_0, out PointF pointF_1, out PointF pointF_2)
	{
		pointF_0 = pointF_1 = pointF_2 = PointF.Empty;
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		char[] char_ = new char[2] { ':', ',' };
		try
		{
			string[] array = string_1.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length <= 0)
			{
				return;
			}
			if (array.Length > 0)
			{
				string[] array2 = method_2(array[0], char_);
				if (array2?.Length >= 3)
				{
					float x = ReadSingle(array2[1]);
					float y = ReadSingle(array2[2]);
					pointF_0 = new PointF(x, y);
				}
			}
			if (array.Length > 1)
			{
				string[] array3 = method_2(array[1], char_);
				if (array3?.Length >= 3)
				{
					float x2 = ReadSingle(array3[1]);
					float y2 = ReadSingle(array3[2]);
					pointF_1 = new PointF(x2, y2);
				}
			}
			if (array.Length > 2)
			{
				string[] array4 = method_2(array[2], char_);
				if (array4?.Length >= 3)
				{
					float x3 = ReadSingle(array4[1]);
					float y3 = ReadSingle(array4[2]);
					pointF_2 = new PointF(x3, y3);
				}
			}
		}
		catch (FormatException error)
		{
			ReportReadError(error);
		}
	}

	private string[] method_2(string string_1, char[] char_0)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			return string_1.Split(char_0, StringSplitOptions.RemoveEmptyEntries);
		}
		return null;
	}

}
