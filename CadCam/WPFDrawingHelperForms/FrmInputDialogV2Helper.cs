using System;
using System.Reflection;
using System.Windows;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class FrmInputDialogV2Helper
{
	public static readonly DependencyProperty IsExpansionGroupProperty = DependencyProperty.RegisterAttached("IsExpansionGroup", typeof(bool), typeof(FrmInputDialogV2), new UIPropertyMetadata(false));

	public static bool GetIsExpansionGroup(DependencyObject dependencyObject_0)
	{
		return (bool)dependencyObject_0.GetValue(IsExpansionGroupProperty);
	}

	public static void SetIsExpansionGroup(DependencyObject dependencyObject_0, bool bool_0)
	{
		dependencyObject_0.SetValue(IsExpansionGroupProperty, bool_0);
	}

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
