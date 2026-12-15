using System.Collections.Generic;
using Avalonia.Threading;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.Command;

public class SimulationCommand : BaseCommand
{
	private const CommonEnums.eOperationMode eOperationMode_0 = CommonEnums.eOperationMode.Loop;

	public string simulationFileName;

	public List<List<IDrawObject>> AllShapes;

	public override void Execute()
	{
		if (CanExecute())
		{
			method_0();
		}
	}

	private void method_0()
	{
		simulationFileName = ApplicationExtensions.GetSimulationFileName();
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
		}
		var waitDialog = new PleaseWaitDialog();
		if (GetParentWindow() is { IsVisible: true } owner)
			waitDialog.Show(owner);
		else
			waitDialog.Show();
		try
		{
			Dispatcher.UIThread.RunJobs(DispatcherPriority.Render);
			method_1(simulationFileName);
		}
		finally
		{
			waitDialog.Close();
		}
	}

	private void method_1(string string_0)
	{
		GenerateEssiCommandV7 generateEssiCommandV = new GenerateEssiCommandV7();
		generateEssiCommandV.CurrentCanvas = CurrentCanvas;
		GenerateEssiCommandV7 generateEssiCommandV2 = generateEssiCommandV;
		generateEssiCommandV2.GenerateEssiCodeAsPerV6OrV7(string_0);
	}
}
