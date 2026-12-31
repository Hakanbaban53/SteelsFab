using System;
using System.IO;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SteelsFab.Desktop.Windows
{
    // Only transports paths. Reading and validating the sheet stays in the existing open flow.
    internal sealed class NestFileActivation : IDisposable
    {
        private readonly CancellationTokenSource shutdown = new();
        private readonly string pipeName;
        private NamedPipeServerStream? server;
        private bool disposed;

        internal NestFileActivation(string profileRoot)
        {
            pipeName = "SteelsFab-NEST-" + Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(profileRoot))))[..24];
        }

        internal static bool IsNestFile(string? path)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                string.Equals(Path.GetExtension(path), ".nest", StringComparison.OrdinalIgnoreCase);
        }

        internal async Task<bool> TryForwardAsync(string path)
        {
            if (!IsNestFile(path))
            {
                return false;
            }

            try
            {
                using NamedPipeClientStream client = new(".", pipeName, PipeDirection.Out,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await client.ConnectAsync(100, shutdown.Token).ConfigureAwait(false);
                using StreamWriter writer = new(client);
                await writer.WriteLineAsync(Path.GetFullPath(path)).ConfigureAwait(false);
                return true;
            }
            catch (Exception error) when (error is IOException or TimeoutException)
            {
                return false;
            }
        }

        internal async Task ListenAsync(Action<string> receive)
        {
            try
            {
                while (!shutdown.IsCancellationRequested)
                {
                    using NamedPipeServerStream listener = new(pipeName, PipeDirection.In, 1,
                        PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    server = listener;
                    await listener.WaitForConnectionAsync(shutdown.Token).ConfigureAwait(false);
                    using StreamReader reader = new(listener);
                    string? path = await reader.ReadLineAsync(shutdown.Token).ConfigureAwait(false);
                    if (IsNestFile(path))
                    {
                        receive(path!);
                    }
                }
            }
            catch (Exception error) when (error is IOException or OperationCanceledException or ObjectDisposedException)
            {
                // Another app instance can own the listener; shutdown also unblocks the pending read.
            }
        }

        internal static string Stage(Stream input, string name, string cacheRoot)
        {
            if (!IsNestFile(name))
            {
                throw new InvalidDataException("Only .NEST documents can be opened here.");
            }

            string folder = Path.Combine(cacheRoot, "received", Guid.NewGuid().ToString("N"));
            _ = Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, Path.GetFileName(name));
            using FileStream output = File.Create(path);
            input.CopyTo(output);
            return path;
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            shutdown.Cancel();
            server?.Dispose();
            shutdown.Dispose();
        }
    }
}
