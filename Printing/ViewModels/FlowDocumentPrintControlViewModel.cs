using System;
using System.ComponentModel;
using System.Drawing.Printing;
using System.IO;
using System.IO.Packaging;
using System.Printing;
using System.Windows.Documents;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.Views;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public sealed class FlowDocumentPrintControlViewModel : APrintControlViewModel, IFlowDocumentPrintControlViewModel, IViewModel
{
	private MemoryStream _ms;

	private Package _pkg;

	private XpsDocument _xpsDocument;

	public FlowDocument FlowDocument { get; set; }

	public FlowDocumentPrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view, unityContainer)
	{
	}

	public override void ReloadPreview()
	{
		if (CurrentPaper != null)
		{
			ReloadPreview(PageOrientation, CurrentPaper);
		}
	}

	public void ReloadPreview(PageOrientation pageOrientation, PaperSize currentPaper)
	{
		ReloadingPreview = true;
		if (FullScreenPrintWindow != null)
		{
			WaitScreen.Show("Loading Preview");
		}
		if (PageOrientation == PageOrientation.Portrait)
		{
			FlowDocument.PageHeight = currentPaper.Height;
			FlowDocument.PageWidth = currentPaper.Width;
		}
		else
		{
			FlowDocument.PageHeight = currentPaper.Width;
			FlowDocument.PageWidth = currentPaper.Height;
		}
		_ms = new MemoryStream();
		_pkg = Package.Open(_ms, FileMode.Create, FileAccess.ReadWrite);
		Package package = PackageStore.GetPackage(new Uri("pack://temp.xps"));
		if (package == null)
		{
			PackageStore.AddPackage(new Uri("pack://temp.xps"), _pkg);
		}
		else
		{
			PackageStore.RemovePackage(new Uri("pack://temp.xps"));
			PackageStore.AddPackage(new Uri("pack://temp.xps"), _pkg);
		}
		_xpsDocument = new XpsDocument(_pkg, CompressionOption.SuperFast, "pack://temp.xps");
		XpsDocumentWriter xpsDocumentWriter = XpsDocument.CreateXpsDocumentWriter(_xpsDocument);
		DocumentPaginator documentPaginator = ((IDocumentPaginatorSource)FlowDocument).DocumentPaginator;
		xpsDocumentWriter.Write(documentPaginator);
		Paginator = documentPaginator;
		int num = (ApproaxNumberOfPages = Paginator.PageCount);
		num = (NumberOfPages = num);
		MaxCopies = num;
		PagesAcross = 2;
		DisplayPagePreviewsAll(documentPaginator);
		WaitScreen.Hide();
		ReloadingPreview = false;
	}

	public void ShowPrintPreview(FlowDocument flowDocument)
	{
		FlowDocument = flowDocument;
		if (FullScreenPrintWindow == null)
		{
			CreatePrintPreviewWindow();
		}
		Loading = true;
		if (FullScreenPrintWindow != null)
		{
			FullScreenPrintWindow.ShowDialog();
		}
		ApplicationExtention.MainWindow = null;
	}

	public override void FullScreenPrintWindowClosing(object sender, CancelEventArgs e)
	{
		base.FullScreenPrintWindowClosing(sender, e);
		if (e.Cancel)
		{
			return;
		}
		if (_xpsDocument != null)
		{
			_xpsDocument.Close();
		}
		if (_pkg != null)
		{
			_pkg.Close();
		}
		if (_ms != null)
		{
			_ms.Close();
		}
	}
}
