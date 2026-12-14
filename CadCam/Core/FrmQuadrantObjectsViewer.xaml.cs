using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;

namespace SteelsCAM.CadCam;

public partial class FrmQuadrantObjectsViewer : Window, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private List<IDrawObject> list_0;

	private List<IDrawObject> _DrawingObjects
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	private FrmQuadrantObjectsViewer()
	{
		InitializeComponent();
	}

	public FrmQuadrantObjectsViewer(List<IDrawObject> list_1)
	{
		InitializeComponent();
		_DrawingObjects = list_1;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		imgPreview.SetPreview(_DrawingObjects);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_0(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
