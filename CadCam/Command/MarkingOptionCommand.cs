using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.Command;

public class MarkingOptionCommand : BaseCommand
{
	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private CommonEnums.eApplicationMode eApplicationMode_0;

	public bool IsCAD
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public CommonEnums.eApplicationMode ApplicationMode
	{
		[CompilerGenerated]
		get
		{
			return eApplicationMode_0;
		}
		[CompilerGenerated]
		set
		{
			eApplicationMode_0 = value;
		}
	}

	public MarkingOptionCommand(CommonEnums.eApplicationMode eApplicationMode_1)
	{
		IsCAD = eApplicationMode_1 == CommonEnums.eApplicationMode.CAD;
		ApplicationMode = eApplicationMode_1;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		List<IDrawObject> list = ((CurrentCanvas.DataModel.SelectedCount > 0) ? CurrentCanvas.DataModel.SelectedObjects.ToList() : CurrentCanvas.DataModel.ActiveDrawingObjects.ToList());
		if (list.Count == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		try
		{
			method_0(list);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_0(List<IDrawObject> list_0)
	{
		if (!list_0.Any())
		{
			return;
		}
		UcMarkingOptionWindow ucMarkingOptionWindow = new UcMarkingOptionWindow(ApplicationMode);
		ucMarkingOptionWindow.Owner = GetParentWindow();
		UcMarkingOptionWindow ucMarkingOptionWindow2 = ucMarkingOptionWindow;
		if (!ucMarkingOptionWindow2.ShowDialog().Value)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		MarkingCommandArgs markingCommandArgs = new MarkingCommandArgs();
		markingCommandArgs.IsCAD = IsCAD;
		markingCommandArgs.CurrentOperationType = ucMarkingOptionWindow2.CurrentOperationType;
		markingCommandArgs.SelectedMarkingValue = ucMarkingOptionWindow2.SelectedMarkingValue;
		markingCommandArgs.SelectedMarkingOption = ucMarkingOptionWindow2.SelectedMarkingOption;
		markingCommandArgs.IsOverWrite = ucMarkingOptionWindow2.IsOverWrite;
		markingCommandArgs.ShapesToPerformMarking = list_0;
		MarkingCommandArgs markingCommandArgs_ = markingCommandArgs;
		MarkingCommand markingCommand = MarkingCommand.CreateInstance(ucMarkingOptionWindow2.SelectedMarkingOption, markingCommandArgs_);
		if (markingCommand == null)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		CurrentCanvas.SetCommand(markingCommand);
		markingCommand.Execute();
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.SetCommand(new NoneCommand());
	}
}
