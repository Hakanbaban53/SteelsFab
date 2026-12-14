using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;

public partial class UcSplinePropertyInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcSplinePropertyInputControl()
	{
		InitializeComponent();
	}

	public UcSplinePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new SplineInputParam(drawingObjectParameter.CloneParameter() as SplineParameter)
		{
			Select = 0
		})
	{
		InitializeComponent();
		method_3(drawingObjectParameter.Points.Count());
		SetButtonEvents(ucButtonsControl);
		DataContext = this;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		FocusControl(cbControlPointIndex, DispatcherPriority.Render);
	}

	private void method_3(int int_0)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < int_0; i++)
		{
			list.Add(i + 1);
		}
		cbControlPointIndex.ItemsSource = list;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_4(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
