using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media;

internal class Class2235
{
	[CompilerGenerated]
	private sealed class Class2236
	{
		public MediaPlayer mediaPlayer_0;

		public Class2235 class2235_0;

		public Uri uri_0;

		public void method_0()
		{
			mediaPlayer_0 = new MediaPlayer();
			mediaPlayer_0.Open(uri_0);
			class2235_0.linkedList_0.AddLast(mediaPlayer_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2237
	{
		public Class2235 class2235_0;

		public MediaPlayer mediaPlayer_0;

		public void method_0()
		{
			mediaPlayer_0.Close();
			class2235_0.linkedList_0.Remove(mediaPlayer_0);
		}
	}

	private readonly Thread thread_0;

	private readonly Class2234 class2234_0;

	private readonly string string_0;

	private readonly LinkedList<MediaPlayer> linkedList_0;

	public static readonly Class2235 class2235_0 = new Class2235();

	private Class2235()
	{
		EventHandler eventHandler = null;
		class2234_0 = new Class2234();
		linkedList_0 = new LinkedList<MediaPlayer>();
		string_0 = smethod_0("resource-extractor-");
		thread_0 = new Thread(method_8);
		thread_0.Name = "Allocation Thread";
		thread_0.IsBackground = true;
		thread_0.SetApartmentState(ApartmentState.STA);
		thread_0.Start();
		AppDomain currentDomain = AppDomain.CurrentDomain;
		eventHandler = (object sender, EventArgs e) =>
		{
			method_0();
		};
		currentDomain.ProcessExit += eventHandler;
	}

	private void method_0()
	{
		class2234_0.method_2();
		thread_0.Join();
		Thread.Sleep(200);
		try
		{
			Directory.Delete(string_0, recursive: true);
		}
		catch (IOException)
		{
		}
	}

	public MediaPlayer method_1(string string_1)
	{
		if (!File.Exists(Path.GetFullPath(string_1)))
		{
			throw new FileNotFoundException("The audio file '" + string_1 + "' doesn't exist.");
		}
		Uri uri_ = new Uri(string_1, UriKind.RelativeOrAbsolute);
		return method_3(uri_);
	}

	public MediaPlayer method_2(Assembly assembly_0, string string_1, string string_2)
	{
		string text = string_1 + "." + string_2.Replace('/', '.').Replace('\\', '.');
		string text2 = Path.Combine(string_0, text);
		if (!File.Exists(text2))
		{
			using Stream stream = assembly_0.GetManifestResourceStream(text);
			if (stream == null)
			{
				throw new FileNotFoundException("The audio file '" + text + "' doesn't exist in the specified assembly: " + assembly_0.FullName);
			}
			using Stream stream_ = File.OpenWrite(text2);
			smethod_1(stream, stream_);
		}
		return method_3(new Uri(text2));
	}

	private MediaPlayer method_3(Uri uri_0)
	{
		MediaPlayer mediaPlayer_0 = null;
		Action action_ = () =>
		{
			mediaPlayer_0 = new MediaPlayer();
			mediaPlayer_0.Open(uri_0);
			linkedList_0.AddLast(mediaPlayer_0);
		};
		method_6(action_);
		return mediaPlayer_0;
	}

	public void method_4(MediaPlayer mediaPlayer_0, bool bool_0 = false)
	{
		Action action_ = () =>
		{
			mediaPlayer_0.Close();
			linkedList_0.Remove(mediaPlayer_0);
		};
		if (bool_0)
		{
			method_6(action_);
		}
		else
		{
			method_7(action_);
		}
	}

	public void method_5(bool bool_0 = false)
	{
		Action action_ = () =>
		{
			foreach (MediaPlayer item in linkedList_0)
			{
				item.Close();
			}
			linkedList_0.Clear();
		};
		if (bool_0)
		{
			method_6(action_);
		}
		else
		{
			method_7(action_);
		}
	}

	public void method_6(Action action_0)
	{
		if (class2234_0.method_1())
		{
			action_0();
		}
		else
		{
			class2234_0.method_4(action_0);
		}
	}

	public void method_7(Action action_0)
	{
		if (class2234_0.method_1())
		{
			action_0();
		}
		else
		{
			class2234_0.method_5(action_0);
		}
	}

	private void method_8()
	{
		class2234_0.method_0();
		foreach (MediaPlayer item in linkedList_0)
		{
			item.Close();
		}
		linkedList_0.Clear();
	}

	private static string smethod_0(string string_1 = "")
	{
		string text;
		do
		{
			text = Path.Combine(Path.GetTempPath(), string_1 + Guid.NewGuid().ToString());
		}
		while (Directory.Exists(text));
		Directory.CreateDirectory(text);
		return text;
	}

	private static void smethod_1(Stream stream_0, Stream stream_1)
	{
		byte[] array = new byte[8192];
		int count;
		while ((count = stream_0.Read(array, 0, array.Length)) > 0)
		{
			stream_1.Write(array, 0, count);
		}
	}

	[CompilerGenerated]
	private void method_9(object sender, EventArgs e)
	{
		method_0();
	}

	[CompilerGenerated]
	private void method_10()
	{
		foreach (MediaPlayer item in linkedList_0)
		{
			item.Close();
		}
		linkedList_0.Clear();
	}
}
