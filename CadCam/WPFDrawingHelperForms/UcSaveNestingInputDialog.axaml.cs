using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcSaveNestingInputDialog : PropertyDialogPanel
{
	[CompilerGenerated]
	private SheetFileName sheetFileName_0;

	private SheetFileName _SheetFileName
	{
		[CompilerGenerated]
		get
		{
			return sheetFileName_0;
		}
		[CompilerGenerated]
		set
		{
			sheetFileName_0 = value;
		}
	}

	public UcSaveNestingInputDialog()
	{
		InitializeComponent();
		LoadText();
	}

	public UcSaveNestingInputDialog(SheetFileName sheetFileName_1) : this()
	{
		_SheetFileName = sheetFileName_1;
	}

	private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = _SheetFileName;
		txtSheetName.Focus();
	}

	public override void SetPropertyNameAndDescription(string controlName)
	{
		string propertyName = string.Empty;
		string propertyDescription = string.Empty;
		if (tbSheetName.Name == controlName)
		{
			propertyName = tbSheetName.Text;
			propertyDescription = Resources["SheetNameDesc"].ToString();
		}
		SetDescription(propertyName, propertyDescription);
	}
}
