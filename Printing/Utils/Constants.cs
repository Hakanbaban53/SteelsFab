using System;
using System.IO;
using System.Windows;

using SteelsCAM.Branding;

namespace SteelsCAM.Printing.Utils;

public class Constants
{
	public class CsBook
	{
		public const int ColumnHeaderMargin = 10;

		public const int MaxColumnWidth = 400;

		public const int SSTGridFontSize = 8;

		public const int EntityChartPageHeaderSize = 50;

		public const int PageNumberTextLength = 75;
	}

	public class Print
	{
		public const string EntityDataReportHeader = "Entity Data";

		public const string TransactionDataHeader = "Transaction Data";

		public static readonly Size PaperSizeA4Portrait = new Size(793.0, 1122.0);

		public static readonly Size PaperSizeA4Landscape = new Size(1122.0, 793.0);

		public static readonly Size Letter = new Size(850.0, 1100.0);

		public static readonly Size Legal = new Size(850.0, 1400.0);

		public static readonly Size A3 = new Size(1169.0, 1654.0);

		public static readonly Size A4 = new Size(827.0, 1169.0);

		public static readonly Size A5 = new Size(583.0, 827.0);

		public static string SETTINGS_FOLDER
		{
			get
			{
				string isolatedProfile = Environment.GetEnvironmentVariable("STEELSCAM_PROFILE_ROOT");
				string product = ProductBuildMetadata.Get("ApplicationProfileName");
				string text = string.IsNullOrWhiteSpace(isolatedProfile)
					? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), product, "SETTINGS")
					: Path.Combine(Path.GetFullPath(isolatedProfile), "SETTINGS");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				return text;
			}
		}
	}
}
