using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class CommandManager
{
	[CompilerGenerated]
	private ICommand icommand_0;

	public ICommand CurrentCommand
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

	public void Execute()
	{
		if (CurrentCommand != null)
		{
			CurrentCommand.Execute();
		}
	}

	public void SetCommand(ICommand icommand_1, WPFCommonCanvas wpfcommonCanvas_0)
	{
		CurrentCommand = icommand_1;
		CurrentCommand.CurrentCanvas = wpfcommonCanvas_0;
	}

	public CommandManager()
	{
		CurrentCommand = new SelectCommand();
	}

	public void SetSelectCommand()
	{
		CurrentCommand = new SelectCommand();
	}
}
