using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources.Properties;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmTextToolsInputDialog : WindowBase, IComponentConnector
{
	private object object_0;

	public PropertyGrid PropInputDialog;

	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private TextCommand.TextToolsCommandType textToolsCommandType_0;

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

	public TextToolInputData SelectedTextInput => PropInputDialog.SelectedObject as TextToolInputData;

	public TextCommand.TextToolsCommandType CommandType
	{
		[CompilerGenerated]
		get
		{
			return textToolsCommandType_0;
		}
		[CompilerGenerated]
		set
		{
			textToolsCommandType_0 = value;
		}
	}

	public FrmTextToolsInputDialog(TextCommand.TextToolsCommandType textToolsCommandType_1, object object_1 = null)
	{
		System.Windows.Input.KeyEventHandler keyEventHandler = null;
		InitializeComponent();
		CommandType = textToolsCommandType_1;
		PropInputDialog = new PropertyGrid
		{
			PropertySort = PropertySort.Alphabetical,
			BackColor = Color.FromArgb(204, 217, 234),
			HelpBackColor = Color.FromArgb(204, 217, 234)
		};
		PropInputDialog.PropertyValueChanged += PropInputDialog_PropertyValueChanged;
		keyEventHandler = (object sender, System.Windows.Input.KeyEventArgs e) =>
		{
			switch (e.Key)
			{
			case Key.Return:
				btnOK_Click(this, new EventArgs());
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
		PreviewKeyDown += keyEventHandler;
		winFormPropertygridHost.Child = PropInputDialog;
		AppTheme.ThemeHostedControl(winFormPropertygridHost);
		if (object_1 != null)
		{
			object_0 = object_1;
		}
		if (object_0 != null)
		{
			PropInputDialog.SelectedObject = object_0;
		}
		method_1(bool_2: true);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		IsOkClicked = false;
		Close();
	}

	private void btnOK_Click(object sender, EventArgs e)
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
		if ((e.ChangedItem.PropertyDescriptor.Name == "FontSize" || e.ChangedItem.PropertyDescriptor.Name == "TextWidth") && Convert.ToSingle(e.ChangedItem.Value) < 0f)
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if ((e.ChangedItem.Label == "Angle" || e.ChangedItem.Label == "Start Angle" || e.ChangedItem.Label == "End Angle") && !smethod_2(Convert.ToSingle(e.ChangedItem.Value)))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ANGLE_VALUE_MESSAGE), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.Label == "Sides" && !smethod_3((int)e.ChangedItem.Value))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SIDES_VALUE_MESSAGE"), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.Label == "Radius" && !smethod_4((double)e.ChangedItem.Value))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.PropertyDescriptor.Name == "SkewAngle" && !smethod_5(Convert.ToSingle(e.ChangedItem.Value)))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(PropInputDialog.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SLANT_MUST_BE_BETWEEN_90_TO_90"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		winFormPropertygridHost.ReleaseMouseCapture();
	}

	private static bool smethod_2(float float_0)
	{
		if (float_0 >= 0f)
		{
			return float_0 <= 360f;
		}
		return false;
	}

	private static bool smethod_3(int int_0)
	{
		if (int_0 >= 3)
		{
			return int_0 <= 360;
		}
		return false;
	}

	private static bool smethod_4(double double_0)
	{
		return double_0 >= 0.0;
	}

	private static bool smethod_5(float float_0)
	{
		if (float_0 > -90f)
		{
			return float_0 < 90f;
		}
		return false;
	}

	private void method_1(bool bool_2)
	{
		PropInputDialog.SelectedObject = smethod_8(PropInputDialog.SelectedObject, CommandType);
		switch (CommandType)
		{
		case TextCommand.TextToolsCommandType.TextToVectorTool:
			if (PropInputDialog.SelectedObject == null)
			{
				PropInputDialog.SelectedObject = new TextToolInputData();
			}
			if (bool_2)
			{
				cbVectorTextTool.IsChecked = false;
			}
			break;
		case TextCommand.TextToolsCommandType.TextTool:
			if (PropInputDialog.SelectedObject == null)
			{
				PropInputDialog.SelectedObject = new TextToolInputData();
			}
			break;
		case TextCommand.TextToolsCommandType.VectorTextTool:
			if (PropInputDialog.SelectedObject == null)
			{
				PropInputDialog.SelectedObject = new VectorTextParam();
			}
			if (bool_2)
			{
				cbVectorTextTool.IsChecked = true;
			}
			break;
		}
	}

	private static string smethod_6(object object_1)
	{
		if (object_1 is TextToolInputData)
		{
			return (object_1 as TextToolInputData).Text;
		}
		if (object_1 is VectorTextParam)
		{
			return (object_1 as VectorTextParam).Text;
		}
		return string.Empty;
	}

	private static void smethod_7(object object_1, string string_0)
	{
		if (object_1 is TextToolInputData)
		{
			(object_1 as TextToolInputData).Text = string_0;
		}
		else if (object_1 is VectorTextParam)
		{
			(object_1 as VectorTextParam).Text = string_0;
		}
	}

	private static object smethod_8(object object_1, TextCommand.TextToolsCommandType textToolsCommandType_1)
	{
		Font font = new Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular);
		System.Drawing.FontStyle fontStyle = System.Drawing.FontStyle.Regular;
		double num = 10.0;
		string text = string.Empty;
		double skewAngle = 0.0;
		double textWidth = 0.0;
		if (object_1 is TextToolInputData)
		{
			TextToolInputData textToolInputData = object_1 as TextToolInputData;
			num = textToolInputData.FontSize;
			fontStyle = textToolInputData.FontStyle;
			font = textToolInputData.Font;
			text = textToolInputData.Text;
			skewAngle = textToolInputData.SkewAngle;
			textWidth = textToolInputData.TextWidth;
		}
		else if (object_1 is VectorTextParam)
		{
			VectorTextParam vectorTextParam = object_1 as VectorTextParam;
			num = vectorTextParam.FontHeight;
			text = vectorTextParam.Text;
			skewAngle = vectorTextParam.SkewAngle;
			textWidth = vectorTextParam.TextWidth;
		}
		if (textToolsCommandType_1 == TextCommand.TextToolsCommandType.VectorTextTool)
		{
			VectorTextParam vectorTextParam2 = new VectorTextParam();
			vectorTextParam2.Text = text;
			vectorTextParam2.FontHeight = num;
			vectorTextParam2.SkewAngle = skewAngle;
			vectorTextParam2.TextWidth = textWidth;
			return vectorTextParam2;
		}
		TextToolInputData textToolInputData2 = new TextToolInputData();
		textToolInputData2.Text = text;
		textToolInputData2.Font = font;
		textToolInputData2.FontStyle = fontStyle;
		textToolInputData2.FontSize = num;
		textToolInputData2.SkewAngle = skewAngle;
		textToolInputData2.TextWidth = textWidth;
		return textToolInputData2;
	}

	private void cbVectorTextTool_Unchecked(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is System.Windows.Controls.CheckBox { IsChecked: var isChecked })
		{
			if (isChecked ?? false)
			{
				CommandType = TextCommand.TextToolsCommandType.VectorTextTool;
			}
			else
			{
				CommandType = TextCommand.TextToolsCommandType.TextTool;
			}
			method_1(bool_2: false);
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_3(object sender, System.Windows.Input.KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Return:
			btnOK_Click(this, new EventArgs());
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
