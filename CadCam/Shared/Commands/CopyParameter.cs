using System.Collections.Generic;

namespace SteelsCAM.CadCam.Command;

public class CopyParameter : BaseCommandParameter
{
	public bool DoExecute;

	public string StatusBarMessage { get; set; }

	public UnitPoint MousePoint { get; set; }

	public List<IDrawObject> Objects { get; set; }
}
