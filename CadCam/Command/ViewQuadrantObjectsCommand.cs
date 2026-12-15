using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class ViewQuadrantObjectsCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1189
	{
		public ViewQuadrantObjectsCommand viewQuadrantObjectsCommand_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.PointInObject(viewQuadrantObjectsCommand_0.CurrentCanvas, unitPoint_0);
		}
	}

	private Quadrant quadrant_0;

	private List<IDrawObject> list_0 = new List<IDrawObject>();

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			Common.ShowMessage(SteelsCAM.Localization.LocalizedText.Get("Cad.CanvasNotFound"), SteelsCAM.Localization.LocalizedText.Get("Cad.QuadrantObjects"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
			{
				method_0(mousePoint);
			}
		}
	}

	private void method_0(UnitPoint unitPoint_1)
	{
		if (!unitPoint_1.IsEmpty)
		{
			if (quadrant_0 == null)
			{
				Common.ShowMessage(SteelsCAM.Localization.LocalizedText.Get("Cad.QuadrantNotFound"), SteelsCAM.Localization.LocalizedText.Get("Cad.QuadrantObjects"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return;
			}
			FrmQuadrantObjectsViewer frmQuadrantObjectsViewer = new FrmQuadrantObjectsViewer(method_3());
			DialogHelper.ShowAvaloniaDialog(null, frmQuadrantObjectsViewer);
			quadrant_0 = null;
		}
	}

	private void method_1(UnitPoint unitPoint_1, Quadrant quadrant_1)
	{
		if (quadrant_0 != null)
		{
			return;
		}
		if (quadrant_1.HasChildQuadrants())
		{
			for (int i = 0; i < quadrant_1.ChildQuadrants.Count; i++)
			{
				if (quadrant_0 != null)
				{
					break;
				}
				method_1(unitPoint_1, quadrant_1.ChildQuadrants[i]);
			}
		}
		else if (method_2(unitPoint_1, quadrant_1))
		{
			quadrant_0 = quadrant_1;
		}
	}

	private bool method_2(UnitPoint unitPoint_1, Quadrant quadrant_1)
	{
		if (!RectangleHelper.IsPointInsideRectangle(quadrant_1.GetBoundingBox(), unitPoint_1))
		{
			return false;
		}
		return quadrant_1.QuadrantDrawingObjects.Keys.Any((IDrawObject idrawObject_0) => idrawObject_0.PointInObject(CurrentCanvas, unitPoint_1));
	}

	private List<IDrawObject> method_3()
	{
		List<IDrawObject> list = quadrant_0.QuadrantDrawingObjects.Keys.ToList();
		RectangleF boundingBox = quadrant_0.GetBoundingBox();
		list.Add(RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingBox.X, boundingBox.Y), boundingBox.Width, boundingBox.Height)));
		return list;
	}

	private void method_4(Quadrant quadrant_1)
	{
		RectangleF boundingBox = quadrant_1.GetBoundingBox();
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingBox.X, boundingBox.Y), boundingBox.Width, boundingBox.Height));
		rectangle.IsSelected = false;
		list_0.Add(rectangle);
		if (quadrant_1.HasChildQuadrants())
		{
			for (int i = 0; i < quadrant_1.ChildQuadrants.Count; i++)
			{
				method_4(quadrant_1.ChildQuadrants[i]);
			}
		}
	}
}
