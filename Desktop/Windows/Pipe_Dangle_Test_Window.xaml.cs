using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.Desktop;

public partial class Pipe_Dangle_Test_Window : Window, IComponentConnector
{
	public class ResultVM
	{
		[CompilerGenerated]
		private sealed class Class147
		{
			public ResultVM resultVM_0;

			public void method_0(LineData lineData_0)
			{
				resultVM_0.LineDataList.Add(lineData_0);
			}
		}

		[CompilerGenerated]
		private ObservableCollection<LineData> observableCollection_0;

		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private double double_2;

		[CompilerGenerated]
		private double double_3;

		[CompilerGenerated]
		private double double_4;

		[CompilerGenerated]
		private double double_5;

		[CompilerGenerated]
		private double double_6;

		[CompilerGenerated]
		private double double_7;

		[CompilerGenerated]
		private double double_8;

		[CompilerGenerated]
		private double double_9;

		[CompilerGenerated]
		private static Func<LineData, bool> func_0;

		[CompilerGenerated]
		private static Func<LineData, double> func_1;

		[CompilerGenerated]
		private static Func<LineData, double> func_2;

		[CompilerGenerated]
		private static Func<LineData, double> func_3;

		[CompilerGenerated]
		private static Func<LineData, double> func_4;

		[CompilerGenerated]
		private static Func<LineData, double> func_5;

		[CompilerGenerated]
		private static Func<LineData, double> func_6;

		public ObservableCollection<LineData> LineDataList
		{
			[CompilerGenerated]
			get
			{
				return observableCollection_0;
			}
			[CompilerGenerated]
			set
			{
				observableCollection_0 = value;
			}
		}

		public double MinDAngle
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		public double MaxDAngle
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		public double MinDAngleDiff
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		public double MaxDAngleDiff
		{
			[CompilerGenerated]
			get
			{
				return double_3;
			}
			[CompilerGenerated]
			set
			{
				double_3 = value;
			}
		}

		public double MinLineAngle
		{
			[CompilerGenerated]
			get
			{
				return double_4;
			}
			[CompilerGenerated]
			set
			{
				double_4 = value;
			}
		}

		public double MaxLineAngle
		{
			[CompilerGenerated]
			get
			{
				return double_5;
			}
			[CompilerGenerated]
			set
			{
				double_5 = value;
			}
		}

		public double MinLineAngleDiff
		{
			[CompilerGenerated]
			get
			{
				return double_6;
			}
			[CompilerGenerated]
			set
			{
				double_6 = value;
			}
		}

		public double MaxLineAngleDiff
		{
			[CompilerGenerated]
			get
			{
				return double_7;
			}
			[CompilerGenerated]
			set
			{
				double_7 = value;
			}
		}

		public double AvgDAngle => (MinDAngle + MaxDAngle) / 2.0;

		public double AvgLineAngle => (MinLineAngle + MaxLineAngle) / 2.0;

		public double MinLineLength
		{
			[CompilerGenerated]
			get
			{
				return double_8;
			}
			[CompilerGenerated]
			set
			{
				double_8 = value;
			}
		}

		public double MaxLineLength
		{
			[CompilerGenerated]
			get
			{
				return double_9;
			}
			[CompilerGenerated]
			set
			{
				double_9 = value;
			}
		}

		public ResultVM()
		{
			LineDataList = new ObservableCollection<LineData>();
		}

