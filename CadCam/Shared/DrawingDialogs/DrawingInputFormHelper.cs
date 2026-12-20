using System;
using System.Reflection;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class DrawingInputFormHelper
    {
        public static string GetMemberLabel(MemberInfo memberInfo_0)
        {
            string result = memberInfo_0.Name;
            if (Attribute.GetCustomAttribute(memberInfo_0, typeof(LocalizedDisplayNameAttribute)) is LocalizedDisplayNameAttribute localizedDisplayNameAttribute)
            {
                result = localizedDisplayNameAttribute.DisplayName;
            }
            return result;
        }

        public static string GetMemberCategory(MemberInfo memberInfo_0)
        {
            string result = string.Empty;
            if (Attribute.GetCustomAttribute(memberInfo_0, typeof(LocCategoryAttribute)) is LocCategoryAttribute locCategoryAttribute)
            {
                result = locCategoryAttribute.Category;
            }
            return result;
        }

        public static bool IsValidMember(MemberInfo memberInfo_0)
        {
            return Attribute.GetCustomAttribute(memberInfo_0, typeof(LocCategoryAttribute)) is LocCategoryAttribute locCategoryAttribute;
        }
    }
}
