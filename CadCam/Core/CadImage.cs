using System;
using System.IO;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class CadImage
{
	private static Random random_0 = new Random();

	private int int_0;

	private RectangleF rectangleF_0;

	private string string_0;

	private BitmapImage image;

	public int Id => int_0;

	public RectangleF CurrentLocation
	{
		get
		{
			return rectangleF_0;
		}
		set
		{
			rectangleF_0 = value;
		}
	}

	public string FilePath
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
		}
	}

	public BitmapImage Image => image;

	public CadImage(string string_1, RectangleF rectangleF_1)
	{
		if (IsImagePath(string_1))
		{
			image = LoadBitmapImage(string_1);
			rectangleF_0 = rectangleF_1;
			string_0 = string_1;
		}
		int_0 = random_0.Next(1000);
	}

	public CadImage(string string_1)
		: this(string_1, RectangleF.Empty)
	{
	}

	public void SetId(int int_1)
	{
		int_0 = int_1;
	}

	public void Draw()
	{
		Display.DrawImage(Image, CurrentLocation.X, 0.0 - CurrentLocation.Bottom, CurrentLocation.Width, CurrentLocation.Height);
	}

	public static bool IsImagePath(string string_1)
	{
		if (string.IsNullOrEmpty(string_1.Trim()))
		{
			return false;
		}
		switch (Path.GetExtension(string_1).ToLowerInvariant())
		{
		case ".jpg":
		case ".gif":
		case ".png":
		case ".bmp":
			return true;
		default:
			return false;
		}
	}

	public static BitmapImage LoadBitmapImage(string string_1)
	{
		return new BitmapImage(new Uri(string_1));
	}

	public static bool IsImageExtension(string string_1)
	{
		string_1 = string_1.ToLowerInvariant();
		switch (string_1)
		{
		default:
			return string_1 == ".gif";
		case ".jpg":
		case ".png":
		case ".bmp":
			return true;
		}
	}
}
