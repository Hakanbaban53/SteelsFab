using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources.Properties;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmInputDialog : WindowBase, IComponentConnector
{
	public PropertyGrid PropInputDialog;

	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	public bool IsOkClicked
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		private set
		{
			bool_1 = value;
		}
	}

	public FrmInputDialog(bool bool_2 = false, PropertySort propertySort_0 = PropertySort.NoSort)
	{
		InitializeComponent();
		if (bool_2)
		{
			btnOK.Visibility = Visibility.Collapsed;
			btnApply.Visibility = Visibility.Visible;
		}
		PropInputDialog = new PropertyGrid
		{
			PropertySort = PropertySort.Alphabetical,
			BackColor = Color.FromArgb(204, 217, 234),
			HelpBackColor = Color.FromArgb(204, 217, 234)
		};
		PropInputDialog.PropertySort = propertySort_0;
		PropInputDialog.PropertyValueChanged += PropInputDialog_PropertyValueChanged;
		PreviewKeyDown += (object sender, System.Windows.Input.KeyEventArgs e) =>
		{
			switch (e.Key)
			{
			case Key.Return:
				btnApply_Click(this, new EventArgs());
				break;
			case Key.Tab:
			{
				GridItem parent = PropInputDialog.SelectedGridItem.Parent;
				int num = -1;
				for (int i = 0; i < parent.GridItems.Count; i++)
				{
					GridItem gridItem = parent.GridItems[i];
					if (gridItem.Equals(PropInputDialog.SelectedGridItem))
					{
						num = i;
						break;
					}
				}
				if (num >= 0)
				{
					PropInputDialog.SelectedGridItem = ((num == parent.GridItems.Count - 1) ? parent.GridItems[0] : parent.GridItems[num + 1]);
					e.Handled = true;
				}
				break;
			}
			}
		};
		winFormPropertygridHost.Child = PropInputDialog;
		AppTheme.ThemeHostedControl(winFormPropertygridHost);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		IsOkClicked = false;
		Close();
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		IsOkClicked = true;
		Close();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		PropInputDialog.Focus();
	}

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			btnCancel_Click(this, e);
		}
	}

	private void PropInputDialog_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
	{
		PropInputDialog.Refresh();
		if ((e.ChangedItem.Label == "Angle" || e.ChangedItem.Label == "Start Angle" || e.ChangedItem.Label == "End Angle") && !smethod_3(Convert.ToSingle(e.ChangedItem.Value)))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ANGLE_VALUE_MESSAGE), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.Label == "Sides" && !smethod_4((int)e.ChangedItem.Value))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SIDES_VALUE_MESSAGE"), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.Label == "Radius" && !smethod_5((double)e.ChangedItem.Value))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.PropertyDescriptor.Attributes.Count > 0)
		{
			AttributeCollection attributes = e.ChangedItem.PropertyDescriptor.Attributes;
			if (attributes.Matches(new NonZeroPositiveDoubleIndicatorAttribute()) && !smethod_2((double)e.ChangedItem.Value))
			{
				e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
				Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		winFormPropertygridHost.ReleaseMouseCapture();
	}

	private static bool smethod_2(double double_0)
	{
		return double_0 > 0.0;
	}

	private static bool smethod_3(float float_0)
	{
		if (float_0 >= 0f)
		{
			return float_0 <= 360f;
		}
		return false;
	}

	private static bool smethod_4(int int_0)
	{
		if (int_0 >= 3)
		{
			return int_0 <= 360;
		}
		return false;
	}

	private static bool smethod_5(double double_0)
	{
		return double_0 >= 0.0;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_2(object sender, System.Windows.Input.KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Return:
			btnApply_Click(this, new EventArgs());
			break;
		case Key.Tab:
		{
			GridItem parent = PropInputDialog.SelectedGridItem.Parent;
			int num = -1;
			for (int i = 0; i < parent.GridItems.Count; i++)
			{
				GridItem gridItem = parent.GridItems[i];
				if (gridItem.Equals(PropInputDialog.SelectedGridItem))
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				PropInputDialog.SelectedGridItem = ((num == parent.GridItems.Count - 1) ? parent.GridItems[0] : parent.GridItems[num + 1]);
				e.Handled = true;
			}
			break;
		}
		}
	}
}
