using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.CAM.Parts;
using ProtoBuf;

namespace SteelsCAM.CadCam.Command;

[Serializable]
[ProtoContract]
public class PdfExportSettings
{
	[NonSerialized]
	private Dictionary<IPartInfo, string> _partNotes;

	[ProtoMember(1)]
	private string mCustomerLogo = string.Empty;

	[ProtoMember(2)]
	private string mCustomerName = "";

	[ProtoMember(3)]
	private string mNumbersFillColor = Common.DefaultPdfNumbersFillColorStr;

	[ProtoMember(4)]
	private bool mShowCuttingCost;

	[ProtoMember(5)]
	private bool mShowTotalCutList;

	[ProtoMember(6)]
	private bool mShowExtraCutting;

	[ProtoMember(7)]
	private bool? mShowOnlyLeadGeneratedParts;

	[ProtoMember(8)]
	private bool? mShowPartCuttingTime;

	[ProtoMember(9)]
	private bool? mShowLeadInOutCuttingTime;

	[ProtoMember(10)]
	private bool? mShowRapidTraverseTime;

	[ProtoMember(14)]
	private string fileNamePrefix = "";

	[ProtoMember(15)]
	private bool savePdfSeparately;

	[ProtoMember(16)]
	private int mFileCounterV7 = 1;

	[ProtoMember(23)]
	public bool mShowTotalJobList;

	[ProtoMember(11)]
	[LocalizedDisplayName("Fill_Parts_With_Color")]
	public bool IsFillColorAllowed { get; set; }

	[LocalizedDisplayName("Show_Toolpath")]
	[ProtoMember(12)]
	public bool IsDrawToolPathAllowed { get; set; }

	[LocalizedDisplayName("Show_Part_Id")]
	[ProtoMember(13)]
	public bool IsAddNumbersAllowed { get; set; }

	[ProtoMember(17)]
	public int FileCounter { get; set; }

	[ProtoMember(18)]
	public bool IsAddNumberCounterForFileName { get; set; }

	[ProtoMember(19)]
	public bool IsExcludeFirstFileFromCounting { get; set; }

	[ProtoMember(20)]
	public string SymbolBetweenFileNameAndNumber { get; set; }

	public Dictionary<IPartInfo, string> PartNotes
	{
		get
		{
			return _partNotes;
		}
		set
		{
			_partNotes = value;
		}
	}

	public string CustomerLogo
	{
		get
		{
			if (!File.Exists(mCustomerLogo))
			{
				return ApplicationExtensions.PdfReportLogo();
			}
			return mCustomerLogo;
		}
		set
		{
			mCustomerLogo = value;
		}
	}

	public string CustomerName
	{
		get
		{
			if (string.IsNullOrEmpty(mCustomerName))
			{
				mCustomerName = "";
			}
			return mCustomerName;
		}
		set
		{
			mCustomerName = value;
		}
	}

	public Color NumbersFillColor
	{
		get
		{
			return (Color)ColorConverter.ConvertFromString(mNumbersFillColor ?? Common.DefaultPdfNumbersFillColorStr);
		}
		set
		{
			mNumbersFillColor = value.ToString();
		}
	}

	public bool ShowCuttingCost
	{
		get
		{
			return mShowCuttingCost;
		}
		set
		{
			mShowCuttingCost = value;
		}
	}

	public bool ShowTotalCutList
	{
		get
		{
			return mShowTotalCutList;
		}
		set
		{
			mShowTotalCutList = value;
		}
	}

	public bool ShowExtraCutting
	{
		get
		{
			return mShowExtraCutting;
		}
		set
		{
			mShowExtraCutting = value;
		}
	}

	public bool? ShowOnlyLeadGeneratedParts
	{
		get
		{
			return !mShowOnlyLeadGeneratedParts.HasValue || mShowOnlyLeadGeneratedParts.Value;
		}
		set
		{
			mShowOnlyLeadGeneratedParts = value;
		}
	}

	public bool? ShowPartCuttingTime
	{
		get
		{
			return !mShowPartCuttingTime.HasValue || mShowPartCuttingTime.Value;
		}
		set
		{
			mShowPartCuttingTime = value;
		}
	}

