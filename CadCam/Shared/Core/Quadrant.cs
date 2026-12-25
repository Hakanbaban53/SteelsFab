using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class Quadrant
    {

        private UnitPoint unitPoint_0;

        private RectangleF rectangleF_0;

        private double double_0;

        [field: CompilerGenerated]
        public string Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public int Level
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public bool IsInitialQuadrant
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public bool IsProcessed
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public QuadrantLocation? Location { get; }

        [field: CompilerGenerated]
        public List<Quadrant> ChildQuadrants
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public int TotalDistributedDrawingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public Dictionary<IDrawObject, QuadrantDrawingObject> QuadrantDrawingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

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
            rectangleF_0 = rectangleF1;
            Level = 0;
            IsInitialQuadrant = true;
        }

        public Quadrant(int int2, int int3, RectangleF rectangleF1)
            : this()
        {
            rectangleF_0 = rectangleF1;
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
            return !unitPoint_0.IsEmpty && !rectangleF_0.IsEmpty && (rectangleF_0.Width / 2.0 >= double_0 || rectangleF_0.Height / 2.0 >= double_0);
        }

        public bool CanAddDrawingObject(IDrawObject idrawObject0)
        {
            return idrawObject0 != null && !QuadrantDrawingObjects.ContainsKey(idrawObject0);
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

        public UnitPoint GetOriginPoint()
        {
            return unitPoint_0;
        }

        public RectangleF GetBoundingBox()
        {
            return rectangleF_0;
        }

        public List<LineTool> GetInnerQuadrantLines()
        {
            List<LineTool> list = [];
            double num = rectangleF_0.Width / 2.0;
            double num2 = rectangleF_0.Height / 2.0;
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X + num, unitPoint_0.Y))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X, unitPoint_0.Y + num2))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X - num, unitPoint_0.Y))));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint_0, new UnitPoint(unitPoint_0.X, unitPoint_0.Y - num2))));
            return list;
        }

        public List<List<LineTool>> GetOuterQuadrantLines()
        {
            List<List<LineTool>> list = [];
            double num = rectangleF_0.Width / 2.0;
            double num2 = rectangleF_0.Height / 2.0;
            UnitPoint unitPoint = new(unitPoint_0.X + num, unitPoint_0.Y);
            UnitPoint unitPoint2 = new(unitPoint_0.X, unitPoint_0.Y + num2);
            UnitPoint unitPoint3 = new(unitPoint_0.X - num, unitPoint_0.Y);
            UnitPoint unitPoint4 = new(unitPoint_0.X, unitPoint_0.Y - num2);
            UnitPoint unitPoint5 = new(unitPoint_0.X + num, unitPoint_0.Y + num2);
            UnitPoint unitPoint6 = new(unitPoint_0.X - num, unitPoint_0.Y + num2);
            UnitPoint unitPoint7 = new(unitPoint_0.X - num, unitPoint_0.Y - num2);
            UnitPoint unitPoint8 = new(unitPoint_0.X + num, unitPoint_0.Y - num2);
            List<LineTool> list2 =
            [
                LineTool.GetLine(new LineParameter(unitPoint, unitPoint5)),
                LineTool.GetLine(new LineParameter(unitPoint5, unitPoint2)),
            ];
            List<LineTool> item = list2;
            List<LineTool> list3 =
            [
                LineTool.GetLine(new LineParameter(unitPoint2, unitPoint6)),
                LineTool.GetLine(new LineParameter(unitPoint6, unitPoint3)),
            ];
            List<LineTool> item2 = list3;
            List<LineTool> list4 =
            [
                LineTool.GetLine(new LineParameter(unitPoint3, unitPoint7)),
                LineTool.GetLine(new LineParameter(unitPoint7, unitPoint4)),
            ];
            List<LineTool> item3 = list4;
            List<LineTool> list5 =
            [
                LineTool.GetLine(new LineParameter(unitPoint4, unitPoint8)),
                LineTool.GetLine(new LineParameter(unitPoint8, unitPoint)),
            ];
            List<LineTool> item4 = list5;
            list.Add(item);
            list.Add(item2);
            list.Add(item3);
            list.Add(item4);
            return list;
        }

        public List<RectangleF> GetQuadrantBoundingBoxes()
        {
            List<RectangleF> list = [];
            double num = rectangleF_0.Width / 2.0;
            double num2 = rectangleF_0.Height / 2.0;
            list.Add(new RectangleF(unitPoint_0.X, unitPoint_0.Y, num, num2));
            list.Add(new RectangleF(unitPoint_0.X - num, unitPoint_0.Y, num, num2));
            list.Add(new RectangleF(unitPoint_0.X - num, unitPoint_0.Y - num2, num, num2));
            list.Add(new RectangleF(unitPoint_0.X, unitPoint_0.Y - num2, num, num2));
            return list;
        }

        public void CountDistributedDrawingObjects()
        {
            TotalDistributedDrawingObjects = ChildQuadrants.Count > 0
                ? ChildQuadrants.Sum(quadrant_1 => quadrant_1.TotalDistributedDrawingObjects)
                : QuadrantDrawingObjects.Count;
        }

        public void SetSmallestQuadrantSize(double double1)
        {
            double_0 = double1;
        }

        private Quadrant Method0(CommonEnums.Quadrant quadrant_1)
        {
            RectangleF rectangleF_ = RectangleF.Empty;
            double num = rectangleF_0.Width / 2.0;
            double num2 = rectangleF_0.Height / 2.0;
            switch (quadrant_1)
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
