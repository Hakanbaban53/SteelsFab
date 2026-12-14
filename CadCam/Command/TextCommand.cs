using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.Command;

public class TextCommand : BaseCommand
{
	public enum TextToolsCommandType
	{
		TextToVectorTool,
		TextTool,
		VectorTextTool
	}

	private TextTool textTool_0;

	[CompilerGenerated]
	private TextToolsCommandType textToolsCommandType_0;

	[CompilerGenerated]
	private object object_0;

	public TextToolsCommandType CommandType
	{
		[CompilerGenerated]
		get
		{
			return textToolsCommandType_0;
		}
		[CompilerGenerated]
		set
		{
			textToolsCommandType_0 = value;
		}
	}

	private object InputParam
	{
		[CompilerGenerated]
		get
		{
			return object_0;
		}
		[CompilerGenerated]
		set
		{
			object_0 = value;
		}
	}

	public TextCommand(TextToolsCommandType textToolsCommandType_1)
	{
		CommandType = textToolsCommandType_1;
		CaptureSnapPoint = true;
	}

	public TextCommand(TextToolsCommandType textToolsCommandType_1, TextTool textTool_1)
		: this(textToolsCommandType_1)
	{
		textTool_0 = textTool_1;
	}

	public override void Execute()
	{
		method_4();
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CommandType == TextToolsCommandType.TextTool || CommandType == TextToolsCommandType.TextToVectorTool)
		{
			method_2(mousePoint, commandSenderType);
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CommandType == TextToolsCommandType.TextTool || CommandType == TextToolsCommandType.TextToVectorTool)
		{
			method_2(mousePoint, commandSenderType);
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("TEXTTOOLS");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TEXT_VARIABLE");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	private void method_0()
	{
		TextTool textTool = CurrentCanvas.DataModel.SelectedObjects.First() as TextTool;
		IShapeParameter oldShapeParam = textTool.TextParam.CloneParameter();
		TextToolInputData textToolInputData = new TextToolInputData();
		textToolInputData.Font = textTool.TextParam.TextFont;
		textToolInputData.FontSize = textTool.TextParam.FontSize;
		textToolInputData.TextWidth = textTool.TextParam.TextWidth;
		textToolInputData.FontStyle = textTool.TextParam.FontStyle;
		textToolInputData.Text = textTool.TextParam.Text;
		textToolInputData.SkewAngle = textTool.TextParam.ObliqueAngle;
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		FrmTextToolsInputDialog frmTextToolsInputDialog = new FrmTextToolsInputDialog(CommandType, textToolInputData);
		frmTextToolsInputDialog.ShowDialog();
		if (!frmTextToolsInputDialog.IsOkClicked)
		{
			return;
		}
		CommandType = frmTextToolsInputDialog.CommandType;
		InputParam = frmTextToolsInputDialog.PropInputDialog.SelectedObject;
		if (CommandType == TextToolsCommandType.TextTool)
		{
			textToolInputData = InputParam as TextToolInputData;
			textTool.TextParam.ObliqueAngle = textToolInputData.SkewAngle;
			textTool.TextParam.TextFont = textToolInputData.Font;
			textTool.TextParam.FontSize = textToolInputData.FontSize;
			textTool.TextParam.TextWidth = textToolInputData.TextWidth;
			if (textToolInputData.TextWidth <= 0.0)
			{
				textTool.TextParam.XScaleFactor = 1.0;
			}
			textTool.TextParam.FontStyle = textToolInputData.FontStyle;
			textTool.TextParam.Text = textToolInputData.Text;
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPropertyEdit(textTool.Id, oldShapeParam, textTool.ShapeParam));
		}
		else if (CommandType == TextToolsCommandType.VectorTextTool)
		{
			VectorTextParam vectorTextParam = InputParam as VectorTextParam;
			if (CommandType == TextToolsCommandType.VectorTextTool && vectorTextParam != null)
			{
				UnitPoint unitPoint_ = new UnitPoint(textTool.GetBoundingRect().Location);
				CurrentCanvas.DataModel.DeleteObject(textTool);
				CurrentCanvas.DataModel.RemoveSelectedObjects();
				VectorTextCommand vectorTextCommand = new VectorTextCommand(vectorTextParam, unitPoint_);
				CurrentCanvas.SetCommand(vectorTextCommand);
				vectorTextCommand.Execute();
			}
		}
		else if (CommandType == TextToolsCommandType.TextToVectorTool)
		{
			textToolInputData = InputParam as TextToolInputData;
			textTool.TextParam.TextFont = textToolInputData.Font;
			textTool.TextParam.FontSize = textToolInputData.FontSize;
			textTool.TextParam.FontStyle = textToolInputData.FontStyle;
			textTool.TextParam.Text = textToolInputData.Text;
			TextToVectorCommand textToVectorCommand = new TextToVectorCommand();
			CurrentCanvas.SetCommand(textToVectorCommand);
			textToVectorCommand.Execute();
		}
	}

