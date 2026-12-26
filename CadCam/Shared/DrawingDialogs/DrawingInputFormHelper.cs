using SteelsFab.CadCam.Shared.Core;
using System;
using System.Reflection;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal static class DrawingInputFormHelper
    {
        public static string GetMemberLabel(MemberInfo memberInfo)
        {
            ArgumentNullException.ThrowIfNull(memberInfo);
            string result = memberInfo.Name;
            if (Attribute.GetCustomAttribute(memberInfo, typeof(LocalizedDisplayNameAttribute)) is LocalizedDisplayNameAttribute localizedDisplayNameAttribute)
            {
                result = localizedDisplayNameAttribute.DisplayName;
            }
            return result;
        }

        public static string GetMemberCategory(MemberInfo memberInfo)
        {
            string result = string.Empty;
            if (Attribute.GetCustomAttribute(memberInfo, typeof(LocCategoryAttribute)) is LocCategoryAttribute locCategoryAttribute)
            {
                result = locCategoryAttribute.Category;
            }
            return result;
        }

        public static bool IsValidMember(MemberInfo memberInfo)
        {
            return Attribute.GetCustomAttribute(memberInfo, typeof(LocCategoryAttribute)) is LocCategoryAttribute;
        }
    }
}
