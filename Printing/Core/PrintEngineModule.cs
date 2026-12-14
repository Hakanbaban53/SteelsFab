using SteelsCAM.Printing.Controls.ProgressDialog;
using SteelsCAM.Printing.Controls.WaitScreen;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;
using Unity;

namespace SteelsCAM.Printing;

public class PrintEngineModule
{
	public static IUnityContainer Container { get; set; }

	private static void RegisterGlobalClasses(IUnityContainer unityContainer)
	{
		unityContainer.RegisterType(typeof(IProgressDialogView), typeof(ProgressDialogView), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(IProgressDialogViewModel), typeof(ProgressDialogViewModel), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(PrintUtility));
		unityContainer.RegisterType(typeof(IPrintControlView), typeof(PrintControlView), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(IWaitScreenView), typeof(WaitScreenView), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(IWaitScreenViewModel), typeof(WaitScreenViewModel), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(IPrintControlViewModel), typeof(PrintControlViewModel), registerAsSingleton: true);
		unityContainer.RegisterType(typeof(IGridPrintControlViewModel), typeof(GridPrintControlViewModel), registerAsSingleton: false);
		unityContainer.RegisterType(typeof(IItemsPrintControlViewModel), typeof(ItemsPrintControlViewModel), registerAsSingleton: false);
		unityContainer.RegisterType(typeof(IFlowDocumentPrintControlViewModel), typeof(FlowDocumentPrintControlViewModel), registerAsSingleton: false);
		unityContainer.RegisterType(typeof(IDataTablePrintControlViewModel), typeof(DataTablePrintControlViewModel), registerAsSingleton: false);
	}

	public static void Initialize(UnityContainer unityContainer)
	{
		Container = unityContainer;
		RegisterGlobalClasses(unityContainer);
	}
}
