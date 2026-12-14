using Avalonia.Controls;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.Desktop;

public partial class CamSheetStrip : UserControl
{
	public CamSheetStrip() => InitializeComponent();

	internal StackPanel SheetCards => pnlMultiSheet;

	internal void RefreshPreviews()
	{
		foreach (UcSheetInfo card in pnlMultiSheet.Children)
			card.SetStaticSheetImage();
	}
}
