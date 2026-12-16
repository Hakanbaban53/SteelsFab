using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SteelsCAM.CadCam;

public class Tracing
{
	private static Tracing tracing_0 = new Tracing();

	private Stack<int> stack_0 = new Stack<int>();

	private Queue<StringBuilder> queue_0 = new Queue<StringBuilder>();

	private Dictionary<int, bool> dictionary_0 = new Dictionary<int, bool>();

	private Thread thread_0;

	private ManualResetEvent manualResetEvent_0 = new ManualResetEvent(initialState: false);

	public static void StartTrack(int int_0)
	{
		if (tracing_0.method_0(int_0))
		{
			tracing_0.method_1();
		}
	}

	public static void EndTrack(int int_0, string string_0)
	{
		if (tracing_0.method_0(int_0))
		{
			tracing_0.method_2(string_0, null);
		}
	}

	public static void EndTrack(int int_0, string string_0, params object[] object_0)
	{
		if (tracing_0.method_0(int_0))
		{
			tracing_0.method_2(string_0, object_0);
		}
	}

	public static void AddId(int int_0)
	{
		tracing_0.dictionary_0[int_0] = true;
	}

	public static void WriteLine(int int_0, string string_0, params object[] object_0)
	{
		if (tracing_0.method_0(int_0))
		{
			tracing_0.method_3(string_0, object_0);
		}
	}

	public static void WriteLineWithConstantID(string string_0, params object[] object_0)
	{
		if (tracing_0.method_0(101))
		{
			tracing_0.method_3(string_0, object_0);
		}
	}

	public static void EnableTrace()
	{
		if (tracing_0.thread_0 == null)
		{
			tracing_0.thread_0 = new Thread(tracing_0.method_4);
			tracing_0.thread_0.Name = "Tracing";
			tracing_0.thread_0.Priority = ThreadPriority.Normal;
			tracing_0.thread_0.Start();
		}
	}

	public static void Terminate()
	{
		if (tracing_0.thread_0 != null)
		{
			tracing_0.thread_0.Interrupt();
			tracing_0.thread_0.Join();
		}
		tracing_0.thread_0 = null;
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

	private void method_2(string string_0, params object[] object_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = Environment.TickCount - stack_0.Pop();
		if (object_0 == null)
		{
			stringBuilder.AppendFormat("{0}: {1}, Ticks({2})", DateTime.Now.ToLongTimeString(), string_0, num.ToString());
		}
		else
		{
			stringBuilder.AppendFormat("{0}: ", DateTime.Now.ToLongTimeString());
			stringBuilder.AppendFormat(string_0, object_0);
			stringBuilder.AppendFormat(", Ticks({0})", num.ToString());
		}
		stringBuilder.AppendLine();
		lock (queue_0)
		{
			queue_0.Enqueue(stringBuilder);
			manualResetEvent_0.Set();
		}
	}

	private void method_3(string string_0, params object[] object_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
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

	private void method_4()
	{
		try
		{
			while (true)
			{
				manualResetEvent_0.WaitOne();
				while (queue_0.Count > 0)
				{
					StringBuilder stringBuilder = null;
					lock (queue_0)
					{
						stringBuilder = queue_0.Dequeue();
					}
					Console.Write(stringBuilder.ToString());
				}
				manualResetEvent_0.Reset();
			}
		}
		catch (ThreadInterruptedException)
		{
		}
	}
}
