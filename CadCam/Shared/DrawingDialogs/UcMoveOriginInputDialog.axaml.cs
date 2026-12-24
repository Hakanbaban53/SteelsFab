using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class UcMoveOriginInputDialog : PropertyDialogPanel
    {
        private bool bool_0;

        private readonly OriginDetails? originDetails_0;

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
            Method0();
            FocusControl(txtXShift);
            bool_0 = true;
        }

        private void OnXShiftTextChanged(object sender, TextChangedEventArgs e)
        {
            if (bool_0)
            {
                Method_1();
            }
        }

        private void OnYShiftTextChanged(object sender, TextChangedEventArgs e)
        {
            if (bool_0)
            {
                Method_1();
            }
        }

        private void OnPickOiriginPointClick(object sender, RoutedEventArgs e)
        {
            if (originDetails_0 == null)
            {
                return;
            }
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
                propertyDescription = DialogHelper.FindLocalizedResource(this, "XShiftDescription");
            }
            else if (tbYShift.Name == controlName)
            {
                propertyName = tbYShift.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "YShiftDescription");
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void Method0()
        {
            if (txtXShift != null && txtYShift != null && originDetails_0 != null)
            {
                txtXShift.Text = (originDetails_0.NewOriginPoint.X - originDetails_0.CurrentOriginPoint.X).ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtYShift.Text = (originDetails_0.NewOriginPoint.Y - originDetails_0.CurrentOriginPoint.Y).ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

        private void Method_1()
        {
            if (originDetails_0 != null && txtXShift?.Text is { } xShift && txtYShift?.Text is { } yShift)
            {
                double num = xShift.Trim().ConvertToDoubleSafe();
                double num2 = yShift.Trim().ConvertToDoubleSafe();
                originDetails_0.NewOriginPoint = new UnitPoint(originDetails_0.CurrentOriginPoint.X + num, originDetails_0.CurrentOriginPoint.Y + num2);
            }
        }
    }
}
