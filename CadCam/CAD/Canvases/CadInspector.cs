using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Controls;
using Avalonia.Input.TextInput;
using Avalonia.Markup.Xaml.MarkupExtensions;
using SteelsFab.Appearance;
using Avalonia.Layout;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>Editable size, position and plate/hole relations of the selection.</summary>
    internal sealed class CadInspector : Border
    {
        private enum Field { Width, Height, Radius, Diameter, Length, Angle, X, Y, Left, Right, Top, Bottom, Across, Down }

        // In the order of CadAlign.
        private static readonly string[] AlignmentIcons =
            ["align-left", "align-center", "align-right", "spread-across", "align-top", "align-middle", "align-bottom", "spread-down"];

        private readonly TextBlock title = new() { Classes = { "drawing-input-label" }, FontSize = 14 };
        private readonly WrapPanel fields = new();
        private readonly List<TextBox> boxes = [];
        private CadCanvas? canvas;
        private List<IDrawObject> shapes = [];
        private Field[] shownFields = [];
        private CadCanvas? relationCanvas;
        private long relationRevision = -1;
        private List<IDrawObject> relationSelection = [];
        private CadHoleRelations? cachedRelations;
        private bool docked;
        private bool phone;

        /// <summary>The phone puts the values side by side, so that they stay in sight above the drawer's edge.</summary>
        internal bool IsPhone
        {
            get => phone;
            set
            {
                if (phone == value)
                {
                    return;
                }
                phone = value;
                shapes = [];
                Arrange();
            }
        }

        protected override Type StyleKeyOverride => typeof(Border);

        public CadInspector()
        {
            IsVisible = false;
            Arrange();
        }

        /// <summary>Whether the values stand in the side panel, which names the selection itself, instead of over the drawing.</summary>
        public bool IsDocked
        {
            get => docked;
            set
            {
                docked = value;
                shapes = [];
                Arrange();
            }
        }

        private void Arrange()
        {
            Classes.Set("drawing-input-border", !docked);
            Margin = new Avalonia.Thickness(docked ? 0 : 8);
            Padding = new Avalonia.Thickness(docked ? 0 : 6);
            MaxWidth = double.PositiveInfinity;
            HorizontalAlignment = HorizontalAlignment.Stretch;
            VerticalAlignment = VerticalAlignment.Top;
            fields.Children.Clear();
            boxes.Clear();
            (fields.Parent as Panel)?.Children.Clear();
            Child = docked ? null : new StackPanel { Children = { title, fields } };
        }

        /// <summary>Follows the selection; a value still being typed is left alone.</summary>
        public void Follow(CadCanvas source)
        {
            canvas = source;
            bool selecting = source.CurrentCommand is SelectCommand or NoneCommand;
            // The side panel keeps its place while a command works on the selection, but takes no values then.
            List<IDrawObject> selected = selecting || docked ? [.. source.DataModel.SelectedObjects] : [];
            (Field Field, double Value)[] values = selected.Count == 1 && selected[0].CanEditInCad ? Values(selected[0])
                : EqualDiameter(selected) is { } diameter ? [(Field.Diameter, diameter)]
                : docked && SelectionResize.CanResize(selected) ? Together(source, selected) : [];
            if (docked && ReadRelations(source, selected) is { } relations)
            {
                values = [.. values, .. relations.Values.Select(entry => (Enum.Parse<Field>(entry.Relation.ToString()), entry.Value))];
            }
            if (values.Length == 0)
            {
                shapes = [];
                IsVisible = false;
                return;
            }

            Field[] nextFields = [.. values.Select(value => value.Field)];
            if (!selected.SequenceEqual(shapes) || !nextFields.SequenceEqual(shownFields))
            {
                shapes = selected;
                // A rounded rectangle is a joined contour, and still reads as a rectangle here.
                CommonEnums.EShape kind = values.Any(value => value.Field == Field.Radius) ? CommonEnums.EShape.Rectangle : shapes[0].ObjectType;
                title.Text = source.GetStatusBarMessage(kind.ToString().ToUpperInvariant());
                shownFields = nextFields;
                ShowFields(nextFields);
            }

            if (shapes.Count > 1 && EqualDiameter(shapes) is { } equalDiameter)
            {
                title.Text = EqualHolesText(shapes.Count, equalDiameter, source.CurrentUICulture);
            }

            IsEnabled = selecting;
            for (int i = 0; i < values.Length; i++)
            {
                TextBox box = boxes[i];
                if (!box.IsFocused || box.Text == (string?)box.Tag)
                {
                    box.Text = Math.Round(values[i].Value, 3).ToString(source.CurrentUICulture);
                    box.Tag = box.Text;
                }
            }
            IsVisible = true;
        }

        private CadHoleRelations? ReadRelations(CadCanvas source, List<IDrawObject> selected)
        {
            long revision = source.DataModel.UndoRedoBuffer.GeometryRevision;
            if (relationCanvas != source || relationRevision != revision || !selected.SequenceEqual(relationSelection))
            {
                relationCanvas = source;
                relationRevision = revision;
                relationSelection = selected;
                cachedRelations = selected.All(shape => shape.ShapeParam is CircleParameter)
                    ? CadHoleRelations.Read(source.DataModel.ActiveDrawingObjects, selected) : null;
            }
            return cachedRelations;
        }

        /// <summary>The diameter that several selected circles share.</summary>
        internal static double? EqualDiameter(IReadOnlyList<IDrawObject> selected)
        {
            return selected.Count > 1 && selected[0].ShapeParam is CircleParameter first &&
                selected.All(shape => shape is { CanEditInCad: true, ShapeParam: CircleParameter circle } &&
                    Math.Abs(circle.Radius - first.Radius) < 0.0005)
                ? first.Radius * 2
                : null;
        }

        internal static string EqualHolesText(int count, double diameter, CultureInfo culture)
        {
            return $"{count} × Ø{Math.Round(diameter, 2).ToString(culture)}";
        }

        private void ShowFields(Field[] shown)
        {
            boxes.Clear();
            fields.Children.Clear();
            if (phone)
            {
                ShowPhoneFields(shown);
                return;
            }
            if (!docked)
            {
                fields.Children.AddRange(shown.Select(field => Row(shapes, field)));
                return;
            }

            StackPanel sections = new();
            _ = AddAlignment(sections);
            if (shown.Any(field => field is not (Field.X or Field.Y) && !IsRelation(field)))
            {
                sections.Children.Add(CadSidePanel.Heading("CadPanel.Size"));
            }
            foreach (Field field in shown.Where(field => field is not (Field.X or Field.Y) && !IsRelation(field)))
            {
                TextBox box = Box(shapes, field);
                TextBlock label = Label(field);
                DockPanel.SetDock(box, Dock.Right);
                sections.Children.Add(new DockPanel { Children = { box, label } });
            }

            if (shown.Contains(Field.X))
            {
                sections.Children.Add(CadSidePanel.Heading("CadPanel.Position"));
                foreach (Field field in new[] { Field.X, Field.Y })
                {
                    TextBox box = Box(shapes, field);
                    DockPanel.SetDock(box, Dock.Right);
                    sections.Children.Add(new DockPanel { Children = { box, Label(field) } });
                }
            }

            (string Key, Field[] Fields)[] groups =
            [
                ("CadRelation.Edges", [Field.Left, Field.Right, Field.Top, Field.Bottom]),
                ("CadRelation.Between", [Field.Across, Field.Down])
            ];
            foreach ((string key, Field[] group) in groups)
            {
                if (!group.Any(shown.Contains))
                {
                    if (key == "CadRelation.Between" && shapes.Count > 1 && shown.Any(IsRelation))
                    {
                        sections.Children.Add(CadSidePanel.Heading(key));
                        sections.Children.Add(new TextBlock
                        {
                            Classes = { "drawing-input-label" },
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                            Text = LocalizedText.Get("CadRelation.LayoutHint", CultureInfo.CurrentUICulture)
                        });
                    }
                    continue;
                }
                sections.Children.Add(CadSidePanel.Heading(key));
                foreach (Field field in group.Where(shown.Contains))
                {
                    TextBox box = Box(shapes, field);
                    DockPanel.SetDock(box, Dock.Right);
                    sections.Children.Add(new DockPanel { Children = { box, Label(field) } });
                }
            }

            Child = sections;
        }

        private void ShowPhoneFields(Field[] shown)
        {
            // Keep the value/box order used by Follow; only their visual positions change.
            Dictionary<Field, TextBox> inputs = shown.ToDictionary(field => field, field => Box(shapes, field));
            SideBySidePanel sections = new();
            StackPanel own = new() { Children = { CadSidePanel.Heading("CadPanel.Size") } };
            sections.Children.Add(own);
            Field[] size = [.. shown.Where(field => field is not (Field.X or Field.Y) && !IsRelation(field))];
            Field[] position = [.. shown.Where(field => field is Field.X or Field.Y)];
            Field[][] rows = size.Length == 1 ? [[.. size, .. position]] : [size, position];
            foreach (Field[] row in rows)
            {
                AddPhoneRow(own, row, inputs);
            }

            StackPanel relations = new();
            (string Key, Field[] Fields)[] groups =
            [
                ("CadRelation.Edges", [Field.Left, Field.Right, Field.Top, Field.Bottom]),
                ("CadRelation.Between", [Field.Across, Field.Down])
            ];
            foreach ((string key, Field[] group) in groups)
            {
                Field[] row = [.. group.Where(shown.Contains)];
                if (row.Length > 0)
                {
                    relations.Children.Add(CadSidePanel.Heading(key));
                    AddPhoneRow(relations, row, inputs);
                }
            }

            StackPanel alignment = new();
            if (AddAlignment(alignment))
            {
                sections.Children.Add(alignment);
            }

            if (relations.Children.Count > 0)
            {
                sections.Children.Add(relations);
            }

            Child = sections;
        }

        /// <summary>Buttons that line up the selected pieces, when there are several.</summary>
        private bool AddAlignment(StackPanel sections)
        {
            int pieces = SelectionResize.CanResize(shapes) ? DrawingParts.Pieces(shapes).Count : 0;
            if (pieces < 2)
            {
                return false;
            }

            // Left stays left in languages that are read from the right.
            UniformGrid buttons = new() { Columns = 4, FlowDirection = Avalonia.Media.FlowDirection.LeftToRight };
            foreach (CadAlign how in Enum.GetValues<CadAlign>())
            {
                string text = LocalizedText.GetRequired($"CadAlign.{how}", CultureInfo.CurrentUICulture);
                AvaloniaCommandIcon icon = new() { IconName = AlignmentIcons[(int)how], Width = 20, Height = 20 };
                _ = icon.Bind(AvaloniaCommandIcon.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
                Button button = new()
                {
                    Name = $"align{how}",
                    Content = icon,
                    IsEnabled = pieces >= CadAlignment.Needed(how),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Classes = { "part-row", "align" }
                };
                ToolTip.SetTip(button, text);
                AutomationProperties.SetName(button, text);
                button.Click += (_, _) =>
                {
                    if (canvas is { } source)
                    {
                        CadAlignment.Apply(source, how);
                        Follow(source);
                    }
                };
                buttons.Children.Add(button);
            }

            sections.Children.AddRange([CadSidePanel.Heading("CadPanel.Align"), buttons]);
            return true;
        }

        private static void AddPhoneRow(StackPanel sections, Field[] row, Dictionary<Field, TextBox> inputs)
        {
            if (row.Length == 0)
            {
                return;
            }

            UniformGrid grid = new() { Rows = 1 };
            foreach (Field field in row)
            {
                TextBox box = inputs[field];
                box.MinWidth = 0;
                box.MaxWidth = double.PositiveInfinity;
                box.MinHeight = 40;
                box.HorizontalAlignment = HorizontalAlignment.Stretch;
                TextBlock label = Label(field);
                label.FontSize = 11;
                label.FontWeight = Avalonia.Media.FontWeight.Normal;
                label.TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis;
                grid.Children.Add(new StackPanel { Children = { label, box } });
            }

            sections.Children.Add(grid);
        }

        private static bool IsRelation(Field field)
        {
            return field >= Field.Left;
        }

        /// <summary>A plate that leans with its holes keeps the size of its own sides.</summary>
        private static (Field Field, double Value)[] Together(CadCanvas canvas, IReadOnlyList<IDrawObject> shapes)
        {
            RectangleF bounds = RectangleHelper.GetExactBounds(shapes);
            (double width, double height) = canvas.FrameOf(shapes).Size;
            return [(Field.Width, width), (Field.Height, height), (Field.X, bounds.X), (Field.Y, bounds.Y)];
        }

        private static (Field Field, double Value)[] Values(IDrawObject shape)
        {
            bool upright = RoundedRectangle.TryRead(shape, out RectangleF outline, out double radius);
            if (upright && shape is JoinTool)
            {
                return [(Field.Width, outline.Width), (Field.Height, outline.Height), (Field.Radius, radius), (Field.X, outline.X), (Field.Y, outline.Y)];
            }

            switch (shape.ShapeParam)
            {
                case RectangleParameter rectangle:
                    RectangleF bounds = shape.GetBoundingRectWOThreshold();
                    (Field, double)[] corners = upright ? [(Field.Radius, 0)] : [];
                    return [(Field.Width, rectangle.BrowsableWidth), (Field.Height, rectangle.BrowsableHeight), .. corners, (Field.X, bounds.X), (Field.Y, bounds.Y)];
                case CircleParameter circle:
                    return [(Field.Diameter, circle.Radius * 2), (Field.X, circle.CenterPoint.X), (Field.Y, circle.CenterPoint.Y)];
                case LineParameter line:
                    return [(Field.Length, line.Length), (Field.Angle, line.Angle), (Field.X, line.StartPoint.X), (Field.Y, line.StartPoint.Y)];
                default:
                    return [];
            }
        }

        private StackPanel Row(List<IDrawObject> owners, Field field)
        {
            TextBlock label = Label(field);
            label.Width = 66;
            return new StackPanel { Orientation = Orientation.Horizontal, Children = { label, Box(owners, field) } };
        }

        private static TextBlock Label(Field field)
        {
            return new TextBlock
            {
                Classes = { "drawing-input-label" },
                Text = field is Field.X or Field.Y ? field.ToString() :
                    LocalizedText.Get($"{(IsRelation(field) ? "CadRelation" : "Properties")}.{field}", CultureInfo.CurrentUICulture)
            };
        }

        private TextBox Box(List<IDrawObject> owners, Field field)
        {
            TextBox box = new() { Name = $"inspector{field}", Classes = { "drawing-input-number" } };
            TextInputOptions.SetContentType(box, TextInputContentType.Number);
            box.AddHandler(NumberStepping.SteppedEvent, (_, _) => Commit(box, owners, field));
            box.LostFocus += (_, _) => Commit(box, owners, field);
            box.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    Commit(box, owners, field);
                    box.SelectAll();
                    e.Handled = true;
                }
            };
            boxes.Add(box);
            return box;
        }

        private void Commit(TextBox box, List<IDrawObject> owners, Field field)
        {
            // A box left over from another selection must not write to the new one.
            if (box.Text == (string?)box.Tag || canvas is not { } source || owners != shapes)
            {
                return;
            }

            bool size = field is Field.Width or Field.Height or Field.Diameter or Field.Length;
            if (!DoubleProperty.TryParseTyped(box.Text, out double value) || (size && value <= 0) || (field == Field.Radius && value < 0))
            {
                box.Text = (string?)box.Tag;
                return;
            }

            box.Tag = box.Text;
            if (IsRelation(field))
            {
                CadHoleRelations? relations = ReadRelations(source, owners);
                if (relations != null && relations.TryEdit(Enum.Parse<CadRelation>(field.ToString()), value, out List<IShapeParameter> after))
                {
                    List<IShapeParameter> before = [.. owners.Select(shape => shape.ShapeParam)];
                    for (int i = 0; i < owners.Count; i++)
                    {
                        owners[i].ShapeParam = after[i];
                        owners[i].UpdateInRTree();
                    }
                    Record(source, owners, before, after);
                }
            }
            else if (owners.Count > 1 && field == Field.Diameter)
            {
                ApplyDiameter(source, owners, value);
            }
            else if (owners.Count > 1)
            {
                ApplyTogether(source, owners, field, value);
            }
            else
            {
                Apply(source, owners[0], field, value);
            }

            Follow(source);
        }

        /// <summary>Moves the shapes together, or scales them evenly so that holes stay round.</summary>
        private static void ApplyTogether(CadCanvas canvas, List<IDrawObject> shapes, Field field, double value)
        {
            RectangleF bounds = RectangleHelper.GetExactBounds(shapes);
            double now = Together(canvas, shapes).First(entry => entry.Field == field).Value;
            if (field is Field.X or Field.Y)
            {
                canvas.ReplaceShapes(shapes, [.. CadAlignment.Moved(shapes, field == Field.X ? new UnitPoint(value - now, 0) : new UnitPoint(0, value - now))]);
            }
            else if (now > 0)
            {
                canvas.ReplaceShapes(shapes, ScaleCommand.ScaleShapes(shapes, new UnitPoint(bounds.X, bounds.Y), value / now, value / now));
            }
        }

        private static void ApplyDiameter(CadCanvas canvas, List<IDrawObject> circles, double diameter)
        {
            List<IShapeParameter> before = [.. circles.Select(circle => circle.ShapeParam)];
            List<IShapeParameter> after = [.. before.Select(parameter => parameter.CloneParameter())];
            for (int i = 0; i < circles.Count; i++)
            {
                ((CircleParameter)after[i]).Radius = diameter / 2;
                circles[i].ShapeParam = after[i];
                circles[i].UpdateInRTree();
            }

            Record(canvas, circles, before, after);
        }

        private static void Apply(CadCanvas canvas, IDrawObject shape, Field field, double value)
        {
            // A radius, and any change to a rounded rectangle, builds the contour anew.
            if ((field == Field.Radius || shape is JoinTool) && RoundedRectangle.TryRead(shape, out RectangleF outline, out double radius))
            {
                RectangleF next = new(field == Field.X ? value : outline.X, field == Field.Y ? value : outline.Y,
                    field == Field.Width ? value : outline.Width, field == Field.Height ? value : outline.Height);
                canvas.ReplaceShape(shape, RoundedRectangle.Create(next, field == Field.Radius ? value : radius, shape));
                return;
            }

            // Edit a copy so that undo keeps the untouched original.
            IShapeParameter before = shape.ShapeParam;
            IShapeParameter after = before.CloneParameter();
            shape.ShapeParam = after;
            if (field is Field.X or Field.Y)
            {
                double current = Values(shape).First(entry => entry.Field == field).Value;
                shape.Move(field == Field.X ? new UnitPoint(value - current, 0) : new UnitPoint(0, value - current));
            }
            else if (after is RectangleParameter rectangle)
            {
                if (field == Field.Width)
                {
                    rectangle.BrowsableWidth = value;
                }
                else
                {
                    rectangle.BrowsableHeight = value;
                }
            }
            else if (after is CircleParameter circle)
            {
                circle.Radius = value / 2;
            }
            else if (after is LineParameter line)
            {
                double angle = field == Field.Angle ? value : line.Angle;
                double length = field == Field.Length ? value : line.Length;
                line.EndPoint = HitUtil.LineEndpointFloating(line.StartPoint, ConversionHelper.DegressToRadians(angle), length, roundToWhole: false);
            }

            shape.ShapeParam = after;
            shape.UpdateInRTree();
            Record(canvas, [shape], [before], [after]);
        }

        /// <summary>One undo step for the change.</summary>
        private static void Record(CadCanvas canvas, List<IDrawObject> changed, List<IShapeParameter> before, List<IShapeParameter> after)
        {
            canvas.DataModel.UpdateRTree();
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoDrawingPropertyEdit([.. changed.Select(shape => shape.Id)], before, after));
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DoInvalidate();
        }
    }
}
