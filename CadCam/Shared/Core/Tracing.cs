using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class Tracing
    {
        private static Tracing tracing_0 = new();

        private Stack<int> stack_0 = new();

        private Queue<StringBuilder> queue_0 = new();

        private Dictionary<int, bool> dictionary_0 = new();

        private Thread thread_0;

        private ManualResetEvent manualResetEvent_0 = new(initialState: false);

        public static void WriteLine(int int_0, string string_0, params object[] object_0)
        {
            if (tracing_0.method_0(int_0))
            {
                tracing_0.method_3(string_0, object_0);
            }
        }

        private Tracing()
        {
        }

        private bool method_0(int int_0)
        {
            if (thread_0 != null)
            {
                return dictionary_0.ContainsKey(int_0);
            }
            return false;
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
                stringBuilder.AppendFormat("{0}: {1}", DateTime.Now.ToLongTimeString(), string_0);
            }
            else
            {
                stringBuilder.AppendFormat("{0}: ", DateTime.Now.ToLongTimeString());
                stringBuilder.AppendFormat(string_0, object_0);
            }
            stringBuilder.AppendLine();
            lock (queue_0)
            {
                queue_0.Enqueue(stringBuilder);
                manualResetEvent_0.Set();
            }
        }
    }
}
