using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam.Command;

internal static class CadProductionRoles
{
	internal static List<IDrawObject> Targets(IModel model, IReadOnlyCollection<IDrawObject> selected,
		ProductionRole role, bool byLayer)
	{
		var roots = byLayer ? model.ActiveDrawingObjects : selected;
		var layers = selected.Select(shape => shape.DxfLayerName).Where(layer => !string.IsNullOrEmpty(layer))
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		var isMachining = role is ProductionRole.Cut or ProductionRole.Marking;

		return Enumerate(roots)
			.Where(entry => entry.Shape.CanEditInCad && (!byLayer || layers.Contains(entry.Layer)))
			.Where(entry => !isMachining ||
				(CanMachine(entry.Shape) ||
				 role == ProductionRole.Marking && !byLayer && selected.Contains(entry.Shape) && IsMarkableText(entry.Shape)) &&
				(entry.Shape.ProductionRole != ProductionRole.Excluded || !byLayer && selected.Contains(entry.Shape)))
			.Select(entry => entry.Shape)
			.Distinct()
			.ToList();
	}

	internal static bool Assign(IModel model, IReadOnlyCollection<IDrawObject> selected, ProductionRole role, bool byLayer)
	{
		var changed = Targets(model, selected, role, byLayer).Where(shape => shape.EffectiveProductionRole != role).ToList();
		if (changed.Count == 0)
			return false;

		var undo = new UndoRedoOperationMode(changed);
		changed.ForEach(shape => shape.AssignProductionRole(role));
		model.UndoRedoBuffer.AddCommand(undo);
		return true;
	}

	private static bool CanMachine(IDrawObject shape) => !shape.IsDxfHatch && shape is not GuideTool && shape.ObjectType is not
		(CommonEnums.eShape.Text or CommonEnums.eShape.MText or CommonEnums.eShape.Dimension or
		 CommonEnums.eShape.Image or CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Remnant);

	private static bool IsMarkableText(IDrawObject shape) => shape is
		TextTool { TextParam.lstShapePolyLines.Count: > 0 } or
		MTextTool { MTextParam: { ContainsDxfFormatting: false, lstShapePolyLines.Count: > 0 } };

	private static IEnumerable<(IDrawObject Shape, string Layer)> Enumerate(IEnumerable<IDrawObject> shapes,
		string inheritedLayer = null)
	{
		foreach (var shape in shapes)
		{
			if (shape.DxfLayerLocked || shape.IsDxfHidden)
				continue;
			string layer = shape.DxfLayerName ?? inheritedLayer;
			yield return (shape, layer);
			IEnumerable<IDrawObject> children = shape switch
			{
				InsertTool insert => insert.InsertParam.InsertObjects,
				JoinTool join when !shape.IsDxfHatch => join.JointToolParameter.DrawingObjects,
				_ => []
			};
			foreach (var child in Enumerate(children, layer))
				yield return child;
		}
	}
}
