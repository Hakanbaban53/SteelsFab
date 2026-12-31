using SteelsFab.CadCam;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;
using SteelsFab.CadCam.Shared.Controls;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.Platform.Storage;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal sealed class App : Application, IDisposable
    {
        private Mutex? instanceMutex;
        private ProcessStartInfo? startAfterExit;
        private DesktopArguments startup = null!;
        private NestFileActivation? fileActivation;
        private static readonly Queue<string> PendingNestFiles = new();
        private static MainWorkspace? activityWorkspace;
        private static MainWindow? desktopWindow;
        private static bool openingNestFile;

        internal static void QueueNestFile(string path)
        {
            Dispatcher.UIThread.Post(() =>
            {
                PendingNestFiles.Enqueue(path);
                OpenPendingNestFiles();
            });
        }

        private static async void OpenPendingNestFiles()
        {
            if (openingNestFile || (activityWorkspace == null && desktopWindow == null))
            {
                return;
            }
            openingNestFile = true;
            try
            {
                while (PendingNestFiles.TryDequeue(out string? path))
                {
                    if (desktopWindow is { } window)
                    {
                        await window.OpenAssociatedNestFile(path).ConfigureAwait(true);
                    }
                    else if (activityWorkspace is { } workspace)
                    {
                        await workspace.OpenAssociatedNestFile(path).ConfigureAwait(true);
                    }
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                openingNestFile = false;
            }
        }

        [STAThread]
        public static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) => ExceptionHelper.LogError((e.ExceptionObject as Exception)!);
            TaskScheduler.UnobservedTaskException += (_, e) => ExceptionHelper.LogError(e.Exception);

            DesktopArguments arguments = DesktopArguments.Parse(args);
            if (!arguments.VerifyStartup && NestFileActivation.IsNestFile(arguments.DrawingPath))
            {
                using NestFileActivation activation = new(ApplicationPaths.ProfileRoot);
                if (activation.TryForwardAsync(arguments.DrawingPath!).GetAwaiter().GetResult())
                {
                    return 0;
                }
            }
            try
            {
                if (OperatingSystem.IsWindows() && arguments.UninstallProduct != null)
                {
                    using Process? installer = Process.Start(arguments.CreateUninstallStartInfo());
                    try
                    {
                        string gallery = ApplicationPaths.LegacyUninstallGalleryDirectory;
                        if (Directory.Exists(gallery))
                        {
                            Directory.Delete(gallery, recursive: true);
                        }
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        ExceptionHelper.LogError(exception);
                    }
                    return 0;
                }
                AppBuilder builder = AppBuilder.Configure(() => new App { startup = arguments }).UsePlatformDetect();
                if (OperatingSystem.IsMacOS() && SceneRenderingPreference.Read() != SceneRenderingMode.Cpu)
                {
                    _ = builder.With(new AvaloniaNativePlatformOptions
                    {
                        RenderingMode = [AvaloniaNativeRenderingMode.OpenGl, AvaloniaNativeRenderingMode.Metal, AvaloniaNativeRenderingMode.Software]
                    });
                }
                if (OperatingSystem.IsLinux())
                {
#pragma warning disable AVALONIA_X11_CSD // Without it X11 ignores the extended client area and keeps the system title bar.
                    _ = builder.With(new X11PlatformOptions { EnableDrawnDecorations = true });
#pragma warning restore AVALONIA_X11_CSD
                }
                return builder.StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                if (arguments.VerifyStartup)
                {
                    Console.Error.WriteLine(exception);
                }

                return 1;
            }
        }

        public override void Initialize()
        {
            if (TryGetFeature(typeof(IActivatableLifetime)) is IActivatableLifetime activatable)
            {
                activatable.Activated += (_, args) =>
                {
                    if (args is FileActivatedEventArgs files)
                    {
                        foreach (IStorageItem file in files.Files)
                        {
                            if (file.TryGetLocalPath() is { } path && NestFileActivation.IsNestFile(path))
                            {
                                QueueNestFile(path);
                            }
                        }
                    }
                };
            }
            NumberStepping.Register();
            Styles.Add(new DesktopStyles());
        }

        public override void OnFrameworkInitializationCompleted()
        {
            base.OnFrameworkInitializationCompleted();
            if (ApplicationLifetime is IActivityApplicationLifetime activity)
            {
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                AppTheme.Initialize(this);
                Dispatcher.UIThread.UnhandledException += (_, e) =>
                {
                    e.Handled = true;
                    ExceptionHelper.LogError(e.Exception);
                };
                InitializeWorkspaceRuntime();
                StandardPartGallery.InstallAsset(new Uri("avares://SteelsFab/Assets/logo-128.png"), ApplicationPaths.ReportLogo);
                AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
                activity.MainViewFactory = () =>
                {
                    MainWorkspace workspace = new();
                    ContentControl host = new() { Content = workspace };
                    ActivityInsets.ApplyTo(host);
                    workspace.ConnectInput(workspace);
                    workspace.Unloaded += (_, _) => workspace.Dispose();
                    activityWorkspace = workspace;
                    OpenPendingNestFiles();
                    return host;
                };
                return;
            }

            if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            {
                return;
            }

            Dispatcher.UIThread.UnhandledException += (_, e) => ExceptionHelper.LogError(e.Exception);
            if (!startup.VerifyStartup)
            {
                fileActivation = new NestFileActivation(ApplicationPaths.ProfileRoot);
                _ = fileActivation.ListenAsync(QueueNestFile);
            }
            desktop.Exit += OnExit;
            AppTheme.Initialize(this);
            // Set outside the async method below, which would drop the culture at its first await.
            InitializeWorkspaceRuntime();
            SetStartupCulture();
            Dispatcher.UIThread.Post(() => OpenMainWindow(desktop), DispatcherPriority.Background);
        }

        private async void OpenMainWindow(IClassicDesktopStyleApplicationLifetime desktop)
        {
            StartupSplash? splash = null;
            try
            {
                splash = new StartupSplash();
                splash.Show();
                // Let the splash paint before the main window blocks the UI thread.
                await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Background);
                AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
                instanceMutex = new Mutex(initiallyOwned: false, Path.GetFileName(ApplicationPaths.InstanceDirectory));

                string? path = startup.VerifyStartup ? Path.GetFullPath(startup.DrawingPath!) : startup.DrawingPath;

                MainWindow window = new(path!, startup.VerifyStartup);
                ApplicationExtensions.BaseOwner = window;
                desktop.MainWindow = window;
                desktopWindow = window;
                desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
                window.Show();
                OpenPendingNestFiles();
                if (startup.VerifyStartup)
                {
                    // Large drawings are read on a worker thread, so the check waits for the read to end.
                    await window.InitialDrawingOpened.ConfigureAwait(true);
                    Dispatcher.UIThread.Post(() => window.RequestAnimationFrame(_ =>
                    {
                        bool opened = window.HasOpenedDrawing(path!);
                        if (!opened)
                        {
                            Console.Error.WriteLine($"The desktop did not load the startup drawing '{path}'.");
                        }

                        desktop.Shutdown(opened ? 0 : 1);
                    }), DispatcherPriority.ApplicationIdle);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                if (startup.VerifyStartup)
                {
                    Console.Error.WriteLine(exception);
                }

                desktop.Shutdown(1);
            }
            finally
            {
                splash?.Close();
            }
        }

        private static void InitializeWorkspaceRuntime()
        {
            ProtoBufInitializer.Init();
            CommonConstants.Initialize();
            Configuration.ValidateConfiguration();
        }

        /// <summary>Closes the application, unless the user keeps it open for unsaved work, and then starts the process.</summary>
        internal void CloseAndStart(ProcessStartInfo process)
        {
            startAfterExit = process;
            if ((ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.TryShutdown() != true)
            {
                startAfterExit = null;
            }
        }

        private void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
        {
            fileActivation?.Dispose();
            fileActivation = null;
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmbeddedAssembly;
            AppTheme.Shutdown();
            if (instanceMutex != null)
            {
                instanceMutex.Dispose();
                ApplicationExtensions.DeleteInstanceBaseDirectory();
            }
            if (startAfterExit != null)
            {
                try
                {
                    using Process? process = Process.Start(startAfterExit);
                }
                catch (Win32Exception exception)
                {
                    ExceptionHelper.LogError(exception);
                }
            }
        }

        private static void SetStartupCulture()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentUICulture = CommonFunction.GetInterfaceCulture(Configuration.GetConfiguration().CurrentLanguage);
            WindowsInputLanguage.Apply(CultureInfo.CurrentUICulture);
        }

        private static Assembly ResolveEmbeddedAssembly(object? sender, ResolveEventArgs args)
        {
            string dllName = new AssemblyName(args.Name).Name + ".dll";
            Assembly assembly = typeof(CommonResources.MessageContainer).Assembly;
            string? resource = assembly.GetManifestResourceNames().FirstOrDefault(name => name.EndsWith(dllName, StringComparison.Ordinal));
            if (string.IsNullOrEmpty(resource))
            {
                return null!;
            }

            using Stream? stream = assembly.GetManifestResourceStream(resource);
            if (stream == null)
            {
                return null!;
            }

            byte[] bytes = new byte[checked((int)stream.Length)];
            stream.ReadExactly(bytes);
            return Assembly.Load(bytes);
        }

        public void Dispose()
        {
            fileActivation?.Dispose();
            fileActivation = null;
            instanceMutex?.Dispose();
            instanceMutex = null;
        }
    }
}
