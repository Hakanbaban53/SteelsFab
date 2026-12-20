using ProtoBuf.Meta;

namespace SteelsCAM.CadCam
{
    public static class RuntimeTypeModelExt
    {
        public static MetaType Add<T>(this RuntimeTypeModel runtimeTypeModel0)
        {
            return runtimeTypeModel0.Add(typeof(T), applyDefaultBehaviour: true);
        }
    }
}
