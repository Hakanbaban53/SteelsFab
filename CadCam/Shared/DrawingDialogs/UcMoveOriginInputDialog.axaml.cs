using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcMoveOriginInputDialog : PropertyDialogPanel
    {
        private bool bool_0;

        private readonly OriginDetails originDetails_0;

        public UcMoveOriginInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcMoveOriginInputDialog(OriginDetails originDetails1) : this()
        {
            originDetails_0 = originDetails1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = originDetails_0;
            method_0();
            FocusControl(txtXShift);
            bool_0 = true;
        }

        private void txtXShift_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (bool_0)
            {
                method_1();
            }
        }

        private void txtYShift_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (bool_0)
            {
                method_1();
            }
        }

        private void btnPickOiriginPoint_Click(object sender, RoutedEventArgs e)
        {
            originDetails_0.PickOriginPoint = true;
            if (!AcceptDialog())
            {
                originDetails_0.PickOriginPoint = false;
            }
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbXShift.Name == controlName)
            {
                propertyName = tbXShift.Text;
                propertyDescription = Resources["XShiftDescription"].ToString();
            }
            else if (tbYShift.Name == controlName)
            {
                propertyName = tbYShift.Text;
                propertyDescription = Resources["YShiftDescription"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void method_0()
        {
            if (txtXShift != null && txtYShift != null && originDetails_0 != null)
            {
                txtXShift.Text = (originDetails_0.NewOriginPoint.X - originDetails_0.CurrentOriginPoint.X).ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtYShift.Text = (originDetails_0.NewOriginPoint.Y - originDetails_0.CurrentOriginPoint.Y).ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

        private void method_1()
        {
            if (txtXShift != null && txtYShift != null)
            {
                double num = txtXShift.Text.Trim().ConvertToDoubleSafe();
                double num2 = txtYShift.Text.Trim().ConvertToDoubleSafe();
                originDetails_0.NewOriginPoint = new UnitPoint(originDetails_0.CurrentOriginPoint.X + num, originDetails_0.CurrentOriginPoint.Y + num2);
            }
        }
    }
}
