using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Platform.Storage;
using CommonHelpers;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator;

public sealed partial class App
{
	private static Control CreateActivityView()
	{
		string openLabel = LocalizedText.Get("Wpf.openfiledialogwithpreview.Open");
		var host = new ContentControl();
		host[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("ThemeWindow");
		TopLevel topLevel = null;
		host.Loaded += (_, _) =>
		{
			topLevel = TopLevel.GetTopLevel(host);
			topLevel.BackRequested += CloseInspector;
		};
		host.Unloaded += (_, _) => topLevel.BackRequested -= CloseInspector;
		ShowWorkspace();
		return host;

		void CloseInspector(object sender, RoutedEventArgs e)
		{
			if (host.Content is SimulationWorkspace { Controller: not null } workspace && workspace.TryCloseInspector())
				e.Handled = true;
		}

		void ShowWorkspace(SimulationDocument document = null)
		{
			var workspace = new SimulationWorkspace();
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
					FileTypeFilter = [new FilePickerFileType("MPG")
					{
						Patterns = ["*.mpg"],
						MimeTypes = ["video/mpeg", "application/octet-stream", "text/plain"]
					}]
				});
				if (selected.Count == 0 || !host.IsLoaded)
					return;

				using var file = selected[0];
				if (!string.Equals(Path.GetExtension(file.Name), ".mpg", StringComparison.OrdinalIgnoreCase))
					throw new InvalidDataException("The selected file is not an MPG job.");

				using var reader = new StreamReader(await file.OpenReadAsync());
				var document = SimulationController.ReadDocument(file.Name, await reader.ReadToEndAsync());
				if (document.Motions.Length == 0)
					throw new InvalidDataException("The file contains no simulation moves.");
				if (host.IsLoaded)
					ShowWorkspace(document);
			}
			catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
			{
				ExceptionHelper.LogError(exception);
				header.JobError.Text = LocalizedText.Get("Simulation.CannotOpenJob");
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
