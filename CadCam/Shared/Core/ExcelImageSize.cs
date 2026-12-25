internal class ExcelImageSize
{
    private readonly int int_0;

    private readonly int int_1;

    private readonly int int_2;

    private readonly int int_3;

    private readonly int int_4;

    private readonly int int_5;

    private readonly float float_0;

    private readonly float float_1;

    public int Int32_0 => Method0(int_0, float_1);

    public int Int32_1 => Method0(int_1, float_0);

    public int Width => Method0(int_2, float_1);

    public int Height => Method0(int_3, float_0);

    public int Int32_2 => Method0(int_4, float_1);

    public int Int32_3 => Method0(int_5, float_0);

    private static int Method0(int int_6, float float_2)
    {
        return (int)(914400 * int_6 / float_2);
    }

    public ExcelImageSize(string string_0, int int_6, int int_7, int int_8, int int_9)
    {
        int_0 = int_6;
        int_1 = int_7;
        int_4 = int_8;
        int_5 = int_9;
        (Avalonia.PixelSize pixels, Avalonia.Vector dpi) = ImageFileHelper.ReadImageMetrics(string_0);
        int_2 = pixels.Width;
        int_3 = pixels.Height;
        float_1 = (float)dpi.X;
        float_0 = (float)dpi.Y;
    }
}
