using System;
using System.Drawing.Printing;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.Desktop;

public partial class Test : Window, IComponentConnector
{
	private bool bool_0;

	public Test()
	{
		InitializeComponent();
		method_1();
		var canvas = new WPFCanvasDirect2D { CurrentCanvas = cadCanvas };
		canvas.Content = canvas.CanvasD2D;
		cadCanvas.DirectXCanvas = canvas;
		cadCanvasDxHost.Child = new WpfAvaloniaHost(canvas);
	}

	private void method_0(object sender, PrintPageEventArgs e)
	{
		e.HasMorePages = false;
	}

	private void btnEnglish_Click(object sender, RoutedEventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
		method_1();
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += method_0;
		printDocument.Print();
	}

	private void btnTrukish_Click(object sender, RoutedEventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
		method_1();
	}

	private void method_1()
	{
		SharedResourceDictionary sharedResourceDictionary = new SharedResourceDictionary();
		switch (Thread.CurrentThread.CurrentCulture.ToString())
		{
		case "tr-TR":
			sharedResourceDictionary.Source = new Uri("pack://application:,,,/Resources/Test.tr-TR.xaml");
			break;
		case "en-US":
			sharedResourceDictionary.Source = new Uri("pack://application:,,,/Resources/Test.xaml");
			break;
		default:
			sharedResourceDictionary.Source = new Uri("pack://application:,,,/Resources/Test.xaml");
			break;
		}
		Resources.Clear();
		Resources.MergedDictionaries.Add(sharedResourceDictionary);
	}
}
