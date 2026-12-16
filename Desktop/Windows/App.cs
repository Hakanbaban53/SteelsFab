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
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.Desktop;

public sealed class App : Application
{
	private Mutex instanceMutex;

	[STAThread]
	public static int Main(string[] args)
	{
		AppDomain.CurrentDomain.UnhandledException += (_, e) => ExceptionHelper.LogError(e.ExceptionObject as Exception);
		TaskScheduler.UnobservedTaskException += (_, e) => ExceptionHelper.LogError(e.Exception);

		try
		{
			return AppBuilder.Configure<App>().UsePlatformDetect()
				.StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			if (args is ["--verify-startup", _])
				Console.Error.WriteLine(exception);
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
		AppTheme.Initialize(this);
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

			string path = desktop.Args?.FirstOrDefault();
			bool verifyStartup = desktop.Args is ["--verify-startup", _];
			if (verifyStartup)
				path = Path.GetFullPath(desktop.Args[1]);
			else if (Uri.TryCreate(Environment.GetEnvironmentVariable("ClickOnce_ActivationUri"), UriKind.Absolute, out Uri activationUri))
				path = activationUri.LocalPath;

			var window = new MainWindowV5(path);
			ApplicationExtensions.BaseOwner = window;
			desktop.MainWindow = window;
			desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
			window.Show();
			if (verifyStartup)
			{
				Dispatcher.UIThread.Post(() => window.RequestAnimationFrame(_ =>
				{
					bool opened = window.HasOpenedDrawing(path);
					if (!opened)
						Console.Error.WriteLine($"The desktop did not load the startup drawing '{path}'.");
					desktop.Shutdown(opened ? 0 : 1);
				}), DispatcherPriority.ApplicationIdle);
			}
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			if (desktop.Args is ["--verify-startup", _])
				Console.Error.WriteLine(exception);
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
		AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmbeddedAssembly;
		AppTheme.Shutdown();
		if (instanceMutex != null)
		{
			instanceMutex.Dispose();
			ApplicationExtensions.DeleteInstanceBaseDirectory();
		}
	}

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
			WindowsInputLanguage.Apply(CultureInfo.CurrentUICulture);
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
