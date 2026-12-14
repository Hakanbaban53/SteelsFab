using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPartPreview : UserControlBase, IComponentConnector
{
	public delegate void PartDeletionHandler(IPartInfo ipartInfo_0);

	public static readonly DependencyProperty ImageWidthProperty = DependencyProperty.Register("ImageWidth", typeof(double), typeof(UcPartPreview), new UIPropertyMetadata(100.0));

	public static readonly DependencyProperty ImageHeightProperty = DependencyProperty.Register("ImageHeight", typeof(double), typeof(UcPartPreview), new UIPropertyMetadata(100.0));

	public static readonly DependencyProperty ShowPartTitleProperty = DependencyProperty.Register("ShowPartTitle", typeof(bool), typeof(UcPartPreview), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowPartSizeProperty = DependencyProperty.Register("ShowPartSize", typeof(bool), typeof(UcPartPreview), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowPartQuantityProperty = DependencyProperty.Register("ShowPartQuantity", typeof(bool), typeof(UcPartPreview), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowEditButtonProperty = DependencyProperty.Register("ShowEditButton", typeof(bool), typeof(UcPartPreview), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowDeleteButtonProperty = DependencyProperty.Register("ShowDeleteButton", typeof(bool), typeof(UcPartPreview), new UIPropertyMetadata(true));

	private PartDeletionHandler partDeletionHandler_0;

	private bool bool_0;

	[CompilerGenerated]
	private IPartInfo ipartInfo_0;

	private IPartInfo _PartInfo
	{
		[CompilerGenerated]
		get
		{
			return ipartInfo_0;
		}
		[CompilerGenerated]
		set
		{
			ipartInfo_0 = value;
		}
	}

	public IPartInfo PartInfo => _PartInfo;

	public double ImageWidth
	{
		get
		{
			return (double)GetValue(ImageWidthProperty);
		}
		set
		{
			SetValue(ImageWidthProperty, value);
		}
	}

	public double ImageHeight
	{
		get
		{
			return (double)GetValue(ImageHeightProperty);
		}
		set
		{
			SetValue(ImageHeightProperty, value);
		}
	}

	public bool ShowPartTitle
	{
		get
		{
			return (bool)GetValue(ShowPartTitleProperty);
		}
		set
		{
			SetValue(ShowPartTitleProperty, value);
		}
	}

	public bool ShowPartSize
	{
		get
		{
			return (bool)GetValue(ShowPartSizeProperty);
		}
		set
		{
			SetValue(ShowPartSizeProperty, value);
		}
	}

	public bool ShowPartQuantity
	{
		get
		{
			return (bool)GetValue(ShowPartQuantityProperty);
		}
		set
		{
			SetValue(ShowPartQuantityProperty, value);
		}
	}

	public bool ShowEditButton
	{
		get
		{
			return (bool)GetValue(ShowEditButtonProperty);
		}
		set
		{
			SetValue(ShowEditButtonProperty, value);
		}
	}

	public bool ShowDeleteButton
	{
		get
		{
			return (bool)GetValue(ShowDeleteButtonProperty);
		}
		set
		{
			SetValue(ShowDeleteButtonProperty, value);
		}
	}

	public event PartDeletionHandler DeletePart
	{
		add
		{
			PartDeletionHandler partDeletionHandler = partDeletionHandler_0;
			PartDeletionHandler partDeletionHandler2;
			do
			{
				partDeletionHandler2 = partDeletionHandler;
				PartDeletionHandler value2 = (PartDeletionHandler)Delegate.Combine(partDeletionHandler2, value);
				partDeletionHandler = Interlocked.CompareExchange(ref partDeletionHandler_0, value2, partDeletionHandler2);
			}
			while ((object)partDeletionHandler != partDeletionHandler2);
		}
		remove
		{
			PartDeletionHandler partDeletionHandler = partDeletionHandler_0;
			PartDeletionHandler partDeletionHandler2;
			do
			{
				partDeletionHandler2 = partDeletionHandler;
				PartDeletionHandler value2 = (PartDeletionHandler)Delegate.Remove(partDeletionHandler2, value);
				partDeletionHandler = Interlocked.CompareExchange(ref partDeletionHandler_0, value2, partDeletionHandler2);
			}
			while ((object)partDeletionHandler != partDeletionHandler2);
		}
	}

	public UcPartPreview(IPartInfo ipartInfo_1)
	{
		InitializeComponent();
		method_0(ipartInfo_1);
	}

	public UcPartPreview(IPartInfo ipartInfo_1, double double_0, double double_1, bool bool_1, bool bool_2, bool bool_3)
	{
		InitializeComponent();
		ImageWidth = double_1;
		ImageHeight = double_0;
		ShowPartTitle = bool_1;
		ShowPartSize = bool_2;
		ShowPartQuantity = bool_3;
		method_0(ipartInfo_1);
	}

	public void UpdatePartPreview()
	{
		if (_PartInfo != null && _PartInfo.Part != null)
		{
			imgPreview.SetPreview(new List<IDrawObject> { _PartInfo.Part });
		}
	}

	private void method_0(IPartInfo ipartInfo_1)
	{
		imgPreview.Width = ImageWidth;
		imgPreview.Height = ImageHeight;
		_PartInfo = ipartInfo_1;
		DataContext = ipartInfo_1;
		if (!ShowPartTitle)
		{
			tbPartTitle.Visibility = Visibility.Collapsed;
		}
		if (!ShowPartSize)
		{
			tbPartSize.Visibility = Visibility.Collapsed;
		}
		if (!ShowPartQuantity)
		{
			partQuantity.Visibility = Visibility.Collapsed;
		}
		if (!ShowPartTitle && !ShowPartSize && !ShowPartQuantity)
		{
			gridPartDetails.Visibility = Visibility.Collapsed;
		}
		if (_PartInfo == null)
		{
			return;
		}
		if (_PartInfo is SinglePartInfo)
		{
			btnDelete.Visibility = Visibility.Collapsed;
			btnEdit.Visibility = Visibility.Visible;
			if (!ShowEditButton)
			{
				btnEdit.Visibility = Visibility.Collapsed;
			}
		}
		else
		{
			btnEdit.Visibility = Visibility.Collapsed;
			btnDelete.Visibility = Visibility.Visible;
			if (!ShowDeleteButton)
			{
				btnDelete.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void btnEdit_Click(object sender, RoutedEventArgs e)
	{
		if (_PartInfo != null && _PartInfo is SinglePartInfo)
		{
			var frmEditPartQuantityDialog = new FrmEditPartQuantityDialog(_PartInfo);
			DialogHelper.ShowAvaloniaDialog(Window.GetWindow(this), frmEditPartQuantityDialog);
			if (!frmEditPartQuantityDialog.IsCancel)
			{
				_PartInfo.TotalParts = frmEditPartQuantityDialog.PartInfo.TotalParts;
				_PartInfo.Exclude = frmEditPartQuantityDialog.PartInfo.Exclude;
			}
		}
	}

	private void btnDelete_Click(object sender, RoutedEventArgs e)
	{
		if (partDeletionHandler_0 != null)
		{
			partDeletionHandler_0(DataContext as IPartInfo);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
