using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam;

public static class MemoryManager
{
	public static void Dispose(this BitmapImage bitmapImage_0)
	{
		if (bitmapImage_0 == null || bitmapImage_0.StreamSource == null)
		{
			return;
		}
		try
		{
			bitmapImage_0.StreamSource.Dispose();
			bitmapImage_0.StreamSource = null;
		}
		catch
		{
		}
	}

}
