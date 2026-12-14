using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCustomControlsLib.CustomGrid;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

public class UcPropertyGridControlBase : UserControlBase
{
	[CompilerGenerated]
	private CustomGrid customGrid_0;

	[CompilerGenerated]
	private CommonEnums.eShape eShape_0;

	public CustomGrid CustomGrid
	{
		[CompilerGenerated]
		get
		{
			return customGrid_0;
		}
		[CompilerGenerated]
		set
		{
			customGrid_0 = value;
		}
	}

	public CommonEnums.eShape ShapeType
	{
		[CompilerGenerated]
		get
		{
			return eShape_0;
		}
		[CompilerGenerated]
		set
		{
			eShape_0 = value;
		}
	}

	public void SetCustomGridControl(CustomGrid customGrid_1)
	{
		CustomGrid = customGrid_1;
	}

	public virtual void SetPropertyNameAndDescription(string controlName)
	{
	}

	public void FrameworkElement_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			FrameworkElement frameworkElement2 = WPFCommon.FindChildElement<FrameworkElement>(CustomGrid, frameworkElement.Tag.ToString(), CommonEnums.SearchElementBy.Name);
			if (frameworkElement2 != null)
			{
				Keyboard.Focus(frameworkElement2);
			}
		}
	}

	public void FrameworkElement_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			FrameworkElement frameworkElement2 = WPFCommon.FindChildElement<FrameworkElement>(CustomGrid, frameworkElement.Name.ToString(), CommonEnums.SearchElementBy.Tag);
			if (frameworkElement2 != null)
			{
				PropertyGridHelper.SetLabelHighlighted(frameworkElement2, highlighted: true);
				SetPropertyNameAndDescription(frameworkElement2.Name);
			}
		}
	}

	public void FrameworkElement_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			FrameworkElement frameworkElement2 = WPFCommon.FindChildElement<FrameworkElement>(CustomGrid, frameworkElement.Name.ToString(), CommonEnums.SearchElementBy.Tag);
			if (frameworkElement2 != null)
			{
				PropertyGridHelper.SetLabelHighlighted(frameworkElement2, highlighted: false);
			}
		}
	}
}
