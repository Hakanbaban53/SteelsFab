using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPreviewImage : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2448
	{
		public bool bool_0;

		public UcPreviewImage ucPreviewImage_0;

		public string string_0;

		public bool bool_1;

		private static Func<IDrawObject, bool> func_0;

		public void method_0()
		{
			ucPreviewImage_0.DrawingShapes = null;
			ucPreviewImage_0.SetNULLImageSource();
			if (bool_0)
			{
				ucPreviewImage_0.string_0 = string_0;
				ucPreviewImage_0.method_4(Class1276.smethod_2(string_0));
			}
		}

		public void method_1()
		{
			lock (object_0)
			{
				if (bool_1)
				{
					ucPreviewImage_0.DrawingShapes = ucPreviewImage_0.list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
				}
				else
				{
					ucPreviewImage_0.DrawingShapes = ucPreviewImage_0.list_0;
				}
			}
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert)
			{
				return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
			}
			return false;
		}
	}

	private const int int_0 = 355;

	private const int int_1 = 320;

	private CancellationToken cancellationToken_0;

	private string string_0;

	private Action refreshThemePreview;

	public static readonly DependencyProperty ImgBackgroundProperty = DependencyProperty.Register("ImgBackground", typeof(Brush), typeof(UcPreviewImage), new UIPropertyMetadata(null));

	public static readonly DependencyProperty DrawingShapesProperty = DependencyProperty.Register("DrawingShapes", typeof(List<IDrawObject>), typeof(UcPreviewImage), new UIPropertyMetadata(null, smethod_0));

	public static readonly DependencyProperty DrawingShapeProperty = DependencyProperty.Register("DrawingShape", typeof(IDrawObject), typeof(UcPreviewImage), new UIPropertyMetadata(null, smethod_1));

	public static readonly DependencyProperty FilePathProperty = DependencyProperty.Register("FilePath", typeof(string), typeof(UcPreviewImage), new UIPropertyMetadata(null, smethod_2));

	private List<IDrawObject> list_0;

	private static readonly object object_0 = new object();

	private bool bool_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	public Brush ImgBackground
	{
		get
		{
			return (Brush)GetValue(ImgBackgroundProperty);
		}
		set
		{
			SetValue(ImgBackgroundProperty, value);
		}
	}

	public List<IDrawObject> DrawingShapes
	{
		get
		{
			return (List<IDrawObject>)GetValue(DrawingShapesProperty);
		}
		set
		{
			SetValue(DrawingShapesProperty, value);
		}
	}

	public IDrawObject DrawingShape
	{
		get
		{
			return (IDrawObject)GetValue(DrawingShapeProperty);
		}
		set
		{
			SetValue(DrawingShapeProperty, value);
		}
	}

	public string FilePath
	{
		get
		{
			return (string)GetValue(FilePathProperty);
		}
		set
		{
			SetValue(FilePathProperty, value);
		}
	}

	public string FileName => string_0;

	public List<IDrawObject> DrawingObjects
	{
		get
		{
			return list_0;
		}
		set
		{
			list_0 = value;
		}
	}

	public UcPreviewImage()
	{
		try
		{
			InitializeComponent();
			SetResourceReference(ImgBackgroundProperty, "ThemeCanvas");
			Loaded += (_, _) => AppTheme.Changed += OnThemeChanged;
			Unloaded += (_, _) => AppTheme.Changed -= OnThemeChanged;
		}
		catch (Exception)
		{
		}
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		try
		{
			UcPreviewImage ucPreviewImage = (UcPreviewImage)dependencyObject_0;
			List<IDrawObject> list_ = dependencyPropertyChangedEventArgs_0.NewValue as List<IDrawObject>;
			ucPreviewImage.method_0(list_);
		}
		catch (Exception innerException)
		{
			ExceptionHelper.LogError(new Exception("UcPreviewImage->DrawingShapesProperty_PropertyChanged exception", innerException));
		}
	}

	private void method_0(List<IDrawObject> list_1)
	{
		if (list_1 != null && list_1.Count > 0)
		{
			SetPreview(list_1);
		}
		else
		{
			ClearPreview();
		}
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		try
		{
			UcPreviewImage ucPreviewImage = (UcPreviewImage)dependencyObject_0;
			if (dependencyPropertyChangedEventArgs_0.NewValue is IDrawObject item)
			{
				ucPreviewImage.SetPreview(new List<IDrawObject> { item });
			}
		}
		catch (Exception innerException)
		{
			ExceptionHelper.LogError(new Exception("UcPreviewImage->DrawingShapeProperty_PropertyChanged exception", innerException));
		}
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		try
		{
			UcPreviewImage ucPreviewImage = (UcPreviewImage)dependencyObject_0;
			ucPreviewImage.SetPreview(dependencyPropertyChangedEventArgs_0.NewValue as string);
		}
		catch (Exception innerException)
		{
			ExceptionHelper.LogError(new Exception("UcPreviewImage->FilePathProperty_PropertyChanged exception", innerException));
		}
	}

	public void SetPreview(string string_1)
	{
		SetPreview(string_1, bool_1: false);
	}

	public void SetPreview(string string_1, bool bool_1)
	{
		list_0 = null;
		DrawingShapes = null;
		SetNULLImageSource();
		if (Class1276.smethod_1(string_1))
		{
			string_0 = string_1;
			method_4(Class1276.smethod_2(string_1));
			return;
		}
		string_0 = string_1;
		list_0 = WPFStaticCanvas.OpenFile(string_1);
		if (bool_1)
		{
			DrawingShapes = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
		}
		else
		{
			DrawingShapes = list_0;
		}
	}

	public void SetPreview(string string_1, bool bool_1, CancellationToken cancellationToken_1)
	{
		bool bool_2 = Class1276.smethod_1(string_1);
		if (bool_2)
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				DrawingShapes = null;
				SetNULLImageSource();
				if (bool_2)
				{
					string_0 = string_1;
					method_4(Class1276.smethod_2(string_1));
				}
			});
			return;
		}
		List<IDrawObject> list = WPFStaticCanvas.OpenFile(string_1, cancellationToken_1);
		if (list == null || cancellationToken_1.IsCancelled())
		{
			return;
		}
		string_0 = string_1;
		list_0 = list;
		cancellationToken_0 = cancellationToken_1;
		Dispatcher.EnsureUIThreadSync(() =>
		{
			lock (object_0)
			{
				if (bool_1)
				{
					DrawingShapes = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
				}
				else
				{
					DrawingShapes = list_0;
				}
			}
		});
	}

	private void OnThemeChanged(object sender, EventArgs e)
	{
		if (Dispatcher.CheckAccess())
		{
			refreshThemePreview?.Invoke();
		}
		else
		{
			Dispatcher.BeginInvoke(new Action(() => refreshThemePreview?.Invoke()));
		}
	}

	private void method_1(List<IDrawObject> list_1)
	{
		refreshThemePreview = () => method_1(list_1);
		int num = 0;
		int num2 = 0;
		try
		{
			num = Convert.ToInt32(ActualHeight);
			num2 = Convert.ToInt32(ActualWidth);
		}
		catch (Exception innerException)
		{
			string message = $"UcPreviewImage: ActualHeight={Convert.ToString(ActualHeight)}, ActualWidth={Convert.ToString(ActualWidth)}";
			ExceptionHelper.LogError(new Exception(message, innerException));
		}
		if (num == 0 || num2 == 0)
		{
			try
			{
				num = Convert.ToInt32(Height);
				num2 = Convert.ToInt32(Width);
			}
			catch (Exception innerException2)
			{
				string message2 = $"UcPreviewImage: Height={Convert.ToString(Height)}, Width={Convert.ToString(Width)}";
				ExceptionHelper.LogError(new Exception(message2, innerException2));
			}
			if (num == 0 || num2 == 0)
			{
				num = 355;
				num2 = 320;
			}
		}
		using var bitmap = CanvasObjectDrawing.RenderPreview(list_1, num2, num, cancellationToken_0, screen: true);
		method_5(WPFStaticCanvas.ToWpfBitmap(bitmap));
		method_6(Visibility.Collapsed);
	}

	public void SetPreview(SheetInfo sheet)
	{
		refreshThemePreview = () => SetPreview(sheet);
		ShowSheetPreview(sheet, Configuration.GetConfiguration());
	}

	private void ShowSheetPreview(SheetInfo sheet, Configuration settings, bool rotated = false)
	{
		var dpi = VisualTreeHelper.GetDpi(this);
		double width = ActualWidth > 0 ? ActualWidth : Width;
		double height = ActualHeight > 0 ? ActualHeight : Height;
		if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0 || height <= 0)
		{
			return;
		}
		try
		{
			using var bitmap = CanvasObjectDrawing.RenderSheetPreview(sheet, new Avalonia.Size(width, height),
				new Avalonia.Vector(dpi.PixelsPerInchX, dpi.PixelsPerInchY), settings, rotated);
			method_5(WPFStaticCanvas.ToWpfBitmap(bitmap));
			method_6(bitmap == null ? Visibility.Visible : Visibility.Collapsed);
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			method_5(new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI()));
			method_6(Visibility.Collapsed);
		}
	}

	public void SetPreview(List<IDrawObject> list_1)
	{
		method_1(list_1);
	}

	public void ClearPreview()
	{
		SetNULLImageSource();
	}

	public void CleanMemoryForPreviewShapes()
	{
		DrawingObjects = null;
		DrawingShapes = null;
	}

	public void SetPreview(IEnumerable<IDrawObject> ienumerable_0, SizeF sizeF_0)
	{
		refreshThemePreview = () => SetPreview(ienumerable_0, sizeF_0);
		using var screenColors = SteelsCAM.CadCam.WPFCanvas.Display.UseScreenColors(Configuration.GetConfiguration());
		if (ActualWidth != 0.0 && ActualHeight != 0.0)
		{
			method_5(WPFStaticCanvas.GetBitmapImageFromShapes(ienumerable_0, null, new Size(ActualWidth, ActualHeight), sizeF_0));
		}
		else
		{
			method_5(WPFStaticCanvas.GetBitmapImageFromShapes(ienumerable_0, null, new Size(Width, Height), sizeF_0));
		}
	}

	public void SetStaticPreview(WPFCamCanvas canvas, SizeF sheetSize) =>
		SetStaticPreview(canvas, sheetSize, () => SetStaticPreview(canvas, sheetSize));

	internal void SetStaticPreview(WPFCamCanvas canvas, SizeF sheetSize, Action refreshPreview)
	{
		refreshThemePreview = refreshPreview;
		var sheet = SheetHelper.GetSheetForPreview(canvas, sheetSize);
		var settings = canvas.ConfigurationSettings;
		ShowSheetPreview(sheet, settings, settings.SheetPosition == CommonEnums.SheetPosition.Type2);
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		if (DrawingShapes != null && DrawingShapes.Count > 0)
		{
			SetPreview(DrawingShapes);
		}
		else if (!string.IsNullOrEmpty(FileName) && File.Exists(FileName))
		{
			SetPreview(FileName);
		}
		else
		{
			refreshThemePreview?.Invoke();
		}
		base.OnRenderSizeChanged(sizeInfo);
	}

	public void SetNULLImageSource()
	{
		refreshThemePreview = null;
		DisposeImage();
		imgPreviewCanvas.Source = null;
		method_6(Visibility.Visible);
	}

	private void method_4(BitmapImage bitmapImage_0)
	{
		DisposeImage();
		imgPreviewCanvas.Source = bitmapImage_0;
		method_6(Visibility.Collapsed);
	}

	private void method_5(BitmapSource bitmapSource_0)
	{
		DisposeImage();
		imgPreviewCanvas.Source = bitmapSource_0;
	}

	private void method_6(Visibility visibility_0)
	{
		tbNoDataMessage.Visibility = visibility_0;
	}

	public void DisposeImage()
	{
		try
		{
			if (imgPreviewCanvas == null || imgPreviewCanvas.Source == null)
			{
				return;
			}
			if (imgPreviewCanvas.Source is RenderTargetBitmap)
			{
				(imgPreviewCanvas.Source as RenderTargetBitmap).Clear();
			}
			else if (imgPreviewCanvas.Source is BitmapImage)
			{
				BitmapImage bitmapImage = imgPreviewCanvas.Source as BitmapImage;
				imgPreviewCanvas.Source = null;
				if (bitmapImage != null && bitmapImage.StreamSource != null)
				{
					bitmapImage.StreamSource.Dispose();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (DrawingObjects != null)
		{
			DrawingObjects.Clear();
			DrawingObjects = null;
		}
		DisposeImage();
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert)
		{
			return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
		}
		return false;
	}
}
