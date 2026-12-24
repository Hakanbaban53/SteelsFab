using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Reflection;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal static class DrawingInputFormHelper
    {
        public static string GetMemberLabel(MemberInfo memberInfo0)
        {
            ArgumentNullException.ThrowIfNull(memberInfo0);
            string result = memberInfo0.Name;
            if (Attribute.GetCustomAttribute(memberInfo0, typeof(LocalizedDisplayNameAttribute)) is LocalizedDisplayNameAttribute localizedDisplayNameAttribute)
            {
                result = localizedDisplayNameAttribute.DisplayName;
            }
            return result;
        }

        public static string GetMemberCategory(MemberInfo memberInfo0)
        {
            string result = string.Empty;
            if (Attribute.GetCustomAttribute(memberInfo0, typeof(LocCategoryAttribute)) is LocCategoryAttribute locCategoryAttribute)
            {
                result = locCategoryAttribute.Category;
            }
            return result;
        }

        public static bool IsValidMember(MemberInfo memberInfo0)
        {
            return Attribute.GetCustomAttribute(memberInfo0, typeof(LocCategoryAttribute)) is LocCategoryAttribute;
        }
    }
}
