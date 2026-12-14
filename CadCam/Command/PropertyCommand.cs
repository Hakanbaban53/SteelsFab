using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.Command;

public class PropertyCommand : BaseCommand
{
	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	public override CommandEnums.CommandStatus CurrentOperationStatus
	{
		get
		{
			return CommandEnums.CommandStatus.SelectShapeToEditProperty;
		}
		set
		{
		}
	}

	public PropertyCommand(WPFCommonCanvas wpfcommonCanvas_1)
	{
		CurrentCanvas = wpfcommonCanvas_1;
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.EditProperty;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		if (CurrentCanvas is WPFCadCanvas wPFCadCanvas && wPFCadCanvas.DataModel.SelectedCount > 0)
		{
			UpdateProperty(wPFCadCanvas, wPFCadCanvas.DataModel.SelectedObjects);
			if (!(CurrentCanvas.CurrentCommand is DimensionBaseCommand))
			{
				method_2();
			}
		}
		else
		{
			SelectCommand selectCommand = new SelectCommand();
			CurrentCanvas.SetCommand(selectCommand);
			selectCommand.Execute();
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string string_2 = string.Empty;
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.EditProperty)
		{
			CoOrdinateHelper coOrdinateHelper = new CoOrdinateHelper();
			List<IDrawObject> hitObjects = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, coOrdinateHelper.ToUnit(CurrentCanvas.MouseDownPoint));
			IDrawObject drawObject = ((hitObjects == null || hitObjects.Count <= 0) ? CurrentCanvas.DataModel.SelectedObjects.FirstOrDefault() : hitObjects.FirstOrDefault());
			if (drawObject == null)
			{
				return;
			}
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
				string_2 = CurrentCanvas.GetStatusBarMessage("LINE");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_AND_ANGLE");
				break;
			case CommonEnums.eShape.Circle:
				string_2 = CurrentCanvas.GetStatusBarMessage("CIRCLE");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
				break;
			case CommonEnums.eShape.Arc:
				string_2 = CurrentCanvas.GetStatusBarMessage("ARC");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
				break;
			case CommonEnums.eShape.Rectangle:
				string_2 = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH_AND_ANGLE");
				break;
			case CommonEnums.eShape.Ellipse:
				string_2 = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH");
				break;
			case CommonEnums.eShape.Polygon:
				string_2 = CurrentCanvas.GetStatusBarMessage("POLYGON");
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_SIDES_RADIUS");
				break;
			}
		}
		CurrentCanvas.SetStatusBarMessage(string_2, string_);
	}

	public void UpdateProperty(WPFCadCanvas wpfcadCanvas_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is TextTool)
		{
			method_1(wpfcadCanvas_0, idrawObject_0);
		}
		else
		{
			method_0(wpfcadCanvas_0, idrawObject_0);
		}
	}

	public void UpdateProperty(WPFCadCanvas wpfcadCanvas_0, IEnumerable<IDrawObject> ienumerable_0)
	{
		IEnumerable<IDrawObject> enumerable = ienumerable_0;
		if (!enumerable.Any())
		{
			return;
		}
		List<IDrawObject> list = enumerable.Where((IDrawObject idrawObject_0) => idrawObject_0 is DimensionToolV7).ToList();
		List<IDrawObject> ienumerable_1 = enumerable.Except(list).ToList();
		bool flag = ienumerable_1.IsNullOrEmpty() && !list.IsNullOrEmpty();
		bool flag2 = !ienumerable_1.IsNullOrEmpty() && list.IsNullOrEmpty();
		if (!enumerable.IsNullOrEmpty())
		{
			if (!flag && !flag2)
			{
				enumerable = enumerable.Except(list);
			}
			FrmPropertyDialogV2 frmPropertyDialogV = new FrmPropertyDialogV2(CurrentCanvas as WPFCadCanvas, enumerable);
			frmPropertyDialogV.Owner = GetParentWindow();
			FrmPropertyDialogV2 frmPropertyDialogV2 = frmPropertyDialogV;
			if (!ShowPropertyDialog(frmPropertyDialogV2))
			{
				return;
			}
			frmPropertyDialogV2.UpdateAllSelectedItems();
		}
		method_2();
		wpfcadCanvas_0.DoInvalidate();
		wpfcadCanvas_0.Focus();
	}

	private static List<IDrawObject> smethod_0(WPFCadCanvas wpfcadCanvas_0)
	{
		return wpfcadCanvas_0.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.JoinTool && idrawObject_0.ObjectType != CommonEnums.eShape.PolyLine).ToList();
	}

	private void method_0(WPFCadCanvas wpfcadCanvas_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine || idrawObject_0.ObjectType == CommonEnums.eShape.JoinTool)
		{
			return;
		}
		wpfcadCanvas_0.DataModel.RemoveSelectedObjects();
		wpfcadCanvas_0.DataModel.AddObjectToSelectedList(idrawObject_0);
		wpfcadCanvas_0.DoInvalidate();
		IShapeParameter shapeParameter = idrawObject_0.ShapeParam.CloneParameter();
		UcDrawingPropertyInputControlBase propertyInputControl = DrawingInputControlHelper.GetPropertyInputControl(idrawObject_0.ObjectType, idrawObject_0.ShapeParam);
		if (propertyInputControl == null)
		{
			return;
		}
		FrmPropertyDialog frmPropertyDialog = new FrmPropertyDialog(propertyInputControl);
		frmPropertyDialog.Owner = GetParentWindow();
		FrmPropertyDialog frmPropertyDialog2 = frmPropertyDialog;
		if (!frmPropertyDialog2.ShowDialog().Value)
		{
			return;
		}
		IShapeParameter updatedShapeParameter = propertyInputControl.GetUpdatedShapeParameter();
		if (updatedShapeParameter != null)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc3)
			{
				ArcParameter arcParameter = updatedShapeParameter as ArcParameter;
				Arc3Parameter arc3Parameter = shapeParameter as Arc3Parameter;
				idrawObject_0.ShapeParam = new Arc3Parameter(arc3Parameter.Arc3Type, arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartAngle, arcParameter.EndAngle, arcParameter.Direction);
				idrawObject_0.ShapeParam.Layer = arc3Parameter.Layer;
			}
			else if (idrawObject_0.ObjectType == CommonEnums.eShape.Spline)
			{
				idrawObject_0.ShapeParam.Points = updatedShapeParameter.Points;
			}
			else if (idrawObject_0.ObjectType == CommonEnums.eShape.Polygon)
			{
				PolygonParameter polygonParameter_ = updatedShapeParameter as PolygonParameter;
				PolygonTool polygon = PolygonTool.GetPolygon(polygonParameter_);
				polygon.ReCalculatePolygonPoints();
				idrawObject_0.ShapeParam = polygon.ShapeParam;
			}
			else
			{
				idrawObject_0.ShapeParam = updatedShapeParameter;
			}
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.DataModel.DeleteSelectedObjects();
			CurrentCanvas.DataModel.AddObject(idrawObject_0);
			wpfcadCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPropertyEdit(idrawObject_0.Id, shapeParameter, idrawObject_0.ShapeParam));
			wpfcadCanvas_0.DoInvalidate();
			wpfcadCanvas_0.Focus();
		}
	}

	private void method_1(WPFCadCanvas wpfcadCanvas_0, IDrawObject idrawObject_0)
	{
		wpfcadCanvas_0.DataModel.RemoveSelectedObjects();
		wpfcadCanvas_0.DataModel.AddObjectToSelectedList(idrawObject_0);
		wpfcadCanvas_0.DoInvalidate();
		TextCommand textCommand = new TextCommand(TextCommand.TextToolsCommandType.TextTool);
		wpfcadCanvas_0.SetCommand(textCommand);
		textCommand.Execute();
	}

	public bool ShowPropertyDialog(FrmPropertyDialogV2 frmPropertyDialogV2_0)
	{
		if (frmPropertyDialogV2_0 == null)
		{
			return false;
		}
		bool value;
		if (!(value = frmPropertyDialogV2_0.ShowDialog().Value))
		{
			if (!frmPropertyDialogV2_0.IsHidden)
			{
				method_2();
			}
			return value;
		}
		return value;
	}

	private void method_2()
	{
		CurrentCanvas.CurrentCommand = null;
		CurrentCanvas.SetCommand(new SelectCommand());
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is DimensionToolV7;
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.JoinTool)
		{
			return idrawObject_0.ObjectType != CommonEnums.eShape.PolyLine;
		}
		return false;
	}
}
