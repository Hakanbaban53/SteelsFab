using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class PartSelectionHelper
{
	[CompilerGenerated]
	private sealed class Class1307
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == idrawObject_0.Id;
		}
	}

	public static bool IsCommandEligible(ICommand icommand_0)
	{
		if (icommand_0 is CutEdgeNotCutEdgeCommand)
		{
			return true;
		}
		return false;
	}

	public static void ChangeSelectionMode(CommonEnums.SelectionMode selectionMode_0, ICommand icommand_0)
	{
		if (icommand_0 != null && IsCommandEligible(icommand_0))
		{
			smethod_1(selectionMode_0, icommand_0);
		}
	}

	public static List<IDrawObject> SelectEdgesOnlyForCutedgeNoCutEdge(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
	{
		if (wpfcamCanvas_0 != null && wpfcamCanvas_0.SelectionRectangle != null)
		{
			List<IDrawObject> list_ = null;
			RectangleF rectangleF_ = RectangleF.Empty;
			List<IDrawObject> list_2 = new List<IDrawObject>();
			smethod_0(wpfcamCanvas_0, unitPoint_0, ref list_, ref rectangleF_);
			if (!list_.IsNullOrEmpty())
			{
				foreach (IDrawObject item in list_)
				{
					CAMShapeTool cAMShapeTool = item as CAMShapeTool;
					HandleRectangleSelectionWithEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList(), rectangleF_, ref list_2);
					foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
					{
						List<IDrawObject> list_3 = closedShapeInnerObject.CloseShapeParam.DrawingObjects.ToList();
						HandleRectangleSelectionWithEdges(list_3, rectangleF_, ref list_2);
					}
				}
			}
			else
			{
				list_2.Clear();
			}
			return list_2;
		}
		return null;
	}

	private static void smethod_0(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, ref List<IDrawObject> list_0, ref RectangleF rectangleF_0)
	{
		if (wpfcamCanvas_0.SelectionRectangle != null)
		{
			rectangleF_0 = wpfcamCanvas_0.SelectionRectangle.ScreenRect();
			RectangleF selection = wpfcamCanvas_0.SelectionRectangle.Selection(wpfcamCanvas_0);
			_ = wpfcamCanvas_0.SelectionRectangle.Type;
			list_0 = wpfcamCanvas_0.DataModel.GetHitObjects(selection, CommonEnums.SelectionRectangleType.RightToLeft, isSearchInnerEdgeInRange: true).ToList();
		}
	}

	private static void smethod_1(CommonEnums.SelectionMode selectionMode_0, ICommand icommand_0)
	{
		if (icommand_0 is CutEdgeNotCutEdgeCommand)
		{
			(icommand_0 as CutEdgeNotCutEdgeCommand).SetSelectionMode(selectionMode_0);
		}
	}

	public static void HandleRectangleSelectionWithEdges(List<IDrawObject> list_0, RectangleF rectangleF_0, ref List<IDrawObject> list_1)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject idrawObject_0 = list_0[i];
			if (!idrawObject_0.GetBoundingRect().IntersectsWith(rectangleF_0))
			{
				continue;
			}
			Envelope envelope = new Envelope(rectangleF_0.X, rectangleF_0.Y, rectangleF_0.Right, rectangleF_0.Bottom);
			Envelope envelope2 = idrawObject_0.GetEnvelope();
			if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(idrawObject_0, envelope) || envelope.method_1(envelope2))
			{
				if (!list_1.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id))
				{
					list_1.Add(idrawObject_0);
				}
				else
				{
					list_1.Remove(idrawObject_0);
				}
			}
		}
	}
}
