using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace SteelsCAM.Printing.Utils
{
    [SupportedOSPlatform("windows")]
    internal static partial class WindowsXpsPrintJob
    {
        private static readonly Guid DocumentTargetFactoryId = new("348ef17d-6c81-4982-92b4-ee188a43867a");
        private static readonly Guid XpsObjectFactoryId = new("e974d26d-3d9b-4d47-88cc-3872f2dc3585");
        private static readonly Guid XpsTargetType = new("9cae40a8-ded1-41c9-a9fd-d735ef33aeda");
        private static readonly Guid OpenXpsTargetType = new("0056bb72-8c9c-4612-bd0f-93012a87099d");

        internal static void Submit(string printer, string title, byte[] ticket, string xpsPath, string? outputPath)
        {
            string? destination = outputPath is null ? null : Path.GetFullPath(outputPath);
            string? directory = destination is null ? null : Path.GetDirectoryName(destination);
            string? stagedOutput = directory is null ? null : Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (WindowsPrintStream? output = stagedOutput == null ? null : new WindowsPrintStream(stagedOutput))
                {
                    SendToQueue(printer, title, ticket, xpsPath, output);
                }

                if (stagedOutput != null && destination != null)
                {
                    File.Move(stagedOutput, destination, overwrite: true);
                }
            }
            finally
            {
                if (stagedOutput != null)
                {
                    File.Delete(stagedOutput);
                }
            }
        }

        private static void SendToQueue(string printer, string title, byte[] ticket, string xpsPath, WindowsPrintStream? output)
        {
            using ComReferences resources = new();
            using WindowsPrintStream ticketStream = new(ticket);
            IXpsObjectFactory xpsFactory = resources.Create<IXpsObjectFactory>(XpsObjectFactoryId);
            IXpsPackage package = resources.Keep<IXpsPackage>(xpsFactory.CreatePackageFromFile(xpsPath, false));
            IXpsSequence sequence = resources.Keep<IXpsSequence>(package.GetDocumentSequence());
            IXpsDocuments documents = resources.Keep<IXpsDocuments>(sequence.GetDocuments());

            IPrintDocumentFactory factory = resources.Create<IPrintDocumentFactory>(DocumentTargetFactoryId);
            factory.CreateDocumentPackageTargetForPrintJob(printer, title, output?.Pointer ?? 0, ticketStream.Pointer, out nint targetPointer);
            IPrintDocumentTarget target = resources.Keep<IPrintDocumentTarget>(targetPointer);

            IConnectionPoint? connection = null;
            int cookie = 0;
            StatusSink sink = new();
            try
            {
                if (output != null)
                {
                    Guid eventId = typeof(IPrintJobStatusEvents).GUID;
                    if (!ComWrappers.TryGetComInstance(target, out nint unknown))
                    {
                        throw new InvalidOperationException("The Windows print queue did not provide a COM target.");
                    }

                    // The status callback is an IDispatch interface, so retain built-in COM for the subscription.
                    IConnectionPointContainer container = (IConnectionPointContainer)Marshal.GetObjectForIUnknown(unknown);
                    resources.KeepClassic(container);
                    container.FindConnectionPoint(ref eventId, out connection);
                    if (connection is null)
                    {
                        throw new InvalidOperationException("The Windows print queue did not provide a status callback.");
                    }

                    resources.KeepClassic(connection);
                    connection.Advise(sink, out cookie);
                }

                Guid interfaceId = typeof(IXpsDocumentTarget).GUID;
                Guid targetType = FindTargetType(target);
                target.GetPackageTarget(in targetType, in interfaceId, out nint xpsTargetPointer);
                IXpsDocumentTarget xpsTarget = resources.Keep<IXpsDocumentTarget>(xpsTargetPointer);
                IntPtr sequenceName = sequence.GetPartName();
                IXpsPackageWriter writer;
                try
                {
                    writer = resources.Keep<IXpsPackageWriter>(xpsTarget.GetXpsOMPackageWriter(sequenceName, IntPtr.Zero));
                }
                finally
                {
                    _ = Marshal.Release(sequenceName);
                }
                for (uint documentIndex = 0, documentCount = documents.GetCount(); documentIndex < documentCount; documentIndex++)
                {
                    using ComReferences documentResources = new();
                    IXpsDocument document = documentResources.Keep<IXpsDocument>(documents.GetAt(documentIndex));
                    IntPtr docName = document.GetPartName();
                    try
                    {
                        writer.StartNewDocument(docName, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                    }
                    finally
                    {
                        _ = Marshal.Release(docName);
                    }
                    IXpsPages pages = documentResources.Keep<IXpsPages>(document.GetPageReferences());
                    for (uint pageIndex = 0, pageCount = pages.GetCount(); pageIndex < pageCount; pageIndex++)
                    {
                        using ComReferences pageResources = new();
                        IXpsPageReference page = pageResources.Keep<IXpsPageReference>(pages.GetAt(pageIndex));
                        XpsSize dimensions = page.GetAdvisoryPageDimensions();
                        IntPtr pageObject = page.GetPage();
                        try
                        {
                            writer.AddPage(pageObject, in dimensions, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                        }
                        finally
                        {
                            _ = Marshal.Release(pageObject);
                        }
                    }
                }
                writer.Close();

                if (output != null)
                {
                    PackageStatus status = sink.Completion.Task.WaitAsync(TimeSpan.FromMinutes(2)).GetAwaiter().GetResult();
                    if (status.Completion == 2)
                    {
                        throw new OperationCanceledException();
                    }

                    if (status.Completion == 3)
                    {
                        Marshal.ThrowExceptionForHR(status.Result);
                        throw new IOException("The Windows print queue could not write the output file.");
                    }
                    output.Value.Commit(0);
                }
            }
            catch
            {
                _ = target.Cancel();
                throw;
            }
            finally
            {
                if (cookie != 0 && connection is not null)
                {
                    connection.Unadvise(cookie);
                }
            }
        }

        private static Guid FindTargetType(IPrintDocumentTarget target)
        {
            target.GetPackageTargetTypes(out uint count, out IntPtr types);
            try
            {
                for (int i = 0; i < count; i++)
                {
                    Guid type = Marshal.PtrToStructure<Guid>(types + (i * Marshal.SizeOf<Guid>()));
                    if (type == XpsTargetType || type == OpenXpsTargetType)
                    {
                        return type;
                    }
                }
                throw new NotSupportedException("The Windows print queue does not support an XPS package target.");
            }
            finally
            {
                Marshal.FreeCoTaskMem(types);
            }
        }

        private sealed class ComReferences : IDisposable
        {
            private static readonly StrategyBasedComWrappers Wrappers = new();
            private readonly List<ComObject> generated = [];
            private readonly List<object> classic = [];

            internal T Create<T>(Guid classId) where T : class
            {
                const uint inProcessServer = 1;
                Guid interfaceId = typeof(T).GUID;
                Marshal.ThrowExceptionForHR(CoCreateInstance(in classId, 0, inProcessServer, in interfaceId, out nint pointer));
                return Keep<T>(pointer);
            }

            internal T Keep<T>(nint pointer) where T : class
            {
                if (pointer == 0)
                {
                    throw new InvalidOperationException("The Windows print queue returned an empty COM reference.");
                }

                try
                {
                    object wrapper = Wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
                    ComObject comObject = (ComObject)wrapper;
                    generated.Add(comObject);
                    return (T)wrapper;
                }
                finally
                {
                    _ = Marshal.Release(pointer);
                }
            }

            internal void KeepClassic(object value)
            {
                classic.Add(value);
            }

            public void Dispose()
            {
                for (int i = classic.Count - 1; i >= 0; i--)
                {
                    _ = Marshal.ReleaseComObject(classic[i]);
                }
                for (int i = generated.Count - 1; i >= 0; i--)
                {
                    generated[i].FinalRelease();
                }
            }
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("ole32.dll")]
        private static partial int CoCreateInstance(in Guid classId, nint outer, uint context, in Guid interfaceId, out nint instance);

        [StructLayout(LayoutKind.Sequential)]
        internal struct XpsSize
        {
            public float Width;
            public float Height;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct PackageStatus
        {
            public uint JobId;
            public int CurrentDocument;
            public int CurrentPage;
            public int TotalPages;
            public int Completion;
            public int Result;
        }

        [ClassInterface(ClassInterfaceType.None), ComVisible(true)]
        private sealed class StatusSink : IPrintJobStatusEvents
        {
            internal TaskCompletionSource<PackageStatus> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

            public void PackageStatusUpdated(ref PackageStatus status)
            {
                if (status.Completion != 0)
                {
                    _ = Completion.TrySetResult(status);
                }
            }
        }

        [ComImport, Guid("ed90c8ad-5c34-4d05-a1ec-0e8a9b3ad7af"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        private interface IPrintJobStatusEvents
        {
            [DispId(1)]
            void PackageStatusUpdated([In] ref PackageStatus status);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("d2959bf7-b31b-4a3d-9600-712eb1335ba4")]
        internal partial interface IPrintDocumentFactory
        {
            void CreateDocumentPackageTargetForPrintJob(string printer,
                string job, nint output, nint ticket, out nint target);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("1b8efec4-3019-4c27-964e-367202156906")]
        internal partial interface IPrintDocumentTarget
        {
            void GetPackageTargetTypes(out uint count, out IntPtr targets);
            void GetPackageTarget(in Guid type, in Guid interfaceId, out nint target);
            [PreserveSig] int Cancel();
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("3b0b6d38-53ad-41da-b212-d37637a6714e")]
        internal partial interface IXpsDocumentTarget
        {
            nint GetXpsOMPackageWriter(IntPtr sequencePartName, IntPtr discardPartName);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("f9b2a685-a50d-4fc2-b764-b56e093ea0ca")]
        internal partial interface IXpsObjectFactory
        {
            nint CreatePackage();
            nint CreatePackageFromFile(string path, [MarshalAs(UnmanagedType.Bool)] bool reuseObjects);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("18c3df65-81e1-4674-91dc-fc452f5a416f")]
        internal partial interface IXpsPackage
        {
            nint GetDocumentSequence();
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("56492eb4-d8d5-425e-8256-4c2b64ad0264")]
        internal partial interface IXpsSequence
        {
            IntPtr GetPartName();
            void SetPartName(IntPtr name);
            IntPtr GetOwner();
            nint GetDocuments();
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("d1c87f0d-e947-4754-8a25-971478f7e83e")]
        internal partial interface IXpsDocuments
        {
            uint GetCount();
            nint GetAt(uint index);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("2c2c94cb-ac5f-4254-8ee9-23948309d9f0")]
        internal partial interface IXpsDocument
        {
            IntPtr GetPartName();
            void SetPartName(IntPtr name);
            IntPtr GetOwner();
            nint GetPageReferences();
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("ca16ba4d-e7b9-45c5-958b-f98022473745")]
        internal partial interface IXpsPages
        {
            uint GetCount();
            nint GetAt(uint index);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("ed360180-6f92-4998-890d-2f208531a0a0")]
        internal partial interface IXpsPageReference
        {
            IntPtr GetOwner();
            IntPtr GetPage();
            void SetPage(IntPtr page);
            void DiscardPage();
            [return: MarshalAs(UnmanagedType.Bool)] bool IsPageLoaded();
            XpsSize GetAdvisoryPageDimensions();
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16), Guid("4e2aa182-a443-42c6-b41b-4f8e9de73ff9")]
        internal partial interface IXpsPackageWriter
        {
            void StartNewDocument(IntPtr name, IntPtr ticket, IntPtr structure, IntPtr signatures, IntPtr fonts);
            void AddPage(IntPtr page, in XpsSize dimensions, IntPtr discard, IntPtr fragments, IntPtr ticket, IntPtr thumbnail);
            void AddResource(IntPtr resource);
            void Close();
        }
    }
}
