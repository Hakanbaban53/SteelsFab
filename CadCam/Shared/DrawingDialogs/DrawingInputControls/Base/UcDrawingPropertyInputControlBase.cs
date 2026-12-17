using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Threading;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

public class UcDrawingPropertyInputControlBase : UserControl, INotifyPropertyChanged
{
	public CommonEnums.eShape ShapeType { get; set; }
	public dynamic InputParameter { get; }

	public UcDrawingPropertyInputControlBase()
	{
	}

	public UcDrawingPropertyInputControlBase(object parameter)
	{
		InputParameter = parameter;
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void SetButtonEvents(UcButtonsControl buttons)
	{
		buttons.OnOkButtonClcik += method_0;
		buttons.OnCancelButtonClcik += method_1;
	}

	public IShapeParameter GetUpdatedShapeParameter() => InputParameter?.GetUpdatedParameter();

	public dynamic GetUpdatedParameters() => InputParameter;

	protected void OnPropertyChanged(string propertyName) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	protected static void FocusControl(Control control, DispatcherPriority priority) =>
		Dispatcher.UIThread.Post(() => control.Focus(), priority);

	private void method_0()
	{
		if (TopLevel.GetTopLevel(this) is FrmPropertyDialog window)
			window.Accept();
	}

	private void method_1() => (TopLevel.GetTopLevel(this) as FrmPropertyDialog)?.Close();
}
