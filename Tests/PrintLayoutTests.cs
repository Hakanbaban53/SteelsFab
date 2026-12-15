using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam;
using SteelsCAM.Printing.Paginators;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PrintLayoutTests
{
    [Fact]
    public void PrintPagesKeepTheSameScaleAndClipWhenTheDrawingStartsOutsideTheOrigin()
    {
        var drawing = new Rect(-30, -20, 200, 70);
        var layout = new VisualPaginator(drawing, 2, new Size(180, 100), new Thickness(10, 15, 10, 5), true);

        Assert.Equal(3, layout.HorizontalPageCount);
        Assert.Equal(9, layout.PageCount);
        Assert.Equal(new Rect(10, 15, 160, 56), layout.ContentFrame);
        Assert.Equal(new Point(10, 15), layout.GetSourceTransform(0).Transform(drawing.Position));
        Assert.Equal(new Point(-150, -41), layout.GetSourceTransform(4).Transform(drawing.Position));
        Assert.Equal(new Point(150, 75), layout.GetPageNumberOrigin(new Size(20, 16)));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public void PrintingAtPageSizeReservesSpaceForPageNumbersWithoutAnExtraHorizontalTile(bool showPageNumbers, int pageCount)
    {
        var drawing = new Rect(0, 0, 160.0001, 80);
        var layout = new VisualPaginator(drawing, 1, new Size(180, 100), new Thickness(10), showPageNumbers);

        Assert.Equal(1, layout.HorizontalPageCount);
        Asser