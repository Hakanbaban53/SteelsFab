using ProtoBuf.Meta;

namespace SteelsCAM.CadCam
{
    public static class RuntimeTypeModelExt
    {
        public static MetaType Add<T>(this RuntimeTypeModel runtimeTypeModel_0)
        {
            return runtimeTypeModel_0.Add(typeof(T), applyDefaultBehaviour: true);
        }
    }
}
