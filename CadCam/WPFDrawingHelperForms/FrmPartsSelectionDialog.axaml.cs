using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ApplyMode = SteelsCAM.CadCam.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmPartsSelectionDialog : Window
{
	public ApplyMode ApplyOperationMode { get; set; }

	public bool Applied { get; private set; }

	public FrmPartsSelectionDialog() : this(ApplyMode.OnlyCurrentPart)
	{
	}

	public FrmPartsSelectionDialog(ApplyMode mode) : this(mode, double.NaN)
	{
		SetPreviews("part-selected.png", "part-sameposition.png", "part-all.png");
	}

	protected FrmPartsSelectionDialog(ApplyMode mode, double previewHeight)
	{
		InitializeComponent();
		AddHandler(KeyDownEvent, Window_KeyDown, RoutingStrategies.Tunnel);
		ApplyOperationMode = mode == ApplyMode.Cancel ? ApplyMode.OnlyCurrentPart : mode;
		if (!double.IsNaN(previewHeight))
		{
			foreach (var image in new[] { option1, option2, option3 })
			{
				image.Height = previewHeight;
				image.Stretch = Stretch.Fill;
			}
		}
	}

	protected void SetPreviews(string current, string samePosition, string identical)
	{
		SetPreview(option1, current);
		SetPreview(option2, samePosition);
		SetPreview(option3, identical);
	}

	private void SetPreview(Image image, string file)
	{
		using var stream = AssetLoader.Open(new Uri($"avares://SteelsCAM.CadCam/Assets/{file}"));
		var bitmap = new Bitmap(stream);
		image.Source = bitmap;
		Closed += (_, _) =>
		{
			image.Source = null;
			bitmap.Dispose();
		};
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		var selection = ApplyOperationMode switch
		{
			ApplyMode.SamePositionParts => rbtnApplyForSamePositionParts,
			ApplyMode.AllIdenticalParts => rbtnApplyForAllIdenticalParts,
			_ => rbtnApplyForThisPartOnly,
		};
		selection.IsChecked = true;
		selection.Focus();
	}

	private void rbtnApplyForThisPartOnly_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.OnlyCurrentPart;
	}

	private void rbtnApplyForSamePositionParts_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.SamePositionParts;
	}

	private void rbtnApplyForAllIdenticalParts_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.AllIdenticalParts;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		Applied = true;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Enter)
		{
			e.Handled = true;
			if (btnCancel.IsKeyboardFocusWithin)
				btnCancel_Click(sender, e);
			else
				btnApply_Click(sender, e);
		}
		else if (e.Key == Key.Escape)
		{
			e.Handled = true;
			btnCancel_Click(sender, e);
		}
	}
}
