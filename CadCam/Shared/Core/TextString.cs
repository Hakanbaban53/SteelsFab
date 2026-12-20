using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [TypeConverter(typeof(TextStringConvertor))]
    [Description("Expand to see the Text String")]
    public class TextString
    {
        [CompilerGenerated]
        private string string_0;

        [LocalizedDescription("Specify_Text_To_Display")]
        [TypeConverter(typeof(TextStringConvertor))]
        [LocCategory("EnterText")]
        [LocalizedDisplayName("EnterText")]
        [DefaultValue(3)]
        public string Text
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }
    }
}
