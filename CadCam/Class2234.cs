using System;
using System.Collections.Generic;
using System.Threading;

internal class Class2234
{
	private struct Struct18
	{
		public Delegate delegate_0;

		public object[] Parameters;

		public ManualResetEvent manualResetEvent_0;
	}

	private bool bool_0;

	private readonly ManualResetEvent manualResetEvent_0 = new ManualResetEvent(initialState: false);

	private readonly AutoResetEvent autoResetEvent_0 = new AutoResetEvent(initialState: false);

	private readonly LinkedList<Struct18> linkedList_0 = new LinkedList<Struct18>();

	private readonly object object_0 = new object();

	private Thread thread_0;

	public void method_0()
	{
		lock (object_0)
		{
			Struct18 @struct = default;
			thread_0 = Thread.CurrentThread;
			while (!bool_0)
			{
				lock (linkedList_0)
				{
					LinkedListNode<Struct18> first = linkedList_0.First;
					if (first != null)
					{
						@struct = first.Value;
						linkedList_0.RemoveFirst();
					}
					else
					{
						@struct.delegate_0 = null;
						@struct.Parameters = null;
					}
				}
				if ((object)@struct.delegate_0 == null)
				{
					autoResetEvent_0.WaitOne();
					continue;
				}
				@struct.delegate_0.DynamicInvoke(@struct.Parameters);
				if (@struct.manualResetEvent_0 != null)
				{
					@struct.manualResetEvent_0.Set();
				}
			}
			manualResetEvent_0.Set();
		}
	}

	public bool method_1()
	{
		return Thread.CurrentThread == thread_0;
	}

	public void method_2()
	{
		bool_0 = true;
		autoResetEvent_0.Set();
		manualResetEvent_0.WaitOne();
	}

	public void method_3()
	{
		bool_0 = true;
		autoResetEvent_0.Set();
	}

	public void method_4(Delegate delegate_0, params object[] object_1)
	{
		ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
		lock (linkedList_0)
		{
			linkedList_0.AddLast(new Struct18
			{
				delegate_0 = delegate_0,
				Parameters = object_1,
				manualResetEvent_0 = manualResetEvent
			});
			autoResetEvent_0.Set();
		}
		manualResetEvent.WaitOne();
	}

	public void method_5(Delegate delegate_0, params object[] object_1)
	{
		lock (linkedList_0)
		{
			linkedList_0.AddLast(new Struct18
			{
				delegate_0 = delegate_0,
				Parameters = object_1
			});
			autoResetEvent_0.Set();
		}
	}
}
