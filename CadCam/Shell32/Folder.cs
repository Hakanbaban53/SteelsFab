using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32;

[ComImport]
[DefaultMember("Title")]
[CompilerGenerated]
[Guid("BBCBDE60-C3FF-11CE-8350-444553540000")]
[TypeIdentifier]
public interface Folder
{
	string Title
	{
		[DispId(0)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	void _VtblGap1_2();

	Folder ParentFolder
	{
		[DispId(1610743811)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743812)]
	[return: MarshalAs(UnmanagedType.Interface)]
	FolderItems Items();
}
