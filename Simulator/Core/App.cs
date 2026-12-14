using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using ExceptionHelper = CommonHelpers.ExceptionHelper;
using SteelsCAM.Appearance;
using SteelsCAM.Data;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator;

public sealed class App : Application
{
	private Process ownerProcess;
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
				.StartWithClassicDesktopLifetime(args, ShutdownMode.OnMainWindowClose);
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			return 1;
		}
	}

	public override void Initialize()
	{
		RequestedThemeVariant = (OperatingSystem.IsWindows() ? WindowsThemeSettings.ReadMode() : null) switch
		{
			"Dark" => ThemeVariant.Dark,
			"Light" => ThemeVariant.Light,
			_ => ThemeVariant.Default
		};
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
			desktop.Exit += (_, _) => DisposeOwner();
			Dispatcher.UIThread.UnhandledException += (_, e) =>
			{
				e.Handled = true;
				ExceptionHelper.LogError(e.Exception);
				Dispatcher.UIThread.Post(() => desktop.Shutdown(1));
			};
			Dispatcher.UIThread.Post(async () => await OpenFromArguments(desktop.Args ?? []));
		}
		base.OnFrameworkInitializationCompleted();
	}

	private async Task OpenFromArguments(string[] arguments)
	{
		try
		{
			if (!WatchOwner(arguments))
			{
				desktop.Shutdown();
				return;
			}
			string path = GetArgument(arguments, "filepath");
			if (arguments.Length == 0 && Debugger.IsAttached)
				path = await ChooseDebugFile();
			if (string.IsNullOrWhiteSpace(path))
			{
				if (arguments.Length != 0 || !Debugger.IsAttached)
					ShowInvalidArguments();
				else
					desktop.Shutdown();
				return;
			}

			var simulator = new WPFSimulatorEx(path, RectangleF.Empty);
			desktop.MainWindow = simulator.Window;
			simulator.Window.Show();
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
			desktop.Shutdown(1);
		}
	}

	private void ShowInvalidArguments()
	{
		var dismiss = new Button
		{
			Content = LocalizedText.Get("Common.Ok"), IsDefault = true, IsCancel = true,
			MinWidth = 80, HorizontalAlignment = HorizontalAlignment.Right
		};
		var notice = new Window
		{
			Title = ProductIdentity.Name, CanResize = false, Width = 420, SizeToContent = SizeToContent.Height,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Content = new StackPanel
			{
				Margin = new Thickness(16),
				Spacing = 16,
				Children =
				{
					new TextBlock { Text = LocalizedText.Get("Simulation.InvalidArguments"), TextWrapping = TextWrapping.Wrap },
					dismiss
				}
			}
		};
		dismiss.Click += (_, _) => notice.Close();
		desktop.MainWindow = notice;
		notice.Show();
		dismiss.Focus();
	}

	private bool WatchOwner(string[] arguments)
	{
		if (Array.IndexOf(arguments, "ownerpid") < 0)
			return true;
		if (!int.TryParse(GetArgument(arguments, "ownerpid"), NumberStyles.None, CultureInfo.InvariantCulture, out int id)
			|| !long.TryParse(GetArgument(arguments, "ownerstart"), NumberStyles.None, CultureInfo.InvariantCulture, out long started))
			return false;
		try
		{
			ownerProcess = Process.GetProcessById(id);
			if (ownerProcess.StartTime.ToUniversalTime().Ticks != started)
				return false;
			ownerProcess.Exited += OwnerExited;
			ownerProcess.EnableRaisingEvents = true;
			return !ownerProcess.HasExited;
		}
		catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
		{
			return false;
		}
	}

	private void OwnerExited(object sender, EventArgs e) => Dispatcher.UIThread.Post(() => desktop.Shutdown(), DispatcherPriority.Send);

	private void DisposeOwner()
	{
		if (ownerProcess == null)
			return;
		ownerProcess.Exited -= OwnerExited;
		ownerProcess.Dispose();
		ownerProcess = null;
	}

	private static string GetArgument(string[] arguments, string name)
	{
		int index = Array.IndexOf(arguments, name);
		return index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : null;
	}

	private static async Task<string> ChooseDebugFile()
	{
		var owner = new Window();
		try
		{
			var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				FileTypeFilter = [new FilePickerFileType("MPG") { Patterns = ["*.mpg"] }, FilePickerFileTypes.All]
			});
			return files.Count > 0 ? files[0].TryGetLocalPath() : null;
		}
		finally
		{
			owner.Close();
		}
	}
}
