using System.Collections.Generic;
using System.Windows.Input;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public interface ICommand
{
	bool CanCompleteExecution { get; set; }

	bool CanCancelExecution { get; set; }

	bool CaptureSnapPoint { get; set; }

	WPFCommonCanvas CurrentCanvas { get; set; }

	CommandEnums.CommandStatus CurrentOperationStatus { get; set; }

	CommandEnums.CommandStatusExtended CurrentCommandStatusExtended { get; set; }

	void Execute();

	void Execute(UnitPoint mousePoint);

	void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType);

	void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType);

	void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key);

	bool CanExecute();

	void Complete();

	void Cancel();
}