	public bool? ShowLeadInOutCuttingTime
	{
		get
		{
			return !mShowLeadInOutCuttingTime.HasValue || mShowLeadInOutCuttingTime.Value;
		}
		set
		{
			mShowLeadInOutCuttingTime = value;
		}
	}

	public bool? ShowRapidTraverseTime
	{
		get
		{
			return !mShowRapidTraverseTime.HasValue || mShowRapidTraverseTime.Value;
		}
		set
		{
			mShowRapidTraverseTime = value;
		}
	}

	public string FileNamePrefix
	{
		get
		{
			return "";
		}
		set
		{
			fileNamePrefix = value;
		}
	}

	[ProtoMember(21)]
	public int FileCounterV7
	{
		get
		{
			return mFileCounterV7;
		}
		set
		{
			mFileCounterV7 = value;
		}
	}

	public bool SavePdfSeparately
	{
		get
		{
			return savePdfSeparately;
		}
		set
		{
			savePdfSeparately = value;
		}
	}

	[ProtoMember(22)]
	public bool ShowPartBarcodeCode { get; set; }

	public bool ShowTotalJobList
	{
		get
		{
			return mShowTotalJobList;
		}
		set
		{
			mShowTotalJobList = value;
		}
	}

	private PdfExportSettings()
	{
		PartNotes = new Dictionary<IPartInfo, string>();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		if (FileCounterV7.Equals(0))
		{
			FileCounterV7 = 1;
		}
	}

	[ProtoAfterDeserialization]
	private void OnProtoDeserialized()
	{
		if (FileCounterV7.Equals(0))
		{
			FileCounterV7 = 1;
		}
		if (_partNotes == null)
		{
			_partNotes = new Dictionary<IPartInfo, string>();
		}
	}

	public static PdfExportSettings GetDefaultPdfExportSettings()
	{
		PdfExportSettings pdfExportSettings = new PdfExportSettings();
		pdfExportSettings.mShowExtraCutting = true;
		pdfExportSettings.mShowCuttingCost = true;
		pdfExportSettings.mShowTotalCutList = false;
		pdfExportSettings.mShowPartCuttingTime = true;
		pdfExportSettings.mShowLeadInOutCuttingTime = true;
		pdfExportSettings.mShowRapidTraverseTime = true;
		pdfExportSettings.mShowOnlyLeadGeneratedParts = true;
		pdfExportSettings.IsAddNumbersAllowed = true;
		pdfExportSettings.IsFillColorAllowed = true;
		pdfExportSettings.IsDrawToolPathAllowed = true;
		pdfExportSettings.mShowTotalJobList = false;
		pdfExportSettings.IsAddNumberCounterForFileName = true;
		pdfExportSettings.IsExcludeFirstFileFromCounting = false;
		pdfExportSettings.FileNamePrefix = string.Empty;
		return pdfExportSettings;
	}

	public string GetPartNotes(SinglePartInfo singlePartInfo)
	{
		if (PartNotes == null)
		{
			return string.Empty;
		}
		if (!PartNotes.ContainsKey(singlePartInfo))
		{
			return string.Empty;
		}
		return PartNotes[singlePartInfo];
	}

	public string GetPartNotes(IPartInfo iPartInfo)
	{
		if (PartNotes == null)
		{
			return string.Empty;
		}
		if (!PartNotes.ContainsKey(iPartInfo))
		{
			return string.Empty;
		}
		return PartNotes[iPartInfo];
	}

	public void SetCustomerLogoPath()
	{
		mCustomerLogo = string.Empty;
	}

	public string GetCustomerLogoLocalValue()
	{
		return mCustomerLogo;
	}

	internal BitmapSource LoadLogoPreview() => LoadLogoPreview(mCustomerLogo, ApplicationExtensions.PdfReportLogo());

	internal static BitmapSource LoadLogoPreview(string customPath, string packagedPath) =>
		ReadLogoImage(customPath) ?? ReadLogoImage(packagedPath);

	internal static BitmapSource ReadLogoImage(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		try
		{
			using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			var image = new BitmapImage();
			image.BeginInit();
			image.CacheOption = BitmapCacheOption.OnLoad;
			image.StreamSource = stream;
			image.EndInit();
			image.Freeze();
			return image;
		}
		catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException ||
			exception is ArgumentException || exception is FormatException || exception is NotSupportedException ||
			exception is SecurityException)
		{
			return null;
		}
	}
}
