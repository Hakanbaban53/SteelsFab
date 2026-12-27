using SteelsFab.CadCam;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using SteelsFab.CadCam.Shared.Controls;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using ExceptionHelper = SteelsFab.Data.CommonHelpers.ExceptionHelper;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using SteelsFab.Localization;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class App : Application
    {
        private IClassicDesktopStyleApplicationLifetime desktop = null!;
        private SimulatorArguments startup = null!;

        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                SimulatorArguments arguments = SimulatorArguments.Parse(args);
                CultureInfo numericCulture = CultureInfo.GetCultureInfo("en-US");
                CultureInfo interfaceCulture = CultureInfo.GetCultureInfo(arguments.InterfaceCulture);
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = numericCulture;
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = interfaceCulture;
                AppBuilder builder = AppBuilder.Configure(() => new App { startup = arguments }).UsePlatformDetect();
                if (OperatingSystem.IsMacOS() && SceneRenderingPreference.Read() != SceneRenderingMode.Cpu)
                {
                    _ = builder.With(new AvaloniaNativePlatformOptions
                    {
                        RenderingMode = [AvaloniaNativeRenderingMode.OpenGl, AvaloniaNativeRenderingMode.Metal, AvaloniaNativeRenderingMode.Software]
                    });
                }
                return builder.StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return 1;
            }
        }

        public override void Initialize()
        {
            NumberStepping.Register();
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
                Dispatcher.UIThread.Post(() => OpenJob(startup));
            }
            else if (ApplicationLifetime is IActivityApplicationLifetime activity)
            {
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                AppTheme.Initialize(this);
                Dispatcher.UIThread.UnhandledException += (_, e) =>
                {
                    e.Handled = true;
                    ExceptionHelper.LogError(e.Exception);
                };
                activity.MainViewFactory = CreateActivityView;
            }
            base.OnFrameworkInitializationCompleted();
        }

        private void OpenJob(SimulatorArguments arguments)
        {
            try
            {
                if (arguments.OpenFilePicker)
                {
                    ShowFilePicker();
                    return;
                }
                string? path = arguments.JobPath;
                if (!File.Exists(path) || (arguments.IsTemporaryJob && !ApplicationExtensions.IsTemporarySimulationJob(path)))
                {
                    _ = DialogHelper.ShowMessage(null, LocalizedText.Get("Simulation.InvalidArguments"));
                    desktop.Shutdown(1);
                    return;
                }

                SimulationWindow window = new(SimulationController.ReadDocument(path, File.ReadAllText(path)));
                desktop.MainWindow = window;
                desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
                window.Show();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                _ = DialogHelper.ShowMessage(null, LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message);
                ShowFilePicker();
            }
            finally
            {
                if (arguments is { IsTemporaryJob: true, JobPath: { } job })
                {
                    ApplicationExtensions.DeleteTemporarySimulationJob(job);
                }
            }
        }

        private void ShowFilePicker()
        {
            OpenFileDialogWithPreview picker = new(Configuration.GetConfiguration().OpenFileDialogFolderPath,
                allowMultiple: false, GCodeProgram.FileTypes)
            {
                ShowInTaskbar = true,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            picker.Closed += (_, _) =>
            {
                string? path = picker.SelectedFiles.Count == 0 ? null : picker.SelectedFiles[0];
                picker.Dispose();
                if (path == null)
                {
                    desktop.Shutdown();
                }
                else
                {
                    OpenJob(new SimulatorArguments(path, startup.InterfaceCulture, IsTemporaryJob: false, OpenFilePicker: false));
                }
            };
            desktop.MainWindow = picker;
            DialogHelper.FitToWorkingArea(null, picker);
            picker.Show();
        }
    }
}
