using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Controls.NumericTextBox;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmInputDialogV2 : Window
{
	private readonly List<Field> fields = new();
	private readonly List<Expander> groups = new();
	private TextBox lastEditor;

	public object SelectedObject { get; }
	internal bool Accepted { get; private set; }

	public FrmInputDialogV2() => InitializeComponent();

	public FrmInputDialogV2(object inputParameter, bool showMouseInput, bool showSheetHeading) : this()
	{
		SelectedObject = inputParameter;
		DataContext = inputParameter;
		epdMouseInput.IsVisible = showMouseInput;
		if (showSheetHeading)
		{
			sheetHeading.IsVisible = true;
			MinWidth = Width;
			SizeToContent = SizeToContent.WidthAndHeight;
		}
		if (inputParameter != null)
			InitializeInputParameters(inputParameter, showSheetHeading);
		pnlRight.IsVisible = pnlRight.Children.Count != 0;
	}

	private void InitializeInputParameters(object inputParameter, bool showSheetHeading)
	{
		var type = inputParameter.GetType();
		var members = type.GetProperties().Cast<MemberInfo>()
			.Concat(type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic))
			.Where(FrmInputDialogV2Helper.IsValidMember);
		foreach (var category in members.GroupBy(FrmInputDialogV2Helper.GetMemberCategory))
		{
			var membersInGroup = category.ToArray();
			if (showSheetHeading && membersInGroup is [MethodInfo action])
			{
				pnlRight.Children.Add(CreateActionButton(action));
				continue;
			}

			var panel = new StackPanel();
			foreach (var member in membersInGroup)
			{
				if (member is PropertyInfo property)
					AddField(panel, property);
				else if (member is MethodInfo method)
					panel.Children.Add(CreateActionButton(method));
			}

			var border = new Border { Child = panel, Classes = { "round-dialog" } };
			if (string.IsNullOrEmpty(category.Key))
			{
				pnlMain.Children.Add(border);
				continue;
			}

			var group = new Expander
			{
				Header = category.Key,
				Content = border,
				IsExpanded = groups.Count == 0,
				Classes = { "input-group" }
			};
			group.Expanded += method_7;
			groups.Add(group);
			pnlMain.Children.Add(group);
		}
	}

	private void AddField(Panel panel, PropertyInfo property)
	{
		string label = FrmInputDialogV2Helper.GetMemberLabel(property);
		panel.Children.Add(new TextBlock { Text = label, Classes = { "input-label" } });
		TextBox editor = property.PropertyType == typeof(double) || property.PropertyType == typeof(int)
			? new DrawingNumericTextBox
			{
				TextBoxType = property.PropertyType == typeof(int) ? NumericTextBoxType.Int : NumericTextBoxType.Double,
				// These dialogs use the unlocked numeric input, without a separate lock indicator.
				InnerRightContent = null,
				TextAlignment = Avalonia.Media.TextAlignment.Right,
				IsInputPositiveOnly = property.GetCustomAttribute<IsUnsignedDoubleAttribute>()?.IsUnsignedDouble == true,
				IsInputNonZeroPositiveOnly = property.IsDefined(typeof(NonZeroPositiveDoubleIndicatorAttribute))
			}
			: new TextBox();
		editor.Classes.AddRange(["application-dialog", "parameter-input"]);
		editor.MaxLength = property.GetCustomAttribute<MaxDoubleValueLengthAttribute>()?.MaxLength ?? 0;
		AutomationProperties.SetName(editor, label);
		AutomationProperties.SetAutomationId(editor, property.Name);
		var field = new Field(property, editor);
		fields.Add(field);
		RefreshField(field);
		editor.GotFocus += (_, _) =>
		{
			lastEditor = editor;
			editor.SelectAll();
		};
		editor.TextChanged += (_, _) => DialogHelper.ClearInvalidNumber(editor);
		editor.LostFocus += (_, _) => Commit(field);
		panel.Children.Add(editor);
	}

	private Button CreateActionButton(MethodInfo method)
	{
		var button = new Button
		{
			Content = FrmInputDialogV2Helper.GetMemberLabel(method),
			Classes = { "application-dialog", "parameter-input" }
		};
		AutomationProperties.SetAutomationId(button, method.Name);
		button.Click += method.CreateDelegate<EventHandler<RoutedEventArgs>>(SelectedObject);
		return button;
	}

	private void method_7(object sender, RoutedEventArgs e)
	{
		foreach (var group in groups)
		{
			if (group != sender)
				group.IsExpanded = false;
		}
	}

	private bool Commit(Field field)
	{
		string text = field.Editor.Text ?? string.Empty;
		if (text == field.DisplayedValue)
			return true;

		object value = text;
		if (field.Editor is DrawingNumericTextBox number)
		{
			try
			{
				var converter = TypeDescriptor.GetConverter(field.Property.PropertyType);
				value = converter.ConvertFromString(null, CultureInfo.CurrentCulture, text);
			}
			catch (Exception error) when (error is FormatException or ArgumentException or OverflowException)
			{
				return false;
			}
			double numericValue = Convert.ToDouble(value);
			if (!double.IsFinite(numericValue) || (number.IsInputPositiveOnly && numericValue < 0)
				|| (number.IsInputNonZeroPositiveOnly && numericValue <= 0))
				return false;
		}
		var context = new ValidationContext(SelectedObject) { MemberName = field.Property.Name };
		if (!Validator.TryValidateProperty(value, context, null))
			return false;

		field.Property.SetValue(SelectedObject, value);
		field.DisplayedValue = text;
		foreach (var entry in fields)
		{
			if (entry.Editor.Text == entry.DisplayedValue)
				RefreshField(entry);
		}
		return true;
	}

	private void RefreshField(Field field)
	{
		object value = field.Property.GetValue(SelectedObject);
		if (value is double number)
			value = number.RoundToThreePrecision();
		field.DisplayedValue = Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
		field.Editor.Text = field.DisplayedValue;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		btnOk.Focus();
		foreach (var field in fields)
		{
			if (!Commit(field))
			{
				ShowInvalidField(field);
				return;
			}
		}
		var results = new List<ValidationResult>();
		if (!Validator.TryValidateObject(SelectedObject, new ValidationContext(SelectedObject), results, validateAllProperties: true))
		{
			var field = fields.Find(candidate => results.Any(result => result.MemberNames.Contains(candidate.Property.Name)));
			if (field != null)
				ShowInvalidField(field);
			return;
		}
		if (SelectedObject is ScaleInputParam scale)
		{
			var dimensionEditor = fields.Find(field => field.Property.Name == nameof(ScaleInputParam.DesiredScalingFactor))?.Editor;
			if (groups.Exists(group => group.IsExpanded &&
				group.Content is Border { Child: StackPanel panel } && panel.Children.Contains(dimensionEditor)))
				scale.UpdateScaleFromDimensions();
		}
		Accept();
	}

	private void ShowInvalidField(Field field)
	{
		foreach (var group in groups)
		{
			if (group.Content is Border { Child: StackPanel panel } && panel.Children.Contains(field.Editor))
				group.IsExpanded = true;
		}
		DialogHelper.ReportInvalidNumber(field.Editor);
	}

	internal void Accept()
	{
		Accepted = true;
		Close();
	}

	private void method_8(object sender, RoutedEventArgs e)
	{
		if (sender is not Button { Content: string key })
			return;
		var editor = FocusManager?.GetFocusedElement() as TextBox;
		editor ??= lastEditor is { IsEffectivelyVisible: true }
			? lastEditor
			: fields.Find(field => field.Editor.IsEffectivelyVisible)?.Editor;
		if (editor == null)
			return;
		if (!editor.IsFocused)
			editor.Focus();
		if (key == "Tab")
		{
			FocusManager?.TryMoveFocus(NavigationDirection.Next);
			return;
		}
		if (key is "Del" or "Backspace")
		{
			if (editor.SelectionStart == editor.SelectionEnd)
			{
				if (key == "Del")
					editor.SelectionEnd = Math.Min(editor.CaretIndex + 1, editor.Text?.Length ?? 0);
				else
					editor.SelectionStart = Math.Max(0, editor.CaretIndex - 1);
			}
			editor.SelectedText = string.Empty;
			return;
		}
		editor.RaiseEvent(new TextInputEventArgs
		{
			RoutedEvent = TextInputEvent,
			Text = key == "." ? CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator : key
		});
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		if (SelectedObject == null)
		{
			Close();
			return;
		}
		fields.Find(field => field.Editor.IsEffectivelyVisible)?.Editor.Focus();
	}

	private sealed record Field(PropertyInfo Property, TextBox Editor)
	{
		public string DisplayedValue { get; set; } = string.Empty;
	}
}
