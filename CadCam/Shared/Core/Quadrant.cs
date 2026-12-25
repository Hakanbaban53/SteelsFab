using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class Quadrant
    {

        private UnitPoint unitPoint_0;

        private RectangleF rectangleF;

        private double double_0;

        public string Id { get; private set; }

        public int Level { get; private set; }

        public bool IsInitialQuadrant { get; private set; }

        public bool IsProcessed { get; set; }

        public QuadrantLocation? Location { get; }

        public List<Quadrant> ChildQuadrants { get; private set; }

        public int TotalDistributedDrawingObjects { get; private set; }

        public Dictionary<IDrawObject, QuadrantDrawingObject> QuadrantDrawingObjects { get; private set; }

        private Quadrant()
        {
            Id = IDrawObject.GenerateNewID("Quadrant");
            ChildQuadrants = [];
            QuadrantDrawingObjects = [];
        }

        public Quadrant(UnitPoint unitPoint1, RectangleF rectangleF1)
            : this()
        {
            unitPoint_0 = unitPoint1;
            rectangleF = rectangleF1;
            Level = 0;
            IsInitialQuadrant = true;
        }

        public Quadrant(int int2, int int3, RectangleF rectangleF1)
            : this()
        {
            rectangleF = rectangleF1;
            unitPoint_0 = new UnitPoint(rectangleF1.Location);
            Location = new QuadrantLocation(int2, int3);
        }

        private Quadrant(int int_2, double double_1, UnitPoint unitPoint_1, RectangleF rectangleF_1)
            : this(unitPoint_1, rectangleF_1)
        {
            double_0 = double_1;
            Level = int_2 + 1;
            IsInitialQuadrant = false;
        }

        public bool CanCreateChildQuadrants()
        {
            return !unitPoint_0.IsEmpty && !rectangleF.IsEmpty && (rectangleF.Width / 2.0 >= double_0 || rectangleF.Height / 2.0 >= double_0);
        }

        public bool CanAddDrawingObject(IDrawObject drawObject)
        {
            return drawObject != null && !QuadrantDrawingObjects.ContainsKey(drawObject);
        }

        public bool HasChildQuadrants()
        {
            return !ChildQuadrants.IsNullOrEmpty();
        }

        public Quadrant GetNewChildQuadrant(CommonEnums.Quadrant quadrant1)
        {
            return Method0(quadrant1);
        }

        public void AddChildQuadrant(Quadrant quadrant1)
        {
            ChildQuadrants.Add(quadrant1);
        }

        public void AddObject(QuadrantDrawingObject? quadrantDrawingObject0)
        {
            if (quadrantDrawingObject0 != null)
            {
                QuadrantDrawingObjects.Add(quadrantDrawingObject0.DrawingObject, quadrantDrawingObject0);
            }
        }

        public RectangleF GetBoundingBox()
        {
            return rectangleF;
        }

        public List<LineTool> GetInnerQuadrantLines()
        {
            List<LineTool> list = [];
            double num = rectangleF.Width / 2.0;
            double num2 = rectangleF.Height / 2.0;
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X + num, unitPoint_0.Y))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X, unitPoint_0.Y + num2))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X - num, unitPoint_0.Y))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X, unitPoint_0.Y - num2))));
            return list;
        }

        public List<List<LineTool>> GetOuterQuadrantLines()
        {
            List<List<LineTool>> list = [];
            double num = rectangleF.Width / 2.0;
            double num2 = rectangleF.Height / 2.0;
            UnitPoint unitPoint = new(unitPoint_0.X + num, unitPoint_0.Y);
            UnitPoint otherUnitPoint = new(unitPoint_0.X, unitPoint_0.Y + num2);
            UnitPoint thirdUnitPoint = new(unitPoint_0.X - num, unitPoint_0.Y);
            UnitPoint fourthUnitPoint = new(unitPoint_0.X, unitPoint_0.Y - num2);
            UnitPoint unitPoint5 = new(unitPoint_0.X + num, unitPoint_0.Y + num2);
            UnitPoint unitPoint6 = new(unitPoint_0.X - num, unitPoint_0.Y + num2);
            UnitPoint unitPoint7 = new(unitPoint_0.X - num, unitPoint_0.Y - num2);
            UnitPoint unitPoint8 = new(unitPoint_0.X + num, unitPoint_0.Y - num2);
            List<LineTool> lines =
            [
                LineTool.GetLine(new LineParameter(unitPoint, unitPoint5)),
                LineTool.GetLine(new LineParameter(unitPoint5, otherUnitPoint)),
            ];
            List<LineTool> item = lines;
            List<LineTool> otherLines =
            [
                LineTool.GetLine(new LineParameter(otherUnitPoint, unitPoint6)),
                LineTool.GetLine(new LineParameter(unitPoint6, thirdUnitPoint)),
            ];
            List<LineTool> thirdLines = otherLines;
            List<LineTool> fourthLines =
            [
                LineTool.GetLine(new LineParameter(thirdUnitPoint, unitPoint7)),
                LineTool.GetLine(new LineParameter(unitPoint7, fourthUnitPoint)),
            ];
            List<LineTool> item3 = fourthLines;
            List<LineTool> list5 =
            [
                LineTool.GetLine(new LineParameter(fourthUnitPoint, unitPoint8)),
                LineTool.GetLine(new LineParameter(unitPoint8, unitPoint)),
            ];
            List<LineTool> item4 = list5;
            list.Add(item);
            list.Add(thirdLines);
            list.Add(item3);
            list.Add(item4);
            return list;
        }

        public List<RectangleF> GetQuadrantBoundingBoxes()
        {
            List<RectangleF> list = [];
            double num = rectangleF.Width / 2.0;
            double num2 = rectangleF.Height / 2.0;
            list.Add(new RectangleF(unitPoint_0.X, unitPoint_0.Y, num, num2));
            list.Add(new RectangleF(unitPoint_0.X - num, unitPoint_0.Y, num, num2));
            list.Add(new RectangleF(unitPoint_0.X - num, unitPoint_0.Y - num2, num, num2));
            list.Add(new RectangleF(unitPoint_0.X, unitPoint_0.Y - num2, num, num2));
            return list;
        }

        public void CountDistributedDrawingObjects()
        {
            TotalDistributedDrawingObjects = ChildQuadrants.Count > 0
                ? ChildQuadrants.Sum(quadrant => quadrant.TotalDistributedDrawingObjects)
                : QuadrantDrawingObjects.Count;
        }

        public void SetSmallestQuadrantSize(double double1)
        {
            double_0 = double1;
        }

        private Quadrant Method0(CommonEnums.Quadrant quadrant)
        {
            RectangleF rectangleF_ = RectangleF.Empty;
            double num = rectangleF.Width / 2.0;
            double num2 = rectangleF.Height / 2.0;
            switch (quadrant)
            {
                case CommonEnums.Quadrant.First:
                    rectangleF_ = new RectangleF(unitPoint_0.X, unitPoint_0.Y, num, num2);
                    break;
                case CommonEnums.Quadrant.Second:
                    rectangleF_ = new RectangleF(unitPoint_0.X - num, unitPoint_0.Y, num, num2);
                    break;
                case CommonEnums.Quadrant.Third:
                    rectangleF_ = new RectangleF(unitPoint_0.X - num, unitPoint_0.Y - num2, num, num2);
                    break;
                case CommonEnums.Quadrant.Fourth:
                    rectangleF_ = new RectangleF(unitPoint_0.X, unitPoint_0.Y - num2, num, num2);
                    break;
                default:
                    break;
            }
            return new Quadrant(Level, double_0, RectangleHelper.RectangleCenterPoint(rectangleF_), rectangleF_);
        }
    }
}
