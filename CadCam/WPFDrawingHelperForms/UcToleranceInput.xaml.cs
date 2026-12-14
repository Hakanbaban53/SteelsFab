using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcToleranceInput : UserControlBase, IComponentConnector
{
	public enum Mode
	{
		DetectFixError,
		ReduceNode,
		ApplyCancelContourNode,
		ApplyCancelOnly
	}

	public class DetectErrorInputEventArg : EventArgs
	{
		public double Tolerance = 0.5;

		public DetectErrorInputEventArg(double double_0)
		{
			Tolerance = double_0;
		}
	}

	private readonly Configuration configuration_0;

	private EventHandler<DetectErrorInputEventArg> eventHandler_0;

	private EventHandler<DetectErrorInputEventArg> eventHandler_1;

	private EventHandler eventHandler_2;

	private bool bool_0;

	[CompilerGenerated]
	private Mode mode_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	public Mode InputType
	{
		[CompilerGenerated]
		get
		{
			return mode_0;
		}
		[CompilerGenerated]
		set
		{
			mode_0 = value;
		}
	}

	public int ContourCount
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public int NodesCount
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public double Tolerance
	{
		get
		{
			return double.Parse(txtTolerance.Text);
		}
		set
		{
			txtTolerance.Text = value.ToString();
		}
	}

	public event EventHandler<DetectErrorInputEventArg> Operation1Selected
	{
		add
		{
			EventHandler<DetectErrorInputEventArg> eventHandler = eventHandler_0;
			EventHandler<DetectErrorInputEventArg> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DetectErrorInputEventArg> value2 = (EventHandler<DetectErrorInputEventArg>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<DetectErrorInputEventArg> eventHandler = eventHandler_0;
			EventHandler<DetectErrorInputEventArg> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DetectErrorInputEventArg> value2 = (EventHandler<DetectErrorInputEventArg>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<DetectErrorInputEventArg> Operation2Selected
	{
		add
		{
			EventHandler<DetectErrorInputEventArg> eventHandler = eventHandler_1;
			EventHandler<DetectErrorInputEventArg> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DetectErrorInputEventArg> value2 = (EventHandler<DetectErrorInputEventArg>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<DetectErrorInputEventArg> eventHandler = eventHandler_1;
			EventHandler<DetectErrorInputEventArg> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DetectErrorInputEventArg> value2 = (EventHandler<DetectErrorInputEventArg>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler CancelRaised
	{
		add
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public UcToleranceInput()
	{
		InitializeComponent();
		configuration_0 = Configuration.GetConfiguration();
	}

	public void InvokeCalcelRaised(EventArgs eventArgs_0)
	{
		eventHandler_2?.Invoke(this, eventArgs_0);
	}

	private void method_0(DetectErrorInputEventArg detectErrorInputEventArg_0)
	{
		eventHandler_0?.Invoke(this, detectErrorInputEventArg_0);
	}

	private void method_1(DetectErrorInputEventArg detectErrorInputEventArg_0)
	{
		eventHandler_1?.Invoke(this, detectErrorInputEventArg_0);
	}

	private void btnOperation1_Click(object sender, RoutedEventArgs e)
	{
		if (double.TryParse(txtTolerance.Text, out var result))
		{
			configuration_0.ToleranceValue = result;
			Configuration.Save(configuration_0);
			Configuration.ReadAndUpdateLastJobConfig();
			method_0(new DetectErrorInputEventArg(result));
		}
	}

	private void btnOperation2_Click(object sender, RoutedEventArgs e)
	{
		if (double.TryParse(txtTolerance.Text, out var result))
		{
			configuration_0.ToleranceValue = result;
			Configuration.Save(configuration_0);
			Configuration.ReadAndUpdateLastJobConfig();
			method_1(new DetectErrorInputEventArg(result));
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		InvokeCalcelRaised(e);
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		txtTolerance.Text = configuration_0.ToleranceValue.ToString();
		txtTolerance.Focus();
		method_2();
	}

	private void method_2()
	{
		btnCancel.Content = Resources["Cancel"];
		btnOperation2.Visibility = Visibility.Collapsed;
		switch (InputType)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case Mode.DetectFixError:
			btnOperation1.Content = Resources["DetectError"];
			lblInputMessage.Content = Resources["Tolerance"];
			btnOperation2.Content = Resources["FixError"];
			btnOperation2.Visibility = Visibility.Visible;
			panelReduceNodeData.Visibility = Visibility.Collapsed;
			break;
		case Mode.ReduceNode:
			btnOperation1.Content = Resources["ReduceNodes"];
			lblInputMessage.Content = Resources["Tolerance"];
			panelReduceNodeData.Visibility = Visibility.Visible;
			lblContour.Content = string.Concat(Resources["Contour"], " = ");
			lblNodes.Content = string.Concat(Resources["Nodes"], " = ");
			break;
		case Mode.ApplyCancelContourNode:
			btnOperation1.Content = SteelsCAM.Localization.LocalizedText.Get("Common.Apply");
			lblInputMessage.Content = Resources["Tolerance"];
			panelReduceNodeData.Visibility = Visibility.Visible;
			lblContour.Content = string.Concat(Resources["Contour"], " = ");
			lblNodes.Content = string.Concat(Resources["Nodes"], " = ");
			break;
		case Mode.ApplyCancelOnly:
			btnOperation1.Content = SteelsCAM.Localization.LocalizedText.Get("Common.Apply");
			lblInputMessage.Content = Resources["Tolerance"];
			panelReduceNodeData.Visibility = Visibility.Collapsed;
			break;
		}
	}

	public void AssignContourNodesValues(int int_2, int int_3)
	{
		ContourCount = int_2;
		NodesCount = int_3;
		Dispatcher.EnsureUIThread(() =>
		{
			lblContourValue.Content = ContourCount.ToString();
			lblNodesValue.Content = NodesCount.ToString();
		});
	}

	public void UpdateResource()
	{
		SetLanguangeDictionary();
		method_2();
		AssignContourNodesValues(ContourCount, NodesCount);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_4()
	{
		lblContourValue.Content = ContourCount.ToString();
		lblNodesValue.Content = NodesCount.ToString();
	}
}
