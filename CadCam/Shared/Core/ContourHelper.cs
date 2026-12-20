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
                ObjectForCorrectContour objectForCorrectContour = new();
                objectForCorrectContour.ChangeStartPoint = bool_0;
                objectForCorrectContour.Shape = idrawObject_0;
                objectForCorrectContour.StartPoint = idrawObject_0.ShapeParam.Points[0];
                objectForCorrectContour.EndPoint = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1];
                return objectForCorrectContour;
            }
        }

        public class MeetShapesPair
        {
            public ObjectForCorrectContour First;

            public ObjectForCorrectContour Second;

            public static MeetShapesPair Create(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
            {
                MeetShapesPair meetShapesPair = new();
                meetShapesPair.First = objectForCorrectContour_0;
                meetShapesPair.Second = objectForCorrectContour_1;
                return meetShapesPair;
            }

            public static MeetShapesPair Create(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
            {
                MeetShapesPair meetShapesPair = new();
                meetShapesPair.First = ObjectForCorrectContour.Create(idrawObject_0, bool_0);
                meetShapesPair.Second = ObjectForCorrectContour.Create(idrawObject_1, bool_1);
                return meetShapesPair;
            }
        }
    }
}
