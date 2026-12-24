using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class ShapeDimensionCommand : BaseCommand
    {
        public interface IDrawObjDimension
        {
            void GetValues(ref IShapeParameter shapeParameter);
        }

        public static class ShapeDimensionAdapter
        {
            public static IDrawObjDimension? GetDrawObjDimension(IShapeParameter shapeParameter)
            {
                return shapeParameter is LineParameter lineParameter
                    ? new LineToolDimension(lineParameter)
                    : shapeParameter is RectangleParameter rectangleParameter
                    ? new RectangleToolDimension(rectangleParameter)
                    : shapeParameter is CircleParameter circleParameter
                    ? new CircleToolDimension(circleParameter)
                    : shapeParameter is PolygonParameter polygonParameter
                    ? new PolygonToolDimension(polygonParameter)
                    : shapeParameter is ArcParameter arcParameter
                    ? new ArcToolDimension(arcParameter)
                    : shapeParameter is EllipseParameter ellipseParameter ? new EllipseToolDimension(ellipseParameter) : (IDrawObjDimension?)null;
            }
        }

        public class LineToolDimension : IDrawObjDimension
        {
            [field: CompilerGenerated]
            [LocalizedDisplayName("Length")]
            public double Length
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("Angle")]
            public double Angle
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public LineToolDimension(LineParameter lineParameter0)
            {
                SetValues(lineParameter0);
            }

            public void SetValues(LineParameter lineParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(lineParameter0);
                Angle = LineHelper.LineAngle(lineParameter0.StartPoint, lineParameter0.EndPoint);
                Length = PointHelper.Distance(lineParameter0.StartPoint, lineParameter0.EndPoint);
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is LineParameter lineParameter)
                {
                    double num = ConversionHelper.DegressToRadians(Angle);
                    lineParameter.EndPoint = HitUtil.LineEndpoint(lineParameter.StartPoint, num, Length, bool0: false);
                }
            }
        }

        public class RectangleToolDimension : IDrawObjDimension
        {
            [field: CompilerGenerated]
            [LocalizedDisplayName("Width")]
            public double Width
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("Height")]
            public double Height
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public RectangleToolDimension(RectangleParameter rectangleParameter0)
            {
                SetValues(rectangleParameter0);
            }

            public void SetValues(RectangleParameter rectangleParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(rectangleParameter0);
                Height = rectangleParameter0.Height;
                Width = rectangleParameter0.Width;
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
            [field: CompilerGenerated]
            public double Diameter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public CircleToolDimension(CircleParameter circleParameter0)
            {
                SetValues(circleParameter0);
            }

            public void SetValues(CircleParameter circleParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(circleParameter0);
                Diameter = circleParameter0.Radius * 2.0;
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
            [field: CompilerGenerated]
            [LocalizedDisplayName("Radius")]
            [LocalizedDescription("Radius_of_Polygon")]
            public double Radius
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDescription("Sides_of_Polygon")]
            [LocalizedDisplayName("Sides")]
            public int Sides
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public PolygonToolDimension(PolygonParameter polygonParameter0)
            {
                SetValues(polygonParameter0);
            }

            public void SetValues(PolygonParameter polygonParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(polygonParameter0);
                Radius = polygonParameter0.Radius;
                Sides = polygonParameter0.Sides;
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
            [field: CompilerGenerated]
            [LocalizedDescription("Radius_of_Arc")]
            [LocalizedDisplayName("Radius")]
            public double Radius
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("StartAngle")]
            public double StartAngle
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("EndAngle")]
            public double EndAngle
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public ArcToolDimension(ArcParameter arcParameter0)
            {
                SetValues(arcParameter0);
            }

            public void SetValues(ArcParameter arcParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(arcParameter0);
                Radius = arcParameter0.Radius;
                StartAngle = arcParameter0.StartAngle;
                EndAngle = arcParameter0.EndAngle;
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
            [field: CompilerGenerated]
            [LocalizedDisplayName("Width")]
            public double Width
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("Height")]
            public double Height
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public EllipseToolDimension(EllipseParameter ellipseParameter0)
            {
                SetValues(ellipseParameter0);
            }

            public void SetValues(EllipseParameter ellipseParameter0)
            {
                System.ArgumentNullException.ThrowIfNull(ellipseParameter0);
                Height = ellipseParameter0.YRadius;
                Width = ellipseParameter0.XRadius;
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
                Smethod0(CurrentCanvas.DataModel.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(hitList.First().Id, System.StringComparison.Ordinal)) ?? throw new UnreachableException("The clicked shape is not in the drawing."));
                CurrentOperationStatus = CommandEnums.CommandStatus.ShapeDimensionStartSelect;
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private static void Smethod0(IDrawObject idrawObject_0)
        {
            IShapeParameter shapeParameter = idrawObject_0.ShapeParam;
            IDrawObjDimension? drawObjDimension = ShapeDimensionAdapter.GetDrawObjDimension(shapeParameter);
            if (drawObjDimension != null)
            {
                DialogHelper.GetDialogInput(drawObjDimension)?.GetValues(ref shapeParameter);
            }
        }
    }
}
