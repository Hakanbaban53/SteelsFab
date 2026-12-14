using System.Drawing;

internal class Class2228
{
	private readonly int int_0;

	private readonly int int_1;

	private readonly int int_2;

	private readonly int int_3;

	private readonly int int_4;

	private readonly int int_5;

	private readonly float float_0;

	private readonly float float_1;

	public int Int32_0 => method_0(int_0, float_1);

	public int Int32_1 => method_0(int_1, float_0);

	public int Width => method_0(int_2, float_1);

	public int Height => method_0(int_3, float_0);

	public int Int32_2 => method_0(int_4, float_1);

	public int Int32_3 => method_0(int_5, float_0);

	private int method_0(int int_6, float float_2)
	{
		return (int)((float)(914400 * int_6) / float_2);
	}

	public Class2228(string string_0, int int_6, int int_7, int int_8, int int_9)
	{
		int_0 = int_6;
		int_1 = int_7;
		int_4 = int_8;
		int_5 = int_9;
		using Bitmap bitmap = new Bitmap(string_0);
		int_2 = bitmap.Width;
		int_3 = bitmap.Height;
		float_1 = bitmap.HorizontalResolution;
		float_0 = bitmap.VerticalResolution;
	}
}
