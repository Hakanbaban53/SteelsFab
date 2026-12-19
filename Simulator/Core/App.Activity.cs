using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using ExceptionHelper = CommonHelpers.ExceptionHelper;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator;

public sealed partial class App
{
	internal static Func<string, string, Task> ActivityShareHandler { get; set; }
	private static string pendingActivityPath;
	internal static event Action<string> ActivityFileReceived;

	internal static void SetActivityFilePath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return;
		if (ActivityFileReceived is { } handler)
			Dispatcher.UIThread.Post(() => handler(path));
		else
			pendingActivityPath = path;
	}

	internal static string ConsumeActivityFilePath()
	{
		string path = pendingActivityPath;
		pendingActivityPath = null;
		return path;
	}

	private static Control CreateActivityView()
	{
		string openLabel = LocalizedText.Get("Wpf.openfiledialogwithpreview.Open");
		var host = new ContentControl();
		ActivityInsets.ApplyTo(host);
		TopLevel topLevel = null;
		host.Loaded += (_, _) =>
		{
			topLevel = TopLevel.GetTopLevel(host);
			topLevel.BackRequested += CloseInspector;
		};
		host.Unloaded += (_, _) => topLevel.BackRequested -= CloseInspector;
		ActivityFileReceived += OpenActivityFile;
		host.Unloaded += (_, _) => ActivityFileReceived -= OpenActivityFile;
		ShowWorkspace();
		if (ConsumeActivityFilePath() is { } initialPath)
			Dispatcher.UIThread.Post(() => OpenActivityFile(initialPath));
		return host;

		void CloseInspector(object sender, RoutedEventArgs e)
		{
			if (host.Content is SimulationWorkspace { Controller: not null } workspace && workspace.TryCloseInspector())
				e.Handled = true;
		}

		void ShowWorkspace(SimulationDocument document = null)
		{
			var workspace = new SimulationWorkspace();
			workspace.SetShareHandler(ActivityShareHandler);
			var header = workspace.Header;
			header.OpenJob.Content = openLabel;
			header.OpenJob.IsVisible = true;
			header.OpenJob.Click += SelectJob;
			workspace.Viewport.IsVisible = workspace.PlaybackControls.IsVisible = document != null;
			header.HeaderMetadata.IsVisible = document != null;
			if (document != null)
				workspace.LoadActivityDocument(document);
			host.Content = workspace;
		}

		async void OpenActivityFile(string path)
		{
			try
			{
				string contents = await File.ReadAllTextAsync(path);
				ShowWorkspace(SimulationController.ReadDocument(Path.GetFileName(path), contents));
			}
			catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
			{
				ExceptionHelper.LogError(exception);
				if (host.Content is SimulationWorkspace workspace)
				{
					workspace.Header.JobError.Text = LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message;
					workspace.Header.JobError.IsVisible = true;
				}
			}
			finally
			{
				try { File.Delete(path); }
				catch (IOException) { }
				catch (UnauthorizedAccessException) { }
			}
		}

		async void SelectJob(object sender, RoutedEventArgs e)
		{
			var workspace = (SimulationWorkspace)host.Content;
			var header = workspace.Header;
			header.OpenJob.IsEnabled = false;
			header.JobError.IsVisible = false;
			try
			{
				var selected = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
				{
					Title = openLabel,
					FileTypeFilter = [new FilePickerFileType(LocalizedText.Get("Program.FileTypes"))
					{
						Patterns = ["*.mpg", "*.nc", "*.cam", "*.gcode"],
						MimeTypes = ["video/mpeg", "application/octet-stream", "text/plain"]
					}]
				});
				if (selected.Count == 0 || !host.IsLoaded)
					return;

				using var file = selected[0];
				using var reader = new StreamReader(await file.OpenReadAsync());
				var document = SimulationController.ReadDocument(file.Name, await reader.ReadToEndAsync());
				if (host.IsLoaded)
					ShowWorkspace(document);
			}
			catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
			{
				ExceptionHelper.LogError(exception);
				header.JobError.Text = LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message;
				header.JobError.IsVisible = true;
			}
			finally
			{
				header.OpenJob.IsEnabled = true;
				if (host.IsLoaded && ReferenceEquals(host.Content, workspace))
					header.OpenJob.Focus();
			}
		}

	}
}
