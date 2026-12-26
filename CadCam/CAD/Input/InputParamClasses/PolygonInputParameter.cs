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
                    double value6 = ParameterHelper.IsValidValue(Xs) ? Xs : polygonParameter.CenterPoint.XWhole;
                    double value7 = ParameterHelper.IsValidValue(Ys) ? Ys : polygonParameter.CenterPoint.YWhole;
                    polygonParameter.CenterPoint = new UnitPoint(value6, value7);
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
                double value6 = polygonParameter.InclinedAngle + (i * num);
                double num2 = ConversionHelper.DegressToRadians(value6);
                double value7 = polygonParameter.CenterPoint.XWhole + (polygonParameter.Radius * Math.Cos(num2));
                double value8 = polygonParameter.CenterPoint.YWhole + (polygonParameter.Radius * Math.Sin(num2));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(value7, value8);
            }
            polygonParameter.PolygonPoints = [.. array];
            polygonParameter.PolygonPoints.Add(polygonParameter.CenterPoint);
        }
    }
}
