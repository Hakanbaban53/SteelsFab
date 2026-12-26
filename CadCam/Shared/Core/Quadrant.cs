using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class Quadrant
    {

        private UnitPoint center;

        private RectangleF area;

        private double smallestSize;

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

        public Quadrant(UnitPoint centerPoint, RectangleF bounds)
            : this()
        {
            center = centerPoint;
            area = bounds;
            Level = 0;
            IsInitialQuadrant = true;
        }

        public Quadrant(int row, int column, RectangleF bounds)
            : this()
        {
            area = bounds;
            center = new UnitPoint(bounds.Location);
            Location = new QuadrantLocation(row, column);
        }

        private Quadrant(int parentLevel, double minimumSize, UnitPoint centerPoint, RectangleF bounds)
            : this(centerPoint, bounds)
        {
            smallestSize = minimumSize;
            Level = parentLevel + 1;
            IsInitialQuadrant = false;
        }

        public bool CanCreateChildQuadrants()
        {
            return !center.IsEmpty && !area.IsEmpty && (area.Width / 2.0 >= smallestSize || area.Height / 2.0 >= smallestSize);
        }

        public bool CanAddDrawingObject(IDrawObject drawObject)
        {
            return drawObject != null && !QuadrantDrawingObjects.ContainsKey(drawObject);
        }

        public bool HasChildQuadrants()
        {
            return !ChildQuadrants.IsNullOrEmpty();
        }

        public Quadrant GetNewChildQuadrant(CommonEnums.Quadrant position)
        {
            return CreateChild(position);
        }

        public void AddChildQuadrant(Quadrant child)
        {
            ChildQuadrants.Add(child);
        }

        public void AddObject(QuadrantDrawingObject? item)
        {
            if (item != null)
            {
                QuadrantDrawingObjects.Add(item.DrawingObject, item);
            }
        }

        public RectangleF GetBoundingBox()
        {
            return area;
        }

        public List<LineTool> GetInnerQuadrantLines()
        {
            List<LineTool> list = [];
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            list.Add(LineTool.GetLine(new LineParameter(center, new UnitPoint(center.X + halfWidth, center.Y))));
            list.Add(LineTool.GetLine(new LineParameter(center, new UnitPoint(center.X, center.Y + halfHeight))));
            list.Add(LineTool.GetLine(new LineParameter(center, new UnitPoint(center.X - halfWidth, center.Y))));
            list.Add(LineTool.GetLine(new LineParameter(center, new UnitPoint(center.X, center.Y - halfHeight))));
            return list;
        }

        public List<List<LineTool>> GetOuterQuadrantLines()
        {
            List<List<LineTool>> list = [];
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            UnitPoint unitPoint = new(center.X + halfWidth, center.Y);
            UnitPoint otherUnitPoint = new(center.X, center.Y + halfHeight);
            UnitPoint thirdUnitPoint = new(center.X - halfWidth, center.Y);
            UnitPoint fourthUnitPoint = new(center.X, center.Y - halfHeight);
            UnitPoint unitPoint5 = new(center.X + halfWidth, center.Y + halfHeight);
            UnitPoint unitPoint6 = new(center.X - halfWidth, center.Y + halfHeight);
            UnitPoint unitPoint7 = new(center.X - halfWidth, center.Y - halfHeight);
            UnitPoint unitPoint8 = new(center.X + halfWidth, center.Y - halfHeight);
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
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            list.Add(new RectangleF(center.X, center.Y, halfWidth, halfHeight));
            list.Add(new RectangleF(center.X - halfWidth, center.Y, halfWidth, halfHeight));
            list.Add(new RectangleF(center.X - halfWidth, center.Y - halfHeight, halfWidth, halfHeight));
            list.Add(new RectangleF(center.X, center.Y - halfHeight, halfWidth, halfHeight));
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
            smallestSize = double1;
        }

        private Quadrant CreateChild(CommonEnums.Quadrant position)
        {
            RectangleF childArea = RectangleF.Empty;
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            switch (position)
            {
                case CommonEnums.Quadrant.First:
                    childArea = new RectangleF(center.X, center.Y, halfWidth, halfHeight);
                    break;
                case CommonEnums.Quadrant.Second:
                    childArea = new RectangleF(center.X - halfWidth, center.Y, halfWidth, halfHeight);
                    break;
                case CommonEnums.Quadrant.Third:
                    childArea = new RectangleF(center.X - halfWidth, center.Y - halfHeight, halfWidth, halfHeight);
                    break;
                case CommonEnums.Quadrant.Fourth:
                    childArea = new RectangleF(center.X, center.Y - halfHeight, halfWidth, halfHeight);
                    break;
                default:
                    break;
            }
            return new Quadrant(Level, smallestSize, RectangleHelper.RectangleCenterPoint(childArea), childArea);
        }
    }
}
