using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class OptionDialogLayoutTests
    {
        [Fact]
        public async Task OptionActionsReachTheWindowEdgesOnTheWindowBackground()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                AddSharedStyles();
                FrmOptionDialog dialog = new([CommonEnums.OptionDialogTabs.SheetSize, CommonEnums.OptionDialogTabs.SheetMargins]);
                dialog.Show();
                try
                {
                    dialog.UpdateLayout();
                    UcOptionDialog options = dialog.OptionsView;
                    Border actions = options.FindControl<Border>("workflowActions")!;
                    Assert.Equal(new Rect(0, dialog.ClientSize.Height - actions.Bounds.Height, dialog.ClientSize.Width, actions.Bounds.Height),
                        new Rect(actions.TranslatePoint(default, dialog)!.Value, actions.Bounds.Size));
                    Assert.Equal(((ISolidColorBrush)dialog.Background!).Color, ((ISolidColorBrush)actions.Background!).Color);
                    Assert.Null(options.sheetSizeSettings.sheetLayout.Background);
                    Assert.Null(options.sheetMarginSettings.marginLayout.Background);
                }
                finally
                {
                    dialog.Close();
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task DialogActionsHaveNoPanelOfTheirOwn()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                AddSharedStyles();
                Func<Window>[] dialogs = [() => new FrmSortPartsDialogWindow(), () => new SaveFileDialogWithPreview(),
                    () => new FolderSelectionDialog("Folder", null, false), () => new UcMouseRightClickTip(), () => new MaterialManagementWindow(new MaterialManagement())];
                Assert.All(dialogs, create =>
                {
                    Window dialog = create();
                    dialog.Show();
                    try
                    {
                        dialog.UpdateLayout();
                        Border actions = Assert.Single(dialog.GetVisualDescendants().OfType<Border>(), border => border.Classes.Contains("notice-footer"));
                        Assert.Equal(((ISolidColorBrush)dialog.Background!).Color, ((ISolidColorBrush)actions.Background!).Color);
                    }
                    finally
                    {
                        dialog.Close();
                        Dispatcher.UIThread.RunJobs();
                    }
                });
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static void AddSharedStyles()
        {
            Uri source = new($"avares://{typeof(FrmOptionDialog).Assembly.GetName().Name}/Appearance/Controls.axaml");
            Application.Current!.Styles.Add(new StyleInclude(source) { Source = source });
        }
    }
}
