using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SteelsCAM.CadCam;

public class WindowSnap
{
	private enum Enum25
	{

	}

	private struct Struct20
	{
		private int int_0;

		private int int_1;

		private int int_2;

		private int int_3;

		public int Left => int_0;

		public int Top => int_1;

		public int Width => int_2 - int_0;

		public int Height => int_3 - int_1;

		[SpecialName]
		public static Rectangle smethod_0(Struct20 struct20_0)
		{
			return new Rectangle(struct20_0.int_0, struct20_0.int_1, struct20_0.Width, struct20_0.Height);
		}
	}

	private delegate bool Delegate42(IntPtr intptr_0, IntPtr intptr_1);

	private struct WINDOWINFO
	{
		public uint uint_0;

		public Struct20 struct20_0;

		public Struct20 struct20_1;

		public Enum26 enum26_0;

		public Enum27 enum27_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public ushort ushort_0;

		public ushort ushort_1;

		public static uint smethod_0()
		{
			return (uint)Marshal.SizeOf(typeof(WINDOWINFO));
		}
	}

	[Flags]
	private enum Enum26 : uint
	{

	}

	[Flags]
	private enum Enum27 : uint
	{

	}

	private const string string_0 = "Program Manager";

	private const string string_1 = "RunDLL";

	private const uint uint_0 = 15u;

	private const int int_0 = -20;

	private const int int_1 = 524288;

	private const int int_2 = 2;

	private static bool bool_0 = true;

	[ThreadStatic]
	private static bool bool_1;

	[ThreadStatic]
	private static bool bool_2;

	[ThreadStatic]
	private static int int_3;

	[ThreadStatic]
	private static bool bool_3 = false;

	private Bitmap image;

	private Size size_0;

	private Point point_0;

	private string text;

	private IntPtr intptr_0;

	private bool bool_4;

	public static bool ForceMDICapturing
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public Bitmap Image
	{
		get
		{
			if (image != null)
			{
				return image;
			}
			return null;
		}
	}

	public Size Size => size_0;

	public Point Location => point_0;

	public string Text => text;

	public IntPtr Handle => intptr_0;

	public bool IsMinimized => bool_4;

