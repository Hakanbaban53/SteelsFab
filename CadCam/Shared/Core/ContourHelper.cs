namespace SteelsCAM.CadCam
{
    public static class ContourHelper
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

            public static ObjectForCorrectContour Create(IDrawObject idrawObject0, bool bool0)
            {
                ObjectForCorrectContour objectForCorrectContour = new()
                {
                    ChangeStartPoint = bool0,
                    Shape = idrawObject0,
                    StartPoint = idrawObject0.ShapeParam.Points[0],
                    EndPoint = idrawObject0.ShapeParam.Points[^1]
                };
                return objectForCorrectContour;
            }
        }

        public class MeetShapesPair
        {
            public ObjectForCorrectContour First;

            public ObjectForCorrectContour Second;

            public static MeetShapesPair Create(ObjectForCorrectContour objectForCorrectContour0, ObjectForCorrectContour objectForCorrectContour1)
            {
                MeetShapesPair meetShapesPair = new()
                {
                    First = objectForCorrectContour0,
                    Second = objectForCorrectContour1
                };
                return meetShapesPair;
            }

            public static MeetShapesPair Create(IDrawObject idrawObject0, IDrawObject idrawObject1, bool bool0, bool bool1)
            {
                MeetShapesPair meetShapesPair = new()
                {
                    First = ObjectForCorrectContour.Create(idrawObject0, bool0),
                    Second = ObjectForCorrectContour.Create(idrawObject1, bool1)
                };
                return meetShapesPair;
            }
        }
    }
}
