using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class Uc3DPartPreview : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2378
	{
		public Uc3DPartPreview uc3DPartPreview_0;

		public bool bool_0;

		public void method_0(Task task_0)
		{
			if (uc3DPartPreview_0.bool_1)
			{
				bool_0 = false;
				uc3DPartPreview_0.method_6(bool_0);
			}
		}

		public void method_1()
		{
			uc3DPartPreview_0.bool_1 = false;
			uc3DPartPreview_0.method_7(bool_0);
			uc3DPartPreview_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (uc3DPartPreview_0.method_9())
				{
					uc3DPartPreview_0.method_10();
					foreach (MeshGeometry3D item in uc3DPartPreview_0.list_1)
					{
						ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, uc3DPartPreview_0._CurrentMaterial, uc3DPartPreview_0._CurrentMaterial);
						uc3DPartPreview_0.viewPort.Scene.Add(value);
					}
					uc3DPartPreview_0.viewPort.ZoomExtents();
				}
				if (uc3DPartPreview_0.list_1 != null)
				{
					uc3DPartPreview_0.list_1.Clear();
				}
			});
		}

		private void method_2()
		{
			if (uc3DPartPreview_0.method_9())
			{
				uc3DPartPreview_0.method_10();
				foreach (MeshGeometry3D item in uc3DPartPreview_0.list_1)
				{
					ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, uc3DPartPreview_0._CurrentMaterial, uc3DPartPreview_0._CurrentMaterial);
					uc3DPartPreview_0.viewPort.Scene.Add(value);
				}
				uc3DPartPreview_0.viewPort.ZoomExtents();
			}
			if (uc3DPartPreview_0.list_1 != null)
			{
				uc3DPartPreview_0.list_1.Clear();
			}
		}
	}

	private bool bool_0;

	private bool bool_1;

	private WPFCommonCanvas wpfcommonCanvas_0;

	private double double_0;

	private Task task_0;

	private List<Visual3D> list_0;

	private List<MeshGeometry3D> list_1;

	private bool bool_2;

	[CompilerGenerated]
	private Configuration configuration_0;

	[CompilerGenerated]
	private BevelOffsetInput bevelOffsetInput_0;

	[CompilerGenerated]
	private Material material_0;

	private Configuration _Configuration
	{
		[CompilerGenerated]
		get
		{
			return configuration_0;
		}
		[CompilerGenerated]
		set
		{
			configuration_0 = value;
		}
	}

	private BevelOffsetInput _BevelOffsetInput
	{
		[CompilerGenerated]
		get
		{
			return bevelOffsetInput_0;
		}
		[CompilerGenerated]
		set
		{
			bevelOffsetInput_0 = value;
		}
	}

	private Material _CurrentMaterial
	{
		[CompilerGenerated]
		get
		{
			return material_0;
		}
		[CompilerGenerated]
		set
		{
			material_0 = value;
		}
	}

	public static readonly DependencyProperty SheetBrushProperty = DependencyProperty.Register(
		nameof(SheetBrush), typeof(Brush), typeof(Uc3DPartPreview), new PropertyMetadata(Brushes.LightSlateGray));

	public Brush SheetBrush
	{
		get => (Brush)GetValue(SheetBrushProperty);
		set => SetValue(SheetBrushProperty, value);
	}

	public Uc3DPartPreview()
	{
		InitializeComponent();
		method_1(null);
	}

	public Uc3DPartPreview(PerspectiveCamera perspectiveCamera_0)
	{
		InitializeComponent();
		method_1(perspectiveCamera_0);
	}

	public void LoadPart(WPFCommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, CAMShapeTool camshapeTool_0, double double_1, List<string> list_2)
	{
		try
		{
			if (wpfcommonCanvas_1 != null && camshapeTool_0 != null && bevelOffsetInput_1 != null)
			{
				method_0(wpfcommonCanvas_1, bevelOffsetInput_1, double_1);
				if (method_4())
				{
					Preview3DBevelHelper.Initialize3DPreview(wpfcommonCanvas_0, camshapeTool_0, _BevelOffsetInput.Mode, double_0, list_2, _Configuration.CuttingOffset);
					method_11(camshapeTool_0.BoundingBox);
					method_5(bool_3: true);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void SetPerspectiveCamera(PerspectiveCamera perspectiveCamera_0)
	{
		if (perspectiveCamera_0 != null)
		{
			viewPort.Camera = perspectiveCamera_0;
		}
	}

	private void method_0(WPFCommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, double double_1)
	{
		bool_0 = true;
		_BevelOffsetInput = bevelOffsetInput_1;
		double_0 = double_1;
		wpfcommonCanvas_0 = wpfcommonCanvas_1;
		_Configuration = wpfcommonCanvas_0.ConfigurationSettings;
	}

	private void method_1(PerspectiveCamera perspectiveCamera_0)
	{
		if (perspectiveCamera_0 == null)
		{
			perspectiveCamera_0 = Preview3DBevelHelper.GetDefaultPerspectiveCamera();
		}
		viewPort.Camera = perspectiveCamera_0;
		SetResourceReference(SheetBrushProperty, "ThemePreviewSheet");
		var sheetMaterial = new DiffuseMaterial();
		BindingOperations.SetBinding(sheetMaterial, DiffuseMaterial.BrushProperty, new Binding(nameof(SheetBrush)) { Source = this });
		_CurrentMaterial = sheetMaterial;
		viewPort.AddDefaultLights();
		method_3();
	}

	private void method_3()
	{
		list_0 = new List<Visual3D>();
		foreach (Visual3D child in viewPort.Scene)
		{
			list_0.Add(child);
		}
	}

	private bool method_4()
	{
		if (!bool_0)
		{
			return false;
		}
		if (!(_BevelOffsetInput.TopAngle < 0.0) && _BevelOffsetInput.TopAngle <= 45.0)
		{
			if (!(_BevelOffsetInput.BottomAngle < 0.0) && _BevelOffsetInput.BottomAngle <= 45.0)
			{
				_BevelOffsetInput.TopAngle %= 360.0;
				_BevelOffsetInput.BottomAngle %= 360.0;
				double num = (double_0 - (_BevelOffsetInput.TopHeight + _BevelOffsetInput.BottomHeight)).RoundToSystemPrecision();
				if (num < 0.0)
				{
					return false;
				}
				_BevelOffsetInput.SideHeight = num;
				return true;
			}
			return false;
		}
		return false;
	}

	private void method_5(bool bool_3 = false)
	{
		try
		{
			if (task_0 == null || task_0.Status == TaskStatus.RanToCompletion)
			{
				method_6(bool_3);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_6(bool bool_3)
	{
		try
		{
			task_0 = Task.Factory.StartNew(() =>
			{
				bool_1 = false;
				method_7(bool_3);
				Dispatcher.EnsureUIThreadSync(() =>
				{
					if (method_9())
					{
						method_10();
						foreach (MeshGeometry3D item in list_1)
						{
							ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, _CurrentMaterial, _CurrentMaterial);
							viewPort.Scene.Add(value);
						}
						viewPort.ZoomExtents();
					}
					if (list_1 != null)
					{
						list_1.Clear();
					}
				});
			}).ContinueWith((Task task_0) =>
			{
				if (bool_1)
				{
					bool_3 = false;
					method_6(bool_3);
				}
			});
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_7(bool bool_3 = false)
	{
		try
		{
			if (!bool_3)
			{
				BevelVGroove bevelVGroove = new BevelVGroove();
				bevelVGroove.TopAngle = _BevelOffsetInput.TopAngle;
				bevelVGroove.TopHeight = _BevelOffsetInput.TopHeight;
				bevelVGroove.SideHeight = _BevelOffsetInput.SideHeight;
				bevelVGroove.BottomAngle = _BevelOffsetInput.BottomAngle;
				bevelVGroove.BottomHeight = _BevelOffsetInput.BottomHeight;
				bevelVGroove.AppliedOn = _BevelOffsetInput.Mode;
				BevelVGroove ibevel_ = bevelVGroove;
				Preview3DBevelHelper.GeneratePreviewDataOnDemand(ibevel_);
			}
			if (method_9())
			{
				method_8();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_8()
	{
		list_1 = Preview3DBevelHelper.Get3DMeshGeometries();
	}

	private bool method_9()
	{
		if (Preview3DBevelHelper.IsTopBevelProper)
		{
			return Preview3DBevelHelper.IsBottomBevelProper;
		}
		return false;
	}

	private void method_10()
	{
		if (viewPort != null)
		{
			viewPort.Scene.Clear();
		}
		foreach (Visual3D item in list_0)
		{
			viewPort.Scene.Add(item);
		}
	}

	private void method_11(RectangleF rectangleF_0)
	{
		if (viewPort != null && !rectangleF_0.IsEmpty)
		{
			double num = 200.0 * CommonConstants.MMScan;
			double num2 = 20.0 * CommonConstants.MMScan;
			double axisDiameter = Math.Max(rectangleF_0.Width, rectangleF_0.Height) * 0.0045;
			double x = (0.0 - (rectangleF_0.Width + num)) / 2.0;
			double y = (0.0 - (rectangleF_0.Height + num)) / 2.0;
			double z = double_0 / 2.0;
			Point3D point3D = new Point3D(x, y, z);
			var endX = new Point3D(rectangleF_0.Width / 2.0, y, z);
			var endY = new Point3D(x, rectangleF_0.Height / 2.0, z);
			var endZ = new Point3D(x, y, rectangleF_0.Height / 2.0);
			customCoOrdinateSystem.Update(point3D, endX, endY, endZ, axisDiameter, viewPort.CoordinateSystemLabelForeground);
			viewPort.SceneLabels =
			[
				("X", endX + new Vector3D(num2, 0, 0)),
				("Y", endY + new Vector3D(0, num2, 0)),
				("Z", endZ + new Vector3D(0, 0, num2))
			];
		}
	}
}
