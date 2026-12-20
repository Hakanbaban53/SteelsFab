using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class Tracing : IDisposable
    {
        private static readonly Tracing tracing_0 = new();

        private readonly Stack<int> stack_0 = new();

        private readonly Queue<StringBuilder> queue_0 = new();

        private readonly Dictionary<int, bool> dictionary_0 = [];

        private readonly Thread thread_0;

        private readonly ManualResetEvent manualResetEvent_0 = new(initialState: false);

        public static void WriteLine(int int0, string string0, params object[] object0)
        {
            if (tracing_0.method_0(int0))
            {
                tracing_0.method_3(string0, object0);
            }
        }

        private Tracing()
        {
        }

        private bool method_0(int int_0)
        {
            return thread_0 != null && dictionary_0.ContainsKey(int_0);
        }

        private void method_1()
        {
            stack_0.Push(Environment.TickCount);
        }

        private void method_3(string string_0, params object[] object_0)
        {
            StringBuilder stringBuilder = new();
            if (object_0 == null)
            {
                _ = stringBuilder.AppendFormat("{0}: {1}", DateTime.Now.ToLongTimeString(), string_0);
            }
            else
            {
                _ = stringBuilder.AppendFormat("{0}: ", DateTime.Now.ToLongTimeString());
                _ = stringBuilder.AppendFormat(string_0, object_0);
            }
            _ = stringBuilder.AppendLine();
            lock (queue_0)
            {
                queue_0.Enqueue(stringBuilder);
                _ = manualResetEvent_0.Set();
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
