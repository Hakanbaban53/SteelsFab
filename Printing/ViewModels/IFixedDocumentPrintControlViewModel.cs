using System.Drawing.Printing;
using System.Printing;
using System.Windows.Documents;
using System.Windows.Forms;

namespace SteelsCAM.Printing.ViewModels;

public interface IFixedDocumentPrintControlViewModel : IViewModel
{
	PrintQueue CurrentPrinter { get; set; }

	string CurrentPrinterName { get; set; }

	int NumberOfPages { get; set; }

	PaperSize CurrentPaper { get; set; }

	void ReloadPreview(PageOrientation pageOrientation, PaperSize currentPaper);

	void ReloadPreview();

	void OnDialogResultEvent(DialogResult result);

	void InitializeProperties();

	void ShowPrintPreview(IDocumentPaginatorSource source);

	void ShowPrintPreview(IDocumentPaginatorSource paginator, double pageaccrosswith);
}
