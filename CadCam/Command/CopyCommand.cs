using System.Collections.Generic;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class CopyCommand : BaseCommand
{
	public CopyParameter CommandParam { get; set; }

	public override void Execute()
	{
		if (CanExecute())
		{
			CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
			CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
			CurrentCanvas.DoInvalidate();
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Execute(UnitPoint mousePoint)
	{
		if (CanExecute() && CurrentOperationStatus != CommandEnums.CommandStatus.CopyStart)
		{
			CommandParam.MousePoint = mousePoint;
			switch (CurrentOperationStatus)
			{
			case CommandEnums.CommandStatus.CopyMove:
				CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
				break;
			case CommandEnums.CommandStatus.CopyEnd:
				CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
				CurrentCanvas.CurrentCommand = new NoneCommand();
				break;
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			CommandParam.MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
				CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
				break;
			case CommandEnums.CommandSenderType.MouseUp:
				CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
				CurrentCanvas.CurrentCommand = new NoneCommand();
				break;
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			CommandParam.MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
				CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
				break;
			case CommandEnums.CommandSenderType.MouseUp:
				CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
				CurrentCanvas.CurrentCommand = new NoneCommand();
				break;
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	public CopyCommand()
	{
		CommandParam = new CopyParameter();
		CurrentOperationStatus = CommandEnums.CommandStatus.CopyStart;
	}

	private void method_0()
	{
		if (CurrentCanvas is WPFCamCanvas)
		{
			CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
		}
		else
		{
			CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.eCommandType.Copy);
		}
	}

	private void method_1(UnitPoint unitPoint_1)
	{
		if (CurrentCanvas is WPFCamCanvas)
		{
			if (CurrentCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes, ref unitPoint_1))
			{
				CurrentCanvas.DoInvalidate();
			}
			else
			{
				CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(unitPoint_1);
			}
		}
	}
}
