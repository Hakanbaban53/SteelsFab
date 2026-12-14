using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32;

[ComImport]
[TypeIdentifier]
[CompilerGenerated]
[Guid("FAC32C80-CBE4-11CE-8350-444553540000")]
[DefaultMember("Name")]
public interface FolderItem
{
	void _VtblGap1_2();

	string Name
	{
		[DispId(0)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(0)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	string Path
	{
		[DispId(1610743812)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	void _VtblGap2_1();

	object GetFolder
	{
		[DispId(1610743814)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		get;
	}

	bool IsLink
	{
		[DispId(1610743815)]
		get;
	}

	bool IsFolder
	{
		[DispId(1610743816)]
		get;
	}

	bool IsFileSystem
	{
		[DispId(1610743817)]
		get;
	}

	bool IsBrowsable
	{
		[DispId(1610743818)]
		get;
	}
}
