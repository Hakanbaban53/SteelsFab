internal class ExcelImageSize
{
    private readonly int maxWidthPixels;

    private readonly int maxHeightPixels;

    private readonly int widthPixels;

    private readonly int heightPixels;

    private readonly int offsetXPixels;

    private readonly int offsetYPixels;

    private readonly float dpiY;

    private readonly float dpiX;

    public int MaxWidth => ToEmu(maxWidthPixels, dpiX);

    public int MaxHeight => ToEmu(maxHeightPixels, dpiY);

    public int Width => ToEmu(widthPixels, dpiX);

    public int Height => ToEmu(heightPixels, dpiY);

    public int OffsetX => ToEmu(offsetXPixels, dpiX);

    public int OffsetY => ToEmu(offsetYPixels, dpiY);

    private static int ToEmu(int pixels, float dpi)
    {
        return (int)(914400 * pixels / dpi);
    }

    public ExcelImageSize(string path, int maxWidth, int maxHeight, int offsetX, int offsetY)
    {
        maxWidthPixels = maxWidth;
        maxHeightPixels = maxHeight;
        offsetXPixels = offsetX;
        offsetYPixels = offsetY;
        (Avalonia.PixelSize pixels, Avalonia.Vector dpi) = ImageFileHelper.ReadImageMetrics(path);
        widthPixels = pixels.Width;
        heightPixels = pixels.Height;
        dpiX = (float)dpi.X;
        dpiY = (float)dpi.Y;
    }
}
