using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs;

public class FrmBevelPartsSelectionDialog : FrmPartsSelectionDialog
{
	public CommonEnums.SelectionMode SelectionBehaviour { get; set; }

	public ICommand CommandType { get; set; }

	public BevelOffsetInput BevelOffsetInputData { get; set; }

	public FrmBevelPartsSelectionDialog() : this(null, null, CommonEnums.ApplyOperationMode.OnlyCurrentPart)
	{
	}

	public FrmBevelPartsSelectionDialog(ICommand command, BevelOffsetInput input, CommonEnums.ApplyOperationMode mode)
		: base(mode, showDefaultPreviews: false)
	{
		CommandType = command;
		BevelOffsetInputData = input;
		DialogHelper.ApplyDialogResources(this, "frmpartsselectiondialog");
		Opened += LoadBevelPreviews;
	}

	private void LoadBevelPreviews(object sender, System.EventArgs args)
	{
		BevelScopePreview.Operation? operation = CommandType switch
		{
			BevelCommand when BevelOffsetInputData?.Mode == 2 => BevelScopePreview.Operation.AllEdges,
			BevelCommand when BevelOffsetInputData?.Mode == 0 => BevelScopePreview.Operation.InnerEdge,
			ManualBevelEdgeCutCommand => BevelScopePreview.Operation.SingleEdge,
			LastCutEdgeCommand => BevelScopePreview.Operation.LastCutEdge,
			DeleteBevelCommand when BevelOffsetInputData?.Type == 0 => BevelScopePreview.Operation.RemoveTop,
			DeleteBevelCommand when BevelOffsetInputData?.Type == 2 => BevelScopePreview.Operation.RemoveBottom,
			DeleteBevelCommand when BevelOffsetInputData?.Type == 3 => BevelScopePreview.Operation.RemoveAll,
			_ => null,
		};
		if (operation is { } preview)
			SetPreviews(preview);
	}
}
