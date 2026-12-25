using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class Arc3InputParam(Arc3Parameter arcParam) : BaseInputParam<Arc3Parameter>(arcParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => ShapeParameter.StartAngle;
            set
            {
                ShapeParameter.StartAngle = value;
                ShapeParameter.P2 = ShapeParameter.ArcCenter;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndAngle")]
        [LocCategory("")]
        public double EndAngle
        {
            get => ShapeParameter.EndAngle;
            set
            {
                ShapeParameter.EndAngle = value;
                ShapeParameter.P2 = ShapeParameter.ArcCenter;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xc
        {
            get => ShapeParameter.CenterPoint.X;
            set
            {
                UnitPoint centerPoint = ShapeParameter.CenterPoint;
                ShapeParameter.CenterPoint = new UnitPoint(value, ShapeParameter.CenterPoint.YWhole);
                NotifyAll();
                UnitPoint offset = ShapeParameter.CenterPoint - centerPoint;
                ShapeParameter.AddOffset(offset);
            }
        }

        [LocalizedDisplayName("CenterPoint", "-Y")]
        [LocCategory("")]
        public double Yc
        {
            get => ShapeParameter.CenterPoint.Y;
            set
            {
                UnitPoint centerPoint = ShapeParameter.CenterPoint;
                ShapeParameter.CenterPoint = new UnitPoint(ShapeParameter.CenterPoint.XWhole, value);
                NotifyAll();
                UnitPoint offset = ShapeParameter.CenterPoint - centerPoint;
                ShapeParameter.AddOffset(offset);
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get => ShapeParameter.Radius;
            set
            {
                ShapeParameter.Radius = value;
                double double_ = LineHelper.LineAngleR(ShapeParameter.CenterPoint, ShapeParameter.P1, 0.0);
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(ShapeParameter.CenterPoint, double_, value, bool0: false);
                double double_2 = LineHelper.LineAngleR(ShapeParameter.CenterPoint, ShapeParameter.P2, 0.0);
                UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(ShapeParameter.CenterPoint, double_2, value, bool0: false);
                double double_3 = LineHelper.LineAngleR(ShapeParameter.CenterPoint, ShapeParameter.P3, 0.0);
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(ShapeParameter.CenterPoint, double_3, value, bool0: false);
                ShapeParameter.Points = [unitPoint, unitPoint2, unitPoint3];
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-X")]
        public double Xs => ShapeParameter.P1.X;

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys => ShapeParameter.P1.Y;

        [LocalizedDisplayName("EndPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xe => ShapeParameter.P3.X;

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye => ShapeParameter.P3.Y;
    }
}
