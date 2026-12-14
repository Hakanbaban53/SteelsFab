using System.Windows;
using System.Windows.Input;
using SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ToggleButton;

public class PersistToggleButtonWithTextBox : PersistToggleButton
{
	public static readonly RoutedEvent TextBoxLostKeyboardFocusEvent;

	public event RoutedEventHandler TextBoxLostKeyboardFocus
	{
		add
		{
			AddHandler(TextBoxLostKeyboardFocusEvent, value);
		}
		remove
		{
			RemoveHandler(TextBoxLostKeyboardFocusEvent, value);
		}
	}

	public override void OnApplyTemplate()
	{
		DependencyObject templateChild = GetTemplateChild("controlTextBox");
		if (templateChild != null)
		{
			(templateChild as SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox.NumericTextBox).TextAlignment = TextAlignment.Left;
		}
		base.OnApplyTemplate();
	}

	static PersistToggleButtonWithTextBox()
	{
		TextBoxLostKeyboardFocusEvent = EventManager.RegisterRoutedEvent("TextBoxLostKeyboardFocus", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PersistToggleButtonWithTextBox));
		EventManager.RegisterClassHandler(typeof(PersistToggleButtonWithTextBox), Keyboard.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(smethod_0));
	}

	private static void smethod_0(object sender, KeyboardFocusChangedEventArgs e)
	{
		PersistToggleButtonWithTextBox persistToggleButtonWithTextBox = sender as PersistToggleButtonWithTextBox;
		persistToggleButtonWithTextBox.method_0();
	}

	private void method_0()
	{
		RoutedEventArgs e = new RoutedEventArgs(TextBoxLostKeyboardFocusEvent);
		RaiseEvent(e);
	}
}
