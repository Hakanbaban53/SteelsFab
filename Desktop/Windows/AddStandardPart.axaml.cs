using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using SteelsCAM.Data;

namespace SteelsCAM.Desktop;

public partial class AddStandardPart : Window
{
	public delegate void DelAddStandardPart(CAMShapeTool camshapeTool_0);
	public DelAddStandardPart AddStandradPartToList;

	private readonly string string_0;
	private StandardPartLibHelper.PartLibShape SelectedPart { get; }
	private List<IDrawObject> previewShapes;
	private Bitmap preview;
	private Bitmap diagram;

	public AddStandardPart()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "addstandardpart");
		Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
	}

	public AddStandardPart(string file) : this()
	{
		string_0 = file;
		SelectedPart = StandardPartLibHelper.DeserializePart(file);
		var directory = ApplicationPaths.StandardPartImagesDirectory;
		if (!Directory.Exists(directory))
			return;
		var path = Directory.EnumerateFiles(directory).FirstOrDefault(candidate =>
			string.Equals(Path.GetFileNameWithoutExtension(candidate), Path.GetFileNameWithoutExtension(file),
				StringComparison.InvariantCultureIgnoreCase));
		method_3(path);
	}

	private void CreateDimensionFields()
	{
		for (int i = 0; i < SelectedPart.Inputs.Count; i++)
		{
			var input = SelectedPart.Inputs[i];
			var field = new TextBox { Text = input.InputValue, Tag = input };
			field.Classes.Add("application-dialog");
			field.Classes.Add("dimension-field");
			field.TextChanged += method_6;
			field.AddHandler(TextInputEvent, method_4, RoutingStrategies.Tunnel);
			field.LostFocus += method_5;
			string key = input.InputName.ToLowerInvariant();
			var caption = Resources.TryGetResource(key, ActualThemeVariant, out var resource)
				? (string)resource : input.InputName.ToUpperInvariant();
			var label = new Label
			{
				Content = new TextBlock { Text = caption, TextWrapping = TextWrapping.Wrap },
				Target = field,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0, 0, 0, 6),
				Padding = new Thickness(0)
			};
			AutomationProperties.SetName(field, caption);
			pnlProperty.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
			Grid.SetRow(label, i);
			Grid.SetRow(field, i);
			Grid.SetColumn(field, 2);
			pnlProperty.Children.Add(label);
			pnlProperty.Children.Add(field);
		}
	}

	private void method_3(string path)
	{
		if (string.IsNullOrEmpty(path))
			return;
		diagram = new Bitmap(path);
		imgShape.Source = diagram;
		DiagramFrame.IsVisible = true;
	}

	private void method_4(object sender, TextInputEventArgs e)
	{
		e.Handled = e.Text?.Any(character => character != '.' && !char.IsNumber(character)) == true;
	}

	private void method_5(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox field && string.IsNullOrEmpty(field.Text))
			field.Text = "0";
	}

	private void method_6(object sender, TextChangedEventArgs e)
	{
		var field = (TextBox)sender;
		if (string.IsNullOrWhiteSpace(field.Text))
			return;

		var input = (StandardPartLibHelper.PartLibShapeInput)field.Tag;
		input.InputValue = field.Text;
		method_7(StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart));
	}

	private void method_7(List<IDrawObject> shapes)
	{
		var part = CAMShapeTool.CreateCAMShape(shapes);
		if (part == null)
			previewShapes = shapes;
		else
		{
			part.DrawingFillColor = ((ISolidColorBrush)Resources["ThemeAccentFill"]).Color.ToString();
			previewShapes = [part];
		}
		RefreshPreview();
	}

	private void StandardPartSizeChanged(object sender, SizeChangedEventArgs e)
	{
		bool compact = e.NewSize.Width < 650;
		Classes.Set("compact", compact);
		PartLayout.ColumnDefinitions[1].Width = new GridLength(compact ? 0 : 16);
		PartLayout.ColumnDefinitions[2].Width = new GridLength(compact ? 0 : 292);
		PartLayout.RowDefinitions[0].Height = compact
			? new GridLength(Math.Clamp(e.NewSize.Height * 0.28, 92, 190))
			: GridLength.Star;
		PartLayout.RowDefinitions[1].Height = compact ? GridLength.Star : new GridLength(0);
		Grid.SetRow(DimensionsCard, compact ? 1 : 0);
		Grid.SetColumn(DimensionsCard, compact ? 0 : 2);
		DimensionsCard.Margin = compact ? new Thickness(0, 8, 0, 0) : default;
	}

	private void PreviewViewport_SizeChanged(object sender, SizeChangedEventArgs e) => RefreshPreview();

	private void RefreshPreview()
	{
		if (previewShapes == null || PreviewViewport.Bounds.Width < 1 || PreviewViewport.Bounds.Height < 1)
			return;

		var image = CanvasObjectDrawing.RenderPreview(previewShapes, (int)(PreviewViewport.Bounds.Width * RenderScaling),
			(int)(PreviewViewport.Bounds.Height * RenderScaling), screen: true);
		imgPart.Source = image;
		preview?.Dispose();
		preview = image;
		NoDataMessage.IsVisible = image == null;
	}

	private void ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon) =>
		DialogHelper.ShowMessage(this, message, title, buttons, icon);

	protected override void OnClosed(EventArgs e)
	{
		imgPart.Source = null;
		imgShape.Source = null;
		preview?.Dispose();
		diagram?.Dispose();
		base.OnClosed(e);
	}

	private void btnAdd_Click(object sender, RoutedEventArgs e)
	{
		if (AddStandradPartToList != null)
		{
			List<IDrawObject> camShapeOfPartLibShape = StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart);
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(camShapeOfPartLibShape);
			if (cAMShapeTool == null)
			{
				ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("INVALID_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return;
			}
			string uniqueTmpStandardPartFileName = ApplicationExtensions.GetUniqueTmpStandardPartFileName();
			new CCAImportExport().Save(camShapeOfPartLibShape, uniqueTmpStandardPartFileName);
			cAMShapeTool.Data = uniqueTmpStandardPartFileName;
			Close();
			AddStandradPartToList(cAMShapeTool);
		}
	}

	private void btnSetAsDefault_Click(object sender, RoutedEventArgs e)
	{
		if (StandardPartLibHelper.SerializePart(SelectedPart, string_0))
		{
			ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVED"), CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
		else
		{
			ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVING_FAILED"), CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (SelectedPart == null)
		{
			return;
		}
		CreateDimensionFields();
		method_7(StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart));
	}
}
