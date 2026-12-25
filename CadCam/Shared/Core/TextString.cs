using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(TextStringConverter))]
    [Description("Expand to see the Text String")]
    internal class TextString
    {
        [field: CompilerGenerated]
        [LocalizedDescription("Specify_Text_To_Display")]
        [TypeConverter(typeof(TextStringConverter))]
        [LocCategory("EnterText")]
        [LocalizedDisplayName("EnterText")]
        [DefaultValue(3)]
        public string? Text
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
