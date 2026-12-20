namespace SteelsCAM.CadCam
{
    public class ContourHelper
    {
        public enum CorrectContourResult
        {
            Failure,
            Success,
            NoMatchedPairWithinTolerance
        }

        public class ObjectForCorrectContour
        {
            public IDrawObject Shape;

            public UnitPoint StartPoint = UnitPoint.Empty;

            public UnitPoint EndPoint = UnitPoint.Empty;

            public UnitPoint Point = UnitPoint.Empty;

            public bool ChangeStartPoint;

            public static ObjectForCorrectContour Create(IDrawObject idrawObject_0, bool bool_0)
            {
                ObjectForCorrectContour objectForCorrectContour = new()
                {
                    ChangeStartPoint = bool_0,
                    Shape = idrawObject_0,
                    StartPoint = idrawObject_0.ShapeParam.Points[0],
                    EndPoint = idrawObject_0.ShapeParam.Points[^1]
                };
                return objectForCorrectContour;
            }
        }

        public class MeetShapesPair
        {
            public ObjectForCorrectContour First;

            public ObjectForCorrectContour Second;

            public static MeetShapesPair Create(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
            {
                MeetShapesPair meetShapesPair = new()
                {
                    First = objectForCorrectContour_0,
                    Second = objectForCorrectContour_1
                };
                return meetShapesPair;
            }

            public static MeetShapesPair Create(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
            {
                MeetShapesPair meetShapesPair = new()
                {
                    First = ObjectForCorrectContour.Create(idrawObject_0, bool_0),
                    Second = ObjectForCorrectContour.Create(idrawObject_1, bool_1)
                };
                return meetShapesPair;
            }
        }
    }
}
