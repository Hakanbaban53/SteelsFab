using SteelsFab.CadCam.Shared.Core;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal sealed class NestingTaskContext : IDisposable
    {
        public class NestingCompletedEventArgument(object? addedCamShapes, Stopwatch stopWatch) : EventArgs
        {
            public object? AddedCamShapes { get; set; } = addedCamShapes;

            public Stopwatch StopWatch { get; set; } = stopWatch;

            public bool IsOutOfSheet { get; set; }
        }

        public delegate void NestingProgressChangeHandler(double double0, string? string0, string? message);

        public delegate void NestingCancellationHandler();

        public delegate void NestingExceptionHandler(Exception exception);

        public delegate void NestingCompletionHandler(NestingCompletedEventArgument? argument);

        private readonly CancellationTokenSource cancellationTokenSource = new();

        private Action? showProgressBar;

        public Task? NestingTask { get; private set; }

        public CancellationToken CancellationToken { get; set; }

        public Exception? Exception => NestingTask?.Exception;

        public void SetShowProgressBarCallback(Action? callback)
        {
            showProgressBar = callback;
        }

        public NestingCompletedEventArgument? NestingCompletedEventArg { get; set; }

        public event NestingProgressChangeHandler? NestingProgressChanged;

        public event NestingCancellationHandler? NestingCancelled;

        public event NestingExceptionHandler? NestingErrorOccured;

        public event NestingCompletionHandler? NestingCompleted;

        public event Action? OnResetProgressBar;

        public NestingTaskContext()
        {
            CancellationToken = cancellationTokenSource.Token;
        }

        public void StartNestingTask(Action action)
        {
            Start(Task.Factory.StartNew(action, CancellationToken, TaskCreationOptions.None, TaskScheduler.Default));
        }

        internal void StartNestingTaskAsync(Func<Task> action)
        {
            Start(Task.Factory.StartNew(action, CancellationToken, TaskCreationOptions.None, TaskScheduler.Default).Unwrap());
        }

        private void Start(Task task)
        {
            NestingTask = task;
            _ = task.ContinueWith(RaiseResultEvents, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            ReportProgress(0.0, "", CommonFunction.GetUIMessageByCurrentSettingLanguage("NESTING_PROGRESS_PLEASE_WAIT"));
        }

        public void ReportProgress(double percent, string? title, string? message)
        {
            if (Debugger.IsAttached && percent > 100.0)
            {
                Debugger.Break();
            }
            if (!(percent > 100.0))
            {
                NestingProgressChanged?.Invoke(percent, title, message);
            }
        }

        internal void ReportProgressUsingDispatcher(double percent, string? title, string? message)
        {
            if (Debugger.IsAttached && percent > 100.0)
            {
                Debugger.Break();
            }
            if (!(percent > 100.0))
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    NestingProgressChanged?.Invoke(percent, title, message);
                });
            }
        }

        public void ResetProgress()
        {
            OnResetProgressBar?.Invoke();
        }

        public void ShowProgressbar()
        {
            showProgressBar?.Invoke();
        }

        public void CancelTask()
        {
            ReportProgress(0.0, null, CommonFunction.GetUIMessage("CancellingOperation"));
            showProgressBar = null;
            cancellationTokenSource.Cancel();
        }

        public TaskStatus GetNestingTaskStaus()
        {
            return NestingTask == null ? TaskStatus.RanToCompletion : NestingTask.Status;
        }

        public void RemoveAllEvents()
        {
            NestingProgressChanged = null;
            NestingCancelled = null;
            NestingErrorOccured = null;
            NestingCompleted = null;
            OnResetProgressBar = null;
            showProgressBar = null;
        }

        public void Dispose()
        {
            if (NestingCompletedEventArg != null)
            {
                NestingCompletedEventArg.AddedCamShapes = null;
            }
            NestingCompletedEventArg = null;
            cancellationTokenSource?.Dispose();
            if (NestingTask != null)
            {
                if (!NestingTask.IsCompleted)
                {
                    NestingTask.Wait();
                }
                NestingTask.Dispose();
                NestingTask = null;
            }
            RemoveAllEvents();
        }

        public static void Dispose(NestingTaskContext? context)
        {
            context?.Dispose();
        }

        private void RaiseResultEvents(Task task)
        {
            _ = task.ContinueWith(completed =>
            {
                NestingCancelled?.Invoke();
                NestingCompleted?.Invoke(NestingCompletedEventArg);
                Dispose();
            }, CancellationToken.None, TaskContinuationOptions.OnlyOnCanceled, TaskScheduler.Default);
            _ = task.ContinueWith(completed =>
            {
                if (completed.Exception is { } error)
                {
                    NestingErrorOccured?.Invoke(error);
                }
                Dispose();
            }, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
            _ = task.ContinueWith(completed =>
            {
                NestingCompleted?.Invoke(NestingCompletedEventArg);
                Dispose();
            }, CancellationToken.None, TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.Default);
        }
    }
}
