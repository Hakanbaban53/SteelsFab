using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    internal sealed class CamSheetDocument
    {
        public const double DefaultWidth = SheetInfo.DefaultWidth;
        public const double DefaultHeight = SheetInfo.DefaultHeight;
        private readonly SheetInfo sheet;

        private CamSheetDocument(SheetInfo sheet)
        {
            this.sheet = sheet;
            RefreshGeometry();
        }

        [MemberNotNull(nameof(Entities))]
        private void RefreshGeometry()
        {
            Entities = [.. new[] { sheet.ActiveLayer, sheet.InformerLayer, sheet.DimensionLayer }
                .Where(layer => layer != null)
                .SelectMany(layer => (layer ?? throw new UnreachableException("layer has no value.")).Objects)
                .SelectMany(shape => (shape ?? throw new InvalidDataException("The NEST sheet contains an empty shape.")).GetSheetGeometry())];
        }

        public double Width => sheet.SheetSize.Width;
        public double Height => sheet.SheetSize.Height;
        public bool IsDirty { get; private set; }
        public int ReplicationCount => sheet.ReplicationCount;
        public IReadOnlyList<IPartInfo> Parts => sheet.PartsColletion is { } parts ? parts : Array.Empty<IPartInfo>();
        public UnitPoint Origin => sheet.OriginPoint;
        public bool CanUndo => CanApply(sheet.UndoRedoBuffer?.GetLastUndoCommand());
        public bool CanRedo => CanApply(sheet.UndoRedoBuffer?.GetLastRedoCommand());
        internal SheetMargins? Margins => sheet.SheetMargins;
        internal IReadOnlyList<EntityObject> Entities { get; private set; }
        private IEnumerable<CAMShapeTool> PlacedParts => (sheet.ActiveLayer?.Objects ?? []).OfType<CAMShapeTool>();

        public SheetMargins GetMargins()
        {
            return CopyMargins(Margins);
        }

        private static SheetMargins CopyMargins(SheetMargins? margins)
        {
            return new()
            {
                Left = margins?.Left ?? SheetInfo.DefaultMargin,
                Top = margins?.Top ?? SheetInfo.DefaultMargin,
                Right = margins?.Right ?? SheetInfo.DefaultMargin,
                Bottom = margins?.Bottom ?? SheetInfo.DefaultMargin
            };
        }

        public UnitPoint GetUsedSize()
        {
            CloseShapeTool[] outlines = [.. PlacedParts
                .Select(part => part.CAMShapeParam.ClosedShapeOuterLayer)
                .OfType<CloseShapeTool>()];
            if (outlines.Length == 0)
            {
                return new UnitPoint(0, 0);
            }

            double maxX = 0, maxY = 0;
            foreach (BoundingRectangle bounds in outlines.SelectMany(contour => contour.GetSheetGeometry()).Select(DxfGeometry.Bounds))
            {
                maxX = Math.Max(maxX, bounds.Max.X);
                maxY = Math.Max(maxY, bounds.Max.Y);
            }
            return new UnitPoint(Math.Round(maxX, 3) + (Margins?.Right ?? 0), Math.Round(maxY, 3) + (Margins?.Top ?? 0));
        }

        public static CamSheetDocument Read(Stream stream, CancellationToken cancellationToken = default)
        {
            return new(NativeDrawingFile.ReadSheet(stream, cancellationToken));
        }

        public static CamSheetDocument Create(string name, double width, double height, CamSheetDocument? template = null)
        {
            return !TrySize(width, height, out SizeF size)
                ? throw new ArgumentOutOfRangeException(nameof(width), "Sheet dimensions must be finite and positive.")
                : new CamSheetDocument(new SheetInfo
                {
                    FileName = name,
                    SheetSize = size,
                    ReplicationCount = 1,
                    DistanceBetweenShapes = template?.sheet.DistanceBetweenShapes ?? SheetInfo.DefaultPartSpacing,
                    SheetMargins = CopyMargins(template?.Margins),
                    ActiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, true),
                    InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, false),
                    InactiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.InActiveLayer, false),
                    DimensionLayer = new DrawingLayer(CommonEnums.CanvasLayers.DimensionLayer, true)
                })
                { IsDirty = true };
        }

        public bool TryResize(double width, double height)
        {
            if (!TrySize(width, height, out SizeF size))
            {
                return false;
            }

            if (size != sheet.SheetSize)
            {
                sheet.SheetSize = size;
                IsDirty = true;
            }
            return true;
        }

        public static bool AreValidMargins(SheetMargins margins)
        {
            return margins != null
            && IsValidMargin(margins.Top) && IsValidMargin(margins.Bottom)
            && IsValidMargin(margins.Left) && IsValidMargin(margins.Right);
        }

        private static bool IsValidMargin(double value)
        {
            return value is >= 0 and <= float.MaxValue;
        }

        public bool FitsWithMargins(SheetMargins margins)
        {
            if (margins is null || !AreValidMargins(margins))
            {
                return false;
            }

            UnitPoint shift = MarginOffset(GetMargins(), margins);
            foreach (CloseShapeTool contour in PlacedParts.SelectMany(PartOutlines))
            {
                foreach (BoundingRectangle bounds in contour.GetSheetGeometry().Select(DxfGeometry.Bounds))
                {
                    if (bounds.Min.X + shift.XWhole < margins.Left || bounds.Max.X + shift.XWhole > Width - margins.Right
                        || bounds.Min.Y + shift.YWhole < margins.Top || bounds.Max.Y + shift.YWhole > Height - margins.Bottom)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static IEnumerable<CloseShapeTool> PartOutlines(CAMShapeTool part)
        {
            CAMShapeParameter parameters = part.CAMShapeParam;
            if (parameters.ClosedShapeOuterLayer is { } outer)
            {
                yield return outer;
                foreach (CloseShapeTool contour in outer.StoredBevelContours())
                {
                    yield return contour;
                }
            }
            foreach (CloseShapeTool contour in parameters.ClosedShapeInnerObjects.SelectMany(inner => inner.StoredBevelContours()))
            {
                yield return contour;
            }
        }

        public bool TrySetMargins(SheetMargins margins, bool allowOutside = false)
        {
            if (!AreValidMargins(margins))
            {
                return false;
            }

            SheetMargins previous = GetMargins();
            ArgumentNullException.ThrowIfNull(margins);
            if ((previous.Left, previous.Top, previous.Right, previous.Bottom) == (margins.Left, margins.Top, margins.Right, margins.Bottom))
            {
                return true;
            }

            if (!allowOutside && !FitsWithMargins(margins))
            {
                return false;
            }

            List<IUndoRedoBase> commands = [];
            CAMShapeTool[] parts = [.. PlacedParts.Distinct()];
            UnitPoint shift = MarginOffset(previous, margins);
            if (parts.Length != 0 && (shift.XWhole != 0 || shift.YWhole != 0))
            {
                commands.Add(new UndoRedoMove(shift, parts));
            }

            commands.AddRange(UndoRedoSheetMargin.Changes(previous, margins));
            UndoRedoBunch edit = new(commands);
            _ = Apply(edit, undo: false);
            (sheet.UndoRedoBuffer ??= new UndoRedoBuffer()).AddCommand(edit);
            return true;
        }

        private static UnitPoint MarginOffset(SheetMargins previous, SheetMargins next)
        {
            return new(next.Left - previous.Left, next.Top - previous.Top);
        }

        public bool Undo()
        {
            return sheet.UndoRedoBuffer?.TryApply(true, command => Apply(command, undo: true)) == true;
        }

        public bool Redo()
        {
            return sheet.UndoRedoBuffer?.TryApply(false, command => Apply(command, undo: false)) == true;
        }

        private static bool CanApply(IUndoRedoBase? command)
        {
            return command is UndoRedoSheetMargin or UndoRedoMove
            || (command is UndoRedoBunch group && group.Commands.Count > 0
                && group.Commands.All(item => item is UndoRedoSheetMargin or UndoRedoMove));
        }

        private bool Apply(IUndoRedoBase command, bool undo)
        {
            if (!CanApply(command))
            {
                return false;
            }

            SheetMargins margins = GetMargins();
            IEnumerable<IUndoRedoBase> commands = command is UndoRedoBunch group
                ? (undo ? group.Commands.Reverse() : group.Commands) : [command];
            foreach (IUndoRedoBase item in commands)
            {
                if (item is UndoRedoSheetMargin margin)
                {
                    margin.Apply(margins, undo);
                }
                else if (item is UndoRedoMove move)
                {
                    move.Apply(undo);
                }
            }
            sheet.SheetMargins = margins;
            RefreshGeometry();
            IsDirty = true;
            return true;
        }

        public void Save(string path)
        {
            NativeDrawingFile.SaveSheet(path, sheet);
            IsDirty = false;
        }

        private static bool TrySize(double width, double height, out SizeF size)
        {
            size = new SizeF((float)width, (float)height);
            return float.IsFinite(size.Width) && float.IsFinite(size.Height) && size.Width > 0 && size.Height > 0;
        }

        public static bool IsSheetPath(string path)
        {
            return string.Equals(Path.GetExtension(path), ".nest", StringComparison.OrdinalIgnoreCase);
        }
    }
}
