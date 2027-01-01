using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Answers the phone's file and folder pickers with a folder on this computer.</summary>
    public class StoragePicker : DispatchProxy
    {
        private string choice = string.Empty;
        private string path = string.Empty;

        internal static StoragePicker Create(string choice, string path)
        {
            return Create<IStorageProvider>(choice, path);
        }

        private static StoragePicker Create<T>(string choice, string path) where T : class
        {
            StoragePicker proxy = (StoragePicker)(object)Create<T, StoragePicker>();
            proxy.choice = choice;
            proxy.path = path;
            return proxy;
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            ArgumentNullException.ThrowIfNull(targetMethod);
            ArgumentNullException.ThrowIfNull(args);
            switch (targetMethod.Name)
            {
                case "get_CanSave":
                case "get_CanPickFolder":
                    return true;
                case "get_Name":
                    return Path.GetFileName(path);
                case nameof(IStorageProvider.SaveFilePickerAsync):
                    FilePickerSaveOptions options = (FilePickerSaveOptions)args[0]!;
                    Assert.False(Path.HasExtension(options.SuggestedFileName));
                    return Task.FromResult(choice == "cancel" ? null
                        : (IStorageFile)(object)Create<IStorageFile>(choice, Path.Combine(path, "sheet." + options.DefaultExtension)));
                case nameof(IStorageProvider.OpenFolderPickerAsync):
                    return Task.FromResult<IReadOnlyList<IStorageFolder>>([(IStorageFolder)(object)Create<IStorageFolder>(choice, path)]);
                case nameof(IStorageFolder.GetFileAsync):
                    return Task.FromResult<IStorageFile?>(null);
                case nameof(IStorageFolder.CreateFileAsync):
                    return Task.FromResult<IStorageFile?>((IStorageFile)(object)Create<IStorageFile>(choice, Path.Combine(path, (string)args[0]!)));
                case nameof(IStorageFile.OpenWriteAsync):
                    return choice == "failure" ? throw new IOException("full") : Task.FromResult<Stream>(File.Create(path));
                default:
                    return null;
            }
        }
    }
}
