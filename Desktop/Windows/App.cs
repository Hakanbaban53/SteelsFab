using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.Desktop;

public sealed class App : Application
{
	private Mutex instanceMutex;
	private System.Windows.Application legacyApplication;

	[STAThread]
	public static int Main(string[] args)
	{
		AppDomain.CurrentDomain.UnhandledException += (_, e) => ExceptionHelper.LogError(e.ExceptionObject as Exception);
		TaskScheduler.UnobservedTaskException += (_, e) => ExceptionHelper.LogError(e.Exception);
		System.Windows.Forms.Application.EnableVisualStyles();
		System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

		try
		{
			return AppBuilder.Configure<App>().UsePlatformDetect()
				.StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			return 1;
		}
	}

	public override void Initialize()
	{
		Styles.Add(new FluentTheme());
		var colorPickerTheme = new Uri("avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml");
		Styles.Add(new StyleInclude(colorPickerTheme) { Source = colorPickerTheme });
		Styles.Add(new StyleInclude(new Uri("avares://" + typeof(App).Assembly.GetName().Name + "/"))
		{
			Source = new Uri("Appearance/Controls.axaml", UriKind.Relative)
		});
	}

	public override void OnFrameworkInitializationCompleted()
	{
		base.OnFrameworkInitializationCompleted();
		if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
			return;

		Dispatcher.UIThread.UnhandledException += (_, e) => ExceptionHelper.LogError(e.Exception);
		desktop.Exit += OnExit;
		var splash = new StartupSplash();
		splash.Show();
		Dispatcher.UIThread.Post(() => OpenMainWindow(desktop, splash), DispatcherPriority.Background);
	}

	private void OpenMainWindow(IClassicDesktopStyleApplicationLifetime desktop, StartupSplash splash)
	{
		try
		{
			ProtoBufInitializer.Init();
			CommonConstants.Initialize();
			Configuration.ValidateConfiguration();
			SetStartupCulture();
			AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
			instanceMutex = new Mutex(initiallyOwned: false, ApplicationExtensions.GetInstanceBaseDirectoryNameOnly());

			legacyApplication = new System.Windows.Application { ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown };
			legacyApplication.DispatcherUnhandledException += (_, e) => ExceptionHelper.LogError(e.Exception);
			AppTheme.Initialize(legacyApplication);
			ApplyTheme();
			AppTheme.Changed += OnThemeChanged;

			string path = desktop.Args?.FirstOrDefault();
			if (Uri.TryCreate(Environment.GetEnvironmentVariable("ClickOnce_ActivationUri"), UriKind.Absolute, out Uri activationUri))
				path = activationUri.LocalPath;

			var window = new MainWindowV5(path);
			ApplicationExtensions.BaseOwner = window;
			desktop.MainWindow = window;
			desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
			window.Show();
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			desktop.Shutdown(1);
		}
		finally
		{
			if (splash.IsVisible)
				splash.Close();
		}
	}

	private void OnExit(object sender, ControlledApplicationLifetimeExitEventArgs e)
	{
		AppTheme.Changed -= OnThemeChanged;
		AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmbeddedAssembly;
		legacyApplication?.Shutdown();
		if (instanceMutex != null)
		{
			instanceMutex.Dispose();
			ApplicationExtensions.DeleteInstanceBaseDirectory();
		}
	}

	private void OnThemeChanged(object sender, EventArgs e) => ApplyTheme();

	private void ApplyTheme() => RequestedThemeVariant = AppTheme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;

	private static void SetStartupCulture()
	{
		CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
		string language = Configuration.GetConfiguration().CurrentLanguage switch
		{
			CommonEnums.eLanguare.English => "en-US",
			CommonEnums.eLanguare.Turkey => "tr-TR",
			CommonEnums.eLanguare.Russian => "ru-RU",
			CommonEnums.eLanguare.Hungarian => "hu-HU",
			CommonEnums.eLanguare.Polish => "pl-PL",
			CommonEnums.eLanguare.Arabic => "ar-AE",
			_ => null
		};
		if (language != null)
		{
			CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
			System.Windows.Forms.Application.CurrentInputLanguage = System.Windows.Forms.InputLanguage.FromCulture(CultureInfo.CurrentUICulture);
		}
	}

	private static Assembly ResolveEmbeddedAssembly(object sender, ResolveEventArgs args)
	{
		string dllName = new AssemblyName(args.Name).Name + ".dll";
		Assembly assembly = typeof(SteelsCAM.CommonResources.CommonResources).Assembly;
		string resource = assembly.GetManifestResourceNames().FirstOrDefault(name => name.EndsWith(dllName));
		if (string.IsNullOrEmpty(resource))
			return null;

		using Stream stream = assembly.GetManifestResourceStream(resource);
		if (stream == null)
			return null;

		byte[] bytes = new byte[checked((int)stream.Length)];
		stream.ReadExactly(bytes);
		return Assembly.Load(bytes);
	}
}
