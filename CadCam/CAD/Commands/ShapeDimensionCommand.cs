using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class ShapeDimensionCommand : BaseCommand
    {
        public interface IDrawObjDimension
        {
            void GetValues(ref IShapeParameter shapeParameter);
        }

        public static class ShapeDimensionAdapter
        {
            public static IDrawObjDimension GetDrawObjDimension(IShapeParameter shapeParameter)
            {
                if (shapeParameter is LineParameter)
                {
                    return new LineToolDimension(shapeParameter as LineParameter);
                }
                if (shapeParameter is RectangleParameter)
                {
                    return new RectangleToolDimension(shapeParameter as RectangleParameter);
                }
                if (shapeParameter is CircleParameter)
                {
                    return new CircleToolDimension(shapeParameter as CircleParameter);
                }
                if (shapeParameter is PolygonParameter)
                {
                    return new PolygonToolDimension(shapeParameter as PolygonParameter);
                }
                if (shapeParameter is ArcParameter)
                {
                    return new ArcToolDimension(shapeParameter as ArcParameter);
                }
                if (shapeParameter is EllipseParameter)
                {
                    return new EllipseToolDimension(shapeParameter as EllipseParameter);
                }
                return null;
            }
        }

        public class LineToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [LocalizedDisplayName("Length")]
            public double Length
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

            [LocalizedDisplayName("Angle")]
            public double Angle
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

            public LineToolDimension(LineParameter lineParameter_0)
            {
                SetValues(lineParameter_0);
            }

            public void SetValues(LineParameter lineParameter_0)
            {
                Angle = LineHelper.LineAngle(lineParameter_0.StartPoint, lineParameter_0.EndPoint);
                Length = PointHelper.Distance(lineParameter_0.StartPoint, lineParameter_0.EndPoint);
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is LineParameter lineParameter)
                {
                    double num = ConversionHelper.DegressToRadians(Angle);
                    lineParameter.EndPoint = HitUtil.LineEndpoint(lineParameter.StartPoint, num, Length, bool_0: false);
                }
            }
        }

        public class RectangleToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [LocalizedDisplayName("Width")]
            public double Width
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

            [LocalizedDisplayName("Height")]
            public double Height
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

            public RectangleToolDimension(RectangleParameter rectangleParameter_0)
            {
                SetValues(rectangleParameter_0);
            }

            public void SetValues(RectangleParameter rectangleParameter_0)
            {
                Height = rectangleParameter_0.Height;
                Width = rectangleParameter_0.Width;
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is RectangleParameter { StartPoint: var startPoint } rectangleParameter)
                {
                    UnitPoint point = new(startPoint.XWhole + Width, startPoint.YWhole + Height);
                    rectangleParameter.SetPoint(1, point);
                }
            }
        }

        public class CircleToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            public double Diameter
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

            public CircleToolDimension(CircleParameter circleParameter_0)
            {
                SetValues(circleParameter_0);
            }

            public void SetValues(CircleParameter circleParameter_0)
            {
                Diameter = circleParameter_0.Radius * 2.0;
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is CircleParameter circleParameter)
                {
                    circleParameter.Radius = Diameter / 2.0;
                }
            }
        }

        public class PolygonToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private int int_0;

            [LocalizedDisplayName("Radius")]
            [LocalizedDescription("Radius_of_Polygon")]
            public double Radius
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

            [LocalizedDescription("Sides_of_Polygon")]
            [LocalizedDisplayName("Sides")]
            public int Sides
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

            public PolygonToolDimension(PolygonParameter polygonParameter_0)
            {
                SetValues(polygonParameter_0);
            }

            public void SetValues(PolygonParameter polygonParameter_0)
            {
                Radius = polygonParameter_0.Radius;
                Sides = polygonParameter_0.Sides;
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is PolygonParameter polygonParameter)
                {
                    polygonParameter.Radius = Radius;
                    polygonParameter.Sides = Sides;
                }
            }
        }

        public class ArcToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private double double_2;

            [LocalizedDescription("Radius_of_Arc")]
            [LocalizedDisplayName("Radius")]
            public double Radius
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

            [LocalizedDisplayName("StartAngle")]
            public double StartAngle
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

            [LocalizedDisplayName("EndAngle")]
            public double EndAngle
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

            public ArcToolDimension(ArcParameter arcParameter_0)
            {
                SetValues(arcParameter_0);
            }

            public void SetValues(ArcParameter arcParameter_0)
            {
                Radius = arcParameter_0.Radius;
                StartAngle = arcParameter_0.StartAngle;
                EndAngle = arcParameter_0.EndAngle;
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is ArcParameter arcParameter)
                {
                    arcParameter.Radius = Radius;
                    arcParameter.StartAngle = StartAngle;
                    arcParameter.EndAngle = EndAngle;
                }
            }
        }

        public class EllipseToolDimension : IDrawObjDimension
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [LocalizedDisplayName("Width")]
            public double Width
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

            [LocalizedDisplayName("Height")]
            public double Height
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

            public EllipseToolDimension(EllipseParameter ellipseParameter_0)
            {
                SetValues(ellipseParameter_0);
            }

            public void SetValues(EllipseParameter ellipseParameter_0)
            {
                Height = ellipseParameter_0.YRadius;
                Width = ellipseParameter_0.XRadius;
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is EllipseParameter ellipseParameter)
                {
                    ellipseParameter.XRadius = Width;
                    ellipseParameter.YRadius = Height;
                }
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ShapeDimensionStartSelect;
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseUp && CanExecute() && hitList != null && hitList.Count == 1)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.DataModel.AddObjectToSelectedList(hitList.First());
                CurrentCanvas.DoInvalidate();
                smethod_0(CurrentCanvas.DataModel.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(hitList.First().Id)));
                CurrentOperationStatus = CommandEnums.CommandStatus.ShapeDimensionStartSelect;
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private static void smethod_0(IDrawObject idrawObject_0)
        {
            IShapeParameter shapeParameter = idrawObject_0.ShapeParam;
            IDrawObjDimension drawObjDimension = ShapeDimensionAdapter.GetDrawObjDimension(shapeParameter);
            if (drawObjDimension != null)
            {
                DialogHelper.GetDialogInput(drawObjDimension)?.GetValues(ref shapeParameter);
            }
        }
    }
}
