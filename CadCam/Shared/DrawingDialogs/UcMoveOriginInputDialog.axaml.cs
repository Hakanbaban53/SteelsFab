using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcMoveOriginInputDialog : PropertyDialogPanel
    {
        private bool flag;

        private readonly OriginDetails? originDetails;

        public UcMoveOriginInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcMoveOriginInputDialog(OriginDetails otherOriginDetails) : this()
        {
            originDetails = otherOriginDetails;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = originDetails;
            ShowShift();
            FocusControl(txtXShift);
            flag = true;
        }

        private void OnXShiftTextChanged(object sender, TextChangedEventArgs e)
        {
            if (flag)
            {
                ApplyShift();
            }
        }

        private void OnYShiftTextChanged(object sender, TextChangedEventArgs e)
        {
            if (flag)
            {
                ApplyShift();
            }
        }

        private void OnPickOiriginPointClick(object sender, RoutedEventArgs e)
        {
            if (originDetails == null)
            {
                return;
            }
            originDetails.PickOriginPoint = true;
            if (!AcceptDialog())
            {
                originDetails.PickOriginPoint = false;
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

        private void ShowShift()
        {
            if (txtXShift != null && txtYShift != null && originDetails != null)
            {
                txtXShift.Text = (originDetails.NewOriginPoint.X - originDetails.CurrentOriginPoint.X).ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtYShift.Text = (originDetails.NewOriginPoint.Y - originDetails.CurrentOriginPoint.Y).ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

        private void ApplyShift()
        {
            if (originDetails != null && txtXShift?.Text is { } xShift && txtYShift?.Text is { } yShift)
            {
                double num = xShift.Trim().ConvertToDoubleSafe();
                double shiftY = yShift.Trim().ConvertToDoubleSafe();
                originDetails.NewOriginPoint = new UnitPoint(originDetails.CurrentOriginPoint.X + num, originDetails.CurrentOriginPoint.Y + shiftY);
            }
        }
    }
}
