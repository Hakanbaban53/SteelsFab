using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal static class CadProductionRoles
    {
        internal static List<IDrawObject> Targets(IModel model, IReadOnlyCollection<IDrawObject> selected,
            ProductionRole role, bool byLayer)
        {
            IReadOnlyCollection<IDrawObject> roots = byLayer ? model.ActiveDrawingObjects : selected;
            HashSet<string> layers = selected.Select(shape => shape.DxfLayerName).OfType<string>().Where(layer => layer.Length != 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            bool isMachining = role is ProductionRole.Cut or ProductionRole.Marking;

            return [.. Enumerate(roots)
                .Where(entry => entry.Shape.CanEditInCad && (!byLayer || (entry.Layer is { } layer && layers.Contains(layer))))
                .Where(entry => !isMachining ||
                    ((CanMachine(entry.Shape) ||
                     (role == ProductionRole.Marking && !byLayer && selected.Contains(entry.Shape) && IsMarkableText(entry.Shape))) &&
                    (entry.Shape.ProductionRole != ProductionRole.Excluded || (!byLayer && selected.Contains(entry.Shape)))))
                .Select(entry => entry.Shape)
                .Distinct()];
        }

        internal static bool Assign(IModel model, IReadOnlyCollection<IDrawObject> selected, ProductionRole role, bool byLayer)
        {
            List<IDrawObject> changed = [.. Targets(model, selected, role, byLayer).Where(shape => shape.EffectiveProductionRole != role)];
            if (changed.Count == 0)
            {
                return false;
            }

            UndoRedoOperationMode undo = new(changed);
            changed.ForEach(shape => shape.AssignProductionRole(role));
            model.UndoRedoBuffer.AddCommand(undo);
            return true;
        }

        private static bool CanMachine(IDrawObject shape)
        {
            return !shape.IsDxfHatch && shape is not GuideTool && shape.ObjectType is not
            (CommonEnums.EShape.Text or CommonEnums.EShape.MText or CommonEnums.EShape.Dimension or
             CommonEnums.EShape.Image or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Remnant);
        }

        private static bool IsMarkableText(IDrawObject shape)
        {
            return shape is
            TextTool { TextParam.lstShapePolyLines.Count: > 0 } or
            MTextTool { MTextParam: { ContainsDxfFormatting: false, lstShapePolyLines.Count: > 0 } };
        }

        private static IEnumerable<(IDrawObject Shape, string? Layer)> Enumerate(IEnumerable<IDrawObject> shapes,
            string? inheritedLayer = null)
        {
            foreach (IDrawObject shape in shapes)
            {
                if (shape.DxfLayerLocked || shape.IsDxfHidden)
                {
                    continue;
                }

                string? layer = shape.DxfLayerName ?? inheritedLayer;
                yield return (shape, layer);
                IEnumerable<IDrawObject> children = shape switch
                {
                    InsertTool insert => insert.InsertParam.InsertObjects,
                    JoinTool join when !shape.IsDxfHatch => join.JointToolParameter.DrawingObjects,
                    _ => []
                };
                foreach ((IDrawObject Shape, string? Layer) child in Enumerate(children, layer))
                {
                    yield return child;
                }
            }
        }
    }
}
