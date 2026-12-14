using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam;

public class CanvasRenderEngine
{
	private class Class1539
	{
		[CompilerGenerated]
		private WPFCamCanvas wpfcamCanvas_0;

		[CompilerGenerated]
		private Transform transform_0;

		[CompilerGenerated]
		private CancellationToken cancellationToken_0;

		public WPFCamCanvas WPFCamCanvas_0
		{
			[CompilerGenerated]
			get
			{
				return wpfcamCanvas_0;
			}
			[CompilerGenerated]
			set
			{
				wpfcamCanvas_0 = value;
			}
		}

		public Transform Transform_0
		{
			[CompilerGenerated]
			get
			{
				return transform_0;
			}
			[CompilerGenerated]
			set
			{
				transform_0 = value;
			}
		}

		public CancellationToken CancellationToken_0
		{
			[CompilerGenerated]
			get
			{
				return cancellationToken_0;
			}
			[CompilerGenerated]
			set
			{
				cancellationToken_0 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1540
	{
		public Class1539 class1539_0;

		public void method_0()
		{
			smethod_0(class1539_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1541
	{
		public Class1539 class1539_0;

		public WPFCamCanvas wpfcamCanvas_0;

		public void method_0()
		{
			if (class1539_0.CancellationToken_0.IsCancellationRequested)
			{
				return;
			}
			wpfcamCanvas_0.CancellationToken = class1539_0.CancellationToken_0;
			DrawingGroup drawingGroup = new DrawingGroup();
			_ = class1539_0.Transform_0;
			DrawingContext drawingContext_ = drawingGroup.Open();
			wpfcamCanvas_0.DrawCanvasImage(ref drawingContext_);
			drawingContext_.Close();
			if (!class1539_0.CancellationToken_0.IsCancellationRequested)
			{
				DrawingGroup drawingGroup2 = drawingGroup.CloneCurrentValue();
				if (drawingGroup2.CanFreeze)
				{
					drawingGroup2.Freeze();
				}
				wpfcamCanvas_0.CanvasDrawing = drawingGroup2;
				wpfcamCanvas_0.InvalidateVisual();
			}
		}
	}

	private object object_0 = new object();

	private static object object_1 = new object();

	private Task task_0;

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

	public void Render(WPFCamCanvas wpfcamCanvas_0, Transform transform_0)
	{
		lock (object_0)
		{
			if (cancellationTokenSource_0 != null && !cancellationTokenSource_0.IsCancellationRequested)
			{
				if (task_0 != null)
				{
					cancellationTokenSource_0.Cancel();
					cancellationTokenSource_0 = new CancellationTokenSource();
				}
			}
			else
			{
				cancellationTokenSource_0 = new CancellationTokenSource();
			}
			Class1539 class1539_0 = new Class1539
			{
				WPFCamCanvas_0 = wpfcamCanvas_0,
				Transform_0 = transform_0,
				CancellationToken_0 = cancellationTokenSource_0.Token
			};
			task_0 = Task.Factory.StartNew(() =>
			{
				smethod_0(class1539_0);
			}, class1539_0.CancellationToken_0);
		}
	}

	private static void smethod_0(object object_2)
	{
		lock (object_1)
		{
			Class1539 class1539_0 = object_2 as Class1539;
			if (class1539_0.CancellationToken_0.IsCancellationRequested)
			{
				return;
			}
			WPFCamCanvas wpfcamCanvas_0 = class1539_0.WPFCamCanvas_0;
			wpfcamCanvas_0.Dispatcher.EnsureUIThreadRenderSync(() =>
			{
				if (!class1539_0.CancellationToken_0.IsCancellationRequested)
				{
					wpfcamCanvas_0.CancellationToken = class1539_0.CancellationToken_0;
					DrawingGroup drawingGroup = new DrawingGroup();
					_ = class1539_0.Transform_0;
					DrawingContext drawingContext_ = drawingGroup.Open();
					wpfcamCanvas_0.DrawCanvasImage(ref drawingContext_);
					drawingContext_.Close();
					if (!class1539_0.CancellationToken_0.IsCancellationRequested)
					{
						DrawingGroup drawingGroup2 = drawingGroup.CloneCurrentValue();
						if (drawingGroup2.CanFreeze)
						{
							drawingGroup2.Freeze();
						}
						wpfcamCanvas_0.CanvasDrawing = drawingGroup2;
						wpfcamCanvas_0.InvalidateVisual();
					}
				}
			});
		}
	}
}
