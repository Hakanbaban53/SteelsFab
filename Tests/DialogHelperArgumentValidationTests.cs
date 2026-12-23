using System;
using System.IO;
using Avalonia.Controls;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.DrawingDialogs.Base;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments for Avalonia dialog helpers.</summary>
    public sealed class DialogHelperArgumentValidationTests
    {
        /// <summary>Rejects a missing window before applying dialog resources.</summary>
        [Fact]
        public void ApplyDialogResourcesRejectsNullWindow()
        {
            _ = Assert.Throws<ArgumentNullException>(() => DialogHelper.ApplyDialogResources(null!));
        }

        /// <summary>Rejects a missing dialog before displaying it.</summary>
        [Fact]
        public void ShowAvaloniaDialogRejectsNullDialog()
        {
            _ = Assert.Throws<ArgumentNullException>(() => DialogHelper.ShowAvaloniaDialog(null, null!));
        }

        /// <summary>Rejects a missing pointer event before reading its current point.</summary>
        [Fact]
        public void PropertyDialogMouseDownRejectsNullEvent()
        {
            PropertyDialogPanel panel = new();

            _ = Assert.Throws<ArgumentNullException>(() => panel.FrameworkElement_MouseDown(null!, null!));
        }

        /// <summary>Requires file filters only when a directory exists and will be enumerated.</summary>
        [Fact]
        public void BindFilesPreservesMissingDirectoryBehaviorAndValidatesFilter()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-file-explorer-");
            try
            {
                UcFileExplorer explorer = new();

                explorer.BindFiles(Path.Combine(directory.FullName, "missing"), null!);
                _ = Assert.Throws<ArgumentNullException>(() => explorer.BindFiles(directory.FullName, null!));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

    }
}
