using System;
using System.Reflection;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class DrawingInputFormHelper
    {
        public static string GetMemberLabel(MemberInfo memberInfo_0)
        {
            LocalizedDisplayNameAttribute localizedDisplayNameAttribute = Attribute.GetCustomAttribute(memberInfo_0, typeof(LocalizedDisplayNameAttribute)) as LocalizedDisplayNameAttribute;
            string result = memberInfo_0.Name;
            if (localizedDisplayNameAttribute != null)
            {
                result = localizedDisplayNameAttribute.DisplayName;
            }
            return result;
        }

        public static string GetMemberCategory(MemberInfo memberInfo_0)
        {
            LocCategoryAttribute locCategoryAttribute = Attribute.GetCustomAttribute(memberInfo_0, typeof(LocCategoryAttribute)) as LocCategoryAttribute;
            string result = string.Empty;
            if (locCategoryAttribute != null)
            {
                result = locCategoryAttribute.Category;
            }
            return result;
        }

        public static bool IsValidMember(MemberInfo memberInfo_0)
        {
            LocCategoryAttribute locCategoryAttribute = Attribute.GetCustomAttribute(memberInfo_0, typeof(LocCategoryAttribute)) as LocCategoryAttribute;
            return locCategoryAttribute != null;
        }
    }
}
