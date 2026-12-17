using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Data.Storage;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class DialogTestApplication : Application
{
	public static AppBuilder BuildAvaloniaApp() =>
		AppBuilder.Configure<DialogTestApplication>()
			.UseSkia()
			.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

	public override void Initialize() => Styles.Add(new FluentTheme());
}

[CollectionDefinition(nameof(DialogInteractionTests), DisableParallelization = true)]
public sealed class DialogInteractionTestCollection;

[Collection(nameof(DialogInteractionTests))]
public sealed class DialogInteractionTests
{
	[Theory]
	[InlineData(PhysicalKey.Enter, true)]
	[InlineData(PhysicalKey.Escape, false)]
	public async Task CompactLeadWarningReturnsTheKeyboardChoiceToItsOwner(PhysicalKey key, bool accepted)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var dialog = new FrmLeadInLeadOutValidationErrorDialog { Width = 344, Height = 312 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				dialog.KeyPressQwerty(key, RawInputModifiers.None);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.Equal(accepted, dialog.IsOkClicked);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task RemnantPreviewSelectsTheSameRegionAfterResizeAndEscapeDiscardsTheDraft()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var remnant = new StockUsedSheetInfo
			{
				Width = 100,
				Height = 100,
				RemainingSheetBoundingBox = new RectangleF(450, 200, 100, 100),
				UsedPortionInfo = StockUsedPortionInfo.CreateNew([], []),
			};
			var dialog = new FrmStockSheetSaveDialogNew(new StockHelper.DummyUsedSheetInfo
			{
				SheetRectangle = new RectangleF(0, 0, 1000, 500),
				LatestStockUsedSheetInfos = [remnant],
			}) { Width = 344, Height = 500 };
			var owner = new Window();
			var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			dialog.Loaded += (_, _) => loaded.SetResult();
			int saveCount = 0;
			dialog.SaveSheetStockDelegate = (stock, _) =>
			{
				Assert.Equal("saved", stock.Code);
				Assert.Equal(100, stock.Width);
				saveCount++;
				return true;
			};
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5));
				var viewport = dialog.FindControl<Grid>("previewViewport");
				var editorPanel = dialog.FindControl<Grid>("pnlSaveDialog");
				Assert.NotNull(dialog.FindControl<Image>("previewCamCanvas").Source);
				ClickPreview(new Point(5, 5));
				Assert.False(editorPanel.IsVisible);

				ClickPreview(new Rect(viewport.Bounds.Size).Center);
				var editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
				editor.FindControl<TextBox>("txtSheetCode").Text = "discarded";
				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				Assert.False(editorPanel.IsVisible);
				Assert.Equal(0, saveCount);

				dialog.Width = 624;
				dialog.Height = 312;
				dialog.UpdateLayout();
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				ClickPreview(new Rect(viewport.Bounds.Size).Center);
				editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
				var code = editor.FindControl<TextBox>("txtSheetCode");
				Assert.True(string.IsNullOrEmpty(code.Text));
				code.Text = "saved";
				editor.FindControl<Button>("btnOK").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(1, saveCount);
				Assert.False(editorPanel.IsVisible);
				Assert.True(dialog.IsVisible);
				dialog.Close();
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(owner.IsVisible);

				void ClickPreview(Point position)
				{
					Point target = viewport.TranslatePoint(position, dialog).Value;
					dialog.MouseDown(target, MouseButton.Left);
					dialog.MouseUp(target, MouseButton.Left);
				}
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task NewSheetRejectsInvalidLengthAndAcceptsCorrectedLengthAfterResize()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var sheet = new NewSheetInputParam { Width = 3000, Height = 1500 };
			var dialog = new FrmInputDialogV2(sheet, false, true);
			var owner = new Window();
			owner.Show();

			try
			{
				var completion = dialog.ShowDialog(owner);
				var length = dialog.GetVisualDescendants().OfType<TextBox>().First();
				var ok = dialog.FindControl<Button>("btnOk");
				length.Text = "0";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(dialog.IsVisible);
				Assert.False(dialog.Accepted);
				Assert.Contains("invalid", length.Classes);

				dialog.Width = 320;
				dialog.MaxHeight = 200;
				dialog.UpdateLayout();
				Assert.Equal("0", length.Text);
				Assert.Same(length, dialog.FocusManager?.GetFocusedElement());

				length.Text = "2400";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(dialog.Accepted);
				Assert.Equal(2400, sheet.Width);
				Assert.Equal(1500, sheet.Height);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task ClosingConfirmationLeavesParentDraftOpenAndReturnsCancel()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var sheet = new NewSheetInputParam { Width = 3000, Height = 1500 };
			var parent = new FrmInputDialogV2(sheet, false, true);
			owner.Show();

			try
			{
				var parentCompletion = parent.ShowDialog(owner);
				var length = parent.GetVisualDescendants().OfType<TextBox>().First();
				length.Text = "2000";
				var confirmation = new FrmMessageBoxExtended(new string('a', 1400), "Confirm",
					CommonEnums.MessageBoxButtons.YesNoCancel, CommonEnums.MessageBoxIcon.Warning);
				var confirmationCompletion = confirmation.ShowDialog(parent);
				confirmation.Close();
				await confirmationCompletion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.Equal(CommonEnums.MessageBoxResult.Cancel, confirmation.Outcome);
				Assert.True(parent.IsVisible);
				Assert.False(parentCompletion.IsCompleted);
				Assert.Equal("2000", length.Text);

				parent.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await parentCompletion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.False(parent.Accepted);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (parent.IsVisible)
					parent.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommandEnums.CommandStatusExtended.Step1)]
	[InlineData(CommandEnums.CommandStatusExtended.Step3)]
	public async Task CancellingPointSelectionClosesTheHiddenDimensionDialog(CommandEnums.CommandStatusExtended placementStep)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			owner.Show();
			var dialog = new FrmPropertyDialogV2();
			var closed = false;
			dialog.Closed += (_, _) => closed = true;

			try
			{
				var completion = dialog.ShowDialog(owner);
				dialog.IsHidden = true;
				dialog.Hide();
				var command = new LinearDimensionCommand(true, null, dialog)
				{
					CurrentCommandStatusExtended = placementStep
				};

				command.Cancel();

				Assert.True(closed);
				Assert.True(owner.IsVisible);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
			}
			finally
			{
				if (!closed)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task EscapeClosesCustomSortWithoutApplying()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var dialog = new FrmSortPartsDialog([], Configuration.CreateApplicationDefaults());
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.False(dialog.Accepted);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task RestoringConsumableCostsRevertsPriceAndCurrency()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var dialog = new FrmConsumableCostManagment();
			var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			dialog.Loaded += (_, _) => loaded.SetResult();
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5));
				var currency = dialog.FindControl<ComboBox>("cbCurrency");
				var price = dialog.FindControl<TextBox>("txtTorchPrice");
				var previousCurrency = currency.SelectedItem;
				var previousPrice = price.Text;
				Assert.NotNull(previousCurrency);

				currency.SelectedIndex = (currency.SelectedIndex + 1) % currency.Items.Count;
				Assert.True(price.Focus());
				price.SelectAll();
				dialog.KeyTextInput("19");
				Assert.NotSame(previousCurrency, currency.SelectedItem);
				Assert.Equal("19", price.Text);
				var restore = dialog.FindControl<Button>("btnReset");
				restore.Focus();
				restore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

				Assert.Same(previousCurrency, currency.SelectedItem);
				Assert.Equal(previousPrice, price.Text);
				dialog.Close();
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CompactArrayKeepsBothDraftsAndReturnsThePolarCenterPick()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var input = new CopyAsArrayByOptionCadInputParam();
			var owner = new Window();
			var dialog = new FrmCopyAsArrayDialog(input) { Width = 344 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				var rectangular = dialog.FindControl<RadioButton>("radioAsRectangularArray");
				var polar = dialog.FindControl<RadioButton>("radioAsPolarArray");
				var rows = dialog.FindControl<TextBox>("txtRowQuantity");
				var parts = dialog.FindControl<TextBox>("txtPartQuantity");
				rows.Text = "2";
				polar.IsChecked = true;
				polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(rows.IsEffectivelyVisible);
				Assert.True(parts.IsEffectivelyVisible);
				parts.Text = "3";

				rectangular.IsChecked = true;
				rectangular.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(rows.IsEffectivelyVisible);
				Assert.Equal("2", rows.Text);
				polar.IsChecked = true;
				polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal("3", parts.Text);
				dialog.FindControl<Button>("btnPickCenterPoint").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.True(dialog.IsOkClicked);
				Assert.True(input.IsPcikCenterPoint);
				Assert.False(input.IsRectangularArray);
				Assert.Equal(3, input.PartsQty);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task FolderPickerReturnsOnlyTheConfirmedDirectory()
	{
		var temporary = Directory.CreateTempSubdirectory("steelscam-folder-picker-");
		try
		{
			await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
			await session.Dispatch(async () =>
			{
				var ownerDraft = new TextBox { Text = "Existing setting" };
				var owner = new Window { Content = ownerDraft };
				owner.Show();
				try
				{
					var cancelled = new FolderSelectionDialog("Choose directory", temporary.FullName, allowNewFolder: true);
					var cancellation = cancelled.ShowDialog<string>(owner);
					cancelled.FindControl<Button>("cancelButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Assert.Null(await cancellation.WaitAsync(TimeSpan.FromSeconds(5)));
					Assert.True(owner.IsVisible);
					Assert.Equal("Existing setting", ownerDraft.Text);

					var selected = new FolderSelectionDialog("Choose directory", temporary.FullName, allowNewFolder: true);
					var selection = selected.ShowDialog<string>(owner);
					selected.FindControl<Button>("selectButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Assert.Equal(temporary.FullName, await selection.WaitAsync(TimeSpan.FromSeconds(5)));
					Assert.True(owner.IsVisible);
				}
				finally
				{
					owner.Close();
				}
				return true;
			}, CancellationToken.None);
		}
		finally
		{
			temporary.Delete();
		}
	}

	[Fact]
	public async Task LoopSettingsCommitOnlyAfterTheSelectedStrategyHasAValidLength()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var setting = new LoopSetting { IsArc = true, Radius = 5 };
			var owner = new Window();
			var dialog = new FrmLoopSettingDialog(setting) { Width = 344 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				var length = dialog.FindControl<TextBox>("txtRadius");
				var ok = dialog.FindControl<Button>("btnOk");
				dialog.FindControl<RadioButton>("rbtnStrategy2").IsChecked = true;
				length.Text = "-1";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(dialog.IsOkClicked);
				Assert.True(setting.IsArc);
				Assert.Equal(5, setting.Radius);
				Assert.Contains("invalid", length.Classes);

				length.Text = "8";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(dialog.IsOkClicked);
				Assert.False(setting.IsArc);
				Assert.Equal(8, setting.Radius);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task DisplaySettingsRefreshSelectedLabelsWithoutChangingSelections()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var originalCulture = CultureInfo.CurrentUICulture;
			try
			{
				CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
				var display = new DisplaySettings { RenderingMode = SceneRenderingMode.Automatic };
				var ruler = display.FindControl<ComboBox>("cmbRulerStyle");
				var rendering = display.FindControl<ComboBox>("cmbRendering3d");
				ruler.SelectedIndex = 1;

				CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar-AE");
				display.RefreshLanguage();

				Assert.Equal(1, ruler.SelectedIndex);
				Assert.Equal(LocalizedText.Get("Wpf.ucoptiondialog.ThickRuler"), ruler.SelectionBoxItem);
				Assert.Equal(SceneRenderingMode.Automatic, display.RenderingMode);
				Assert.Equal(LocalizedText.Get("Rendering3D.Automatic"), rendering.SelectionBoxItem);
			}
			finally
			{
				CultureInfo.CurrentUICulture = originalCulture;
			}
		}, CancellationToken.None);
	}

}
