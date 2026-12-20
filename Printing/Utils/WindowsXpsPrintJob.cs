using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace SteelsCAM.Printing.Utils
{
    [SupportedOSPlatform("windows")]
    internal static class WindowsXpsPrintJob
    {
        private static readonly Guid DocumentTargetFactoryId = new("348ef17d-6c81-4982-92b4-ee188a43867a");
        private static readonly Guid XpsObjectFactoryId = new("e974d26d-3d9b-4d47-88cc-3872f2dc3585");
        private static readonly Guid XpsTargetType = new("9cae40a8-ded1-41c9-a9fd-d735ef33aeda");
        private static readonly Guid OpenXpsTargetType = new("0056bb72-8c9c-4612-bd0f-93012a87099d");

        internal static void Submit(string printer, string title, byte[] ticket, string xpsPath, string outputPath)
        {
            string stagedOutput = outputPath == null ? null
                : Path.Combine(Path.GetDirectoryName(outputPath), Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (WindowsPrintStream output = stagedOutput == null ? null : new WindowsPrintStream(stagedOutput))
                {
                    SendToQueue(printer, title, ticket, xpsPath, output);
                }

                if (stagedOutput != null)
                {
                    File.Move(stagedOutput, outputPath, overwrite: true);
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

        private static void SendToQueue(string printer, string title, byte[] ticket, string xpsPath, WindowsPrintStream output)
        {
            using ComReferences resources = new();
            using WindowsPrintStream ticketStream = new(ticket);
            IXpsObjectFactory xpsFactory = resources.Keep((IXpsObjectFactory)Activator.CreateInstance(Type.GetTypeFromCLSID(XpsObjectFactoryId)));
            IXpsPackage package = resources.Keep(xpsFactory.CreatePackageFromFile(xpsPath, false));
            IXpsSequence sequence = resources.Keep(package.GetDocumentSequence());
            IXpsDocuments documents = resources.Keep(sequence.GetDocuments());

            IPrintDocumentFactory factory = resources.Keep((IPrintDocumentFactory)Activator.CreateInstance(Type.GetTypeFromCLSID(DocumentTargetFactoryId)));
            factory.CreateDocumentPackageTargetForPrintJob(printer, title, output?.Value, ticketStream.Value, out IPrintDocumentTarget target);
            _ = resources.Keep(target);

            IConnectionPoint connection = null;
            int cookie = 0;
            StatusSink sink = new();
            try
            {
                if (output != null)
                {
                    Guid eventId = typeof(IPrintJobStatusEvents).GUID;
                    ((IConnectionPointContainer)target).FindConnectionPoint(ref eventId, out connection);
                    _ = resources.Keep(connection);
                    connection.Advise(sink, out cookie);
                }

                Guid interfaceId = typeof(IXpsDocumentTarget).GUID;
                Guid targetType = FindTargetType(target);
                target.GetPackageTarget(in targetType, in interfaceId, out IXpsDocumentTarget xpsTarget);
                _ = resources.Keep(xpsTarget);
                IntPtr sequenceName = sequence.GetPartName();
                IXpsPackageWriter writer;
                try
                {
                    writer = resources.Keep(xpsTarget.GetXpsOMPackageWriter(sequenceName, IntPtr.Zero));
                }
                finally
                {
                    _ = Marshal.Release(sequenceName);
                }
                for (uint documentIndex = 0, documentCount = documents.GetCount(); documentIndex < documentCount; documentIndex++)
                {
                    using ComReferences documentResources = new();
                    IXpsDocument document = documentResources.Keep(documents.GetAt(documentIndex));
                    IntPtr docName = document.GetPartName();
                    try
                    {
                        writer.StartNewDocument(docName, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                    }
                    finally
                    {
                        _ = Marshal.Release(docName);
                    }
                    IXpsPages pages = documentResources.Keep(document.GetPageReferences());
                    for (uint pageIndex = 0, pageCount = pages.GetCount(); pageIndex < pageCount; pageIndex++)
                    {
                        using ComReferences pageResources = new();
                        IXpsPageReference page = pageResources.Keep(pages.GetAt(pageIndex));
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
                if (cookie != 0)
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
            private readonly List<object> values = [];
            internal T Keep<T>(T value) where T : class
            {
                values.Add(value);
                return value;
            }

            public void Dispose()
            {
                for (int i = values.Count - 1; i >= 0; i--)
                {
                    _ = Marshal.ReleaseComObject(values[i]);
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct XpsSize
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

        [ComImport, Guid("d2959bf7-b31b-4a3d-9600-712eb1335ba4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPrintDocumentFactory
        {
            void CreateDocumentPackageTargetForPrintJob([MarshalAs(UnmanagedType.LPWStr)] string printer,
                [MarshalAs(UnmanagedType.LPWStr)] string job, IStream output, IStream ticket, out IPrintDocumentTarget target);
        }

        [ComImport, Guid("1b8efec4-3019-4c27-964e-367202156906"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPrintDocumentTarget
        {
            void GetPackageTargetTypes(out uint count, out IntPtr targets);
            void GetPackageTarget(in Guid type, in Guid interfaceId, out IXpsDocumentTarget target);
            [PreserveSig] int Cancel();
        }

        [ComImport, Guid("3b0b6d38-53ad-41da-b212-d37637a6714e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsDocumentTarget
        {
            IXpsPackageWriter GetXpsOMPackageWriter(IntPtr sequencePartName, IntPtr discardPartName);
        }

        [ComImport, Guid("f9b2a685-a50d-4fc2-b764-b56e093ea0ca"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsObjectFactory
        {
            IXpsPackage CreatePackage();
            IXpsPackage CreatePackageFromFile([MarshalAs(UnmanagedType.LPWStr)] string path, [MarshalAs(UnmanagedType.Bool)] bool reuseObjects);
        }

        [ComImport, Guid("18c3df65-81e1-4674-91dc-fc452f5a416f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPackage
        {
            IXpsSequence GetDocumentSequence();
        }

        [ComImport, Guid("56492eb4-d8d5-425e-8256-4c2b64ad0264"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsSequence
        {
            IntPtr GetPartName();
            void SetPartName(IntPtr name);
            IntPtr GetOwner();
            IXpsDocuments GetDocuments();
        }

        [ComImport, Guid("d1c87f0d-e947-4754-8a25-971478f7e83e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsDocuments
        {
            uint GetCount();
            IXpsDocument GetAt(uint index);
        }

        [ComImport, Guid("2c2c94cb-ac5f-4254-8ee9-23948309d9f0"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsDocument
        {
            IntPtr GetPartName();
            void SetPartName(IntPtr name);
            IntPtr GetOwner();
            IXpsPages GetPageReferences();
        }

        [ComImport, Guid("ca16ba4d-e7b9-45c5-958b-f98022473745"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPages
        {
            uint GetCount();
            IXpsPageReference GetAt(uint index);
        }

        [ComImport, Guid("ed360180-6f92-4998-890d-2f208531a0a0"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPageReference
        {
            IntPtr GetOwner();
            IntPtr GetPage();
            void SetPage(IntPtr page);
            void DiscardPage();
            [return: MarshalAs(UnmanagedType.Bool)] bool IsPageLoaded();
            XpsSize GetAdvisoryPageDimensions();
        }

        [ComImport, Guid("4e2aa182-a443-42c6-b41b-4f8e9de73ff9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPackageWriter
        {
            void StartNewDocument(IntPtr name, IntPtr ticket, IntPtr structure, IntPtr signatures, IntPtr fonts);
            void AddPage(IntPtr page, in XpsSize dimensions, IntPtr discard, IntPtr fragments, IntPtr ticket, IntPtr thumbnail);
            void AddResource(IntPtr resource);
            void Close();
        }
    }
}