	[DllImport("user32")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ShowWindow(IntPtr intptr_1, Enum25 enum25_0);

	[DllImport("user32.dll")]
	private static extern uint SendMessage(IntPtr intptr_1, uint uint_1, uint uint_2, uint uint_3);

	[DllImport("user32")]
	private static extern int GetWindowRect(IntPtr intptr_1, ref Struct20 struct20_0);

	[DllImport("user32")]
	private static extern int PrintWindow(IntPtr intptr_1, IntPtr intptr_2, uint uint_1);

	[DllImport("user32")]
	private static extern int GetWindowText(IntPtr intptr_1, StringBuilder stringBuilder_0, int int_4);

	[DllImport("user32")]
	private static extern int GetWindowTextLength(IntPtr intptr_1);

	[DllImport("user32")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsWindowVisible(IntPtr intptr_1);

	[DllImport("user32")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsIconic(IntPtr intptr_1);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumWindows(Delegate42 delegate42_0, IntPtr intptr_1);

	[DllImport("user32")]
	private static extern int GetWindowLong(IntPtr intptr_1, int int_4);

	[DllImport("user32")]
	private static extern int SetWindowLong(IntPtr intptr_1, int int_4, int int_5);

	[DllImport("user32")]
	private static extern int SetLayeredWindowAttributes(IntPtr intptr_1, byte byte_0, byte byte_1, int int_4);

	[DllImport("user32")]
	private static extern int GetClassName(IntPtr intptr_1, StringBuilder stringBuilder_0, int int_4);

	[DllImport("user32")]
	private static extern IntPtr GetParent(IntPtr intptr_1);

	[DllImport("user32")]
	private static extern IntPtr SetParent(IntPtr intptr_1, IntPtr intptr_2);

	[DllImport("user32.dll")]
	private static extern bool MoveWindow(IntPtr intptr_1, int int_4, int int_5, int int_6, int int_7, bool bool_5);

	[DllImport("user32.dll")]
	private static extern bool GetWindowInfo(IntPtr intptr_1, ref WINDOWINFO windowinfo_0);

	public static WindowSnap GetWindowSnap(IntPtr intptr_1, bool bool_5, Rectangle rectangle_0)
	{
		if (!bool_5)
		{
			return new WindowSnap(intptr_1, bool_5: false, rectangle_0);
		}
		return new WindowSnap(intptr_1, smethod_0(intptr_1), rectangle_0);
	}

	private static bool smethod_0(IntPtr intptr_1)
	{
		if (IsIconic(intptr_1))
		{
			return true;
		}
		return false;
	}

	private static Bitmap smethod_1(IntPtr intptr_1, Size size_1)
	{
		try
		{
			if (!size_1.IsEmpty && size_1.Height >= 0 && size_1.Width >= 0)
			{
				Bitmap result = new Bitmap(size_1.Width, size_1.Height);
				using (Graphics graphics = Graphics.FromImage(result))
				{
					IntPtr hdc = graphics.GetHdc();
					PrintWindow(intptr_1, hdc, 0u);
					graphics.ReleaseHdc();
					graphics.Dispose();
				}
				return result;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static string smethod_2(IntPtr intptr_1)
	{
		int num = GetWindowTextLength(intptr_1) + 1;
		StringBuilder stringBuilder = new StringBuilder(num);
		GetWindowText(intptr_1, stringBuilder, num);
		return stringBuilder.ToString();
	}

	private static Rectangle smethod_3(IntPtr intptr_1)
	{
		Struct20 struct20_ = default;
		GetWindowRect(intptr_1, ref struct20_);
		return Struct20.smethod_0(struct20_);
	}

	private static void smethod_4(IntPtr intptr_1)
	{
		if (Class2612.Boolean_0)
		{
			Class2612.Boolean_0 = false;
			bool_3 = true;
		}
		int_3 = GetWindowLong(intptr_1, -20);
		SetWindowLong(intptr_1, -20, int_3 | 0x80000);
		SetLayeredWindowAttributes(intptr_1, 0, 1, 2);
		ShowWindow(intptr_1, (Enum25)9);
		SendMessage(intptr_1, 15u, 0u, 0u);
	}

	private static void smethod_5(IntPtr intptr_1)
	{
		ShowWindow(intptr_1, (Enum25)6);
		SetWindowLong(intptr_1, -20, int_3);
		if (bool_3)
		{
			Class2612.Boolean_0 = true;
			bool_3 = false;
		}
	}

	private WindowSnap(IntPtr intptr_1, bool bool_5, Rectangle rectangle_0)
	{
		bool_4 = IsIconic(intptr_1);
		intptr_0 = intptr_1;
		if (bool_5)
		{
			smethod_4(intptr_1);
		}
		WINDOWINFO windowinfo_ = new WINDOWINFO
		{
			uint_0 = WINDOWINFO.smethod_0()
		};
		GetWindowInfo(intptr_1, ref windowinfo_);
		bool flag = false;
		IntPtr parent = GetParent(intptr_1);
		Rectangle rectangle = default;
		Rectangle rectangle2 = default;
		if (bool_0 && parent != IntPtr.Zero && (windowinfo_.enum27_0 & (Enum27)0x40u) == (Enum27)64u)
		{
			StringBuilder stringBuilder = new StringBuilder();
			GetClassName(parent, stringBuilder, "RunDLL".Length + 1);
			if (stringBuilder.ToString() != "RunDLL")
			{
				flag = true;
				rectangle = smethod_3(intptr_1);
				MoveWindow(intptr_1, int.MaxValue, int.MaxValue, rectangle.Width, rectangle.Height, bool_5: true);
				SetParent(intptr_1, IntPtr.Zero);
				rectangle2 = smethod_3(parent);
			}
		}
		Rectangle rectangle3 = rectangle_0;
		if (rectangle3.IsEmpty)
		{
			rectangle3 = smethod_3(intptr_1);
		}
		size_0 = rectangle3.Size;
		point_0 = rectangle3.Location;
		text = smethod_2(intptr_1);
		image = smethod_1(intptr_1, size_0);
		if (flag)
		{
			SetParent(intptr_1, parent);
			int num = windowinfo_.struct20_0.Left - rectangle2.X;
			int num2 = windowinfo_.struct20_0.Top - rectangle2.Y;
			if ((windowinfo_.enum26_0 & (Enum26)0x40000u) == (Enum26)262144u)
			{
				num -= SystemInformation.Border3DSize.Width;
				num2 -= SystemInformation.Border3DSize.Height;
			}
			MoveWindow(intptr_1, num, num2, rectangle.Width, rectangle.Height, bool_5: true);
		}
		if (bool_5)
		{
			smethod_5(intptr_1);
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Window Text: {0}, Handle: {1}", text, intptr_0.ToString());
		return stringBuilder.ToString();
	}
}
