using System;
using System.Diagnostics;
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
using SteelsCAM.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Desktop
{
    internal sealed class App : Application, IDisposable
    {
        private Mutex instanceMutex;
        private DesktopArguments startup;

        [STAThread]
        public static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) => ExceptionHelper.LogError(e.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (_, e) => ExceptionHelper.LogError(e.Exception);

            DesktopArguments arguments = DesktopArguments.Parse(args);
            try
            {
                if (OperatingSystem.IsWindows() && arguments.UninstallProduct != null)
                {
                    using Process installer = Process.Start(arguments.CreateUninstallStartInfo());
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
                return builder.StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
            }
            catch (Exception exception)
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
            Styles.Add(new FluentTheme());
            Uri colorPickerTheme = new("avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml");
            Styles.Add(new StyleInclude(colorPickerTheme) { Source = colorPickerTheme });
            Styles.Add(new StyleInclude(new Uri("avares://" + typeof(App).Assembly.GetName().Name + "/"))
            {
                Source = new Uri("Appearance/Controls.axaml", UriKind.Relative)
            });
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
                AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
                activity.MainViewFactory = () =>
                {
                    MainWorkspace workspace = new();
                    ContentControl host = new() { Content = workspace };
                    ActivityInsets.ApplyTo(host);
                    workspace.ConnectInput(workspace);
                    workspace.Unloaded += (_, _) => workspace.Dispose();
                    return host;
                };
                return;
            }

            if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            {
                return;
            }

            Dispatcher.UIThread.UnhandledException += (_, e) => ExceptionHelper.LogError(e.Exception);
            desktop.Exit += OnExit;
            AppTheme.Initialize(this);
            StartupSplash splash = new();
            splash.Show();
            Dispatcher.UIThread.Post(() => OpenMainWindow(desktop, splash), DispatcherPriority.Background);
        }

        private void OpenMainWindow(IClassicDesktopStyleApplicationLifetime desktop, StartupSplash splash)
        {
            try
            {
                InitializeWorkspaceRuntime();
                SetStartupCulture();
                AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
                instanceMutex = new Mutex(initiallyOwned: false, Path.GetFileName(ApplicationPaths.InstanceDirectory));

                string path = startup.VerifyStartup ? Path.GetFullPath(startup.DrawingPath) : startup.DrawingPath;

                MainWindow window = new(path, startup.VerifyStartup);
                ApplicationExtensions.BaseOwner = window;
                desktop.MainWindow = window;
                desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
                window.Show();
                if (startup.VerifyStartup)
                {
                    Dispatcher.UIThread.Post(() => window.RequestAnimationFrame(_ =>
                    {
                        bool opened = window.HasOpenedDrawing(path);
                        if (!opened)
                        {
                            Console.Error.WriteLine($"The desktop did not load the startup drawing '{path}'.");
                        }

                        desktop.Shutdown(opened ? 0 : 1);
                    }), DispatcherPriority.ApplicationIdle);
                }
            }
            catch (Exception exception)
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
                if (splash.IsVisible)
                {
                    splash.Close();
                }
            }
        }

        private static void InitializeWorkspaceRuntime()
        {
            ProtoBufInitializer.Init();
            CommonConstants.Initialize();
            Configuration.ValidateConfiguration();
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
                CommonEnums.eLanguare.Portugese => throw new NotImplementedException(),
                CommonEnums.eLanguare.Spanish => throw new NotImplementedException(),
                CommonEnums.eLanguare.German => throw new NotImplementedException(),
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
            Assembly assembly = typeof(CommonResources.MessageContainer).Assembly;
            string resource = assembly.GetManifestResourceNames().FirstOrDefault(name => name.EndsWith(dllName));
            if (string.IsNullOrEmpty(resource))
            {
                return null;
            }

            using Stream stream = assembly.GetManifestResourceStream(resource);
            if (stream == null)
            {
                return null;
            }

            byte[] bytes = new byte[checked((int)stream.Length)];
            stream.ReadExactly(bytes);
            return Assembly.Load(bytes);
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
