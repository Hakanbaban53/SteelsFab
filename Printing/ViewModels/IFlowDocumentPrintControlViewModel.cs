using System.Drawing.Printing;
using System.Printing;
using System.Windows.Documents;

namespace SteelsCAM.Printing.ViewModels;

public interface IFlowDocumentPrintControlViewModel : IViewModel
{
	PrintQueue CurrentPrinter { get; set; }

	string CurrentPrinterName { get; set; }

	int NumberOfPages { get; set; }

	void ReloadPreview(PageOrientation pageOrientation, PaperSize paperSize);

	void ReloadPreview();

	void InitializeProperties();

	void ShowPrintPreview(FlowDocument flowDocument);
}
