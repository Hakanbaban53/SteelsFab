using System.Runtime.CompilerServices;

namespace SteelsCAM.Data;

public class PairItem
{
	[CompilerGenerated]
	private long long_0;

	[CompilerGenerated]
	private long long_1;

	public long OldValue
	{
		[CompilerGenerated]
		get
		{
			return long_0;
		}
		[CompilerGenerated]
		set
		{
			long_0 = value;
		}
	}

	public long NewValue
	{
		[CompilerGenerated]
		get
		{
			return long_1;
		}
		[CompilerGenerated]
		set
		{
			long_1 = value;
		}
	}

	public PairItem(long long_2, long long_3)
	{
		OldValue = long_2;
		NewValue = NewValue;
	}
}
