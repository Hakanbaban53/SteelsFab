using System;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using ExceptionHelper = CommonHelpers.ExceptionHelper;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator;

public sealed class App : Application
{
	private IClassicDesktopStyleApplicationLifetime desktop;

	[STAThread]
	public static int Main(string[] args)
	{
		try
		{
			CultureInfo numericCulture = CultureInfo.GetCultureInfo("en-US");
			CultureInfo interfaceCulture = CultureInfo.GetCultureInfo(GetArgument(args, "currentculture") ?? "en-US");
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = numericCulture;
			CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = interfaceCulture;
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
		Styles.Add(new StyleInclude(new Uri("avares://" + typeof(App).Assembly.GetName().Name + "/"))
		{
			Source = new Uri("Appearance/Controls.axaml", UriKind.Relative)
		});
	}

	public override void OnFrameworkInitializationCompleted()
	{
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
		{
			desktop = lifetime;
			AppTheme.Initialize(this);
			desktop.Exit += (_, _) => AppTheme.Shutdown();
			Dispatcher.UIThread.UnhandledException += (_, e) =>
			{
				e.Handled = true;
				ExceptionHelper.LogError(e.Exception);
				Dispatcher.UIThread.Post(() => desktop.Shutdown(1));
			};
			Dispatcher.UIThread.Post(() => OpenFromArguments(desktop.Args ?? []));
		}
		base.OnFrameworkInitializationCompleted();
	}

	private void OpenFromArguments(string[] arguments)
	{
		string temporaryJob = GetArgument(arguments, "temporaryjob");
		try
		{
			if (arguments.Length == 0)
			{
				ShowFilePicker();
				return;
			}
			string path = arguments.Length == 1 ? arguments[0] : temporaryJob ?? GetArgument(arguments, "filepath");
			if (!File.Exists(path) || (temporaryJob != null && !ApplicationExtensions.IsTemporarySimulationJob(temporaryJob)))
			{
				DialogHelper.ShowMessage(null, LocalizedText.Get("Simulation.InvalidArguments"));
				desktop.Shutdown(1);
				return;
			}

			var simulator = new SimulationController(path);
			desktop.MainWindow = simulator.Window;
			desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
			simulator.Window.Show();
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			desktop.Shutdown(1);
		}
		finally
		{
			if (temporaryJob != null)
				ApplicationExtensions.DeleteTemporarySimulationJob(temporaryJob);
		}
	}

	private void ShowFilePicker()
	{
		var picker = new OpenFileDialogWithPreview(Configuration.GetConfiguration().OpenFileDialogFolderPath,
			allowMultiple: false, CommonEnums.FileExtension.ESSI)
		{
			ShowInTaskbar = true,
			WindowStartupLocation = WindowStartupLocation.CenterScreen
		};
		picker.Closed += (_, _) =>
		{
			string path = picker.SelectedFiles.Count == 0 ? null : picker.SelectedFiles[0];
			picker.Dispose();
			if (path == null)
				desktop.Shutdown();
			else
				OpenFromArguments([path]);
		};
		desktop.MainWindow = picker;
		picker.Show();
	}

	private static string GetArgument(string[] arguments, string name)
	{
		int index = Array.IndexOf(arguments, name);
		return index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : null;
	}
}