	private void method_1(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
	{
		switch (commandSenderType_0)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			if (CurrentCanvas.NewDrawingObject == null)
			{
				TextToolInputData textToolInputData = CurrentCanvas.Other1 as TextToolInputData;
				CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Text, new TextParameter(unitPoint_1, textToolInputData.Text.Trim(), 0.0, textToolInputData.SkewAngle, textToolInputData.Font, textToolInputData.FontStyle, textToolInputData.FontSize, textToolInputData.TextWidth, 0.0));
				CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, unitPoint_1);
				break;
			}
			CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, unitPoint_1);
			if (CommandType == TextToolsCommandType.TextToVectorTool)
			{
				CurrentCanvas.DataModel.AddObjectToSelectedList(CurrentCanvas.NewDrawingObject);
				TextToVectorCommand textToVectorCommand = new TextToVectorCommand();
				CurrentCanvas.SetCommand(textToVectorCommand);
				textToVectorCommand.Execute();
			}
			else
			{
				CurrentCanvas.NewDrawingObject.IsSelected = false;
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
				CurrentCanvas.NewDrawingObject = null;
				CurrentCanvas.DoInvalidate();
				CurrentCanvas.SetCommand(new NoneCommand());
				ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
			}
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			if (CurrentCanvas.NewDrawingObject != null)
			{
				CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, unitPoint_1);
				CurrentCanvas.DoInvalidate();
			}
			break;
		case CommandEnums.CommandSenderType.MouseUp:
			if (CurrentCanvas.NewDrawingObject != null)
			{
				CurrentCanvas.NewDrawingObject.OnMouseUp(CurrentCanvas, unitPoint_1);
			}
			break;
		}
	}

	private void method_2(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
	{
		switch (commandSenderType_0)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			if (CurrentCanvas.NewDrawingObject == null)
			{
				TextToolInputData textToolInputData = CurrentCanvas.Other1 as TextToolInputData;
				textToolInputData.Font = new Font(textToolInputData.Font.FontFamily, (float)textToolInputData.FontSize, textToolInputData.FontStyle);
				unitPoint_1 = new UnitPoint(unitPoint_1.XWhole, unitPoint_1.YWhole + textToolInputData.FontSize);
				CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Text, new TextParameter(unitPoint_1, textToolInputData.Text.Trim(), 0.0, textToolInputData.SkewAngle, textToolInputData.Font, textToolInputData.FontStyle, textToolInputData.FontSize, textToolInputData.TextWidth, 0.0));
				if (CommandType == TextToolsCommandType.TextToVectorTool)
				{
					CurrentCanvas.DataModel.AddObjectToSelectedList(CurrentCanvas.NewDrawingObject);
					TextToVectorCommand textToVectorCommand = new TextToVectorCommand();
					textToVectorCommand.SkewAngle = textToolInputData.SkewAngle;
					textToVectorCommand.TextSize = new System.Windows.Size(textToolInputData.TextWidth, textToolInputData.FontSize);
					CurrentCanvas.SetCommand(textToVectorCommand);
					textToVectorCommand.Execute();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
				}
				else
				{
					CurrentCanvas.NewDrawingObject.IsSelected = false;
					CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
					CurrentCanvas.NewDrawingObject = null;
					CurrentCanvas.DoInvalidate();
					CurrentCanvas.SetCommand(new NoneCommand());
					ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
				}
			}
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			CurrentCanvas.DoInvalidate();
			break;
		}
	}

	private void method_3()
	{
		if (InputParam is TextToolInputData textToolInputData && !string.IsNullOrEmpty(textToolInputData.Text))
		{
			CurrentCanvas.Other1 = textToolInputData;
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		}
		else
		{
			CurrentCanvas.SetCommand(new SelectCommand());
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
		}
	}

	private void method_4()
	{
		if (CurrentCanvas.DataModel.SelectedObjects.Count() == 1 && CurrentCanvas.DataModel.SelectedObjects.First() is TextTool)
		{
			method_7();
			CurrentCanvas.SetCommand(new SelectCommand());
			return;
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		_ = CommandType;
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		method_5();
		if (!method_6(InputParam))
		{
			return;
		}
		if (CommandType != TextToolsCommandType.VectorTextTool && (InputParam as TextToolInputData).IsVector)
		{
			CommandType = TextToolsCommandType.VectorTextTool;
		}
		if (CommandType == TextToolsCommandType.VectorTextTool)
		{
			TextToolInputData textToolInputData_ = InputParam as TextToolInputData;
			VectorTextParam vectorTextParam = method_8(textToolInputData_);
			if (vectorTextParam != null)
			{
				CurrentCanvas.SetCommand(new VectorTextCommand(vectorTextParam));
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				return;
			}
		}
		method_3();
	}

	private void method_5()
	{
		switch (CommandType)
		{
		case TextToolsCommandType.TextToVectorTool:
			if (InputParam == null)
			{
				InputParam = new TextToolInputData();
			}
			break;
		case TextToolsCommandType.TextTool:
			if (InputParam == null)
			{
				InputParam = new TextToolInputData();
			}
			break;
		case TextToolsCommandType.VectorTextTool:
			if (InputParam == null)
			{
				InputParam = new TextToolInputData
				{
					IsVector = true
				};
			}
			break;
		}
	}

	private bool method_6(object object_1)
	{
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.TextSettings, object_1);
		bool value;
		if (!(value = frmPropertyGridDialog.ShowModal()))
		{
			CurrentCanvas.SetCommand(new SelectCommand());
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
			return value;
		}
		InputParam = frmPropertyGridDialog.GetModifiedData();
		method_9(InputParam);
		return value;
	}

	private void method_7()
	{
		TextTool textTool = CurrentCanvas.DataModel.SelectedObjects.First() as TextTool;
		IShapeParameter oldShapeParam = textTool.TextParam.CloneParameter();
		TextToolInputData textToolInputData = new TextToolInputData();
		textToolInputData.Font = textTool.TextParam.TextFont;
		textToolInputData.FontFamily = textTool.TextParam.TextFont.FontFamily;
		textToolInputData.FontSize = textTool.TextParam.FontSize;
		textToolInputData.TextWidth = textTool.TextParam.TextWidth;
		textToolInputData.FontStyle = textTool.TextParam.FontStyle;
		textToolInputData.Text = textTool.TextParam.Text;
		textToolInputData.SkewAngle = textTool.TextParam.ObliqueAngle;
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		if (!method_6(textToolInputData))
		{
			return;
		}
		if (CommandType != TextToolsCommandType.VectorTextTool && (InputParam as TextToolInputData).IsVector)
		{
			CommandType = TextToolsCommandType.VectorTextTool;
		}
		if (CommandType == TextToolsCommandType.TextTool)
		{
			textToolInputData = InputParam as TextToolInputData;
			textTool.TextParam.ObliqueAngle = textToolInputData.SkewAngle;
			textTool.TextParam.TextFont = textToolInputData.Font;
			textTool.TextParam.FontSize = textToolInputData.FontSize;
			textTool.TextParam.TextWidth = textToolInputData.TextWidth;
			if (textToolInputData.TextWidth <= 0.0)
			{
				textTool.TextParam.XScaleFactor = 1.0;
			}
			textTool.TextParam.FontStyle = textToolInputData.FontStyle;
			textTool.TextParam.Text = textToolInputData.Text;
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPropertyEdit(textTool.Id, oldShapeParam, textTool.ShapeParam));
		}
		else if (CommandType == TextToolsCommandType.VectorTextTool)
		{
			TextToolInputData textToolInputData_ = InputParam as TextToolInputData;
			VectorTextParam vectorTextParam = method_8(textToolInputData_);
			if (vectorTextParam != null)
			{
				UnitPoint unitPoint_ = new UnitPoint(textTool.GetBoundingRect().Location);
				CurrentCanvas.DataModel.DeleteObject(textTool);
				CurrentCanvas.DataModel.RemoveSelectedObjects();
				VectorTextCommand vectorTextCommand = new VectorTextCommand(vectorTextParam, unitPoint_);
				CurrentCanvas.SetCommand(vectorTextCommand);
				vectorTextCommand.Execute();
			}
		}
		else if (CommandType == TextToolsCommandType.TextToVectorTool)
		{
			textToolInputData = InputParam as TextToolInputData;
			textTool.TextParam.TextFont = textToolInputData.Font;
			textTool.TextParam.FontSize = textToolInputData.FontSize;
			textTool.TextParam.FontStyle = textToolInputData.FontStyle;
			textTool.TextParam.Text = textToolInputData.Text;
			TextToVectorCommand textToVectorCommand = new TextToVectorCommand();
			CurrentCanvas.SetCommand(textToVectorCommand);
			textToVectorCommand.Execute();
		}
	}

	private VectorTextParam method_8(TextToolInputData textToolInputData_0)
	{
		if (textToolInputData_0 == null)
		{
			return null;
		}
		VectorTextParam vectorTextParam = new VectorTextParam();
		vectorTextParam.FontAngle = textToolInputData_0.FontAngle;
		vectorTextParam.FontHeight = textToolInputData_0.FontSize;
		vectorTextParam.SkewAngle = textToolInputData_0.SkewAngle;
		vectorTextParam.Text = textToolInputData_0.Text;
		vectorTextParam.TextWidth = textToolInputData_0.TextWidth;
		vectorTextParam.Units = textToolInputData_0.Units;
		vectorTextParam.VectorTextType = textToolInputData_0.VectorTextType;
		return vectorTextParam;
	}

	private void method_9(object object_1)
	{
		if (object_1 != null && object_1 is TextToolInputData textToolInputData && textToolInputData.FontFamily.IsStyleAvailable(System.Drawing.FontStyle.Regular))
		{
			Font font = TextHelper.CreateFont(textToolInputData.FontFamily.Name, 10f, System.Drawing.FontStyle.Regular);
			textToolInputData.Font = font;
		}
	}
}