		public static ResultVM Load(List<IDrawObject> list_0)
		{
			ResultVM resultVM_0 = new ResultVM();
			List<LineData> list = LineData.LoadData(list_0);
			list.ForEach((LineData lineData_0) =>
			{
				resultVM_0.LineDataList.Add(lineData_0);
			});
			List<LineData> list2 = list.Where((LineData lineData_0) => !double.IsNaN(lineData_0.DAngle)).ToList();
			if (list2.IsNullOrEmpty())
			{
				resultVM_0.MinDAngle = double.NaN;
				resultVM_0.MaxDAngle = double.NaN;
			}
			else
			{
				resultVM_0.MinDAngle = list2.Min((LineData lineData_0) => lineData_0.DAngle);
				resultVM_0.MaxDAngle = list2.Max((LineData lineData_0) => lineData_0.DAngle);
			}
			resultVM_0.MinLineAngle = list.Min((LineData lineData_0) => lineData_0.Angle);
			resultVM_0.MaxLineAngle = list.Max((LineData lineData_0) => lineData_0.Angle);
			resultVM_0.MinLineLength = list.Min((LineData lineData_0) => lineData_0.Length);
			resultVM_0.MaxLineLength = list.Max((LineData lineData_0) => lineData_0.Length);
			LineData lineData = null;
			double num = double.NaN;
			double num2 = double.NaN;
			double num3 = double.NaN;
			double num4 = double.NaN;
			foreach (LineData item in list)
			{
				if (lineData != null && !double.IsNaN(lineData.DAngle) && !double.IsNaN(item.DAngle))
				{
					double num5 = Math.Abs(item.DAngle - lineData.DAngle);
					if (double.IsNaN(num) || num5 < num)
					{
						num = num5;
					}
					if (double.IsNaN(num2) || num5 > num2)
					{
						num2 = num5;
					}
					num5 = Math.Abs(item.Angle - lineData.Angle);
					if (double.IsNaN(num3) || num5 < num3)
					{
						num3 = num5;
					}
					if (double.IsNaN(num4) || num5 > num4)
					{
						num4 = num5;
					}
					lineData = item;
				}
				else
				{
					lineData = item;
				}
			}
			resultVM_0.MinDAngleDiff = num;
			resultVM_0.MaxDAngleDiff = num2;
			resultVM_0.MinLineAngleDiff = num3;
			resultVM_0.MaxLineAngleDiff = num4;
			return resultVM_0;
		}

		[CompilerGenerated]
		private static bool smethod_0(LineData lineData_0)
		{
			return !double.IsNaN(lineData_0.DAngle);
		}

		[CompilerGenerated]
		private static double smethod_1(LineData lineData_0)
		{
			return lineData_0.DAngle;
		}

		[CompilerGenerated]
		private static double smethod_2(LineData lineData_0)
		{
			return lineData_0.DAngle;
		}

		[CompilerGenerated]
		private static double smethod_3(LineData lineData_0)
		{
			return lineData_0.Angle;
		}

		[CompilerGenerated]
		private static double smethod_4(LineData lineData_0)
		{
			return lineData_0.Angle;
		}

		[CompilerGenerated]
		private static double smethod_5(LineData lineData_0)
		{
			return lineData_0.Length;
		}

		[CompilerGenerated]
		private static double smethod_6(LineData lineData_0)
		{
			return lineData_0.Length;
		}
	}

	public class LineData
	{
		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private double double_2;

		[CompilerGenerated]
		private double double_3;

		[CompilerGenerated]
		private double double_4;

		[CompilerGenerated]
		private double double_5;

		[CompilerGenerated]
		private double double_6;

		[CompilerGenerated]
		private double double_7;

		[CompilerGenerated]
		private double double_8;

		public double X1
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		public double Y1
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		public double X2
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		public double Y2
		{
			[CompilerGenerated]
			get
			{
				return double_3;
			}
			[CompilerGenerated]
			set
			{
				double_3 = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return double_4;
			}
			[CompilerGenerated]
			set
			{
				double_4 = value;
			}
		}

		public double Angle
		{
			[CompilerGenerated]
			get
			{
				return double_5;
			}
			[CompilerGenerated]
			set
			{
				double_5 = value;
			}
		}

		public double DAngle
		{
			[CompilerGenerated]
			get
			{
				return double_6;
			}
			[CompilerGenerated]
			set
			{
				double_6 = value;
			}
		}

		public double LineAngleDifference
		{
			[CompilerGenerated]
			get
			{
				return double_7;
			}
			[CompilerGenerated]
			set
			{
				double_7 = value;
			}
		}

