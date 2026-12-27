using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Controls;
using Avalonia.Input.TextInput;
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
    /// <summary>The size and place of the one selected shape, changed by typing.</summary>
    internal sealed class CadInspector : Border
    {
        private enum Field { Width, Height, Radius, Diameter, Length, Angle, X, Y }

        private readonly TextBlock title = new() { Classes = { "drawing-input-label" }, FontSize = 14 };
        private readonly WrapPanel fields = new();
        private CadCanvas? canvas;
        private IDrawObject? shape;

        protected override Type StyleKeyOverride => typeof(Border);

        public CadInspector()
        {
            Classes.Add("drawing-input-border");
            Padding = new Avalonia.Thickness(6);
            IsVisible = false;
            Child = new StackPanel { Children = { title, fields } };
        }

        /// <summary>Follows the selection; a value still being typed is left alone.</summary>
        public void Follow(CadCanvas source)
        {
            canvas = source;
            IDrawObject? selected = source.CurrentCommand is SelectCommand or NoneCommand && source.DataModel.SelectedCount == 1
                ? source.DataModel.SelectedObjects.First()
                : null;
            (Field Field, double Value)[] values = selected is { CanEditInCad: true } ? Values(selected) : [];
            if (values.Length == 0)
            {
                shape = null;
                IsVisible = false;
                return;
            }

            if (selected != shape)
            {
                shape = selected;
                // A rounded rectangle is a joined contour, and still reads as a rectangle here.
                CommonEnums.EShape kind = values.Any(value => value.Field == Field.Radius) ? CommonEnums.EShape.Rectangle : shape!.ObjectType;
                title.Text = source.GetStatusBarMessage(kind.ToString().ToUpperInvariant());
                fields.Children.Clear();
                foreach ((Field field, _) in values)
                {
                    fields.Children.Add(Row(shape!, field));
                }
            }

            for (int i = 0; i < values.Length; i++)
            {
                TextBox box = (TextBox)((StackPanel)fields.Children[i]).Children[1];
                if (!box.IsFocused || box.Text == (string?)box.Tag)
                {
                    box.Text = Math.Round(values[i].Value, 3).ToString(source.CurrentUICulture);
                    box.Tag = box.Text;
                }
            }
            IsVisible = true;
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

        private StackPanel Row(IDrawObject owner, Field field)
        {
            TextBox box = new() { Name = $"inspector{field}", Classes = { "drawing-input-number" } };
            TextInputOptions.SetContentType(box, TextInputContentType.Number);
            box.AddHandler(NumberStepping.SteppedEvent, (_, _) => Commit(box, owner, field));
            box.LostFocus += (_, _) => Commit(box, owner, field);
            box.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    Commit(box, owner, field);
                    box.SelectAll();
                    e.Handled = true;
                }
            };
            TextBlock label = new()
            {
                Classes = { "drawing-input-label" },
                Width = 66,
                Text = field is Field.X or Field.Y ? field.ToString() : LocalizedText.Get($"Properties.{field}", CultureInfo.CurrentUICulture)
            };
            return new StackPanel { Orientation = Orientation.Horizontal, Children = { label, box } };
        }

        private void Commit(TextBox box, IDrawObject owner, Field field)
        {
            // A box left over from another selection must not write to the new one.
            if (box.Text == (string?)box.Tag || canvas is not { } source || owner != shape)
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
            Apply(source, owner, field, value);
            Follow(source);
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
            canvas.DataModel.UpdateRTree();
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoDrawingPropertyEdit([shape.Id], [before], [after]));
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DoInvalidate();
        }
    }
}
