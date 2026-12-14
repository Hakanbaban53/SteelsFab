using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SteelsCAM.Appearance;

internal static class WinFormsTheme
{
	internal static bool IsDark { get; private set; }

	internal static void Track(Form form)
	{
		bool? previousDark = null;
		bool subscribed = false;
		void ApplyPreference()
		{
			if (!form.TopLevel || form.IsDisposed || form.Disposing)
				return;

			bool dark = WindowsThemeSettings.ResolveDark(WindowsThemeSettings.ReadMode(), WindowsThemeSettings.ReadSystemMode());
			if (previousDark == dark)
				return;
			Apply(form, dark);
			previousDark = dark;
			form.Invalidate(true);
		}

		UserPreferenceChangedEventHandler changed = (_, _) =>
		{
			if (!form.IsHandleCreated || form.IsDisposed || form.Disposing)
				return;
			try
			{
				form.BeginInvoke((MethodInvoker)ApplyPreference);
			}
			catch (InvalidOperationException) when (!form.IsHandleCreated || form.IsDisposed || form.Disposing)
			{
				// The modal form can close while the Windows notification is being dispatched.
			}
		};

		void Attach()
		{
			if (!form.TopLevel || subscribed)
				return;
			previousDark = null;
			SystemEvents.UserPreferenceChanged += changed;
			subscribed = true;
			ApplyPreference();
		}

		void Detach()
		{
			if (!subscribed)
				return;
			SystemEvents.UserPreferenceChanged -= changed;
			subscribed = false;
		}

		form.HandleCreated += (_, _) => Attach();
		form.HandleDestroyed += (_, _) => Detach();
		form.Activated += (_, _) => ApplyPreference();
		form.Disposed += (_, _) => Detach();
		if (form.IsHandleCreated)
			Attach();
	}

	internal static void Apply(Control control, bool dark)
	{
		IsDark = dark;
		ApplyColors(control, dark, new ThemeColors(dark));
	}

	internal static Color FromRgb(uint rgb) => Color.FromArgb(unchecked((int)(0xFF000000u | rgb)));

	private static void ApplyColors(Control control, bool dark, ThemeColors colors)
	{
		Color surface = FromRgb(colors.Surface);
		Color input = FromRgb(colors.Input);
		Color text = FromRgb(colors.Text);
		Color border = FromRgb(colors.Border);
		Color selected = FromRgb(colors.Selected);
		Color background = surface;

		switch (control)
		{
			case PictureBox:
				return;
			case Form form when form.TopLevel:
				WindowsThemeSettings.SetCaption(form.Handle, dark, ColorTranslator.ToWin32(surface), ColorTranslator.ToWin32(text));
				break;
			case PropertyGrid grid:
				grid.ViewBackColor = grid.HelpBackColor = grid.CommandsBackColor = input;
				grid.ViewForeColor = grid.HelpForeColor = grid.CommandsForeColor = text;
				grid.CategoryForeColor = text;
				grid.LineColor = grid.HelpBorderColor = grid.ViewBorderColor = border;
				grid.SelectedItemWithFocusBackColor = selected;
				grid.SelectedItemWithFocusForeColor = text;
				break;
			case DataGridView table:
				table.EnableHeadersVisualStyles = false;
				table.BackgroundColor = surface;
				table.GridColor = border;
				table.DefaultCellStyle.BackColor = input;
				table.ColumnHeadersDefaultCellStyle.BackColor = table.RowHeadersDefaultCellStyle.BackColor = FromRgb(colors.Raised);
				table.DefaultCellStyle.ForeColor = table.ColumnHeadersDefaultCellStyle.ForeColor = table.RowHeadersDefaultCellStyle.ForeColor = text;
				table.DefaultCellStyle.SelectionBackColor = selected;
				table.DefaultCellStyle.SelectionForeColor = text;
				table.RowHeadersDefaultCellStyle.SelectionBackColor = table.ColumnHeadersDefaultCellStyle.SelectionBackColor = selected;
				table.RowHeadersDefaultCellStyle.SelectionForeColor = table.ColumnHeadersDefaultCellStyle.SelectionForeColor = text;
				break;
			case Button button:
				button.UseVisualStyleBackColor = false;
				button.FlatStyle = FlatStyle.Flat;
				button.FlatAppearance.BorderColor = border;
				button.FlatAppearance.MouseOverBackColor = FromRgb(colors.Hover);
				button.FlatAppearance.MouseDownBackColor = selected;
				background = FromRgb(colors.Raised);
				break;
			case ComboBox combo:
				combo.FlatStyle = FlatStyle.Flat;
				break;
			case ToolStrip strip:
				strip.Renderer = new ToolStripProfessionalRenderer(new MenuColors(surface, selected, border));
				foreach (ToolStripItem item in strip.Items)
				{
					ApplyMenuItem(item, surface, text);
				}
				break;
		}
		control.ForeColor = text;
		control.BackColor = control is TextBoxBase or ComboBox or ListBox or ListView or TreeView ? input : background;
		foreach (Control child in control.Controls)
		{
			ApplyColors(child, dark, colors);
		}
	}

	private static void ApplyMenuItem(ToolStripItem item, Color surface, Color text)
	{
		item.BackColor = surface;
		item.ForeColor = text;
		if (item is ToolStripDropDownItem menu)
		{
			foreach (ToolStripItem child in menu.DropDownItems)
			{
				ApplyMenuItem(child, surface, text);
			}
		}
	}

	private sealed class MenuColors(Color surface, Color selected, Color border) : ProfessionalColorTable
	{
		public override Color ToolStripDropDownBackground => surface;
		public override Color MenuStripGradientBegin => surface;
		public override Color MenuStripGradientEnd => surface;
		public override Color MenuItemSelected => selected;
		public override Color MenuItemSelectedGradientBegin => selected;
		public override Color MenuItemSelectedGradientEnd => selected;
		public override Color MenuItemPressedGradientBegin => selected;
		public override Color MenuItemPressedGradientEnd => selected;
		public override Color MenuItemBorder => border;
		public override Color MenuBorder => border;
		public override Color ImageMarginGradientBegin => surface;
		public override Color ImageMarginGradientMiddle => surface;
		public override Color ImageMarginGradientEnd => surface;
	}
}
