using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace SteelsCAM.CadCam;

internal static class ActivityInsets
{
	internal static void ApplyTo(TemplatedControl view)
	{
		view[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("ThemeWindow");
		var margin = view.Margin;
		IInputPane inputPane = null;
		view.Loaded += (_, _) =>
		{
			if (TopLevel.GetTopLevel(view) is not { InsetsManager: { } insets } topLevel)
				return;

			insets.DisplayEdgeToEdgePreference = true;
			inputPane = topLevel.InputPane;
			if (inputPane != null)
				inputPane.StateChanged += UpdateKeyboardMargin;
		};
		view.Unloaded += (_, _) =>
		{
			if (inputPane == null)
				return;

			inputPane.StateChanged -= UpdateKeyboardMargin;
			inputPane = null;
			view.Margin = margin;
		};

		void UpdateKeyboardMargin(object sender, InputPaneStateEventArgs e)
		{
			double keyboardHeight = e.NewState == InputPaneState.Open ? e.EndRect.Height : 0;
			view.Margin = new Thickness(margin.Left, margin.Top, margin.Right, margin.Bottom + keyboardHeight);
		}
	}
}
