using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class FrmBevelPartsSelectionDialog : FrmPartsSelectionDialog
{
	public CommonEnums.SelectionMode SelectionBehaviour { get; set; }

	public ICommand CommandType { get; set; }

	public BevelOffsetInput BevelOffsetInputData { get; set; }

	public FrmBevelPartsSelectionDialog() : this(null, null, CommonEnums.ApplyOperationMode.OnlyCurrentPart)
	{
	}

	public FrmBevelPartsSelectionDialog(ICommand command, BevelOffsetInput input, CommonEnums.ApplyOperationMode mode)
		: base(mode, previewHeight: 150)
	{
		CommandType = command;
		BevelOffsetInputData = input;
		DialogHelper.ApplyDialogResources(this, "frmpartsselectiondialog");
		Opened += LoadBevelPreviews;
	}

	private void LoadBevelPreviews(object sender, System.EventArgs args)
	{
		(string Prefix, string Suffix)? artwork = CommandType switch
		{
			BevelCommand when BevelOffsetInputData?.Mode == 2 => ("", "full"),
			BevelCommand when BevelOffsetInputData?.Mode == 0 => ("", ""),
			ManualBevelEdgeCutCommand => ("singlebevel", ""),
			LastCutEdgeCommand => ("lastcutedge", ""),
			DeleteBevelCommand when BevelOffsetInputData?.Type == 0 => ("", "deletetop"),
			DeleteBevelCommand when BevelOffsetInputData?.Type == 2 => ("", "deletebottom"),
			DeleteBevelCommand when BevelOffsetInputData?.Type == 3 => ("", "deleteall"),
			_ => null,
		};
		if (artwork is { } image)
		{
			SetPreviews($"{image.Prefix}applyforthispartonly{image.Suffix}.jpg",
				$"{image.Prefix}applytosamepositionparts{image.Suffix}.jpg",
				$"{image.Prefix}applytoallidenticalparts{image.Suffix}.jpg");
		}
	}
}
