using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class ModifyLeadParentCommand : BaseCommand
{
	[CompilerGenerated]
	private ICommand icommand_0;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	public ICommand RunningCommand
	{
		[CompilerGenerated]
		get
		{
			return icommand_0;
		}
		[CompilerGenerated]
		set
		{
			icommand_0 = value;
		}
	}

	private CommonEnums.ApplyOperationMode mApplyOperationMode
	{
		[CompilerGenerated]
		get
		{
			return applyOperationMode_0;
		}
		[CompilerGenerated]
		set
		{
			applyOperationMode_0 = value;
		}
	}

	public ModifyLeadParentCommand()
	{
		CaptureSnapPoint = true;
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public ModifyLeadParentCommand(CommonEnums.ApplyOperationMode applyOperationMode_1)
	{
		CaptureSnapPoint = true;
		mApplyOperationMode = applyOperationMode_1;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		ShowCommandStatus();
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			method_0(mousePoint);
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand && RunningCommand.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
			{
				RunningCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
			}
			break;
		}
		if (CaptureSnapPoint)
		{
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Cancel()
	{
		if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand)
		{
			RunningCommand.Cancel();
		}
	}

	public override void ShowCommandStatus()
	{
		string empty = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD");
		CurrentCanvas.SetStatusBarMessage(empty, statusBarMessage);
	}

	public void SetOperationMode(CommonEnums.ApplyOperationMode applyOperationMode_1)
	{
		mApplyOperationMode = applyOperationMode_1;
	}

	public CommonEnums.ApplyOperationMode GetOperationMode()
	{
		return mApplyOperationMode;
	}

	public void ModifyLeadViaInputDialog(SelectedLeadPoint selectedLeadPoint_0)
	{
		if (selectedLeadPoint_0 != null)
		{
			ModifyLeadOnCanvasCommand modifyLeadOnCanvasCommand = new ModifyLeadOnCanvasCommand(mApplyOperationMode);
			modifyLeadOnCanvasCommand.CurrentCanvas = CurrentCanvas;
			modifyLeadOnCanvasCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			modifyLeadOnCanvasCommand.CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection;
			ModifyLeadOnCanvasCommand modifyLeadOnCanvasCommand2 = modifyLeadOnCanvasCommand;
			if (modifyLeadOnCanvasCommand2 != null)
			{
				RunningCommand = null;
				modifyLeadOnCanvasCommand2.ModifyLeadViaInputDialog(selectedLeadPoint_0);
			}
		}
	}

	private void method_0(UnitPoint unitPoint_1)
	{
		if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand)
		{
			if (RunningCommand.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
			{
				RunningCommand.Execute(unitPoint_1, CommandEnums.CommandSenderType.MouseDown);
			}
			RunningCommand = null;
			return;
		}
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)CurrentCanvas;
		ModifyLeadOnCanvasCommand modifyLeadOnCanvasCommand = new ModifyLeadOnCanvasCommand(mApplyOperationMode);
		modifyLeadOnCanvasCommand.CurrentCanvas = wPFCamCanvas;
		modifyLeadOnCanvasCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		modifyLeadOnCanvasCommand.CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection;
		ModifyLeadOnCanvasCommand modifyLeadOnCanvasCommand2 = modifyLeadOnCanvasCommand;
		modifyLeadOnCanvasCommand2.Execute(unitPoint_1, CommandEnums.CommandSenderType.MouseDown);
		if (modifyLeadOnCanvasCommand2.CurrentOperationStatus != CommandEnums.CommandStatus.ModifyLeadCommandStartSelection)
		{
			LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
			RunningCommand = modifyLeadOnCanvasCommand2;
			return;
		}
		modifyLeadOnCanvasCommand2 = null;
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_1(unitPoint_1, wPFCamCanvas);
		if (@class != null)
		{
			LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
			wPFCamCanvas.SetDrawingShape(CommonEnums.eShape.LeadInLeadOut);
			MoveLeadCommand moveLeadCommand = new MoveLeadCommand(mApplyOperationMode);
			moveLeadCommand.CurrentCanvas = wPFCamCanvas;
			moveLeadCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			MoveLeadCommand moveLeadCommand2 = moveLeadCommand;
			moveLeadCommand2.Execute(unitPoint_1, CommandEnums.CommandSenderType.MouseDown);
		}
	}
}
