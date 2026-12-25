using ProtoBuf.Meta;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class RuntimeTypeModelExt
    {
        public static MetaType Add<T>(this RuntimeTypeModel runtimeTypeModel0)
        {
            System.ArgumentNullException.ThrowIfNull(runtimeTypeModel0);
            return runtimeTypeModel0.Add(typeof(T), applyDefaultBehaviour: true);
        }
    }
}
