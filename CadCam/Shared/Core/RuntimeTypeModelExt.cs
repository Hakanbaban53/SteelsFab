using ProtoBuf.Meta;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class RuntimeTypeModelExt
    {
        public static MetaType Add<T>(this RuntimeTypeModel runtimeTypeModel)
        {
            System.ArgumentNullException.ThrowIfNull(runtimeTypeModel);
            return runtimeTypeModel.Add(typeof(T), applyDefaultBehaviour: true);
        }
    }
}
