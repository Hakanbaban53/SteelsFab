using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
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
            [LocalizedDisplayName("Length")]
            public double Length { get; set; }

            [LocalizedDisplayName("Angle")]
            public double Angle { get; set; }

            public LineToolDimension(LineParameter lineParameter)
            {
                SetValues(lineParameter);
            }

            public void SetValues(LineParameter lineParameter)
            {
                System.ArgumentNullException.ThrowIfNull(lineParameter);
                Angle = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
                Length = PointHelper.Distance(lineParameter.StartPoint, lineParameter.EndPoint);
            }

            public void GetValues(ref IShapeParameter shapeParameter)
            {
                if (shapeParameter is LineParameter lineParameter)
                {
                    double num = ConversionHelper.DegressToRadians(Angle);
                    lineParameter.EndPoint = HitUtil.LineEndpoint(lineParameter.StartPoint, num, Length, isRounded: false);
                }
            }
        }

        public class RectangleToolDimension : IDrawObjDimension
        {
            [LocalizedDisplayName("Width")]
            public double Width { get; set; }

            [LocalizedDisplayName("Height")]
            public double Height { get; set; }

            public RectangleToolDimension(RectangleParameter rectangleParameter)
            {
                SetValues(rectangleParameter);
            }

            public void SetValues(RectangleParameter rectangleParameter)
            {
                System.ArgumentNullException.ThrowIfNull(rectangleParameter);
                Height = rectangleParameter.Height;
                Width = rectangleParameter.Width;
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
            public double Diameter { get; set; }

            public CircleToolDimension(CircleParameter circleParameter)
            {
                SetValues(circleParameter);
            }

            public void SetValues(CircleParameter circleParameter)
            {
                System.ArgumentNullException.ThrowIfNull(circleParameter);
                Diameter = circleParameter.Radius * 2.0;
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
            [LocalizedDisplayName("Radius")]
            [LocalizedDescription("Radius_of_Polygon")]
            public double Radius { get; set; }

            [LocalizedDescription("Sides_of_Polygon")]
            [LocalizedDisplayName("Sides")]
            public int Sides { get; set; }

            public PolygonToolDimension(PolygonParameter polygonParameter)
            {
                SetValues(polygonParameter);
            }

            public void SetValues(PolygonParameter polygonParameter)
            {
                System.ArgumentNullException.ThrowIfNull(polygonParameter);
                Radius = polygonParameter.Radius;
                Sides = polygonParameter.Sides;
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
            [LocalizedDescription("Radius_of_Arc")]
            [LocalizedDisplayName("Radius")]
            public double Radius { get; set; }

            [LocalizedDisplayName("StartAngle")]
            public double StartAngle { get; set; }

            [LocalizedDisplayName("EndAngle")]
            public double EndAngle { get; set; }

            public ArcToolDimension(ArcParameter arcParameter)
            {
                SetValues(arcParameter);
            }

            public void SetValues(ArcParameter arcParameter)
            {
                System.ArgumentNullException.ThrowIfNull(arcParameter);
                Radius = arcParameter.Radius;
                StartAngle = arcParameter.StartAngle;
                EndAngle = arcParameter.EndAngle;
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
            [LocalizedDisplayName("Width")]
            public double Width { get; set; }

            [LocalizedDisplayName("Height")]
            public double Height { get; set; }

            public EllipseToolDimension(EllipseParameter ellipseParameter)
            {
                SetValues(ellipseParameter);
            }

            public void SetValues(EllipseParameter ellipseParameter)
            {
                System.ArgumentNullException.ThrowIfNull(ellipseParameter);
                Height = ellipseParameter.YRadius;
                Width = ellipseParameter.XRadius;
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
                EditDimensions(CurrentCanvas.DataModel.DrawingObjects.Find(drawObject => drawObject.Id.Equals(hitList.First().Id, System.StringComparison.Ordinal)) ?? throw new UnreachableException("The clicked shape is not in the drawing."));
                CurrentOperationStatus = CommandEnums.CommandStatus.ShapeDimensionStartSelect;
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private static void EditDimensions(IDrawObject drawObject)
        {
            IShapeParameter shapeParameter = drawObject.ShapeParam;
            IDrawObjDimension? drawObjDimension = ShapeDimensionAdapter.GetDrawObjDimension(shapeParameter);
            if (drawObjDimension != null)
            {
                DialogHelper.GetDialogInput(drawObjDimension)?.GetValues(ref shapeParameter);
            }
        }
    }
}
