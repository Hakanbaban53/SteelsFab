using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using Avalonia;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace SteelsCAM.Desktop;

public class App : System.Windows.Application
{
	[CompilerGenerated]
	private sealed class Class175
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return string_1.EndsWith(string_0);
		}
	}

	private static Mutex mutex_0;

	[CompilerGenerated]
	private static Func<StockSheetInfo, StockSheetInfo> func_0;

	public App()
	{
		DispatcherUnhandledException += App_DispatcherUnhandledException;
		AppDomain.CurrentDomain.UnhandledException += method_1;
		TaskScheduler.UnobservedTaskException += method_0;
	}

	protected override void OnExit(ExitEventArgs e)
	{
		mutex_0.Close();
		ApplicationExtensions.DeleteInstanceBaseDirectory();
		base.OnExit(e);
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		ProtoBufInitializer.Init();
		method_4(e.Args);
		CommonConstants.Initialize();
		Configuration.ValidateConfiguration();
		method_3();
		AppDomain.CurrentDomain.AssemblyResolve += smethod_0;
		mutex_0 = new Mutex(initiallyOwned: false, ApplicationExtensions.GetInstanceBaseDirectoryNameOnly());
		AppTheme.Initialize(this);
		InitializeAvalonia();
		base.OnStartup(e);
	}

	internal static void InitializeAvalonia()
	{
		if (Avalonia.Application.Current != null)
			return;

		AppBuilder.Configure<Avalonia.Application>().UsePlatformDetect().SetupWithoutStarting();
		var application = Avalonia.Application.Current;
		void ApplyTheme() => application.RequestedThemeVariant = AppTheme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
		ApplyTheme();
		AppTheme.Changed += (_, _) => ApplyTheme();
		application.Styles.Add(new FluentTheme());
		var colorPickerTheme = new Uri("avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml");
		application.Styles.Add(new StyleInclude(colorPickerTheme) { Source = colorPickerTheme });
		application.Styles.Add(new StyleInclude(new Uri("avares://" + typeof(App).Assembly.GetName().Name + "/"))
		{
			Source = new Uri("Appearance/Controls.axaml", UriKind.Relative)
		});
	}

	private void method_0(object sender, UnobservedTaskExceptionEventArgs e)
	{
		method_2(e.Exception);
	}

	private void method_1(object sender, UnhandledExceptionEventArgs e)
	{
		method_2(e.ExceptionObject as Exception);
	}

	private void method_2(Exception exception_0)
	{
		ExceptionHelper.LogError(exception_0);
	}

	private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		ExceptionHelper.LogError(e.Exception);
	}

	private void method_3()
	{
		System.Windows.Forms.Application.CurrentCulture = new CultureInfo("en-US");
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
		switch (Configuration.GetConfiguration().CurrentLanguage)
		{
		case CommonEnums.eLanguare.English:
		{
			CultureInfo cultureInfo6 = new CultureInfo("en-US");
			Thread.CurrentThread.CurrentUICulture = cultureInfo6;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo6);
			break;
		}
		case CommonEnums.eLanguare.Turkey:
		{
			CultureInfo cultureInfo5 = new CultureInfo("tr-TR");
			Thread.CurrentThread.CurrentUICulture = cultureInfo5;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo5);
			break;
		}
		case CommonEnums.eLanguare.Russian:
		{
			CultureInfo cultureInfo4 = new CultureInfo("ru-RU");
			Thread.CurrentThread.CurrentUICulture = cultureInfo4;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo4);
			break;
		}
		case CommonEnums.eLanguare.Hungarian:
		{
			CultureInfo cultureInfo3 = new CultureInfo("hu-HU");
			Thread.CurrentThread.CurrentUICulture = cultureInfo3;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo3);
			break;
		}
		case CommonEnums.eLanguare.Polish:
		{
			CultureInfo cultureInfo2 = new CultureInfo("pl-PL");
			Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo2);
			break;
		}
		case CommonEnums.eLanguare.Arabic:
		{
			CultureInfo cultureInfo = new CultureInfo("ar-AE");
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
			System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo);
			break;
		}
		}
	}

	private void method_4(string[] string_0)
	{
		if (string_0 != null && string_0.Count() > 0)
		{
			Properties["ArbitraryArgName"] = string_0[0];
		}
		if (Uri.TryCreate(Environment.GetEnvironmentVariable("ClickOnce_ActivationUri"), UriKind.Absolute, out Uri activationUri))
			Properties["ArbitraryArgName"] = activationUri.LocalPath;
	}

	private static Assembly smethod_0(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		int num = resolveEventArgs_0.Name.IndexOf(',');
		string text = ((num > -1) ? resolveEventArgs_0.Name.Substring(0, num) : resolveEventArgs_0.Name);
		string string_0 = text + ".dll";
		Assembly assembly = Assembly.GetAssembly(typeof(SteelsCAM.CommonResources.CommonResources));
		string text2 = assembly.GetManifestResourceNames().FirstOrDefault((string text3) => text3.EndsWith(string_0));
		if (!string.IsNullOrEmpty(text2))
		{
			using Stream stream = assembly.GetManifestResourceStream(text2);
			if (stream != null)
			{
				using var reader = new BinaryReader(stream);
				int length = checked((int)stream.Length);
				byte[] array = reader.ReadBytes(length);
				if (array.Length != length)
				{
					throw new EndOfStreamException($"Incomplete embedded assembly: {text2}");
				}
				return Assembly.Load(array);
			}
		}
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		StartupUri = new Uri("MainWindowV5.xaml", UriKind.Relative);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[STAThread]
	[DebuggerNonUserCode]
	public static void Main()
	{
		System.Windows.Forms.Application.EnableVisualStyles();
		System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
		SplashScreen splashScreen = new SplashScreen("images/product-splash.jpg");
		splashScreen.Show(autoClose: true);
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}

	[CompilerGenerated]
	private static StockSheetInfo smethod_1(StockSheetInfo stockSheetInfo_0)
	{
		return stockSheetInfo_0.Clone() as StockSheetInfo;
	}
}
