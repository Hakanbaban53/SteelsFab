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
            RectangleF childArea = GetChildArea(position);
            return new Quadrant(Level, smallestSize, RectangleHelper.RectangleCenterPoint(childArea), childArea);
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

        /// <summary>The lines from the center to the right, top, left and bottom edge.</summary>
        public List<LineTool> GetInnerQuadrantLines()
        {
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            return
            [
                Line(center, Offset(halfWidth, 0)),
                Line(center, Offset(0, halfHeight)),
                Line(center, Offset(-halfWidth, 0)),
                Line(center, Offset(0, -halfHeight))
            ];
        }

        /// <summary>The two outer edge halves of each child quadrant.</summary>
        public List<List<LineTool>> GetOuterQuadrantLines()
        {
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            UnitPoint right = Offset(halfWidth, 0);
            UnitPoint top = Offset(0, halfHeight);
            UnitPoint left = Offset(-halfWidth, 0);
            UnitPoint bottom = Offset(0, -halfHeight);
            UnitPoint topRight = Offset(halfWidth, halfHeight);
            UnitPoint topLeft = Offset(-halfWidth, halfHeight);
            UnitPoint bottomLeft = Offset(-halfWidth, -halfHeight);
            UnitPoint bottomRight = Offset(halfWidth, -halfHeight);
            return
            [
                [Line(right, topRight), Line(topRight, top)],
                [Line(top, topLeft), Line(topLeft, left)],
                [Line(left, bottomLeft), Line(bottomLeft, bottom)],
                [Line(bottom, bottomRight), Line(bottomRight, right)]
            ];
        }

        public List<RectangleF> GetQuadrantBoundingBoxes()
        {
            return
            [
                GetChildArea(CommonEnums.Quadrant.First),
                GetChildArea(CommonEnums.Quadrant.Second),
                GetChildArea(CommonEnums.Quadrant.Third),
                GetChildArea(CommonEnums.Quadrant.Fourth)
            ];
        }

        private UnitPoint Offset(double x, double y)
        {
            return new UnitPoint(center.X + x, center.Y + y);
        }

        private static LineTool Line(UnitPoint start, UnitPoint end)
        {
            return LineTool.GetLine(new LineParameter(start, end));
        }

        private RectangleF GetChildArea(CommonEnums.Quadrant position)
        {
            double halfWidth = area.Width / 2.0;
            double halfHeight = area.Height / 2.0;
            return position switch
            {
                CommonEnums.Quadrant.First => new RectangleF(center.X, center.Y, halfWidth, halfHeight),
                CommonEnums.Quadrant.Second => new RectangleF(center.X - halfWidth, center.Y, halfWidth, halfHeight),
                CommonEnums.Quadrant.Third => new RectangleF(center.X - halfWidth, center.Y - halfHeight, halfWidth, halfHeight),
                CommonEnums.Quadrant.Fourth => new RectangleF(center.X, center.Y - halfHeight, halfWidth, halfHeight),
                _ => RectangleF.Empty
            };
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
    }
}
