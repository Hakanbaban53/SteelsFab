using System.Windows;
using Fluent;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ToggleButton;

public class PersistToggleButton : Fluent.ToggleButton
{
	public static readonly DependencyProperty HeaderResourceKeyProperty = DependencyProperty.Register("HeaderResourceKey", typeof(string), typeof(PersistToggleButton));
	public static readonly DependencyProperty IsMomentaryProperty = DependencyProperty.Register(nameof(IsMomentary), typeof(bool), typeof(PersistToggleButton));

	public string HeaderResourceKey
	{
		get
		{
			return (string)GetValue(HeaderResourceKeyProperty);
		}
		set
		{
			SetValue(HeaderResourceKeyProperty, value);
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (!IsMomentary)
		{
			IsChecked = true;
		}
	}

	public bool IsMomentary
	{
		get => (bool)GetValue(IsMomentaryProperty);
		set => SetValue(IsMomentaryProperty, value);
	}

	protected override void OnToggle()
	{
		if (!IsMomentary)
		{
			base.OnToggle();
		}
	}
}
