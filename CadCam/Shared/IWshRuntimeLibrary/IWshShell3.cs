using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
    [ComImport]
    [CompilerGenerated]
    [Guid("41904400-BE18-11D3-A28B-00104BD35090")]
    [TypeIdentifier]
    public interface IWshShell3 : IWshShell2, IWshShell
    {
        void _VtblGap1_4();

        [DispId(1002)]
        [return: MarshalAs(UnmanagedType.IDispatch)]
        object CreateShortcut([In][MarshalAs(UnmanagedType.BStr)] string string_0);
    }
}