		public double DAngleDifference
		{
			[CompilerGenerated]
			get
			{
				return double_8;
			}
			[CompilerGenerated]
			set
			{
				double_8 = value;
			}
		}

		public static List<LineData> LoadData(List<IDrawObject> list_0)
		{
			List<LineData> list = new List<LineData>();
			LineData lineData = null;
			foreach (IDrawObject item in list_0)
			{
				if (item.ObjectType == CommonEnums.eShape.Line)
				{
					LineData lineData2 = smethod_0(item as LineTool);
					if (lineData != null)
					{
						lineData2.LineAngleDifference = lineData2.Angle - lineData.Angle;
						lineData2.DAngleDifference = lineData2.DAngle - lineData.DAngle;
					}
					list.Add(lineData2);
					lineData = lineData2;
				}
			}
			return list;
		}

		private static LineData smethod_0(LineTool lineTool_0)
		{
			double xWhole = lineTool_0.LineParam.StartPoint.XWhole;
			double yWhole = lineTool_0.LineParam.StartPoint.YWhole;
			double xWhole2 = lineTool_0.LineParam.EndPoint.XWhole;
			double yWhole2 = lineTool_0.LineParam.EndPoint.YWhole;
			double length = lineTool_0.LineParam.Length;
			double angle = lineTool_0.LineParam.Angle;
			double dAngle = lineTool_0.LineParam.DAngle;
			LineData lineData = new LineData();
			lineData.X1 = xWhole;
			lineData.Y1 = yWhole;
			lineData.X2 = xWhole2;
			lineData.Y2 = yWhole2;
			lineData.Length = length;
			lineData.Angle = angle;
			lineData.DAngle = dAngle;
			return lineData;
		}
	}

	public WPFCommonCanvas CommonCanvas;

	private List<IDrawObject> list_0;

	private List<IDrawObject> list_1;

	private bool bool_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_4;

	[CompilerGenerated]
	private static Action<IDrawObject> action_5;

	public Pipe_Dangle_Test_Window(WPFCommonCanvas wpfcommonCanvas_0)
	{
		InitializeComponent();
		CommonCanvas = wpfcommonCanvas_0;
		method_0();
	}

	private void btnLoad2_Click(object sender, RoutedEventArgs e)
	{
		if (sender == btnLoad2)
		{
			method_1();
		}
		else
		{
			method_0();
		}
	}

	private void chkLockGrid2_Checked(object sender, RoutedEventArgs e)
	{
		if (sender == chkLockGrid2)
		{
			btnLoad2.IsEnabled = false;
		}
		else
		{
			btnLoad.IsEnabled = false;
		}
	}

	private void chkLockGrid2_Unchecked(object sender, RoutedEventArgs e)
	{
		if (sender == chkLockGrid2)
		{
			btnLoad2.IsEnabled = true;
		}
		else
		{
			btnLoad.IsEnabled = true;
		}
	}

	private void method_0()
	{
		ResultVM resultVM = ResultVM.Load(CommonCanvas.DataModel.ActiveDrawingObjects.ToList());
		txtMinDAngle.Text = resultVM.MinDAngle.ToString();
		txtMaxDAngle.Text = resultVM.MaxDAngle.ToString();
		txtMinDAngleDiff.Text = resultVM.MinDAngleDiff.ToString();
		txtMaxDAngleDiff.Text = resultVM.MaxDAngleDiff.ToString();
		txtMinLineAngle.Text = resultVM.MinLineAngle.ToString();
		txtMaxLineAngle.Text = resultVM.MaxLineAngle.ToString();
		txtMinLineAngleDiff.Text = resultVM.MinLineAngleDiff.ToString();
		txtMaxLineAngleDiff.Text = resultVM.MaxLineAngleDiff.ToString();
		txtMinLineLength.Text = resultVM.MinLineLength.ToString();
		txtMaxLineLength.Text = resultVM.MaxLineLength.ToString();
		dg.ItemsSource = resultVM.LineDataList;
	}

