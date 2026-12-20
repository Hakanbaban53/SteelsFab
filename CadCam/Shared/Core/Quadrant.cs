using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class Quadrant
    {

        private UnitPoint unitPoint_0;

        private RectangleF rectangleF_0;

        private double double_0;

        private QuadrantLocation quadrantLocation_0;

        private List<LineTool> list_0;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private List<Quadrant> list_1;

        [CompilerGenerated]
        private int int_1;

        [CompilerGenerated]
        private Dictionary<IDrawObject, QuadrantDrawingObject> dictionary_0;

        public string Id
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            private set
            {
                string_0 = value;
            }
        }

        public int Level
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            private set
            {
                int_0 = value;
            }
        }

        public bool IsInitialQuadrant
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            private set
            {
                bool_0 = value;
            }
        }

        public bool IsProcessed
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public QuadrantLocation Location => quadrantLocation_0;

        public List<Quadrant> ChildQuadrants
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            private set
            {
                list_1 = value;
            }
        }

        public int TotalDistributedDrawingObjects
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            private set
            {
                int_1 = value;
            }
        }

        public Dictionary<IDrawObject, QuadrantDrawingObject> QuadrantDrawingObjects
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            private set
            {
                dictionary_0 = value;
            }
        }

        private Quadrant()
        {
            Id = IDrawObject.GenerateNewID("Quadrant");
            ChildQuadrants = new List<Quadrant>();
            QuadrantDrawingObjects = new Dictionary<IDrawObject, QuadrantDrawingObject>();
        }

        public Quadrant(UnitPoint unitPoint_1, RectangleF rectangleF_1)
            : this()
        {
            unitPoint_0 = unitPoint_1;
            rectangleF_0 = rectangleF_1;
            Level = 0;
            IsInitialQuadrant = true;
        }

        public Quadrant(int int_2, int int_3, RectangleF rectangleF_1)
            : this()
        {
            rectangleF_0 = rectangleF_1;
            unitPoint_0 = new UnitPoint(rectangleF_1.Location);
            quadrantLocation_0 = new QuadrantLocation(int_2, int_3);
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
            if (!unitPoint_0.IsEmpty && !rectangleF_0.IsEmpty)
            {
                if (!(rectangleF_0.Width / 2.0 >= double_0))
                {
                    return rectangleF_0.Height / 2.0 >= double_0;
                }
                return true;
            }
            return false;
        }

        public bool CanAddDrawingObject(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            if (QuadrantDrawingObjects.ContainsKey(idrawObject_0))
            {
                return false;
            }
            return true;
        }

        public bool HasChildQuadrants()
        {
            if (!ChildQuadrants.IsNullOrEmpty())
            {
                return true;
            }
            return false;
        }

        public Quadrant GetNewChildQuadrant(CommonEnums.Quadrant quadrant_1)
        {
            return method_0(quadrant_1);
        }

        public void AddChildQuadrant(Quadrant quadrant_1)
        {
            ChildQuadrants.Add(quadrant_1);
        }

        public void AddObject(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            if (quadrantDrawingObject_0 != null)
            {
                QuadrantDrawingObjects.Add(quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_0);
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
            List<LineTool> list = new();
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
            List<List<LineTool>> list = new();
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
            List<LineTool> list2 = new();
            list2.Add(LineTool.GetLine(new LineParameter(unitPoint, unitPoint5)));
            list2.Add(LineTool.GetLine(new LineParameter(unitPoint5, unitPoint2)));
            List<LineTool> item = list2;
            List<LineTool> list3 = new();
            list3.Add(LineTool.GetLine(new LineParameter(unitPoint2, unitPoint6)));
            list3.Add(LineTool.GetLine(new LineParameter(unitPoint6, unitPoint3)));
            List<LineTool> item2 = list3;
            List<LineTool> list4 = new();
            list4.Add(LineTool.GetLine(new LineParameter(unitPoint3, unitPoint7)));
            list4.Add(LineTool.GetLine(new LineParameter(unitPoint7, unitPoint4)));
            List<LineTool> item3 = list4;
            List<LineTool> list5 = new();
            list5.Add(LineTool.GetLine(new LineParameter(unitPoint4, unitPoint8)));
            list5.Add(LineTool.GetLine(new LineParameter(unitPoint8, unitPoint)));
            List<LineTool> item4 = list5;
            list.Add(item);
            list.Add(item2);
            list.Add(item3);
            list.Add(item4);
            return list;
        }

        public List<RectangleF> GetQuadrantBoundingBoxes()
        {
            List<RectangleF> list = new();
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
            if (ChildQuadrants.Count > 0)
            {
                TotalDistributedDrawingObjects = ChildQuadrants.Sum((Quadrant quadrant_1) => quadrant_1.TotalDistributedDrawingObjects);
            }
            else
            {
                TotalDistributedDrawingObjects = QuadrantDrawingObjects.Count;
            }
        }

        public void SetSmallestQuadrantSize(double double_1)
        {
            double_0 = double_1;
        }

        private Quadrant method_0(CommonEnums.Quadrant quadrant_1)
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
            }
            return new Quadrant(Level, double_0, RectangleHelper.RectangleCenterPoint(rectangleF_), rectangleF_);
        }
    }
}
