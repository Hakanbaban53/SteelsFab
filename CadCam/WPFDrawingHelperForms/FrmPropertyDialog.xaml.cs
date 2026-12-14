using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmPropertyDialog : Window, IComponentConnector
{
	private UcDrawingPropertyInputControlBase ucDrawingPropertyInputControlBase_0;

	private bool bool_0;

	private FrmPropertyDialog()
	{
		InitializeComponent();
	}

	public FrmPropertyDialog(UcDrawingPropertyInputControlBase ucDrawingPropertyInputControlBase_1)
	{
		MouseButtonEventHandler mouseButtonEventHandler = null;
		InitializeComponent();
		ucDrawingPropertyInputControlBase_0 = ucDrawingPropertyInputControlBase_1;
		mouseButtonEventHandler = (object sender, MouseButtonEventArgs e) =>
		{
			DragMove();
		};
		MouseDown += mouseButtonEventHandler;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (ucDrawingPropertyInputControlBase_0 != null)
		{
			gridContainer.Children.Clear();
			gridContainer.Children.Add(ucDrawingPropertyInputControlBase_0);
		}
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			DialogResult = false;
			Close();
		}
	}

	[CompilerGenerated]
	private void method_0(object sender, MouseButtonEventArgs e)
	{
		DragMove();
	}
}