	private void method_1()
	{
		ResultVM resultVM = ResultVM.Load(CommonCanvas.DataModel.ActiveDrawingObjects.ToList());
		txtMinDAngle2.Text = resultVM.MinDAngle.ToString();
		txtMaxDAngle2.Text = resultVM.MaxDAngle.ToString();
		txtMinDAngleDiff2.Text = resultVM.MinDAngleDiff.ToString();
		txtMaxDAngleDiff2.Text = resultVM.MaxDAngleDiff.ToString();
		txtMinLineAngle2.Text = resultVM.MinLineAngle.ToString();
		txtMaxLineAngle2.Text = resultVM.MaxLineAngle.ToString();
		txtMinLineAngleDiff2.Text = resultVM.MinLineAngleDiff.ToString();
		txtMaxLineAngleDiff2.Text = resultVM.MaxLineAngleDiff.ToString();
		txtMinLineLength2.Text = resultVM.MinLineLength.ToString();
		txtMaxLineLength2.Text = resultVM.MaxLineLength.ToString();
		dg2.ItemsSource = resultVM.LineDataList;
	}

	private void btnDrawLine_Click(object sender, RoutedEventArgs e)
	{
		ObservableCollection<LineData> observableCollection = dg.ItemsSource as ObservableCollection<LineData>;
		int num = ((dg.SelectedIndex >= 0) ? dg.SelectedIndex : 0);
		int result = 1;
		int.TryParse(txtLineCount.Text, out result);
		int num2 = num + result;
		if (num2 > observableCollection.Count - 1)
		{
			num2 = observableCollection.Count - 1;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = num; i <= num2; i++)
		{
			LineData lineData = observableCollection[i];
			LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(lineData.X1, lineData.Y1), new UnitPoint(lineData.X2, lineData.Y2)));
			line.LineParam.DAngle = lineData.DAngle;
			list.Add(line);
		}
		if (!list_0.IsNullOrEmpty())
		{
			list_0.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
			});
		}
		if (!list.IsNullOrEmpty())
		{
			list_0 = list;
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.OpenShape);
			});
			CommonCanvas.DataModel.AddObjects(list);
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			CommonCanvas.DoInvalidate();
			dg.SelectedIndex = num2;
			dg.BringIntoView();
		}
	}

	private void btnDrawLine2_Click(object sender, RoutedEventArgs e)
	{
		ObservableCollection<LineData> observableCollection = dg2.ItemsSource as ObservableCollection<LineData>;
		int num = ((dg2.SelectedIndex >= 0) ? dg2.SelectedIndex : 0);
		int result = 1;
		int.TryParse(txtLineCount2.Text, out result);
		int num2 = num + result;
		if (num2 > observableCollection.Count - 1)
		{
			num2 = observableCollection.Count - 1;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = num; i <= num2; i++)
		{
			LineData lineData = observableCollection[i];
			LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(lineData.X1, lineData.Y1), new UnitPoint(lineData.X2, lineData.Y2)));
			line.LineParam.DAngle = lineData.DAngle;
			list.Add(line);
		}
		if (!list_1.IsNullOrEmpty())
		{
			list_1.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
			});
		}
		if (!list.IsNullOrEmpty())
		{
			list_1 = list;
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
			});
			CommonCanvas.DataModel.AddObjects(list);
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			CommonCanvas.DoInvalidate();
			dg2.SelectedIndex = num2;
			dg2.BringIntoView();
		}
	}

	[CompilerGenerated]
	private static void smethod_0(IDrawObject idrawObject_0)
	{
		idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
	}

	[CompilerGenerated]
	private static void smethod_1(IDrawObject idrawObject_0)
	{
		idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.OpenShape);
	}

	[CompilerGenerated]
	private static void smethod_2(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_3(IDrawObject idrawObject_0)
	{
		idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
	}

	[CompilerGenerated]
	private static void smethod_4(IDrawObject idrawObject_0)
	{
		idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
	}

	[CompilerGenerated]
	private static void smethod_5(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
