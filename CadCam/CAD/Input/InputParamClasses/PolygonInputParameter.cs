using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class PolygonInputParameter : ShapeEditInputParameters
    {
        private int _sides = 6;

        private double _Radius;

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Sides")]
        public int Sides
        {
            get => _sides;
            set
            {
                if (value > 2)
                {
                    _sides = value;
                }
            }
        }

        [LocalizedDisplayName("Radius")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Radius
        {
            get => _Radius;
            set
            {
                if (!ParameterHelper.IsNegative(value))
                {
                    _Radius = value;
                }
            }
        }

        [LocalizedDisplayName("CenterPoint", "-X")]
        [LocCategory("")]
        public double Xs { get; set; }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-Y")]
        public double Ys { get; set; }

        public PolygonInputParameter(PolygonParameter polyParam)
        {
            ArgumentNullException.ThrowIfNull(polyParam);
            Xs = polyParam.CenterPoint.XWhole;
            Ys = polyParam.CenterPoint.YWhole;
            Radius = polyParam.Radius;
            Sides = polyParam.Sides;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Polygon)
                {
                    PolygonParameter polygonParameter = (PolygonParameter)item.ShapeParam;
                    double centerX = ParameterHelper.IsValidValue(Xs) ? Xs : polygonParameter.CenterPoint.XWhole;
                    double centerY = ParameterHelper.IsValidValue(Ys) ? Ys : polygonParameter.CenterPoint.YWhole;
                    polygonParameter.CenterPoint = new UnitPoint(centerX, centerY);
                    if (ParameterHelper.IsValidValue(Radius))
                    {
                        polygonParameter.Radius = Radius;
                    }
                    if (ParameterHelper.IsValidValue(Sides))
                    {
                        polygonParameter.Sides = Sides;
                    }
                    CalculatePolygonPoints(polygonParameter);
                    item.ShapeParam = polygonParameter;
                    item.UpdateInRTree();
                }
            }
        }

        internal static void CalculatePolygonPoints(PolygonParameter polygonParameter)
        {
            int num = 360 / polygonParameter.Sides;
            UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
            for (int i = 0; i < polygonParameter.Sides; i++)
            {
                double vertexAngle = polygonParameter.InclinedAngle + (i * num);
                double vertexAngleRadians = ConversionHelper.DegressToRadians(vertexAngle);
                double vertexX = polygonParameter.CenterPoint.XWhole + (polygonParameter.Radius * Math.Cos(vertexAngleRadians));
                double vertexY = polygonParameter.CenterPoint.YWhole + (polygonParameter.Radius * Math.Sin(vertexAngleRadians));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(vertexX, vertexY);
            }
            polygonParameter.PolygonPoints = [.. array];
            polygonParameter.PolygonPoints.Add(polygonParameter.CenterPoint);
        }
    }
}
