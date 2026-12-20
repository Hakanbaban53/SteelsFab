using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class NestingTaskContext
    {
        public class NestingCompletedEventArgument : EventArgs
        {
            [field: CompilerGenerated]
            public object AddedCamShapes
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Stopwatch StopWatch
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public bool IsOutOfSheet { get; set; }

            public NestingCompletedEventArgument(object object_1, Stopwatch stopwatch_1)
            {
                AddedCamShapes = object_1;
                StopWatch = stopwatch_1;
            }
        }

        public delegate void NestingProgressChangeHandler(double double_0, string string_0, string string_1);

        public delegate void NestingCancellationHandler();

        public delegate void NestingExceptionHandler(Exception exception_0);

        public delegate void NestingCompletionHandler(NestingCompletedEventArgument nestingCompletedEventArgument_0);

        private readonly CancellationTokenSource cancellationTokenSource_0 = new();

        private List<NestingProgressChangeHandler> list_0 = [];

        private NestingProgressChangeHandler nestingProgressChangeHandler_0;

        private List<NestingCancellationHandler> list_1 = [];

        private NestingCancellationHandler nestingCancellationHandler_0;

        private List<NestingExceptionHandler> list_2 = [];

        private NestingExceptionHandler nestingExceptionHandler_0;

        private List<NestingCompletionHandler> list_3 = [];

        private NestingCompletionHandler nestingCompletionHandler_0;

        private List<Action> list_4 = [];

        private Action action_0;

        private Action action_1;

        private Action action_2;
        [CompilerGenerated]
        private readonly bool bool_0;

        [field: CompilerGenerated]
        public Task NestingTask
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public CancellationToken CancellationToken
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Exception Exception => NestingTask != null && NestingTask.Exception != null ? NestingTask.Exception : (Exception?)null;

        public Action OnShowProgressbar
        {
            set => action_1 = value;
        }

        public Action OnHideProgressbar
        {
            set => action_2 = value;
        }

        [field: CompilerGenerated]
        public NestingCompletedEventArgument NestingCompletedEventArg
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public event NestingProgressChangeHandler NestingProgressChanged
        {
            add
            {
                method_0(value);
                list_0.Add(value);
            }
            remove
            {
                method_1(value);
                _ = list_0.Remove(value);
            }
        }

        public event NestingCancellationHandler NestingCancelled
        {
            add
            {
                method_2(value);
                list_1.Add(value);
            }
            remove
            {
                method_3(value);
                _ = list_1.Remove(value);
            }
        }

        public event NestingExceptionHandler NestingErrorOccured
        {
            add
            {
                method_4(value);
                list_2.Add(value);
            }
            remove
            {
                method_5(value);
                _ = list_2.Remove(value);
            }
        }

        public event NestingCompletionHandler NestingCompleted
        {
            add
            {
                method_6(value);
                list_3.Add(value);
            }
            remove
            {
                method_7(value);
                _ = list_3.Remove(value);
            }
        }

        public event Action OnResetProgressBar
        {
            add
            {
                method_8(value);
                list_4.Add(value);
            }
            remove
            {
                method_9(value);
                _ = list_4.Remove(value);
            }
        }

        [SpecialName]
        private void method_0(NestingProgressChangeHandler nestingProgressChangeHandler_1)
        {
            NestingProgressChangeHandler nestingProgressChangeHandler = nestingProgressChangeHandler_0;
            NestingProgressChangeHandler nestingProgressChangeHandler2;
            do
            {
                nestingProgressChangeHandler2 = nestingProgressChangeHandler;
                NestingProgressChangeHandler value = (NestingProgressChangeHandler)Delegate.Combine(nestingProgressChangeHandler2, nestingProgressChangeHandler_1);
                nestingProgressChangeHandler = Interlocked.CompareExchange(ref nestingProgressChangeHandler_0, value, nestingProgressChangeHandler2);
            }
            while ((object)nestingProgressChangeHandler != nestingProgressChangeHandler2);
        }

        [SpecialName]
        private void method_1(NestingProgressChangeHandler nestingProgressChangeHandler_1)
        {
            NestingProgressChangeHandler nestingProgressChangeHandler = nestingProgressChangeHandler_0;
            NestingProgressChangeHandler nestingProgressChangeHandler2;
            do
            {
                nestingProgressChangeHandler2 = nestingProgressChangeHandler;
                NestingProgressChangeHandler value = (NestingProgressChangeHandler)Delegate.Remove(nestingProgressChangeHandler2, nestingProgressChangeHandler_1);
                nestingProgressChangeHandler = Interlocked.CompareExchange(ref nestingProgressChangeHandler_0, value, nestingProgressChangeHandler2);
            }
            while ((object)nestingProgressChangeHandler != nestingProgressChangeHandler2);
        }

        [SpecialName]
        private void method_2(NestingCancellationHandler nestingCancellationHandler_1)
        {
            NestingCancellationHandler nestingCancellationHandler = nestingCancellationHandler_0;
            NestingCancellationHandler nestingCancellationHandler2;
            do
            {
                nestingCancellationHandler2 = nestingCancellationHandler;
                NestingCancellationHandler value = (NestingCancellationHandler)Delegate.Combine(nestingCancellationHandler2, nestingCancellationHandler_1);
                nestingCancellationHandler = Interlocked.CompareExchange(ref nestingCancellationHandler_0, value, nestingCancellationHandler2);
            }
            while ((object)nestingCancellationHandler != nestingCancellationHandler2);
        }

        [SpecialName]
        private void method_3(NestingCancellationHandler nestingCancellationHandler_1)
        {
            NestingCancellationHandler nestingCancellationHandler = nestingCancellationHandler_0;
            NestingCancellationHandler nestingCancellationHandler2;
            do
            {
                nestingCancellationHandler2 = nestingCancellationHandler;
                NestingCancellationHandler value = (NestingCancellationHandler)Delegate.Remove(nestingCancellationHandler2, nestingCancellationHandler_1);
                nestingCancellationHandler = Interlocked.CompareExchange(ref nestingCancellationHandler_0, value, nestingCancellationHandler2);
            }
            while ((object)nestingCancellationHandler != nestingCancellationHandler2);
        }

        [SpecialName]
        private void method_4(NestingExceptionHandler nestingExceptionHandler_1)
        {
            NestingExceptionHandler nestingExceptionHandler = nestingExceptionHandler_0;
            NestingExceptionHandler nestingExceptionHandler2;
            do
            {
                nestingExceptionHandler2 = nestingExceptionHandler;
                NestingExceptionHandler value = (NestingExceptionHandler)Delegate.Combine(nestingExceptionHandler2, nestingExceptionHandler_1);
                nestingExceptionHandler = Interlocked.CompareExchange(ref nestingExceptionHandler_0, value, nestingExceptionHandler2);
            }
            while ((object)nestingExceptionHandler != nestingExceptionHandler2);
        }

        [SpecialName]
        private void method_5(NestingExceptionHandler nestingExceptionHandler_1)
        {
            NestingExceptionHandler nestingExceptionHandler = nestingExceptionHandler_0;
            NestingExceptionHandler nestingExceptionHandler2;
            do
            {
                nestingExceptionHandler2 = nestingExceptionHandler;
                NestingExceptionHandler value = (NestingExceptionHandler)Delegate.Remove(nestingExceptionHandler2, nestingExceptionHandler_1);
                nestingExceptionHandler = Interlocked.CompareExchange(ref nestingExceptionHandler_0, value, nestingExceptionHandler2);
            }
            while ((object)nestingExceptionHandler != nestingExceptionHandler2);
        }

        [SpecialName]
        private void method_6(NestingCompletionHandler nestingCompletionHandler_1)
        {
            NestingCompletionHandler nestingCompletionHandler = nestingCompletionHandler_0;
            NestingCompletionHandler nestingCompletionHandler2;
            do
            {
                nestingCompletionHandler2 = nestingCompletionHandler;
                NestingCompletionHandler value = (NestingCompletionHandler)Delegate.Combine(nestingCompletionHandler2, nestingCompletionHandler_1);
                nestingCompletionHandler = Interlocked.CompareExchange(ref nestingCompletionHandler_0, value, nestingCompletionHandler2);
            }
            while ((object)nestingCompletionHandler != nestingCompletionHandler2);
        }

        [SpecialName]
        private void method_7(NestingCompletionHandler nestingCompletionHandler_1)
        {
            NestingCompletionHandler nestingCompletionHandler = nestingCompletionHandler_0;
            NestingCompletionHandler nestingCompletionHandler2;
            do
            {
                nestingCompletionHandler2 = nestingCompletionHandler;
                NestingCompletionHandler value = (NestingCompletionHandler)Delegate.Remove(nestingCompletionHandler2, nestingCompletionHandler_1);
                nestingCompletionHandler = Interlocked.CompareExchange(ref nestingCompletionHandler_0, value, nestingCompletionHandler2);
            }
            while ((object)nestingCompletionHandler != nestingCompletionHandler2);
        }

        [SpecialName]
        private void method_8(Action action_5)
        {
            Action action = action_0;
            Action action2;
            do
            {
                action2 = action;
                Action value = (Action)Delegate.Combine(action2, action_5);
                action = Interlocked.CompareExchange(ref action_0, value, action2);
            }
            while ((object)action != action2);
        }

        [SpecialName]
        private void method_9(Action action_5)
        {
            Action action = action_0;
            Action action2;
            do
            {
                action2 = action;
                Action value = (Action)Delegate.Remove(action2, action_5);
                action = Interlocked.CompareExchange(ref action_0, value, action2);
            }
            while ((object)action != action2);
        }

        public NestingTaskContext(TaskScheduler taskScheduler_1)
        {
            CancellationToken = cancellationTokenSource_0.Token;
        }

        public void StartNestingTask(Action action_5)
        {
            Start(Task.Factory.StartNew(action_5, CancellationToken));
        }

        internal void StartNestingTaskAsync(Func<Task> action)
        {
            Start(Task.Factory.StartNew(action, CancellationToken).Unwrap());
        }

        private void Start(Task task)
        {
            NestingTask = task;
            _ = NestingTask.ContinueWith(task_1 =>
            {
                method_11();
            }, TaskContinuationOptions.ExecuteSynchronously);
            ReportProgress(0.0, "", CommonFunction.GetUIMessageByCurrentSettingLanguage("NESTING_PROGRESS_PLEASE_WAIT"));
        }

        public void ReportProgress(double double_0, string string_0, string string_1)
        {
            if (Debugger.IsAttached && double_0 > 100.0)
            {
                Debugger.Break();
            }
            if (!(double_0 > 100.0) && nestingProgressChangeHandler_0 != null)
            {
                method_10(double_0, string_0, string_1);
            }
        }

        private void method_10(double double_0, string string_0, string string_1)
        {
            nestingProgressChangeHandler_0?.Invoke(double_0, string_0, string_1);
        }

        internal void ReportProgressUsingDispatcher(double double_0, string string_0, string string_1)
        {
            if (Debugger.IsAttached && double_0 > 100.0)
            {
                Debugger.Break();
            }
            if (!(double_0 > 100.0))
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    method_10(double_0, string_0, string_1);
                });
            }
        }

        public void ResetProgress()
        {
            action_0?.Invoke();
        }

        public void ShowProgressbar()
        {
            action_1?.Invoke();
        }

        public void CancelTask()
        {
            ReportProgress(0.0, null, CommonFunction.GetUIMessage("CancellingOperation"));
            action_1 = null;
            action_2 = null;
            cancellationTokenSource_0.Cancel();
        }

        public TaskStatus GetNestingTaskStaus()
        {
            return NestingTask == null ? TaskStatus.RanToCompletion : NestingTask.Status;
        }

        public void RemoveAllEvents()
        {
            foreach (NestingProgressChangeHandler item in list_0)
            {
                method_1(item);
            }
            list_0.Clear();
            list_0 = [];
            foreach (NestingCancellationHandler item2 in list_1)
            {
                method_3(item2);
            }
            list_1.Clear();
            list_1 = [];
            foreach (NestingExceptionHandler item3 in list_2)
            {
                method_5(item3);
            }
            list_2.Clear();
            list_2 = [];
            foreach (NestingCompletionHandler item4 in list_3)
            {
                method_7(item4);
            }
            list_3.Clear();
            list_3 = [];
            foreach (Action item5 in list_4)
            {
                method_9(item5);
            }
            list_4.Clear();
            list_4 = [];
            action_1 = null;
            action_2 = null;
        }

        public void Dispose()
        {
            if (NestingCompletedEventArg != null)
            {
                NestingCompletedEventArg.AddedCamShapes = null;
            }
            NestingCompletedEventArg = null;
            cancellationTokenSource_0?.Dispose();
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

        public static void Dispose(NestingTaskContext nestingTaskContext_0)
        {
            nestingTaskContext_0?.Dispose();
        }

        private void method_11()
        {
            _ = NestingTask.ContinueWith(task_1 =>
            {
                nestingCancellationHandler_0?.Invoke();
                nestingCompletionHandler_0?.Invoke(NestingCompletedEventArg);
                Dispose();
            }, TaskContinuationOptions.OnlyOnCanceled);
            _ = NestingTask.ContinueWith(task_1 =>
            {
                nestingExceptionHandler_0?.Invoke(task_1.Exception);
                Dispose();
            }, TaskContinuationOptions.OnlyOnFaulted);
            _ = NestingTask.ContinueWith(task_1 =>
            {
                nestingCompletionHandler_0?.Invoke(NestingCompletedEventArg);
                Dispose();
            }, TaskContinuationOptions.OnlyOnRanToCompletion);
        }
    }
}
