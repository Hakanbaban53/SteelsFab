internal class ExcelImageAnchor
{
    public int Column { get; set; }

    public int Row { get; set; }

    public int MaxHeight { get; set; }

    public int MaxWidth { get; set; }

    public int OffsetX { get; set; }

    public int OffsetY { get; set; }

    public required string ShapesImgFilePath { get; set; }
}
