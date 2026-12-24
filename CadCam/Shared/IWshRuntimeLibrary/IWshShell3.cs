using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SteelsCAM.CadCam.Shared.IWshRuntimeLibrary
{
    [ComImport]
    [CompilerGenerated]
    [Guid("41904400-BE18-11D3-A28B-00104BD35090")]
    [TypeIdentifier]
    internal interface IWshShell3 : IWshShell2, IWshShell
    {
        void VtblGap14();

        [DispId(1002)]
        [return: MarshalAs(UnmanagedType.IDispatch)]
        object CreateShortcut([In][MarshalAs(UnmanagedType.BStr)] string string0);
    }
}
