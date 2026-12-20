using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class VectorTextCommand : BaseCommand
    {
        private bool bool_3 = true;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        [CompilerGenerated]
        private VectorTextParam vectorTextParam_0;

        public VectorTextParam CommandParam
        {
            [CompilerGenerated]
            get
            {
                return vectorTextParam_0;
            }
            [CompilerGenerated]
            set
            {
                vectorTextParam_0 = value;
            }
        }

        public VectorTextCommand()
        {
            CommandParam = new VectorTextParam();
            CurrentOperationStatus = CommandEnums.CommandStatus.SLTextDrawingStarted;
        }

        public VectorTextCommand(VectorTextParam vectorTextParam_1)
        {
            CommandParam = vectorTextParam_1;
            bool_3 = true;
            CurrentOperationStatus = CommandEnums.CommandStatus.SLTextDrawingStarted;
        }

        public VectorTextCommand(VectorTextParam vectorTextParam_1, UnitPoint unitPoint_2)
            : this(vectorTextParam_1)
        {
            unitPoint_1 = unitPoint_2;
        }

        public override void Execute()
        {
            if (CanExecute() && bool_3 && !unitPoint_1.IsEmpty)
            {
                method_0(unitPoint_1);
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (!bool_3)
                {
                    method_1(mousePoint);
                }
                else
                {
                    method_0(mousePoint);
                }
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
            }
        }

        public static List<IDrawObject> GetVectorTextDrawObjs(UnitPoint unitPoint_2, VectorTextParam vectorTextParam_1)
        {
            List<IDrawObject> list = new();
            double num = vectorTextParam_1.FontHeight / 5.0;
            double num2 = 0.0;
            int num3 = 0;
            char[] array = vectorTextParam_1.Text.ToCharArray();
            UnitPoint unitPoint_3 = default;
            foreach (char c in array)
            {
                double fontHeight = vectorTextParam_1.FontHeight;
                List<IDrawObject> list2 = vectorTextParam_1.IsContinuousDrawing ? smethod_0(c, fontHeight) : smethod_1(c, fontHeight);
                if (list2.Count != 0 || c == ' ')
                {
                    list2.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.IsSelected = false;
                    });
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
                    ref UnitPoint reference = ref unitPoint_3;
                    reference = new UnitPoint(0.0, unitPoint_2.YWhole);
                    if (num3 == 0)
                    {
                        unitPoint_3 = unitPoint_2;
                    }
                    else
                    {
                        unitPoint_3 += new UnitPoint(num2 + num, 0.0);
                    }
                    list2.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(unitPoint_3);
                    });
                    boundingRectangle.Offset(unitPoint_3.XWhole, unitPoint_3.YWhole);
                    list.AddRange(list2);
                    num2 = boundingRectangle.Right;
                    num3++;
                }
            }
            if (list.Count > 0)
            {
                UnitPoint unitPoint = new(RectangleHelper.GetBoundingRectangle(list).Location);
                List<PolyLineTool> list3 = list.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolyLine()).ToList();
                foreach (PolyLineTool item in list3)
                {
                    item.PolyLineParam.PolylinePoints = item.PolyLineParam.PolylinePoints.Select((UnitPoint unitPoint2) => PointHelper.GetSkewPoint(unitPoint2, vectorTextParam_1.SkewAngle)).ToList();
                }
                RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list3.Cast<IDrawObject>().ToList());
                double double_ = (vectorTextParam_1.TextWidth.RoundToSmallPrecision() > 0.0) ? GeometryMath.SafeRatio(vectorTextParam_1.TextWidth, boundingRectangle2.Width) : 1.0;
                double double_2 = GeometryMath.SafeRatio(vectorTextParam_1.FontHeight, boundingRectangle2.Height);
                list3 = ScaleCommand.ScaleShapes(list3, new UnitPoint(boundingRectangle2.Location), double_, double_2).Cast<PolyLineTool>().ToList();
                list = list3.Cast<IDrawObject>().ToList();
                UnitPoint unitPoint_4 = unitPoint - new UnitPoint(boundingRectangle2.Location);
                list.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.Move(unitPoint_4);
                });
            }
            if (vectorTextParam_1.FontAngle != 0.0)
            {
                list.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.RotateShape(vectorTextParam_1.FontAngle, unitPoint_2);
                });
            }
            List<IDrawObject> list4 = Class202.smethod_0(list);
            AssignMarkGroupToText(list4);
            return list4;
        }

        public static void AssignMarkGroupToText(List<IDrawObject> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                IDrawObject idrawObject_0 = list_0.FirstOrDefault();
                idrawObject_0.AssignNewIdForgroup();
                list_0.ForEach((IDrawObject drawObject) =>
                {
                    drawObject.MarkingGroupId = idrawObject_0.MarkingGroupId;
                });
            }
        }

        private static List<IDrawObject> smethod_0(char char_0, double double_0)
        {
            List<IDrawObject> list = new();
            IEnumerable<IDrawObject> enumerable = smethod_3(char_0);
            foreach (IDrawObject item3 in enumerable)
            {
                if (item3 is LineTool)
                {
                    LineTool lineTool = item3 as LineTool;
                    UnitPoint p = smethod_4(lineTool.LineParam.StartPoint, double_0);
                    UnitPoint p2 = smethod_4(lineTool.LineParam.EndPoint, double_0);
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
                    list.Add(item);
                }
                else if (item3 is ArcTool)
                {
                    ArcParameter arcParam = (item3 as ArcTool).ArcParam;
                    UnitPoint a = smethod_4(arcParam.StartPoint, double_0);
                    UnitPoint a2 = smethod_4(arcParam.EndPoint, double_0);
                    UnitPoint c = smethod_4(arcParam.CenterPoint, double_0);
                    double r = arcParam.Radius * double_0;
                    ArcTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(c, r, a, a2, arcParam.Direction)) as ArcTool;
                    list.Add(item2);
                }
            }
            return list;
        }

        private static List<IDrawObject> smethod_1(char char_0, double double_0)
        {
            List<IDrawObject> list = new();
            IEnumerable<IDrawObject> enumerable = smethod_2(char_0);
            foreach (IDrawObject item4 in enumerable)
            {
                if (item4 is LineTool)
                {
                    LineTool lineTool = item4 as LineTool;
                    UnitPoint p = smethod_4(lineTool.LineParam.StartPoint, double_0);
                    UnitPoint p2 = smethod_4(lineTool.LineParam.EndPoint, double_0);
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
                    list.Add(item);
                }
                else if (item4 is ArcTool)
                {
                    ArcParameter arcParam = (item4 as ArcTool).ArcParam;
                    UnitPoint a = smethod_4(arcParam.StartPoint, double_0);
                    UnitPoint a2 = smethod_4(arcParam.EndPoint, double_0);
                    UnitPoint c = smethod_4(arcParam.CenterPoint, double_0);
                    double r = arcParam.Radius * double_0;
                    ArcTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(c, r, a, a2, arcParam.Direction)) as ArcTool;
                    list.Add(item2);
                }
                else if (item4 is CurveTool)
                {
                    CurveParameter curveParam = (item4 as CurveTool).CurveParam;
                    UnitPoint startPoint = smethod_4(curveParam.StartPoint, double_0);
                    UnitPoint endPoint = smethod_4(curveParam.EndPoint, double_0);
                    UnitPoint centerPoint = smethod_4(curveParam.CenterPoint, double_0);
                    double radius = curveParam.Radius * double_0;
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(centerPoint, radius, startPoint, endPoint, curveParam.Direction));
                    list.Add(item3);
                }
            }
            return list;
        }

        private static IEnumerable<IDrawObject> smethod_2(char char_0)
        {
            List<IDrawObject> list = new();
            switch (char_0)
            {
                case '!':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.022375, 0.084435), new UnitPoint(0.022375, 0.634435))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.046152, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046152, 0.0), new UnitPoint(0.046152, 0.046155))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046152, 0.046155), new UnitPoint(0.0, 0.046155))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.046155), new UnitPoint(0.0, 0.0))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.2));
                    });
                    break;
                case '"':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.9151186))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1, 1.0), new UnitPoint(0.1, 0.9151186))));
                    break;
                case '#':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.101784, 0.0), new UnitPoint(0.386844, 1.06384))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.581784, 0.0), new UnitPoint(0.866844, 1.06384))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.293911), new UnitPoint(1.0, 0.293911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.773911), new UnitPoint(1.0, 0.773911))));
                    break;
                case '$':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.839716), 0.25, new UnitPoint(0.5, 0.839716), new UnitPoint(0.25, 0.589716), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.339716), 0.25, new UnitPoint(0.0, 0.339716), new UnitPoint(0.25, 0.589716), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.253158, 1.18004), new UnitPoint(0.253158, 0.0))));
                    break;
                case '%':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.461539, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.334686, 0.277742), new UnitPoint(0.380837, 0.277742))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.380837, 0.277742), new UnitPoint(0.380837, 0.323897))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.380837, 0.323897), new UnitPoint(0.334686, 0.323897))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.334686, 0.323897), new UnitPoint(0.334686, 0.277742))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.052676, 0.684523), new UnitPoint(0.098828, 0.684523))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.098828, 0.684523), new UnitPoint(0.098828, 0.730676))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.098828, 0.730677), new UnitPoint(0.052676, 0.730677))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.052676, 0.730677), new UnitPoint(0.052676, 0.684523))));
                    break;
                case '&':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.32, 0.820001), 0.18, new UnitPoint(0.32, 0.640001), new UnitPoint(0.205137, 0.681414), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.32, 0.32), 0.32, new UnitPoint(0.32, 0.64), new UnitPoint(0.627615, 0.408166), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.205138, 0.681412), new UnitPoint(0.693856, 0.096947))));
                    break;
                case '\'':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.9151186))));
                    break;
                case '(':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.353552914937966, 0.250000063262939), 0.353553384542465, new UnitPoint(0.103552919216535, 0.500000058984371), new UnitPoint(0.103552919216535, 6.75415069428809E-08), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case ')':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(-0.2500002415771, 0.250000063262939), 0.353553384542465, new UnitPoint(-2.45855668268291E-07, 6.75415068318586E-08), new UnitPoint(-2.45855668268291E-07, 0.500000058984371), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '*':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000088012701, -4.87531661985674E-07), new UnitPoint(0.250000088012701, 0.507691819702148))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0705033228760001, 0.433341999088287), new UnitPoint(0.4294968531494, 0.074349362884521))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000088012701, 0.253845651184082), new UnitPoint(8.8012701127127E-08, 0.253845651184082))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0732232020263996, 0.077069003616333), new UnitPoint(0.426776973999001, 0.430622358356476))));
                    break;
                case '+':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.19604499918091E-07, 0.253846371047974), new UnitPoint(0.5000002196045, 0.253846371047974))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500002196045, 2.32332230010179E-07), new UnitPoint(0.2500002196045, 0.507692599170685))));
                    break;
                case ',':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0369105128173999, -7.77024030014506E-09), new UnitPoint(0.0753702906493992, 0.0769230673618317))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0753702906493992, 0.0769230673618317), new UnitPoint(0.0369105128173999, 0.153846139699936))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0369105128173999, 0.153846139699936), new UnitPoint(-4.97924800058058E-07, 0.135698164493561))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.97924800058058E-07, 0.135698164493561), new UnitPoint(0.0149302271728988, 0.105210269481659))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0149302271728988, 0.105210269481659), new UnitPoint(0.0519289759520998, 0.122724557907104))));
                    break;
                case '-':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.72070296350557E-07, -3.90972136998791E-07), new UnitPoint(0.499999627929704, -3.90972136998791E-07))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.25));
                    });
                    break;
                case '.':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461542983398004, -1.88852310012422E-07), new UnitPoint(0.0461542983398004, 0.046153654550552))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461542983398004, 0.046153654550552), new UnitPoint(2.7612299646762E-07, 0.046153654550552))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.7612299646762E-07, 0.046153654550552), new UnitPoint(2.7612299646762E-07, -1.88852310012422E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.7612299646762E-07, -1.88852310012422E-07), new UnitPoint(0.0461542983398004, -1.88852310012422E-07))));
                    break;
                case '/':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.74121090832114E-07, 2.4352264399452E-07), new UnitPoint(0.46153878894043, 1.00000012431335))));
                    break;
                case '0':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.153846636139871, 2.31484412971383E-07), new UnitPoint(0.346153154694573, 2.31484412971383E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999895417172, 0.153846376160622), new UnitPoint(0.499999895417172, 0.8461540868082))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.346153154694573, 1.00000023148441), new UnitPoint(0.153846636139871, 1.00000023148441))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.04582827731292E-07, 0.8461540868082), new UnitPoint(-1.04582827731292E-07, 0.153846376160622))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846636139871, 0.153846376160622), 0.15384615957737, new UnitPoint(4.76562501461331E-07, 0.153846376160622), new UnitPoint(0.153846636139871, 2.1658325199958E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346153154694573, 0.153846376160622), 0.15384615957737, new UnitPoint(0.346153154694573, 2.1658325199958E-07), new UnitPoint(0.499999314271943, 0.153846376160622), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346153154694573, 0.8461540868082), 0.15384615957737, new UnitPoint(0.499999314271943, 0.8461540868082), new UnitPoint(0.346153154694573, 1.00000024638557), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846636139871, 0.8461540868082), 0.15384615957737, new UnitPoint(0.153846636139871, 1.00000024638557), new UnitPoint(4.76562501461331E-07, 0.8461540868082), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '1':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24999984436035, -3.29494476147829E-08), new UnitPoint(0.24999984436035, 0.999999940395355))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24999984436035, 0.999999940395355), new UnitPoint(-9.60350039491686E-08, 0.749999940395355))));
                    break;
                case '2':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999964599609, -4.91180658299117E-07), new UnitPoint(-3.54003909963652E-07, -4.91180658299117E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.54003909963652E-07, -4.91180658299117E-07), new UnitPoint(0.43369067077637, 0.566307206264496))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25691378479004, 0.743083973041534), 0.25, new UnitPoint(0.433690480086677, 0.566307277744897), new UnitPoint(0.00691378479004001, 0.743083973041534), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '3':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384592398167, 0.153845846600533), 0.15384615957737, new UnitPoint(-2.35595699837887E-07, 0.153845846600533), new UnitPoint(0.15384592398167, -3.12976837002488E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.15384592398167, -3.31603288314386E-07), new UnitPoint(0.34615434988499, -3.31603288314386E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615434988499, 0.153845846600533), 0.15384615957737, new UnitPoint(0.34615434988499, -3.12976837002488E-07), new UnitPoint(0.50000050946236, 0.153845846600533), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999918325901, 0.153845846600533), new UnitPoint(0.49999918325901, 0.338461220211983))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615434988499, 0.338461220211983), 0.15384615957737, new UnitPoint(0.50000050946236, 0.338461220211984), new UnitPoint(0.34615434988499, 0.492307379789353), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.34615434988499, 0.492307364888192), new UnitPoint(0.24999918325901, 0.492307364888192))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24999918325901, 0.492307364888192), new UnitPoint(0.24999918325901, 0.499999701924324))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24999918325901, 0.499999701924324), new UnitPoint(0.34615434988499, 0.499999701924324))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615434988499, 0.653845846600533), 0.15384615957737, new UnitPoint(0.34615434988499, 0.499999687023163), new UnitPoint(0.50000050946236, 0.653845846600533), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999918325901, 0.653845846600533), new UnitPoint(0.49999918325901, 0.846153557248116))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615434988499, 0.846153557248116), 0.15384615957737, new UnitPoint(0.50000050946236, 0.846153557248117), new UnitPoint(0.34615434988499, 0.999999716825486), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.34615434988499, 0.99999964231968), new UnitPoint(0.15384592398167, 0.99999964231968))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384592398167, 0.846153557248116), 0.15384615957737, new UnitPoint(0.15384592398167, 0.999999716825486), new UnitPoint(-2.35595699837887E-07, 0.846153557248116), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '4':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769179650879, -4.91180658299117E-07), new UnitPoint(0.30769179650879, 0.99999948274231))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769179650879, 0.99999948274231), new UnitPoint(2.22412109618375E-07, 0.307691831699371))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.22412109618375E-07, 0.307691831699371), new UnitPoint(0.50000022241211, 0.307691831699371))));
                    break;
                case '5':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000025463867, 0.250000217376709), 0.25, new UnitPoint(2.54638670149632E-07, 0.250000217376709), new UnitPoint(0.50000025463867, 0.250000217376709), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000025463867, 0.250000217376709), new UnitPoint(0.50000025463867, 0.442307928024292))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000025463867, 0.442307928024292), 0.25, new UnitPoint(0.50000025463867, 0.442307928024292), new UnitPoint(2.54638670149632E-07, 0.442307928024292), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.54638670149632E-07, 0.442307928024292), new UnitPoint(2.54638670149632E-07, 1.00000021737671))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.54638670149632E-07, 1.00000021737671), new UnitPoint(0.50000025463867, 1.00000021737671))));
                    break;
                case '6':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000037097168, 0.750000006053925), 0.25, new UnitPoint(0.50000037097168, 0.750000006053925), new UnitPoint(3.70971680041521E-07, 0.750000006053925), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.70971680041521E-07, 0.750000006053925), new UnitPoint(3.70971680041521E-07, 0.24999994644928))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000037097168, 0.24999994644928), 0.25, new UnitPoint(3.70971680041521E-07, 0.24999994644928), new UnitPoint(0.50000037097168, 0.24999994644928), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000037097168, 0.24999994644928), new UnitPoint(0.50000037097168, 0.442307657096863))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000037097168, 0.442307657096863), 0.25, new UnitPoint(0.50000037097168, 0.442307657096863), new UnitPoint(3.70971680041521E-07, 0.442307657096863), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '7':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.33056596851588E-08, 2.72214412989913E-08), new UnitPoint(0.50000001330566, 1.00000000114441))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000001330566, 1.00000000114441), new UnitPoint(1.33056596851588E-08, 1.00000000114441))));
                    break;
                case '8':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384658242893, 0.384615305256844), 0.15384615957737, new UnitPoint(0.15384658242893, 0.538461464834214), new UnitPoint(4.22851559989113E-07, 0.384615305256844), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.74905490979427E-06, 0.384615305256844), new UnitPoint(1.74905490979427E-06, 0.153846118044854))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384658242893, 0.153846118044854), 0.15384615957737, new UnitPoint(4.22851559989113E-07, 0.153846118044854), new UnitPoint(0.15384658242893, -4.15325160096902E-08), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.15384658242893, -6.01589677066972E-08), new UnitPoint(0.34615500833225, -6.01589677066972E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615500833225, 0.153846118044854), 0.15384615957737, new UnitPoint(0.34615500833225, -4.15325160096902E-08), new UnitPoint(0.50000116790962, 0.153846118044854), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000174905491, 0.153846118044854), new UnitPoint(0.50000174905491, 0.384615305256844))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615500833225, 0.384615305256844), 0.15384615957737, new UnitPoint(0.50000116790962, 0.384615305256844), new UnitPoint(0.34615500833225, 0.538461464834214), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615500833225, 0.692307594609261), 0.15384615957737, new UnitPoint(0.34615500833225, 0.538461435031891), new UnitPoint(0.50000116790962, 0.692307594609261), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000174905491, 0.692307594609261), new UnitPoint(0.50000174905491, 0.846153858494759))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.34615500833225, 0.846153858494759), 0.15384615957737, new UnitPoint(0.50000116790962, 0.846153858494759), new UnitPoint(0.34615500833225, 1.00000001807213), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.34615500833225, 0.99999994356632), new UnitPoint(0.15384658242893, 0.99999994356632))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384658242893, 0.846153858494759), 0.15384615957737, new UnitPoint(0.15384658242893, 1.00000001807213), new UnitPoint(4.22851559989113E-07, 0.846153858494759), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.74905490979427E-06, 0.846153858494759), new UnitPoint(1.74905490979427E-06, 0.692307594609261))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.15384658242893, 0.692307594609261), 0.15384615957737, new UnitPoint(4.22851559989113E-07, 0.692307594609261), new UnitPoint(0.15384658242893, 0.538461435031891), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '9':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000009851074, 0.250000001144409), 0.25, new UnitPoint(9.85107400097718E-08, 0.250000001144409), new UnitPoint(0.50000009851074, 0.250000001144409), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000009851074, 0.250000001144409), new UnitPoint(0.50000009851074, 0.750000060749054))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000009851074, 0.750000060749054), 0.25, new UnitPoint(0.50000009851074, 0.750000060749054), new UnitPoint(9.85107400097718E-08, 0.750000060749054), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(9.85107400097718E-08, 0.750000060749054), new UnitPoint(9.85107400097718E-08, 0.596153856468201))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000009851074, 0.596153856468201), 0.25, new UnitPoint(9.85107400097718E-08, 0.596153856468201), new UnitPoint(0.50000009851074, 0.596153856468201), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case ':':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.02416990443999E-07, 0.04615401612854), new UnitPoint(1.02416990443999E-07, 1.6900038719847E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.02416990443999E-07, 1.6900038719847E-07), new UnitPoint(0.0461541246337909, 1.6900038719847E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461541246337909, 1.6900038719847E-07), new UnitPoint(0.0461541246337909, 0.04615401612854))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.02416990443999E-07, 0.04615401612854), new UnitPoint(0.0461541246337909, 0.04615401612854))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461541246337909, 0.351340824237823), new UnitPoint(0.0461541246337909, 0.397494667640686))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461541246337909, 0.397494667640686), new UnitPoint(1.02416990443999E-07, 0.397494667640686))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.02416990443999E-07, 0.397494667640686), new UnitPoint(1.02416990443999E-07, 0.351340824237823))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.02416990443999E-07, 0.351340824237823), new UnitPoint(0.0461541246337909, 0.351340824237823))));
                    break;
                case ';':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0459521444091795, 6.17558956021724E-08), new UnitPoint(0.08441382958984, 0.07692313781929))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.08441382958984, 0.07692313781929), new UnitPoint(0.0459521444091795, 0.153846239959717))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0459521444091795, 0.153846239959717), new UnitPoint(0.00904113366699022, 0.135698234951019))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00904113366699022, 0.135698234951019), new UnitPoint(0.023969951416019, 0.10521036974144))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.023969951416019, 0.10521036974144), new UnitPoint(0.0544551046142594, 0.119640177404404))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461543233642594, 0.363339519416809), new UnitPoint(0.0461543233642594, 0.409493362819672))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461543233642594, 0.409493362819672), new UnitPoint(3.01147458969808E-07, 0.409493362819672))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.01147458969808E-07, 0.409493362819672), new UnitPoint(3.01147458969808E-07, 0.363339519416809))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.01147458969808E-07, 0.363339519416809), new UnitPoint(0.0461543233642594, 0.363339519416809))));
                    break;
                case '<':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000349853501, 0.333333296867371), new UnitPoint(3.49853500836161E-07, 0.166666610332489))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.49853500836161E-07, 0.166666610332489), new UnitPoint(0.500000349853501, -7.62023930622746E-08))));
                    break;
                case '=':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.5, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.228208), new UnitPoint(0.5, 0.228208))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.16));
                    });
                    break;
                case '>':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-7.34862997120445E-08, 2.09018707009179E-07), new UnitPoint(0.4999999265137, 0.166666895553589))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999999265137, 0.166666895553589), new UnitPoint(-7.34862997120445E-08, 0.333333522483826))));
                    break;
                case '?':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.0454257646483995, 0.0192306137620212), 0.0192307699471712, new UnitPoint(0.0375728258678958, 0.0367849256332018), new UnitPoint(0.0452651369247761, 0.038460712864611), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0452655473633001, 0.0384606814919712), new UnitPoint(0.0452655473633001, 0.320199499183774))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.0678256669921993, 0.321828792148709), 0.0226164814084768, new UnitPoint(0.0681292930567903, 0.344443235376719), new UnitPoint(0.0452679506779567, 0.320199477573154), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.0696529069823999, 0.458138296657681), 0.113705269992352, new UnitPoint(0.0681263995903905, 0.344443273902875), new UnitPoint(0.0678227694274103, 0.571828837251714), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0678256669921993, 0.571828851753354), new UnitPoint(3.49609399208362E-07, 0.571828851753354))));
                    break;
                case '@':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.400333, 0.142374), new UnitPoint(0.400525, 0.399741))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250525, 0.399741), 0.15, new UnitPoint(0.400525, 0.399741), new UnitPoint(0.100525, 0.399741), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.100525, 0.399741), new UnitPoint(0.100525, 0.284357))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250525, 0.284357), 0.15, new UnitPoint(0.100525, 0.284357), new UnitPoint(0.400525, 0.284357), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.342123), new UnitPoint(0.5, 0.442308))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.442308), 0.25, new UnitPoint(0.5, 0.442308), new UnitPoint(0.0, 0.442308), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.442308), new UnitPoint(0.0, 0.25))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.25), 0.25, new UnitPoint(0.0, 0.25), new UnitPoint(0.485367, 0.165725), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.342123), 0.25, new UnitPoint(0.400333, 0.142373), new UnitPoint(0.5, 0.342123), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'A':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000178813934, 4.02996050752336E-07), new UnitPoint(0.425000131130219, 0.300000429153442))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.425000131130219, 0.300000429153442), new UnitPoint(0.0848522856831551, 0.300000429153442))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0848522856831551, 0.300000429153442), new UnitPoint(0.0848522856831551, 0.30769270658493))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0848522856831551, 0.30769270658493), new UnitPoint(0.423077046871185, 0.30769270658493))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.423077046871185, 0.30769270658493), new UnitPoint(0.250000178813934, 1.00000035762787))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000178813934, 1.00000035762787), new UnitPoint(1.8559265413387E-07, 4.02996050752336E-07))));
                    break;
                case 'B':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61057288955635E-07, 3.03099273821217E-05), new UnitPoint(0.249999642372131, 3.03099273821217E-05))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845810890198, 0.246184206381798), 0.246183887124062, new UnitPoint(0.249999663961971, 3.03653934450032E-05), new UnitPoint(0.249999663961971, 0.492338047370151), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999642372131, 0.492338037863732), new UnitPoint(0.00769197614863515, 0.492338037863732))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769197614863515, 0.492338037863732), new UnitPoint(0.00769197614863515, 0.500030285492897))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769197614863515, 0.500030285492897), new UnitPoint(0.249999642372131, 0.500030285492897))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999642372131, 0.750030345097542), 0.25, new UnitPoint(0.249999642372131, 0.500030345097542), new UnitPoint(0.249999642372131, 1.00003034509754), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999642372131, 1.00003040470219), new UnitPoint(-3.61057288955635E-07, 1.00003040470219))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61057288955635E-07, 1.00003040470219), new UnitPoint(-3.61057288955635E-07, 3.03099273821217E-05))));
                    break;
                case 'C':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999523162842, 0.750000178813934), 0.25, new UnitPoint(0.499999523162842, 0.750000178813934), new UnitPoint(-4.76837158008836E-07, 0.750000178813934), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.76943966987164E-07, 0.750000178813934), new UnitPoint(-4.76943966987164E-07, 0.250000178813934))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999523162842, 0.250000178813934), 0.25, new UnitPoint(-4.76837158008836E-07, 0.250000178813934), new UnitPoint(0.499999523162842, 0.250000178813934), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'D':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.45001183177374E-08, 4.56785215874334E-07), new UnitPoint(0.192307740449905, 4.56785215874334E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.192307740449905, 0.307692736387253), 0.307692319154739, new UnitPoint(0.192307740449905, 4.17232513982846E-07), new UnitPoint(0.500000059604644, 0.307692736387253), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000059604645, 0.307692736387253), new UnitPoint(0.500000059604645, 0.692308127880096))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.192307740449905, 0.692308127880096), 0.307692319154739, new UnitPoint(0.500000059604644, 0.692308127880096), new UnitPoint(0.192307740449905, 1.00000044703483), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.192307740449905, 1.00000035762787), new UnitPoint(3.45001183177374E-08, 1.00000035762787))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.45001183177374E-08, 1.00000035762787), new UnitPoint(3.45001183177374E-08, 4.56785215874334E-07))));
                    break;
                case 'E':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999963830566, 1.00000034339142), new UnitPoint(-3.61694339812146E-07, 1.00000034339142))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61694339812146E-07, 1.00000034339142), new UnitPoint(-3.61694339812146E-07, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61694339812146E-07, 0.500000402996063), new UnitPoint(0.30769216607666, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769216607666, 0.500000402996063), new UnitPoint(0.30769216607666, 0.492308125564575))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769216607666, 0.492308125564575), new UnitPoint(-3.61694339812146E-07, 0.492308125564575))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61694339812146E-07, 0.492308125564575), new UnitPoint(-3.61694339812146E-07, 4.029960630203E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.61694339812146E-07, 4.029960630203E-07), new UnitPoint(0.49999963830566, 4.029960630203E-07))));
                    break;
                case 'F':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000043753052, 0.99999972796631), new UnitPoint(4.37530519814544E-07, 0.99999972796631))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.37530519814544E-07, 0.99999972796631), new UnitPoint(4.37530519814544E-07, 0.499999727966309))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.37530519814544E-07, 0.499999727966309), new UnitPoint(0.30769248846436, 0.499999727966309))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769248846436, 0.499999727966309), new UnitPoint(0.30769248846436, 0.492307390930176))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.30769248846436, 0.492307390930176), new UnitPoint(4.37530519814544E-07, 0.492307390930176))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.37530519814544E-07, 0.492307390930176), new UnitPoint(4.37530519814544E-07, -3.01836014016121E-07))));
                    break;
                case 'G':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999728637699, 0.74999972796631), 0.25, new UnitPoint(0.499999728637699, 0.74999972796631), new UnitPoint(-2.71362300630074E-07, 0.74999972796631), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.71362300630074E-07, 0.74999972796631), new UnitPoint(-2.71362300630074E-07, 0.249999727966309))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999728637699, 0.249999727966309), 0.25, new UnitPoint(-2.71362300630074E-07, 0.249999727966309), new UnitPoint(0.499999728637699, 0.249999727966309), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999728637699, 0.249999727966309), new UnitPoint(0.499999728637699, 0.403845872642517))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999728637699, 0.403845872642517), new UnitPoint(0.249999728637699, 0.403845872642517))));
                    break;
                case 'H':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.81707760230177E-07, 0.99999999333191), new UnitPoint(-2.81707760230177E-07, -6.66809096827592E-09))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.81707760230177E-07, 0.499999993331909), new UnitPoint(0.49999971829224, 0.499999993331909))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999971829224, -6.66809096827592E-09), new UnitPoint(0.49999971829224, 0.99999999333191))));
                    break;
                case 'I':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.58734130401217E-07, 2.70313262995536E-07), new UnitPoint(-3.58734130401217E-07, 1.00000032991791))));
                    break;
                case 'J':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999972241211, 0.249999727966309), 0.25, new UnitPoint(-2.77587889563335E-07, 0.249999727966309), new UnitPoint(0.49999972241211, 0.249999727966309), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999972241211, 0.249999727966309), new UnitPoint(0.49999972241211, 0.99999972796631))));
                    break;
                case 'K':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999955471802, 0.99999972796631), new UnitPoint(-4.45281980177015E-07, 0.507692005397797))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.45281980177015E-07, 0.507692005397797), new UnitPoint(-4.45281980177015E-07, 0.99999972796631))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.45281980177015E-07, 0.499999727966309), new UnitPoint(0.49999955471802, -3.01836014016121E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.45281980177015E-07, 0.499999727966309), new UnitPoint(-4.45281980177015E-07, -3.01836014016121E-07))));
                    break;
                case 'L':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.49078370093036E-07, 0.99999986064911), new UnitPoint(-1.49078370093036E-07, -1.3935089099304E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.49078370093036E-07, -1.3935089099304E-07), new UnitPoint(0.499999374084471, -1.3935089099304E-07))));
                    break;
                case 'M':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999865966801, 1.37630462970773E-07), new UnitPoint(0.499999865966801, 1.00000007802582))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999865966801, 1.00000007802582), new UnitPoint(0.249999865966801, 1.37630462970773E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999865966801, 1.37630462970773E-07), new UnitPoint(-1.3403319876204E-07, 1.00000007802582))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3403319876204E-07, 1.00000007802582), new UnitPoint(-1.3403319876204E-07, 1.37630462970773E-07))));
                    break;
                case 'N':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-8.51440393745406E-08, -1.3935089099304E-07), new UnitPoint(-8.51440393745406E-08, 0.99999986064911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-8.51440393745406E-08, 0.99999986064911), new UnitPoint(0.499999914855961, -1.3935089099304E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999914855961, -1.3935089099304E-07), new UnitPoint(0.499999914855961, 0.99999986064911))));
                    break;
                case 'O':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001537476, 0.249999727966309), 0.25, new UnitPoint(1.53747599540566E-07, 0.249999727966309), new UnitPoint(0.5000001537476, 0.249999727966309), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001537476, 0.249999727966309), new UnitPoint(0.5000001537476, 0.74999972796631))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001537476, 0.74999972796631), 0.25, new UnitPoint(0.5000001537476, 0.74999972796631), new UnitPoint(1.53747599540566E-07, 0.74999972796631), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.53747599540566E-07, 0.74999972796631), new UnitPoint(1.53747599540566E-07, 0.249999727966309))));
                    break;
                case 'P':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.63378899695499E-07, 0.500000402996063), new UnitPoint(0.2499995366211, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995366211, 0.75000046260071), 0.25, new UnitPoint(0.2499995366211, 0.50000046260071), new UnitPoint(0.2499995366211, 1.00000046260071), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2499995366211, 1.00000034339142), new UnitPoint(-4.63378899695499E-07, 1.00000034339142))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.63378899695499E-07, 1.00000034339142), new UnitPoint(-4.63378899695499E-07, 4.029960630203E-07))));
                    break;
                case 'Q':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000172180201, 0.249999860649109), 0.25, new UnitPoint(0.432132415703196, 0.0787461136265098), new UnitPoint(0.500000172180201, 0.249999860649109), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000172180201, 0.249999860649109), new UnitPoint(0.500000172180201, 0.74999986064911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000172180201, 0.74999986064911), 0.25, new UnitPoint(0.500000172180201, 0.74999986064911), new UnitPoint(1.72180200763705E-07, 0.74999986064911), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.72180200763705E-07, 0.74999986064911), new UnitPoint(1.72180200763705E-07, 0.249999860649109))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000172180201, 0.249999860649109), 0.25, new UnitPoint(1.72180200763705E-07, 0.249999860649109), new UnitPoint(0.426776867476837, 0.0732231653524721), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4267770581665, 0.073223153476715), new UnitPoint(0.500000172180201, -1.3935089099304E-07))));
                    break;
                case 'R':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000446166998, 4.029960630203E-07), new UnitPoint(0.250000446166998, 0.492308125564575))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000446166998, 0.492308125564575), new UnitPoint(0.0076927832030993, 0.492308125564575))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076927832030993, 0.492308125564575), new UnitPoint(0.0076927832030993, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076927832030993, 0.500000402996063), new UnitPoint(0.250000446166998, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000446166998, 0.75000046260071), 0.25, new UnitPoint(0.250000446166998, 0.50000046260071), new UnitPoint(0.250000446166998, 1.00000046260071), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000446166998, 1.00000034339142), new UnitPoint(4.46166998457898E-07, 1.00000034339142))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.46166998457898E-07, 1.00000034339142), new UnitPoint(4.46166998457898E-07, 4.029960630203E-07))));
                    break;
                case 'S':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499998153687, 0.74999959528351), 0.25, new UnitPoint(0.4999998153687, 0.74999959528351), new UnitPoint(0.2499998153687, 0.49999959528351), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(new UnitPoint(0.2499998153687, 0.249999535678864), 0.25, new UnitPoint(0.2499998153687, 0.499999535678864), new UnitPoint(-1.84631300470528E-07, 0.249999535678864), CommonEnums.eArc3PDirection.kCW)));
                    break;
                case 'T':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000002723389, 0.99999959528351), new UnitPoint(2.7233889987599E-07, 0.99999959528351))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.7233889987599E-07, 0.99999959528351), new UnitPoint(2.7233889987599E-07, 0.99230725824738))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.7233889987599E-07, 0.99230725824738), new UnitPoint(0.2500002723389, 0.99230725824738))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500002723389, 0.99230725824738), new UnitPoint(0.2500002723389, -4.64321135984491E-07))));
                    break;
                case 'U':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.88769499540354E-07, 1.00000032991791), new UnitPoint(-4.88769499540354E-07, 0.250000270313263))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995112305, 0.250000270313263), 0.25, new UnitPoint(-4.88769499540354E-07, 0.250000270313263), new UnitPoint(0.4999995112305, 0.250000270313263), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999985575562, 0.250000270313263), new UnitPoint(0.4999985575562, 1.00000032991791))));
                    break;
                case 'V':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.10339399792292E-07, 0.99999972796631), new UnitPoint(0.2499995896606, -3.01836014016121E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2499995896606, -3.01836014016121E-07), new UnitPoint(0.500000543335, 0.99999972796631))));
                    break;
                case 'W':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.07714800587655E-07, 0.99999986064911), new UnitPoint(0.125000407714801, -1.3935089099304E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000407714801, -1.3935089099304E-07), new UnitPoint(0.250000407714801, 0.99999986064911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000407714801, 0.99999986064911), new UnitPoint(0.375000407714801, -1.3935089099304E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.375000407714801, -1.3935089099304E-07), new UnitPoint(0.500000407714801, 0.99999986064911))));
                    break;
                case 'X':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-7.56836016080342E-08, -3.01836014016121E-07), new UnitPoint(0.499999924316398, 0.99999972796631))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-7.56836016080342E-08, 0.99999972796631), new UnitPoint(0.499999924316398, -3.01836014016121E-07))));
                    break;
                case 'Y':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999886474598, 1.00000034339142), new UnitPoint(0.254299050293, 0.50860069758606))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254299050293, 0.50860069758606), new UnitPoint(0.00687969299319846, 1.00344048506927))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00687969299319846, 1.00344048506927), new UnitPoint(-1.13525402412051E-07, 1.00000034339142))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.13525402412051E-07, 1.00000034339142), new UnitPoint(0.249999886474598, 0.500000402996063))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999886474598, 0.500000402996063), new UnitPoint(0.249999886474598, 4.029960630203E-07))));
                    break;
                case 'Z':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999892822302, -1.3935089099304E-07), new UnitPoint(-1.07177697827865E-07, -1.3935089099304E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.07177697827865E-07, -1.3935089099304E-07), new UnitPoint(0.499999892822302, 0.99999986064911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999892822302, 0.99999986064911), new UnitPoint(-1.07177697827865E-07, 0.99999986064911))));
                    break;
                case '[':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.984616), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.242307, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.242307, 0.984616), new UnitPoint(0.0, 0.984616))));
                    break;
                case '\\':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.41404609680176, 2.40693092300875E-07), new UnitPoint(-1.90734859017994E-07, 1.00000016618729))));
                    break;
                case ']':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.984615), new UnitPoint(0.242308, 0.984615))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.242308, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.242308, 0.984615), new UnitPoint(0.242308, 0.0))));
                    break;
                case '^':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12649, 0.37947), new UnitPoint(0.25298, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12649, 0.37947), new UnitPoint(0.0, 0.0))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.6));
                    });
                    break;
                case '_':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.72070296350557E-07, -3.90972136998791E-07), new UnitPoint(0.499999627929704, -3.90972136998791E-07))));
                    break;
                case '`':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.06002, 0.93998))));
                    break;
                case 'a':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000000046387, -1.46408080992089E-07), new UnitPoint(0.5000000046387, 0.442307564239502))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500000046387, 0.442307564239502), 0.25, new UnitPoint(0.5000000046387, 0.442307564239502), new UnitPoint(4.63870009070888E-09, 0.442307564239502), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.63870009070888E-09, 0.442307564239502), new UnitPoint(4.63870009070888E-09, 0.249999853591919))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500000046387, 0.249999853591919), 0.25, new UnitPoint(4.63870009070888E-09, 0.249999853591919), new UnitPoint(0.5000000046387, 0.249999853591919), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'b':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.83203100082119E-07, 0.9999997780838), new UnitPoint(2.83203100082119E-07, 0.249999837688446))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500002832031, 0.249999837688446), 0.25, new UnitPoint(2.83203100082119E-07, 0.249999837688446), new UnitPoint(0.5000002832031, 0.249999837688446), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000002832031, 0.249999837688446), new UnitPoint(0.5000002832031, 0.442307548336029))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500002832031, 0.442307548336029), 0.25, new UnitPoint(0.5000002832031, 0.442307548336029), new UnitPoint(2.83203100082119E-07, 0.442307548336029), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'c':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999700683603, 0.442307359592438), 0.25, new UnitPoint(0.499999700683603, 0.442307359592438), new UnitPoint(-2.99316397445182E-07, 0.442307359592438), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.99316397445182E-07, 0.442307359592438), new UnitPoint(-2.99316397445182E-07, 0.249999648944855))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999700683603, 0.249999648944855), 0.25, new UnitPoint(-2.99316397445182E-07, 0.249999648944855), new UnitPoint(0.499999700683603, 0.249999648944855), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'd':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999965405273, 0.442307564239502), 0.25, new UnitPoint(0.49999965405273, 0.442307564239502), new UnitPoint(-3.4594726994186E-07, 0.442307564239502), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.4594726994186E-07, 0.442307564239502), new UnitPoint(-3.4594726994186E-07, 0.249999853591919))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999965405273, 0.249999853591919), 0.25, new UnitPoint(-3.4594726994186E-07, 0.249999853591919), new UnitPoint(0.49999965405273, 0.249999853591919), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999965405273, 0.249999853591919), new UnitPoint(0.49999965405273, 0.99999985359192))));
                    break;
                case 'e':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.54541019981025E-07, 0.34615363741684), new UnitPoint(0.50000015454102, 0.34615363741684))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000015454102, 0.34615363741684), new UnitPoint(0.50000015454102, 0.442307492740631))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000015454102, 0.442307492740631), 0.25, new UnitPoint(0.50000015454102, 0.442307492740631), new UnitPoint(1.54541019981025E-07, 0.442307492740631), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.54541019981025E-07, 0.442307492740631), new UnitPoint(1.54541019981025E-07, 0.249999782093048))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000015454102, 0.249999782093048), 0.25, new UnitPoint(1.54541019981025E-07, 0.249999782093048), new UnitPoint(0.50000015454102, 0.249999782093048), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'f':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000037963867, 0.8749997780838), 0.125, new UnitPoint(0.25000037963867, 0.9999997780838), new UnitPoint(0.12500037963867, 0.8749997780838), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12500037963867, 0.8749997780838), new UnitPoint(0.12500037963867, 0.69999982576752))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12500037963867, 0.69999982576752), new UnitPoint(0.13269462402344, 0.69230748873138))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.13269462402344, 0.69230748873138), new UnitPoint(0.25000037963867, 0.69230748873138))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25000037963867, 0.69230748873138), new UnitPoint(0.25000037963867, 0.69999982576752))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25000037963867, 0.69999982576752), new UnitPoint(3.79638670278126E-07, 0.69999982576752))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.79638670278126E-07, 0.69999982576752), new UnitPoint(3.79638670278126E-07, 0.69230748873138))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.79638670278126E-07, 0.69230748873138), new UnitPoint(0.12500037963867, 0.69230748873138))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12500037963867, 0.69230748873138), new UnitPoint(0.12500037963867, -1.6231155403057E-07))));
                    break;
                case 'g':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999987329102, 0.249999550340652), 0.25, new UnitPoint(0.24999987329102, -4.49659347978582E-07), new UnitPoint(0.49999987329102, 0.249999550340652), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999987329102, 0.249999550340652), new UnitPoint(0.49999987329102, 0.749999580142975))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999987329102, 0.749999580142975), 0.25, new UnitPoint(0.49999987329102, 0.749999580142975), new UnitPoint(-1.26708980197066E-07, 0.749999580142975), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.26708980197066E-07, 0.749999580142975), new UnitPoint(-1.26708980197066E-07, 0.557691869495392))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999987329102, 0.557691869495392), 0.25, new UnitPoint(-1.26708980197066E-07, 0.557691869495392), new UnitPoint(0.49999987329102, 0.557691869495392), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'h':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999972167969, -1.46408080992089E-07), new UnitPoint(0.49999972167969, 0.442307564239502))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999972167969, 0.442307564239502), 0.25, new UnitPoint(0.49999972167969, 0.442307564239502), new UnitPoint(-2.7832030990993E-07, 0.442307564239502), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.7832030990993E-07, -1.46408080992089E-07), new UnitPoint(-2.7832030990993E-07, 0.99999985359192))));
                    break;
                case 'i':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.02392580028743E-07, 0.703623492740631), new UnitPoint(4.55739746101358E-05, 4.06526566021359E-07))));
                    break;
                case 'j':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(1.61621089844743E-07, 0.125000158098221), 0.125, new UnitPoint(1.61621089844743E-07, 1.58098220987002E-07), new UnitPoint(0.12500016162109, 0.125000158098221), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.12500016162109, 0.125000158098221), new UnitPoint(0.12500016162109, 1.0000001282959))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'k':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999965380859, 0.6923075642395), new UnitPoint(-3.46191409761332E-07, 0.507692190628052))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.46191409761332E-07, 0.507692190628052), new UnitPoint(-3.46191409761332E-07, 0.99999985359192))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.46191409761332E-07, 0.499999853591919), new UnitPoint(0.49999965380859, -1.46408080992089E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.46191409761332E-07, 0.499999853591919), new UnitPoint(-3.46191409761332E-07, -1.46408080992089E-07))));
                    break;
                case 'l':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.47900389385813E-07, -2.33810425021019E-07), new UnitPoint(3.47900389385813E-07, 0.99999976618958))));
                    break;
                case 'm':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49230559301758, -1.30504608009119E-07), new UnitPoint(0.49230559301758, 0.565384495883942))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.36730559301758, 0.565384495883942), 0.125, new UnitPoint(0.49230559301758, 0.565384495883942), new UnitPoint(0.24230559301758, 0.565384495883942), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24230559301758, 0.565384495883942), new UnitPoint(0.24230559301758, -1.30504608009119E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24230559301758, -1.30504608009119E-07), new UnitPoint(0.24999983740234, -1.30504608009119E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24999983740234, -1.30504608009119E-07), new UnitPoint(0.24999983740234, 0.565384495883942))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.12499983740234, 0.565384495883942), 0.125, new UnitPoint(0.24999983740234, 0.565384495883942), new UnitPoint(-1.6259765978077201E-07, 0.565384495883942), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.6259765978077201E-07, 0.565384495883942), new UnitPoint(-1.6259765978077201E-07, -1.30504608009119E-07))));
                    break;
                case 'n':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25000041748047, -1.46408080992089E-07), new UnitPoint(0.25000041748047, 0.565384479980469))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.12500041748047, 0.565384479980469), 0.125, new UnitPoint(0.25000041748047, 0.565384479980469), new UnitPoint(4.17480469749876E-07, 0.565384479980469), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.17480469749876E-07, 0.565384479980469), new UnitPoint(4.17480469749876E-07, -1.46408080992089E-07))));
                    break;
                case 'o':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999964331055, 0.250000012493134), 0.25, new UnitPoint(-3.56689449532155E-07, 0.250000012493134), new UnitPoint(0.49999964331055, 0.250000012493134), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999964331055, 0.250000012493134), new UnitPoint(0.49999964331055, 0.442307723140717))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999964331055, 0.442307723140717), 0.25, new UnitPoint(0.49999964331055, 0.442307723140717), new UnitPoint(-3.56689449532155E-07, 0.442307723140717), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.56689449532155E-07, 0.442307723140717), new UnitPoint(-3.56689449532155E-07, 0.250000012493134))));
                    break;
                case 'p':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000306396482, 0.557692766189575), 0.25, new UnitPoint(3.06396481519755E-07, 0.557692766189575), new UnitPoint(0.500000306396482, 0.557692766189575), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000306396501, 0.557692766189575), new UnitPoint(0.500000306396501, 0.750000476837158))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000306396482, 0.750000476837158), 0.25, new UnitPoint(0.500000306396482, 0.750000476837158), new UnitPoint(3.06396481519755E-07, 0.750000476837158), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.06396481519755E-07, 0.750000476837158), new UnitPoint(3.06396481519755E-07, 4.4900130546921E-07))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'q':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999708984399, 2.15155720701549E-07), new UnitPoint(0.499999708984399, 0.750000243095398))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999708984399, 0.750000243095398), 0.25, new UnitPoint(0.499999708984399, 0.750000243095398), new UnitPoint(-2.91015600950573E-07, 0.750000243095398), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.91015600950573E-07, 0.750000243095398), new UnitPoint(-2.91015600950573E-07, 0.557692532447815))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999708984399, 0.557692532447815), 0.25, new UnitPoint(-2.91015600950573E-07, 0.557692532447815), new UnitPoint(0.499999708984399, 0.557692532447815), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'r':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000071533199, 0.442307243095398), 0.25, new UnitPoint(0.250000071533199, 0.692307243095398), new UnitPoint(7.15331989198376E-08, 0.442307243095398), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(7.15331989198376E-08, 0.442307243095398), new UnitPoint(7.15331989198376E-08, -4.67552185023923E-07))));
                    break;
                case 's':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.1730766838379, 0.173076894176483), 0.173076927661896, new UnitPoint(-2.43823995660364E-07, 0.173076894176483), new UnitPoint(0.1730766838379, 0.346153821838379), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.1730766838379, 0.519230749500275), 0.173076927661896, new UnitPoint(0.346153611499796, 0.519230749500275), new UnitPoint(0.1730766838379, 0.346153821838379), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 't':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1250001203613, 0.99999996643829), new UnitPoint(0.1250001203613, 0.69999989491272))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1250001203613, 0.69999989491272), new UnitPoint(0.1326905500488, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1326905500488, 0.69230767708588), new UnitPoint(0.2500001203613, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500001203613, 0.69230767708588), new UnitPoint(0.2500001203613, 0.69999989491272))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500001203613, 0.69999989491272), new UnitPoint(1.20361299593696E-07, 0.69999989491272))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.20361299593696E-07, 0.69999989491272), new UnitPoint(1.20361299593696E-07, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.20361299593696E-07, 0.69230767708588), new UnitPoint(0.1250001203613, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1250001203613, 0.69230767708588), new UnitPoint(0.1250001203613, 0.124999936635971))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001203613, 0.124999936635971), 0.125, new UnitPoint(0.1250001203613, 0.124999936635971), new UnitPoint(0.2500001203613, -6.33640289682269E-08), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'u':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.51806599852011E-07, 0.69230799186707), new UnitPoint(-3.51806599852011E-07, 0.250000340824127))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499996481934, 0.250000340824127), 0.25, new UnitPoint(-3.51806599852011E-07, 0.250000340824127), new UnitPoint(0.4999996481934, 0.250000340824127), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999996481934, 0.250000340824127), new UnitPoint(0.4999996481934, 0.69230799186707))));
                    break;
                case 'v':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.49022988896286E-08, 0.69230768989563), new UnitPoint(0.249999975097701, 9.05036900977763E-09))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999975097701, 9.05036900977763E-09), new UnitPoint(0.499999975097701, 0.69230768989563))));
                    break;
                case 'w':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.11523400853275E-07, 0.69230767708588), new UnitPoint(0.125000311523401, -6.33640289682269E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000311523401, -6.33640289682269E-08), new UnitPoint(0.250000311523401, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000311523401, 0.69230767708588), new UnitPoint(0.375000311523401, -6.33640289682269E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.375000311523401, -6.33640289682269E-08), new UnitPoint(0.500000311523401, 0.69230767708588))));
                    break;
                case 'x':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001635742, 0.69230754506683), new UnitPoint(1.63574199518735E-07, -1.65580750000061E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001635742, -1.65580750000061E-07), new UnitPoint(1.63574199518735E-07, 0.69230754506683))));
                    break;
                case 'y':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999704345699, 0.69230767708588), new UnitPoint(0.254745187744099, 0.352722909267426))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254745187744099, 0.352722909267426), new UnitPoint(0.00623673437499939, 0.6968114040451))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623673437499939, 0.6968114040451), new UnitPoint(-2.95654301041282E-07, 0.69230767708588))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.95654301041282E-07, 0.69230767708588), new UnitPoint(0.249999704345699, 0.34615376215744))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999704345699, 0.34615376215744), new UnitPoint(0.249999704345699, -6.33640289682269E-08))));
                    break;
                case 'z':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999748535199, 2.3047637898177E-07), new UnitPoint(-2.51464800982149E-07, 2.3047637898177E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.51464800982149E-07, 2.3047637898177E-07), new UnitPoint(0.499999748535199, 0.69230794112396))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999748535199, 0.69230794112396), new UnitPoint(-2.51464800982149E-07, 0.69230794112396))));
                    break;
                case '{':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.355708, 0.496739), 0.185506, new UnitPoint(0.357238, 0.682239), new UnitPoint(0.170343, 0.489515), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.355708, 0.185506), 0.185506, new UnitPoint(0.170343, 0.19273), new UnitPoint(0.357238, 6E-06), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.139597, 0.488317), 0.030769, new UnitPoint(0.167043, 0.474408), new UnitPoint(0.170343, 0.489515), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.139597, 0.193929), 0.030769, new UnitPoint(0.170343, 0.19273), new UnitPoint(0.167043, 0.207837), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(-0.062442, 0.091545), 0.257269, new UnitPoint(0.167044, 0.207836), new UnitPoint(0.0, 0.341122), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(-0.062442, 0.590698), 0.257269, new UnitPoint(0.0, 0.341122), new UnitPoint(0.167044, 0.474408), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '|':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.848814), new UnitPoint(0.0, 0.0))));
                    break;
                case '}':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.00153, 0.496739), 0.185506, new UnitPoint(0.186895, 0.489515), new UnitPoint(0.0, 0.682239), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.00153, 0.185506), 0.185506, new UnitPoint(0.0, 6E-06), new UnitPoint(0.186895, 0.19273), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217641, 0.488317), 0.030769, new UnitPoint(0.186896, 0.489515), new UnitPoint(0.190195, 0.474408), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217641, 0.193929), 0.030769, new UnitPoint(0.190195, 0.207837), new UnitPoint(0.186896, 0.19273), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.41968, 0.091545), 0.257269, new UnitPoint(0.357238, 0.341122), new UnitPoint(0.190194, 0.207836), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.41968, 0.590698), 0.257269, new UnitPoint(0.190194, 0.474408), new UnitPoint(0.357238, 0.341122), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '~':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25, 0.0), 0.25, new UnitPoint(0.441511, 0.160697), new UnitPoint(0.0, 0.0), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.633011, 0.321423), 0.25, new UnitPoint(0.4415, 0.160726), new UnitPoint(0.883011, 0.321423), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.25));
                    });
                    break;
            }
            return list;
        }

        private static IEnumerable<IDrawObject> smethod_3(char char_0)
        {
            List<IDrawObject> list = new();
            switch (char_0)
            {
                case '!':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.046155, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046155, 0.0), new UnitPoint(0.046155, 0.046155))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046155, 0.046155), new UnitPoint(0.0, 0.046155))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.046155), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.026218, 0.634433), new UnitPoint(0.026218, 0.084433))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.018536, 0.634433), new UnitPoint(0.018536, 0.084433))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.018536, 0.634433), new UnitPoint(0.026218, 0.634433))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.2));
                    });
                    break;
                case '"':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.915119))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1, 1.0), new UnitPoint(0.1, 0.915119))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.00769, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769, 1.0), new UnitPoint(0.00769, 0.915119))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.1, 1.0), new UnitPoint(0.10769, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.10769, 1.0), new UnitPoint(0.10769, 0.915119))));
                    break;
                case '#':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.785885, 0.778911), new UnitPoint(0.862784, 1.066))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.794421, 0.778911), new UnitPoint(0.870784, 1.064))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.794421, 0.778911), new UnitPoint(1.0, 0.778911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.792278, 0.770911), new UnitPoint(1.0, 0.770911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.305885, 0.778911), new UnitPoint(0.382784, 1.066))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.314421, 0.778911), new UnitPoint(0.390784, 1.064))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.770911), new UnitPoint(0.303742, 0.770911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.778911), new UnitPoint(0.305885, 0.778911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.314421, 0.778911), new UnitPoint(0.785885, 0.778911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.577784, 0.002), new UnitPoint(0.655171, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.585784, 0.0), new UnitPoint(0.663707, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.665849, 0.298911), new UnitPoint(0.792278, 0.770911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.663707, 0.290911), new UnitPoint(1.0, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.665849, 0.298911), new UnitPoint(1.0, 0.298911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.097784, 0.002), new UnitPoint(0.175171, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.177314, 0.298911), new UnitPoint(0.303742, 0.770911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.105784, 0.0), new UnitPoint(0.183707, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.298911), new UnitPoint(0.177314, 0.298911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.290911), new UnitPoint(0.175171, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.183707, 0.290911), new UnitPoint(0.655171, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.298911), new UnitPoint(0.0, 0.290911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.778911), new UnitPoint(0.0, 0.770911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.0, 0.290911), new UnitPoint(1.0, 0.298911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.0, 0.770911), new UnitPoint(1.0, 0.778911))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.862784, 1.066), new UnitPoint(0.870784, 1.064))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.382784, 1.066), new UnitPoint(0.390784, 1.064))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.577784, 0.002), new UnitPoint(0.585784, 0.0))));
                    break;
                case '$':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.802308), 0.25, new UnitPoint(0.253713, 1.052276), new UnitPoint(0.253708, 0.552339), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.302308), 0.25, new UnitPoint(0.007692, 0.302308), new UnitPoint(0.25364, 0.052341), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.302308), 0.257692, new UnitPoint(0.0, 0.302308), new UnitPoint(0.253639, 0.044647), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.302308), 0.257692, new UnitPoint(0.26174, 0.044647), new UnitPoint(0.261704, 0.559969), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.007692, 0.302308), new UnitPoint(0.0, 0.302308))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692, 0.802308), new UnitPoint(0.5, 0.802308))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.261706, 1.044582), new UnitPoint(0.261704, 0.559969))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.253708, 0.552339), new UnitPoint(0.25364, 0.052341))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.802308), 0.242308, new UnitPoint(0.5, 0.802308), new UnitPoint(0.261706, 1.044582), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692, 0.802308), 0.25, new UnitPoint(0.507692, 0.802308), new UnitPoint(0.261713, 1.052275), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.253639, 0.044647), new UnitPoint(0.253692, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.261741, 0.044647), new UnitPoint(0.261692, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.253713, 1.052276), new UnitPoint(0.253692, 1.09))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.261713, 1.052275), new UnitPoint(0.261692, 1.09))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.253692, 1.09), new UnitPoint(0.261692, 1.09))));
                    break;
                case '%':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50688, 1.0), new UnitPoint(0.00688, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 1.003439), new UnitPoint(0.0, 0.003439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50688, 1.0), new UnitPoint(0.5, 1.003439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.376605, 0.319176), new UnitPoint(0.422756, 0.319176))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.422756, 0.319176), new UnitPoint(0.422756, 0.365331))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.422756, 0.365331), new UnitPoint(0.376605, 0.365331))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.376605, 0.365331), new UnitPoint(0.376605, 0.319176))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.094595, 0.725957), new UnitPoint(0.140747, 0.725957))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.140747, 0.725957), new UnitPoint(0.140747, 0.77211))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.140747, 0.772111), new UnitPoint(0.094595, 0.772111))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.094595, 0.772111), new UnitPoint(0.094595, 0.725957))));
                    break;
                case '&':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.323129), 0.316155, new UnitPoint(0.323845, 0.639284), new UnitPoint(0.257698, 0.632287), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.323129), 0.316155, new UnitPoint(0.616412, 0.203301), new UnitPoint(0.627763, 0.410236), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.697701, 0.100076), new UnitPoint(0.700691, 0.102496))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.697701, 0.100076), new UnitPoint(0.694711, 0.097656))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.82313), 0.183845, new UnitPoint(0.323845, 0.639285), new UnitPoint(0.195217, 0.691777), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.195217, 0.691776), new UnitPoint(0.243786, 0.636922))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.61851, 0.188786), new UnitPoint(0.694711, 0.097656))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257698, 0.632287), new UnitPoint(0.616408, 0.203292))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.621967, 0.196643), new UnitPoint(0.700691, 0.102496))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.323129), 0.323845, new UnitPoint(0.621967, 0.196643), new UnitPoint(0.635156, 0.412355), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.323129), 0.323845, new UnitPoint(0.243786, 0.636923), new UnitPoint(0.292155, 0.000839), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.323845, 0.323129), 0.323845, new UnitPoint(0.345363, 0.0), new UnitPoint(0.618538, 0.188848), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.627763, 0.410236), new UnitPoint(0.635156, 0.412354))));
                    break;
                case '\'':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.915118))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.00769, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769, 1.0), new UnitPoint(0.00769, 0.915118))));
                    break;
                case '(':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.361243, 0.260763), 0.353553, new UnitPoint(0.111243, 0.510763), new UnitPoint(0.111243, 0.010763), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.361243, 0.260763), 0.361243, new UnitPoint(0.111243, 0.521525), new UnitPoint(0.111245, 0.0), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.111243, 0.521525), new UnitPoint(0.111243, 0.510763))));
                    break;
                case ')':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(-0.249999, 0.260763), 0.353553, new UnitPoint(1E-06, 0.010763), new UnitPoint(1E-06, 0.510763), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(-0.249999, 0.260763), 0.361243, new UnitPoint(0.0, 0.0), new UnitPoint(1E-06, 0.521525), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1E-06, 0.521525), new UnitPoint(1E-06, 0.510763))));
                    break;
                case '*':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.067497, 0.43035), new UnitPoint(0.24, 0.257846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.26, 0.249846), new UnitPoint(0.432497, 0.07735))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254, 0.263846), new UnitPoint(0.424223, 0.434069))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.073497, 0.43635), new UnitPoint(0.246, 0.263847))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.070223, 0.080069), new UnitPoint(0.24, 0.249846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254, 0.243847), new UnitPoint(0.426497, 0.07135))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254, 0.0), new UnitPoint(0.254, 0.243847))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.246, 0.0), new UnitPoint(0.246, 0.243846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.246, 0.263847), new UnitPoint(0.246, 0.508))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254, 0.263846), new UnitPoint(0.254, 0.508))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.076223, 0.074069), new UnitPoint(0.246, 0.243846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.26, 0.257846), new UnitPoint(0.430223, 0.428069))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.257846), new UnitPoint(0.26, 0.257846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24, 0.257846), new UnitPoint(0.0, 0.257846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.24, 0.249846), new UnitPoint(0.0, 0.249846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.249846), new UnitPoint(0.26, 0.249846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.067497, 0.43035), new UnitPoint(0.073497, 0.43635))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.246, 0.508), new UnitPoint(0.254, 0.508))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.424223, 0.434069), new UnitPoint(0.430223, 0.428069))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.257846), new UnitPoint(0.5, 0.249846))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.432497, 0.07735), new UnitPoint(0.426497, 0.07135))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.070223, 0.080069), new UnitPoint(0.076223, 0.074069))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.257846), new UnitPoint(0.0, 0.249846))));
                    break;
                case '+':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257694177246101, 0.507692551895142), new UnitPoint(0.257694177246101, 0.261538720413208))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999999328613, 0.261538720413208), new UnitPoint(0.257694177246101, 0.261538720413208))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2423095031738, 0.507692551895142), new UnitPoint(0.2423095031738, 0.261538720413208))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-6.71386999329116E-08, 0.261538720413208), new UnitPoint(0.2423095031738, 0.261538720413208))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-6.71386999329116E-08, 0.246154105945587), new UnitPoint(0.2423095031738, 0.246154105945587))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2423095031738, 2.44661331028073E-07), new UnitPoint(0.2423095031738, 0.246154105945587))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257694177246101, 0.507692551895142), new UnitPoint(0.2423095031738, 0.507692551895142))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-6.71386999329116E-08, 0.246154105945587), new UnitPoint(-6.71386999329116E-08, 0.261538720413208))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999999328613, 0.261538720413208), new UnitPoint(0.4999999328613, 0.246154105945587))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257694177246101, 2.44661331028073E-07), new UnitPoint(0.257694177246101, 0.246154105945587))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257694177246101, 0.246154105945587), new UnitPoint(0.4999999328613, 0.246154105945587))));
                    break;
                case ',':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0471952700195004, -2.27239608963092E-07), new UnitPoint(0.0856588625487973, 0.076922845098495))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.050659015136695, 0.164120357486725), new UnitPoint(-1.645508049819E-07, 0.139212381097794))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.645508049819E-07, 0.139212381097794), new UnitPoint(0.021644427734401, 0.095009606334686))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.021644427734401, 0.095009606334686), new UnitPoint(0.0660932802733996, 0.116049956533432))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0660932802733996, 0.116049956533432), new UnitPoint(0.0856588625487973, 0.076922845098495))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.050659015136695, 0.164120357486725), new UnitPoint(0.0942571901854947, 0.076922845098495))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0942571901854947, 0.076922845098495), new UnitPoint(0.055797412353499, -2.27239608963092E-07))));
                    break;
                case '-':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.89160199176786E-07, 4.23202515031917E-07), new UnitPoint(0.500000389160199, 4.23202515031917E-07))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.25));
                    });
                    break;
                case '.':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(8.93554954473075E-08, 4.85517501980226E-07), new UnitPoint(0.0461541115722994, 4.85517501980226E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461541115722994, 4.85517501980226E-07), new UnitPoint(0.0461541115722994, 0.046154328920364))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461541115722994, 0.046154328920364), new UnitPoint(8.93554954473075E-08, 0.046154328920364))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(8.93554954473075E-08, 0.046154328920364), new UnitPoint(8.93554954473075E-08, 4.85517501980226E-07))));
                    break;
                case '/':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50688, 1.0), new UnitPoint(0.00688, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 1.003439), new UnitPoint(0.0, 0.003439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50688, 1.0), new UnitPoint(0.5, 1.003439))));
                    break;
                case '0':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.153846636139871, 2.31484412971383E-07), new UnitPoint(0.346153154694573, 2.31484412971383E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999895417172, 0.153846376160622), new UnitPoint(0.499999895417172, 0.8461540868082))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.346153154694573, 1.00000023148441), new UnitPoint(0.153846636139871, 1.00000023148441))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.04582827731292E-07, 0.8461540868082), new UnitPoint(-1.04582827731292E-07, 0.153846376160622))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846636139871, 0.153846376160622), 0.15384615957737, new UnitPoint(4.76562501461331E-07, 0.153846376160622), new UnitPoint(0.153846636139871, 2.1658325199958E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346153154694573, 0.153846376160622), 0.15384615957737, new UnitPoint(0.346153154694573, 2.1658325199958E-07), new UnitPoint(0.499999314271943, 0.153846376160622), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346153154694573, 0.8461540868082), 0.15384615957737, new UnitPoint(0.499999314271943, 0.8461540868082), new UnitPoint(0.346153154694573, 1.00000024638557), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846636139871, 0.8461540868082), 0.15384615957737, new UnitPoint(0.153846636139871, 1.00000024638557), new UnitPoint(4.76562501461331E-07, 0.8461540868082), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '1':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.17358396731515E-07, 0.74999955019379), new UnitPoint(0.0054401756591993, 0.74456026873016))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.242308080322299, 0.98142865023041), new UnitPoint(0.242308080322299, -4.79608535997045E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.242308080322299, 0.98142865023041), new UnitPoint(0.0054401756591993, 0.74456026873016))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000417358397, 0.9999994309845), new UnitPoint(0.250000417358397, -4.79608535997045E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000417358397, 0.9999994309845), new UnitPoint(4.17358396731515E-07, 0.74999955019379))));
                    break;
                case '2':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2630236646729, 0.74308468778992), 0.25, new UnitPoint(0.439800359969539, 0.566307992493283), new UnitPoint(0.0130236646729003, 0.74308468778992), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2630236646729, 0.74308468778992), 0.24230769276619, new UnitPoint(0.434004428835205, 0.571391367418542), new UnitPoint(0.0207159719067107, 0.74308468778992), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4397986433105, 0.566308040222168), new UnitPoint(0.00610761853029729, 3.46502304016116E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00610761853029729, 3.46502304016116E-07), new UnitPoint(0.506107618530297, 3.46502304016116E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0130236646729003, 0.74308468778992), new UnitPoint(0.0207160017089976, 0.74308468778992))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.434004118164101, 0.571391422351837), new UnitPoint(2.88207999687984E-07, 0.00467737396621698))));
                    break;
                case '3':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.52294900807237E-07, 0.161538470952034), new UnitPoint(0.00769198474120003, 0.161538470952034))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769198474120003, 0.85384621140194), new UnitPoint(-3.52294900807237E-07, 0.85384621140194))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.516173964111299, 0.161538470952034), new UnitPoint(0.516173964111299, 0.346153874365806))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.516173964111299, 0.661538441149711), new UnitPoint(0.516173964111299, 0.85384621140194))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.3546367937012, 1.01538457390499), new UnitPoint(0.161538725463899, 1.01538457390499))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.3546367937012, 1.00769223686886), new UnitPoint(0.161538725463899, 1.00769223686886))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.161538725463899, 0.007692326275825), new UnitPoint(0.3546367937012, 0.007692326275825))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.508481627075199, 0.161538470952034), new UnitPoint(0.508481627075199, 0.346153874365806))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.3546367937012, 0.500000019042015), new UnitPoint(0.258481627075199, 0.500000019042015))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.3546367937012, 0.507692296473503), new UnitPoint(0.258481627075199, 0.507692296473503))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.508481627075199, 0.661538441149711), new UnitPoint(0.508481627075199, 0.85384621140194))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.258481627075199, 0.507692296473503), new UnitPoint(0.258481627075199, 0.500000019042015))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.161538725463899, 0.161538470952034), 0.16153846681118, new UnitPoint(2.58652718798658E-07, 0.161538470952034), new UnitPoint(0.161538725463899, 4.14085399302877E-09), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.346153874365806), 0.16153846681118, new UnitPoint(0.51617526051238, 0.346153874365808), new UnitPoint(0.389676931936666, 0.503846185440716), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.661538441149711), 0.16153846681118, new UnitPoint(0.389676889940663, 0.503846120743054), new UnitPoint(0.51617526051238, 0.661538441149711), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.161538470952034), 0.16153846681118, new UnitPoint(0.3546367937012, 4.14085399302877E-09), new UnitPoint(0.51617526051238, 0.161538470952034), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.85384621140194), 0.16153846681118, new UnitPoint(0.51617526051238, 0.853846211401942), new UnitPoint(0.3546367937012, 1.01538467821312), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.161538725463899, 0.85384621140194), 0.16153846681118, new UnitPoint(0.161538725463899, 1.01538467821312), new UnitPoint(2.58652718798658E-07, 0.85384621140194), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.161538725463899, 0.85384621140194), 0.15384615957737, new UnitPoint(0.161538725463899, 1.00769237097931), new UnitPoint(0.00769256588652922, 0.85384621140194), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.161538725463899, 0.161538470952034), 0.15384615957737, new UnitPoint(0.00769256588652922, 0.161538470952034), new UnitPoint(0.161538725463899, 0.00769231137466397), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.161538470952034), 0.15384615957737, new UnitPoint(0.3546367937012, 0.00769231137466397), new UnitPoint(0.50848295327857, 0.161538470952034), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.346153874365806), 0.15384615957737, new UnitPoint(0.50848295327857, 0.346153874365808), new UnitPoint(0.3546367937012, 0.500000033943176), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.661538441149711), 0.15384615957737, new UnitPoint(0.3546367937012, 0.507692281572341), new UnitPoint(0.50848295327857, 0.661538441149711), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3546367937012, 0.85384621140194), 0.15384615957737, new UnitPoint(0.50848295327857, 0.853846211401942), new UnitPoint(0.3546367937012, 1.00769237097931), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '4':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000426757797, 0.30769236125946), new UnitPoint(0.500000426757797, 0.300000083827972))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000426757797, 0.300000083827972), new UnitPoint(0.315386245239299, 0.300000083827972))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.315386245239299, 0.300000083827972), new UnitPoint(0.315386245239299, 7.1907042986652E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.307693908203099, 7.1907042986652E-08), new UnitPoint(0.307693908203099, 1.00000007190704))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.307693908203099, 1.00000007190704), new UnitPoint(4.26757797100663E-07, 0.30769236125946))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.26757797100663E-07, 0.30769236125946), new UnitPoint(0.500000426757797, 0.30769236125946))));
                    break;
                case '5':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999549926802, 0.99999992202568), new UnitPoint(0.499999549926802, 1.00769213985252))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.50073198265954E-07, 0.257692199457168), new UnitPoint(0.00769188696290257, 0.257692199457168))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188696290257, 0.537705701101303), new UnitPoint(0.00769188696290257, 0.99999992202568))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188696290257, 0.99999992202568), new UnitPoint(0.499999549926802, 0.99999992202568))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507691886962903, 0.449999910104751), new UnitPoint(0.507691886962903, 0.257692199457168))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999549926802, 1.00769213985252), new UnitPoint(-4.50073198265954E-07, 1.00769213985252))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.50073198265954E-07, 1.00769213985252), new UnitPoint(-4.50073198265954E-07, 0.449999910104751))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999549926802, 0.449999910104751), new UnitPoint(0.499999549926802, 0.257692199457168))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999549926802, 0.257692199457168), 0.24230769276619, new UnitPoint(0.00769185716061216, 0.257692199457168), new UnitPoint(0.249999549926802, 0.015384506690978), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999549926802, 0.257692199457168), 0.25769230723381, new UnitPoint(0.249999549926802, -1.0777664194439E-07), new UnitPoint(0.507691857160612, 0.257692199457168), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999549926802, 0.449999910104751), 0.25769230723381, new UnitPoint(0.507691857160612, 0.449999910104751), new UnitPoint(0.00769186080591666, 0.537705719492619), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999549926802, 0.449999910104751), 0.25, new UnitPoint(0.499999549926802, 0.449999910104751), new UnitPoint(-4.50073198265954E-07, 0.449999910104751), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999549926802, 0.257692199457168), 0.25, new UnitPoint(-4.50073198265954E-07, 0.257692199457168), new UnitPoint(0.499999549926802, 0.257692199457168), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '6':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995345459, 0.7500000608902), 0.25, new UnitPoint(0.4999995345459, 0.7500000608902), new UnitPoint(-4.65454100151419E-07, 0.7500000608902), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995345459, 0.7500000608902), 0.24230769276619, new UnitPoint(0.492307227312089, 0.7500000608902), new UnitPoint(0.00769184177971027, 0.7500000608902), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995345459, 0.442307771537781), 0.25, new UnitPoint(0.4999995345459, 0.442307771537781), new UnitPoint(0.00769183989653754, 0.503846223855922), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995345459, 0.250000060890198), 0.25, new UnitPoint(-4.65454100151419E-07, 0.250000060890198), new UnitPoint(0.239278140816488, 0.000230063259379854), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995345459, 0.250000060890198), 0.25, new UnitPoint(0.2499995345459, 6.08901979948229E-08), new UnitPoint(0.4999995345459, 0.250000060890198), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.65454100151419E-07, 0.7500000608902), new UnitPoint(-4.65454100151419E-07, 0.250000060890198))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999995345459, 0.250000060890198), new UnitPoint(0.4999995345459, 0.442307771537781))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769187158200069, 0.503846229408264), new UnitPoint(0.00769187158200069, 0.7500000608902))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.492307197509803, 0.7500000608902), new UnitPoint(0.4999995345459, 0.7500000608902))));
                    break;
                case '7':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00688023254389947, 0.9999994309845), new UnitPoint(0.00688023254389947, 0.99230721315765))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.494432875366201, 0.99230721315765), new UnitPoint(4.26025401623065E-07, 0.00343963226699801))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.494432875366201, 0.99230721315765), new UnitPoint(0.00688023254389947, 0.99230721315765))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.506880232543899, 0.9999994309845), new UnitPoint(0.00688023254389947, -4.79608535997045E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.506880232543899, 0.9999994309845), new UnitPoint(0.00688023254389947, 0.9999994309845))));
                    break;
                case '8':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346152983307871, 0.153846196476937), 0.15384615957737, new UnitPoint(0.346152983307871, 3.68995669575156E-08), new UnitPoint(0.49999914288524, 0.153846196476937), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346152983307871, 0.384615413491249), 0.15384615957737, new UnitPoint(0.49999914288524, 0.384615413491249), new UnitPoint(0.346152983307871, 0.538461573068619), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346152983307871, 0.692307762448311), 0.15384615957737, new UnitPoint(0.346152983307871, 0.538461602870941), new UnitPoint(0.49999914288524, 0.692307762448311), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.346152983307871, 0.84615384751987), 0.15384615957737, new UnitPoint(0.49999914288524, 0.84615384751987), new UnitPoint(0.346152983307871, 1.00000000709724), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846464753169, 0.84615384751987), 0.15384615957737, new UnitPoint(0.153846464753169, 1.00000000709724), new UnitPoint(3.05175799297785E-07, 0.84615384751987), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846464753169, 0.692307762448311), 0.15384615957737, new UnitPoint(3.05175799297785E-07, 0.692307762448311), new UnitPoint(0.153846464753169, 0.538461602870941), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846464753169, 0.384615413491249), 0.15384615957737, new UnitPoint(0.153846464753169, 0.538461573068619), new UnitPoint(3.05175799297785E-07, 0.384615413491249), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.153846464753169, 0.153846196476937), 0.15384615957737, new UnitPoint(3.05175799297785E-07, 0.153846196476937), new UnitPoint(0.153846464753169, 3.68995669575156E-08), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.153846464753169, 5.18007279848298E-08), new UnitPoint(0.346152983307871, 5.18007279848298E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999972403047, 0.153846196476937), new UnitPoint(0.49999972403047, 0.384615413491249))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999972403047, 0.692307762448311), new UnitPoint(0.49999972403047, 0.84615384751987))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.346152983307871, 0.99999999219608), new UnitPoint(0.153846464753169, 0.99999999219608))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.75969529894837E-07, 0.84615384751987), new UnitPoint(-2.75969529894837E-07, 0.692307762448311))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.75969529894837E-07, 0.384615413491249), new UnitPoint(-2.75969529894837E-07, 0.153846196476937))));
                    break;
                case '9':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25769233897211, 0.257692498929977), 0.25, new UnitPoint(0.00769233897210952, 0.257692498929977), new UnitPoint(0.50769233897211, 0.257692498929977), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25769233897211, 0.75769249892998), 0.25, new UnitPoint(0.50769233897211, 0.75769249892998), new UnitPoint(0.00769233897210952, 0.75769249892998), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25769233897211, 0.603846354253769), 0.25, new UnitPoint(0.00769233897210952, 0.603846354253769), new UnitPoint(0.500000033621472, 0.542307901935628), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25769233897211, 0.257692498929977), 0.24230769276619, new UnitPoint(0.25769233897211, 0.0153848061637869), new UnitPoint(0.500000031738299, 0.257692498929977), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25769233897211, 0.257692498929977), 0.25769230723381, new UnitPoint(3.17382990999704E-08, 0.257692498929977), new UnitPoint(0.25769233897211, 1.91696166940147E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769233897211, 0.257692498929977), new UnitPoint(0.50769233897211, 0.75769249892998))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769233897210952, 0.75769249892998), new UnitPoint(0.00769233897210952, 0.603846354253769))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000001935909, 0.542307896383285), new UnitPoint(0.500000001935909, 0.257692498929977))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769233897210952, 0.257692498929977), new UnitPoint(1.93590921071518E-09, 0.257692498929977))));
                    break;
                case ':':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.16137698522334E-07, 1.58441543995913E-07), new UnitPoint(0.046154438354499, 1.58441543995913E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046154438354499, 1.58441543995913E-07), new UnitPoint(0.046154438354499, 0.046154001844406))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046154438354499, 0.046154001844406), new UnitPoint(4.16137698522334E-07, 0.046154001844406))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.16137698522334E-07, 1.58441543995913E-07), new UnitPoint(4.16137698522334E-07, 0.046154001844406))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.16137698522334E-07, 0.351340839756012), new UnitPoint(0.046154438354499, 0.351340839756012))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046154438354499, 0.351340839756012), new UnitPoint(0.046154438354499, 0.397494683158875))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.046154438354499, 0.397494683158875), new UnitPoint(4.16137698522334E-07, 0.397494683158875))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.16137698522334E-07, 0.397494683158875), new UnitPoint(4.16137698522334E-07, 0.351340839756012))));
                    break;
                case ';':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.045951638549802, 4.81462479051675E-07), new UnitPoint(0.0844114163818013, 0.076923553800583))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0844114163818013, 0.076923553800583), new UnitPoint(0.045951638549802, 0.153846626138687))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.045951638549802, 0.153846626138687), new UnitPoint(0.00903872045899945, 0.13569862112999))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0239694455566024, 0.10521075592041), new UnitPoint(0.00903872045899945, 0.13569862112999))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.04711898987853E-07, 0.363339935398102), new UnitPoint(0.0461538175049014, 0.363339935398102))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461538175049014, 0.363339935398102), new UnitPoint(0.0461538175049014, 0.409493778800964))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0461538175049014, 0.409493778800964), new UnitPoint(-2.04711898987853E-07, 0.409493778800964))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.04711898987853E-07, 0.409493778800964), new UnitPoint(-2.04711898987853E-07, 0.363339935398102))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0239694455566024, 0.10521075592041), new UnitPoint(0.0544526914063006, 0.119640593385696))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0390699246826003, 0.00344056353569), new UnitPoint(0.0775316098632999, 0.080363665676117))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0775316098632999, 0.073483441925049), new UnitPoint(0.0544526914063006, 0.119640593385696))));
                    break;
                case '<':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.524319, 0.341439), new UnitPoint(0.024319, 0.174773))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.024319, 0.174773), new UnitPoint(0.524319, 0.008105))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.174773), new UnitPoint(0.524319, 0.349545))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.524319, 0.0), new UnitPoint(0.0, 0.174773))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.524319, 0.341439), new UnitPoint(0.524319, 0.349545))));
                    break;
                case '=':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.235889), new UnitPoint(0.5, 0.235889))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.228207), new UnitPoint(0.5, 0.228207))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.007681), new UnitPoint(0.5, 0.007681))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.0), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.007681), new UnitPoint(0.5, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.235889), new UnitPoint(0.5, 0.228207))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.16));
                    });
                    break;
                case '>':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.341439), new UnitPoint(0.5, 0.174773))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.174773), new UnitPoint(0.0, 0.008106))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.524319, 0.174773), new UnitPoint(0.0, 0.349545))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.524319, 0.174773))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.341439), new UnitPoint(0.0, 0.349545))));
                    break;
                case '?':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.045425, 0.023821), 0.019231, new UnitPoint(0.037572, 0.041375), new UnitPoint(0.045265, 0.043051), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.045265, 0.043051), new UnitPoint(0.045265, 0.32479))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.067825, 0.326419), 0.022616, new UnitPoint(0.068129, 0.349033), new UnitPoint(0.045268, 0.324789), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.069653, 0.462728), 0.113705, new UnitPoint(0.068127, 0.349033), new UnitPoint(0.067823, 0.576419), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.067825, 0.576419), new UnitPoint(0.0, 0.576419))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.045425, 0.023821), 0.026921, new UnitPoint(0.058892, 0.00051), new UnitPoint(0.052953, 0.049668), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.584109), new UnitPoint(0.067699, 0.584108))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.069653, 0.462728), 0.121395, new UnitPoint(0.068026, 0.341344), new UnitPoint(0.067699, 0.584108), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.067825, 0.326419), 0.014926, new UnitPoint(0.068026, 0.341344), new UnitPoint(0.052988, 0.324793), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.052956, 0.32479), new UnitPoint(0.052954, 0.049668))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.584109), new UnitPoint(0.0, 0.576419))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.037573, 0.041375), new UnitPoint(0.037573, 0.049571))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.045425, 0.023821), 0.026921, new UnitPoint(0.037526, 0.049556), new UnitPoint(0.032884, 0.0), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case '@':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.400525, 0.402042), new UnitPoint(0.400525, 0.137362))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5, 0.344424), new UnitPoint(0.5, 0.444609))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.444609), 0.246155, new UnitPoint(0.5, 0.444609), new UnitPoint(0.00769, 0.444609), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769, 0.444609), new UnitPoint(0.00769, 0.252301))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.252301), 0.253845, new UnitPoint(0.281798, 0.0), new UnitPoint(0.492832, 0.16673), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.344424), 0.246155, new UnitPoint(0.408114, 0.152609), new UnitPoint(0.5, 0.344424), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25437, 0.402042), 0.146155, new UnitPoint(0.400525, 0.402042), new UnitPoint(0.108215, 0.402042), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25437, 0.286658), 0.146155, new UnitPoint(0.108215, 0.286658), new UnitPoint(0.391565, 0.236273), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25437, 0.286658), 0.153845, new UnitPoint(0.100525, 0.286658), new UnitPoint(0.398834, 0.233759), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.108215, 0.402042), new UnitPoint(0.108215, 0.286658))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25437, 0.402042), 0.153845, new UnitPoint(0.408215, 0.402042), new UnitPoint(0.100525, 0.402042), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.100525, 0.402042), new UnitPoint(0.100525, 0.286658))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.408215, 0.402042), new UnitPoint(0.408114, 0.152609))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.344424), 0.253845, new UnitPoint(0.400684, 0.13736), new UnitPoint(0.50769, 0.344424), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.444609), 0.253845, new UnitPoint(0.50769, 0.444609), new UnitPoint(0.0, 0.444609), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769, 0.444609), new UnitPoint(0.50769, 0.344424))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.252301), 0.246155, new UnitPoint(0.00769, 0.252301), new UnitPoint(0.485592, 0.169322), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.252301), 0.253845, new UnitPoint(0.0, 0.252301), new UnitPoint(0.219642, 0.000771), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.444609), new UnitPoint(0.0, 0.252301))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.485592, 0.169322), new UnitPoint(0.492832, 0.16673))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.392059, 0.23622), new UnitPoint(0.398834, 0.233759))));
                    break;
                case 'A':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999672174454, 0.99999969905853), new UnitPoint(-3.29742420035473E-07, -2.41336823025851E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.423076659440994, 0.307692048015594), new UnitPoint(0.0848517715930939, 0.307692048015594))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0848517715930939, 0.307692048015594), new UnitPoint(0.0848517715930939, 0.299999770584106))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0848517715930939, 0.299999770584106), new UnitPoint(0.424999624490738, 0.299999770584106))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999672174454, -2.41336823025851E-07), new UnitPoint(0.424999624490738, 0.299999770584106))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.423076659440994, 0.307692048015594), new UnitPoint(0.249999672174454, 0.99999969905853))));
                    break;
                case 'B':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25000005388641, 0.492337985798836), new UnitPoint(0.00769227171325693, 0.492337985798836))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769227171325693, 0.500030263230324), new UnitPoint(0.25000005388641, 0.500030263230324))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769227171325693, 0.500030263230324), new UnitPoint(0.00769227171325693, 0.492337985798836))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(5.3886413997617E-08, 3.02930326470663E-05), new UnitPoint(5.3886413997617E-08, 1.00003026323032))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(5.3886413997617E-08, 1.00003026323032), new UnitPoint(0.25000005388641, 1.00003026323032))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(5.3886413997617E-08, 3.02930326470663E-05), new UnitPoint(0.25000005388641, 3.02930326470663E-05))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25384622240448, 0.246184154316903), 0.246183887124062, new UnitPoint(0.250000075476253, 3.03133285500801E-05), new UnitPoint(0.250000075476253, 0.492337995305256), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.25000005388641, 0.750030263230322), 0.25, new UnitPoint(0.25000005388641, 0.500030263230322), new UnitPoint(0.25000005388641, 1.00003026323032), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'C':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999976210785, 0.75769257368278), 0.25, new UnitPoint(0.49999976210785, 0.75769257368278), new UnitPoint(-2.37892149979047E-07, 0.75769257368278), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999976210785, 0.257692573682785), 0.25, new UnitPoint(-2.37892149979047E-07, 0.257692573682785), new UnitPoint(0.49999976210785, 0.257692573682785), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999976210785, 0.75769257368278), 0.24230769276619, new UnitPoint(0.49230745487404, 0.75769257368278), new UnitPoint(0.00769206934166, 0.75769257368278), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999976210785, 0.257692573682785), 0.24230769276619, new UnitPoint(0.00769206934166, 0.257692573682785), new UnitPoint(0.24999976210785, 0.0153848809165951), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.24999976210785, 0.257692573682785), 0.25769230723381, new UnitPoint(0.24999976210785, 2.6644897510586E-07), new UnitPoint(0.50769206934166, 0.257692573682785), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.37892149979047E-07, 0.75769257368278), new UnitPoint(-2.37892149979047E-07, 0.257692573682785))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769209914397995, 0.257692573682785), new UnitPoint(0.00769209914397995, 0.75769257368278))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49230742507172, 0.75769257368278), new UnitPoint(0.49999988131714, 0.75769257368278))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999988131714, 0.257692573682785), new UnitPoint(0.50769221835327, 0.257692573682785))));
                    break;
                case 'D':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.89575199982528E-07, 2.47079848969545E-07), new UnitPoint(0.19230790022278, 2.47079848969545E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001895752, 0.307692536432266), new UnitPoint(0.5000001895752, 0.692307957727429))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.19230790022278, 1.00000024707985), new UnitPoint(1.89575199982528E-07, 1.00000024707985))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.89575199982528E-07, 1.00000024707985), new UnitPoint(1.89575199982528E-07, 2.47079848969545E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.19230790022278, 0.307692536432266), 0.307692319154739, new UnitPoint(0.19230790022278, 2.17277526970427E-07), new UnitPoint(0.500000219377519, 0.307692536432266), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.19230790022278, 0.692307957727429), 0.307692319154739, new UnitPoint(0.500000219377519, 0.692307957727429), new UnitPoint(0.19230790022278, 1.00000027688217), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'E':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769188969421, 0.492307590888977), new UnitPoint(0.50769188969421, 0.49999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769188969421, 0.49999992792511), new UnitPoint(0.00769188969420975, 0.49999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188969420975, 0.492307590888977), new UnitPoint(0.50769188969421, 0.492307590888977))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769188969421, 0.99999992792511), new UnitPoint(0.50769188969421, 1.00769214575195))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.47341919951327E-07, -7.20748900007173E-08), new UnitPoint(-4.47341919951327E-07, 1.00769214575195))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.47341919951327E-07, 1.00769214575195), new UnitPoint(0.50769188969421, 1.00769214575195))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188969420975, 0.99999992792511), new UnitPoint(0.00769188969420975, 0.49999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188969420975, 0.492307590888977), new UnitPoint(0.00769188969420975, -7.20748900007173E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769188969421, 0.99999992792511), new UnitPoint(0.00769188969420975, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769188969420975, -7.20748900007173E-08), new UnitPoint(0.50769188969421, -7.20748900007173E-08))));
                    break;
                case 'F':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769189416504, 1.00000037610626), new UnitPoint(0.00769213258362011, 1.00000037610626))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.31538394509888, 0.500000376106262), new UnitPoint(0.00769213258362011, 0.500000376106262))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769213258362011, 0.492308098674774), new UnitPoint(0.31538394509888, 0.492308098674774))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.31538394509888, 0.492308098674774), new UnitPoint(0.31538394509888, 0.500000376106262))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769213258362011, 1.00000037610626), new UnitPoint(0.00769213258362011, 0.500000376106262))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769213258362011, 0.492308098674774), new UnitPoint(0.00769213258362011, 4.05908584966141E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769189416504, 1.0076927131424), new UnitPoint(-2.04452510033093E-07, 1.0076927131424))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.04452510033093E-07, 1.0076927131424), new UnitPoint(-2.04452510033093E-07, 4.05908584966141E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769189416504, 1.0076927131424), new UnitPoint(0.50769189416504, 1.00000037610626))));
                    break;
                case 'G':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001262207, 0.75769202186394), 0.25, new UnitPoint(0.5000001262207, 0.75769202186394), new UnitPoint(1.26220699669943E-07, 0.75769202186394), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001262207, 0.257692021863937), 0.25, new UnitPoint(1.26220699669943E-07, 0.257692021863937), new UnitPoint(0.5000001262207, 0.257692021863937), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001262207, 0.257692021863937), 0.25769230723381, new UnitPoint(0.2500001262207, -2.85369873065378E-07), new UnitPoint(0.50769243345451, 0.257692021863937), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001262207, 0.75769202186394), 0.24230769276619, new UnitPoint(0.492307818986889, 0.75769202186394), new UnitPoint(0.00769243345451009, 0.75769202186394), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500001262207, 0.257692021863937), 0.24230769276619, new UnitPoint(0.00769243345451009, 0.257692021863937), new UnitPoint(0.2500001262207, 0.0153843290977469), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.26220699669943E-07, 0.75769202186394), new UnitPoint(1.26220699669943E-07, 0.257692021863937))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001262207, 0.257692021863937), new UnitPoint(0.5000001262207, 0.411538166540145))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000001262207, 0.411538166540145), new UnitPoint(0.2500001262207, 0.411538166540145))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500001262207, 0.419230503576278), new UnitPoint(0.50769246325684, 0.419230503576278))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50769246325684, 0.257692021863937), new UnitPoint(0.50769246325684, 0.419230503576278))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500001262207, 0.419230503576278), new UnitPoint(0.2500001262207, 0.411538166540145))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769246325684048, 0.257692021863937), new UnitPoint(0.00769246325684048, 0.75769202186394))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49230778918457, 0.75769202186394), new UnitPoint(0.5000001262207, 0.75769202186394))));
                    break;
                case 'H':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076924150390596, 0.500000420139313), new UnitPoint(0.4923077409668, 0.500000420139313))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4923077409668, 0.500000420139313), new UnitPoint(0.4923077409668, 1.00000036053467))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076924150390596, 1.00000036053467), new UnitPoint(0.0076924150390596, 0.500000420139313))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4923077409668, 1.00000036053467), new UnitPoint(0.500000078002929, 1.00000036053467))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076924150390596, 1.00000036053467), new UnitPoint(7.80029294489282E-08, 1.00000036053467))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000078002929, 1.00000036053467), new UnitPoint(0.500000078002929, 4.20139313006551E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(7.80029294489282E-08, 1.00000036053467), new UnitPoint(7.80029294489282E-08, 4.20139313006551E-07))));
                    break;
                case 'I':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.16131590238911E-07, 1.0000000375824), new UnitPoint(3.16131590238911E-07, 9.71870420252152E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769265316772039, 9.71870420252152E-08), new UnitPoint(0.00769265316772039, 1.0000000375824))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769265316772039, 1.0000000375824), new UnitPoint(3.16131590238911E-07, 1.0000000375824))));
                    break;
                case 'J':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692523267751, 0.25000002614975), 0.25, new UnitPoint(0.0076925232677505, 0.25000002614975), new UnitPoint(0.507692523267751, 0.25000002614975), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692523267751, 0.25000002614975), 0.24230769276619, new UnitPoint(0.257692523267751, 0.00769233338356001), new UnitPoint(0.50000021603394, 0.25000002614975), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692523267751, 0.25000002614975), 0.25769230723381, new UnitPoint(2.16033940958482E-07, 0.25000002614975), new UnitPoint(0.195199899432525, 3.18024034884346E-08), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692523267751, 1.00000008575439), new UnitPoint(0.507692523267751, 0.25000002614975))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000186231611, 0.25000002614975), new UnitPoint(0.500000186231611, 1.00000008575439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000186231611, 1.00000008575439), new UnitPoint(0.507692523267751, 1.00000008575439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.86231610577181E-07, 0.25000002614975), new UnitPoint(0.0076925232677505, 0.25000002614975))));
                    break;
                case 'K':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999994281006, -7.20748900007173E-08), new UnitPoint(0.00156396868896014, 0.498436438488007))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00156396868896014, 0.498436438488007), new UnitPoint(0.5053967857666, 0.99451856558228))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5053967857666, 0.99451856558228), new UnitPoint(0.49999994281006, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.49999994281006, 0.99999992792511), new UnitPoint(0.00769227984618936, 0.515266167568207))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769227984618936, 0.515266167568207), new UnitPoint(0.00769227984618936, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769227984618936, 0.99999992792511), new UnitPoint(-5.71899398948972E-08, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-5.71899398948972E-08, 0.99999992792511), new UnitPoint(-5.71899398948972E-08, -7.20748900007173E-08))));
                    break;
                case 'L':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.01538515130615, 4.05908584966141E-07), new UnitPoint(0.01538515130615, 0.076923478246689))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.01538515130615, 0.076923478246689), new UnitPoint(0.500000477233891, 0.076923478246689))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000477233891, 0.076923478246689), new UnitPoint(0.500000477233891, 4.05908584966141E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.77233890627815E-07, 1.00000037610626), new UnitPoint(0.00769281427002078, 1.00000037610626))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769281427002078, 1.00000037610626), new UnitPoint(0.00769281427002078, 4.05908584966141E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.77233890627815E-07, 4.05908584966141E-07), new UnitPoint(0.500000477233891, 4.05908584966141E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.77233890627815E-07, 4.05908584966141E-07), new UnitPoint(4.77233890627815E-07, 1.00000037610626))));
                    break;
                case 'M':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000036785889, 1.70122146980756E-07), new UnitPoint(0.50000036785889, 1.00000014031982))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000036785889, 1.00000014031982), new UnitPoint(0.25000036785889, 1.70122146980756E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25000036785889, 1.70122146980756E-07), new UnitPoint(3.67858890015782E-07, 1.00000014031982))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.67858890015782E-07, 1.00000014031982), new UnitPoint(3.67858890015782E-07, 1.70122146980756E-07))));
                    break;
                case 'N':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.57360839586818E-07, -4.10598754996272E-07), new UnitPoint(3.57360839586818E-07, 0.99999958940125))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.57360839586818E-07, 0.99999958940125), new UnitPoint(0.50000035736084, -4.10598754996272E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.50000035736084, 0.99999958940125), new UnitPoint(0.50000035736084, -4.10598754996272E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692694396971, -4.10598754996272E-07), new UnitPoint(0.507692694396971, 0.99999958940125))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692694396971, 0.99999958940125), new UnitPoint(0.50000035736084, 0.99999958940125))));
                    break;
                case 'O':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995784302, 0.74999969905853), 0.25, new UnitPoint(0.4999995784302, 0.74999969905853), new UnitPoint(-4.21569799513577E-07, 0.74999969905853), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995784302, 0.249999758663177), 0.25, new UnitPoint(-4.21569799513577E-07, 0.249999758663177), new UnitPoint(0.232535885846559, 0.000610465706674779), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499995784302, 0.249999758663177), 0.25, new UnitPoint(0.2499995784302, -2.41336822970339E-07), new UnitPoint(0.4999995784302, 0.249999758663177), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999995784302, 0.74999969905853), new UnitPoint(0.4999995784302, 0.249999758663177))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.21569799513577E-07, 0.249999758663177), new UnitPoint(-4.21569799513577E-07, 0.74999969905853))));
                    break;
                case 'P':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2500004979248, 0.74999992792511), 0.25, new UnitPoint(0.2500004979248, 0.49999992792511), new UnitPoint(0.2500004979248, 0.99999992792511), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.97924800058058E-07, -7.20748900007173E-08), new UnitPoint(4.97924800058058E-07, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.97924800058058E-07, 0.99999992792511), new UnitPoint(0.2500004979248, 0.99999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500004979248, 0.49999992792511), new UnitPoint(0.0076928349609009, 0.49999992792511))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0076928349609009, 0.49999992792511), new UnitPoint(0.0076928349609009, -7.20748900007173E-08))));
                    break;
                case 'Q':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499997374878, 0.75000000115204), 0.25, new UnitPoint(0.4999997374878, 0.75000000115204), new UnitPoint(-2.62512200421838E-07, 0.75000000115204), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499997374878, 0.250000001152039), 0.25, new UnitPoint(-2.62512200421838E-07, 0.250000001152039), new UnitPoint(0.426776432784436, 0.0732233058554021), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2499997374878, 0.250000001152039), 0.25, new UnitPoint(0.432131981010794, 0.0787462541294398), new UnitPoint(0.4999997374878, 0.250000001152039), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999997374878, 0.75000000115204), new UnitPoint(0.4999997374878, 0.250000001152039))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.62512200421838E-07, 0.75000000115204), new UnitPoint(-2.62512200421838E-07, 0.250000001152039))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4999997374878, 3.09543610188534E-08), new UnitPoint(0.426776623474099, 0.073223323781967))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4322154281006, 0.07866260524559), new UnitPoint(0.510878300414999, 3.09543610188534E-08))));
                    break;
                case 'R':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769264813229853, 0.500000340835571), new UnitPoint(0.00769264813229853, 0.492308063404083))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769264813229853, 0.492308063404083), new UnitPoint(0.250000311096199, 0.492308063404083))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000311096199, 0.500000340835571), new UnitPoint(0.00769264813229853, 0.500000340835571))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000311096199, 0.492308063404083), new UnitPoint(0.500000311096199, 3.70637893987169E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000311096199, 1.00000034083557), new UnitPoint(3.11096199467897E-07, 1.00000034083557))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.11096199467897E-07, 1.00000034083557), new UnitPoint(3.11096199467897E-07, 3.70637893987169E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000311096199, 0.75000034083557), 0.25, new UnitPoint(0.250000311096199, 0.50000034083557), new UnitPoint(0.250000311096199, 1.00000034083557), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'S':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692564758301, 0.75000034083557), 0.25, new UnitPoint(0.507692564758301, 0.75000034083557), new UnitPoint(0.257692564758301, 0.50000034083557), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692564758301, 0.250000340835571), 0.25, new UnitPoint(0.00769256475830105, 0.250000340835571), new UnitPoint(0.257692564758301, 0.500000340835571), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692564758301, 0.250000340835571), 0.25769230723381, new UnitPoint(2.57524490621108E-07, 0.250000340835571), new UnitPoint(0.195199940923075, 3.46488224445274E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692564758301, 0.75000034083557), 0.24230769276619, new UnitPoint(0.500000257524491, 0.75000034083557), new UnitPoint(0.257692564758301, 0.50769264806938), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692564758301, 0.250000340835571), 0.25769230723381, new UnitPoint(0.320185122014498, 3.29845440905086E-07), new UnitPoint(0.257692564758301, 0.507692648069381), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769256475830105, 0.250000340835571), new UnitPoint(2.27722200207836E-07, 0.250000340835571))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692564758301, 0.75000034083557), new UnitPoint(0.5000002277222, 0.75000034083557))));
                    break;
                case 'T':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000003240356, 1.00000022611237), new UnitPoint(3.24035600129946E-07, 1.00000022611237))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.24035600129946E-07, 1.00000022611237), new UnitPoint(3.24035600129946E-07, 0.99230788907623))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2500003240356, 2.8571701099489E-07), new UnitPoint(0.2500003240356, 0.99230788907623))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.24035600129946E-07, 0.99230788907623), new UnitPoint(0.2500003240356, 0.99230788907623))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5000003240356, 1.00000022611237), new UnitPoint(0.5000003240356, 0.99230788907623))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2576926610718, 2.8571701099489E-07), new UnitPoint(0.2576926610718, 0.99230788907623))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2576926610718, 0.99230788907623), new UnitPoint(0.5000003240356, 0.99230788907623))));
                    break;
                case 'U':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515385036865201, 0.99999988642883), new UnitPoint(0.5076926998291, 0.99999988642883))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769269982910004, 0.99999988642883), new UnitPoint(3.62793000974193E-07, 0.99999988642883))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515385036865201, 0.249999946033478), new UnitPoint(0.515385036865201, 0.99999988642883))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.62793000974193E-07, 0.99999988642883), new UnitPoint(3.62793000974193E-07, 0.249999946033478))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769269982910004, 0.249999946033478), new UnitPoint(0.00769269982910004, 0.99999988642883))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5076926998291, 0.249999946033478), new UnitPoint(0.5076926998291, 0.99999988642883))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2576926998291, 0.249999946033478), 0.25769230723381, new UnitPoint(0.320185257085297, -6.49566520571909E-08), new UnitPoint(0.51538500706291, 0.249999946033478), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2576926998291, 0.249999946033478), 0.25769230723381, new UnitPoint(3.92595289611108E-07, 0.249999946033478), new UnitPoint(0.195200075993874, -4.83138685170026E-08), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.2576926998291, 0.249999946033478), 0.25, new UnitPoint(0.00769269982910004, 0.249999946033478), new UnitPoint(0.5076926998291, 0.249999946033478), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'V':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507463671020501, 1.00186522611237), new UnitPoint(0.257463671020501, 0.001865285717011))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257463671020501, 0.001865285717011), new UnitPoint(0.00746367102050094, 1.00186522611237))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.15820300297764E-07, 0.9999996007309), new UnitPoint(0.2500002158203, -3.69466782002004E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.264925218872101, -3.69466782002004E-07), new UnitPoint(0.514925218872101, 0.9999996007309))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.15820300297764E-07, 0.9999996007309), new UnitPoint(0.00746367102050094, 1.00186522611237))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507463671020501, 1.00186522611237), new UnitPoint(0.514925218872101, 0.9999996007309))));
                    break;
                case 'W':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507633310058601, 1.00095411587524), new UnitPoint(0.382633310058601, 0.000954086072921967))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.382633310058601, 0.000954086072921967), new UnitPoint(0.257633310058601, 1.00095411587524))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257633310058601, 1.00095411587524), new UnitPoint(0.132633310058601, 0.000954086072921967))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00763331005860124, 1.00095411587524), new UnitPoint(0.132633310058601, 0.000954086072921967))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.00830099825089E-07, 0.99999996472168), new UnitPoint(0.1250001008301, -5.47599798839116E-09))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.390266519287099, -5.47599798839116E-09), new UnitPoint(0.515266519287099, 0.99999996472168))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.00830099825089E-07, 0.99999996472168), new UnitPoint(0.00763331005860124, 1.00095411587524))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507633310058601, 1.00095411587524), new UnitPoint(0.515266519287099, 0.99999996472168))));
                    break;
                case 'X':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3586429759016E-07, 1.00000011920929), new UnitPoint(0.499999850988388, 8.60729230112156E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3586429759016E-07, 8.60729230112156E-08), new UnitPoint(0.499999850988388, 1.00000011920929))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00688157789409161, 1.00344014167786), new UnitPoint(0.249999865889549, 0.517200589179993))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999865889549, 0.517200589179993), new UnitPoint(0.493120044469833, 1.00344014167786))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3586429759016E-07, 1.00000011920929), new UnitPoint(0.00688157789409161, 1.00344014167786))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.493120044469833, 1.00344014167786), new UnitPoint(0.499999850988388, 1.00000011920929))));
                    break;
                case 'Y':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000422729499, 1.00000000115204), new UnitPoint(0.506880229248001, 0.99655985947418))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.506880229248001, 0.99655985947418), new UnitPoint(0.2576927597656, 0.498184086044312))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2576927597656, 0.498184086044312), new UnitPoint(0.2576927597656, 3.09543610188534E-08))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254299586547901, 0.508600295742035), new UnitPoint(0.0068802292480008, 1.0034401428299))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.254299586547901, 0.508600295742035), new UnitPoint(0.500000422729499, 1.00000000115204))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0068802292480008, 1.0034401428299), new UnitPoint(4.2272949940525E-07, 1.00000000115204))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000422729499, 3.09543610188534E-08), new UnitPoint(0.250000422729499, 0.500000001152039))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000422729499, 0.500000001152039), new UnitPoint(4.2272949940525E-07, 1.00000000115204))));
                    break;
                case 'Z':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.45458985862024E-08, 1.00000034083557), new UnitPoint(-3.45458985862024E-08, 1.0076926778717))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499523128295898, 0.00769267787170397), new UnitPoint(0.0124473226318003, 0.00769267787170397))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0124473226318003, 0.00769267787170397), new UnitPoint(0.5124473226318, 1.0076926778717))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.5124473226318, 1.0076926778717), new UnitPoint(-3.45458985862024E-08, 1.0076926778717))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999965454101, 3.70637893987169E-07), new UnitPoint(-3.45458985862024E-08, 3.70637893987169E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.45458985862024E-08, 3.70637893987169E-07), new UnitPoint(0.499999965454101, 1.00000034083557))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999965454101, 1.00000034083557), new UnitPoint(-3.45458985862024E-08, 1.00000034083557))));
                    break;
                case '[':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.25, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.25, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25, 1.0), new UnitPoint(0.25, 0.992308))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25, 0.992308), new UnitPoint(0.007693, 0.992308))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.007693, 0.992308), new UnitPoint(0.007693, 0.007692))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.007693, 0.007692), new UnitPoint(0.25, 0.007692))));
                    break;
                case '\\':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.5, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00688, 1.003439), new UnitPoint(0.50688, 0.003439))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.00688, 1.003439))));
                    break;
                case ']':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25, 1.0), new UnitPoint(0.25, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25, 0.0), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.25, 1.0), new UnitPoint(0.0, 1.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.992307), new UnitPoint(0.242308, 0.992307))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.007692), new UnitPoint(0.242308, 0.007692))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.242308, 0.992307), new UnitPoint(0.242308, 0.007692))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 1.0), new UnitPoint(0.0, 0.992307))));
                    break;
                case '^':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.134596, 0.37947), new UnitPoint(0.261086, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.134596, 0.37947), new UnitPoint(0.008106, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.134596, 0.403788))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.134596, 0.403788), new UnitPoint(0.269192, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.008106, 0.0))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.6));
                    });
                    break;
                case '_':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.89160199176786E-07, 4.23202515031917E-07), new UnitPoint(0.500000389160199, 4.23202515031917E-07))));
                    break;
                case '`':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.06002), new UnitPoint(0.06002, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.06002), new UnitPoint(0.00544, 0.06546))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00544, 0.06546), new UnitPoint(0.06546, 0.00544))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.93998));
                    });
                    break;
                case 'a':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692277692811, 0.449999985857009), 0.25769230723381, new UnitPoint(0.515384584926622, 0.449999985857009), new UnitPoint(-2.95409989803375E-08, 0.449999985857009), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692277692811, 0.257692275209426), 0.25769230723381, new UnitPoint(-2.95409989803375E-08, 0.257692275209426), new UnitPoint(0.507692288682939, 0.195199717953228), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515386522077613, 0.00769227520942595), new UnitPoint(0.515386522077613, 0.449999985857009))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.84800531144447E-06, 0.449999985857009), new UnitPoint(1.84800531144447E-06, 0.257692275209426))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692277692811, 0.00769227520942595), new UnitPoint(0.507692277692811, 0.195199666185379))));
                    break;
                case 'b':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769404711909516, 0.503845872543335), new UnitPoint(0.00769404711909516, 0.99999970402527))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769404711909516, 0.99999970402527), new UnitPoint(-1.97265599410912E-07, 0.99999970402527))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.97265599410912E-07, 0.99999970402527), new UnitPoint(-1.97265599410912E-07, 0.249999704025269))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999802734401, 0.249999704025269), new UnitPoint(0.499999802734401, 0.442307414672852))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999802734401, 0.442307414672852), 0.25, new UnitPoint(0.499999802734401, 0.442307414672852), new UnitPoint(0.00769210808503829, 0.503845866990993), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999802734401, 0.249999704025269), 0.25, new UnitPoint(0.249999802734401, -2.95974730946114E-07), new UnitPoint(0.499999802734401, 0.249999704025269), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999802734401, 0.249999704025269), 0.25, new UnitPoint(-1.97265599410912E-07, 0.249999704025269), new UnitPoint(0.23748538157453, 0.000313121960807017), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'c':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507690149902302, 0.257692499475479), new UnitPoint(0.499999720214802, 0.257692499475479))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999720214802, 0.450000210123062), new UnitPoint(0.492305475830101, 0.450000210123062))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769014990230232, 0.450000210123062), new UnitPoint(0.00769014990230232, 0.257692499475479))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.79785197676574E-07, 0.257692499475479), new UnitPoint(-2.79785197676574E-07, 0.450000210123062))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999720214802, 0.257692499475479), 0.24230769276619, new UnitPoint(0.00769202744861275, 0.257692499475479), new UnitPoint(0.249999720214802, 0.015384806709289), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999720214802, 0.257692499475479), 0.25769230723381, new UnitPoint(0.249999720214802, 1.92241669028093E-07), new UnitPoint(0.507692027448613, 0.257692499475479), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999720214802, 0.450000210123062), 0.24230769276619, new UnitPoint(0.492307412980992, 0.450000210123062), new UnitPoint(0.00769202744861275, 0.450000210123062), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999720214802, 0.257692499475479), 0.25, new UnitPoint(-2.79785197676574E-07, 0.257692499475479), new UnitPoint(0.499999720214802, 0.257692499475479), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999720214802, 0.450000210123062), 0.25, new UnitPoint(0.499999720214802, 0.450000210123062), new UnitPoint(-2.79785197676574E-07, 0.450000210123062), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'd':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000088867203, 0.442307544979095), 0.25, new UnitPoint(0.492307781467979, 0.503846005363542), new UnitPoint(8.88672033738658E-08, 0.442307544979095), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000088867203, 0.249999834331512), 0.25, new UnitPoint(8.88672033738658E-08, 0.249999834331512), new UnitPoint(0.228493183855377, 0.000926646218435079), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000088867203, 0.249999834331512), 0.25, new UnitPoint(0.250000088867203, -1.65668488039117E-07), new UnitPoint(0.500000088867203, 0.249999834331512), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(8.88672033738658E-08, 0.442307544979095), new UnitPoint(8.88672033738658E-08, 0.249999834331512))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000088867203, 0.249999834331512), new UnitPoint(0.500000088867203, 0.99999977472687))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000088867203, 0.99999977472687), new UnitPoint(0.492309659179703, 0.99999977472687))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.492309659179703, 0.99999977472687), new UnitPoint(0.492309659179703, 0.503846002849579))));
                    break;
                case 'e':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507690305175799, 0.257692011259079), new UnitPoint(0.499999875488299, 0.257692011259079))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999875488299, 0.35384586658287), new UnitPoint(0.00769030517579949, 0.35384586658287))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769030517579949, 0.35384586658287), new UnitPoint(0.00769030517579949, 0.257692011259079))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999875488299, 0.35384586658287), new UnitPoint(0.499999875488299, 0.449999721906662))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.24511700505536E-07, 0.449999721906662), new UnitPoint(-1.24511700505536E-07, 0.257692011259079))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999875488299, 0.257692011259079), 0.25769230723381, new UnitPoint(0.249999875488299, -2.95974730946114E-07), new UnitPoint(0.50769218272211, 0.257692011259079), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999875488299, 0.257692011259079), 0.24230769276619, new UnitPoint(0.00769218272210992, 0.257692011259079), new UnitPoint(0.249999875488299, 0.015384318492889), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999875488299, 0.449999721906662), 0.25, new UnitPoint(0.499999875488299, 0.449999721906662), new UnitPoint(-1.24511700505536E-07, 0.449999721906662), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999875488299, 0.257692011259079), 0.25, new UnitPoint(-1.24511700505536E-07, 0.257692011259079), new UnitPoint(0.499999875488299, 0.257692011259079), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'f':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000113281303, 0.87499968045807), 0.125, new UnitPoint(0.250000113281303, 0.99999968045807), new UnitPoint(0.125000113281303, 0.87499968045807), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000113281303, 0.87499968045807), 0.11730769276619, new UnitPoint(0.250000113281303, 0.99230737322426), new UnitPoint(0.132692420515113, 0.87499968045807), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.13281302560608E-07, 0.692307391105652), new UnitPoint(1.13281302560608E-07, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000113281303, 0.692307391105652), new UnitPoint(0.250000113281303, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000113281303, 0.87499968045807), new UnitPoint(0.125000113281303, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000113281303, -2.89739608971828E-07), new UnitPoint(0.125000113281303, 0.692307391105652))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.13281302560608E-07, 0.692307391105652), new UnitPoint(0.125000113281303, 0.692307391105652))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000113281303, 0.692307391105652), new UnitPoint(0.132694357666004, 0.692307391105652))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132694357666004, 0.87499968045807), new UnitPoint(0.132694357666004, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132694357666004, -2.89739608971828E-07), new UnitPoint(0.132694357666004, 0.692307391105652))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.13281302560608E-07, 0.69999966853714), new UnitPoint(0.125000113281303, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132694357666004, 0.69999966853714), new UnitPoint(0.250000113281303, 0.69999966853714))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000113281303, 0.99230734342194), new UnitPoint(0.250000113281303, 0.99999968045807))));
                    break;
                case 'g':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999755859406, 0.250000074094772), 0.25, new UnitPoint(0.249999755859406, 7.40947720054286E-08), new UnitPoint(0.499999755859406, 0.250000074094772), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999755859406, 0.75000004429245), 0.25, new UnitPoint(0.499999755859406, 0.75000004429245), new UnitPoint(-2.44140593963493E-07, 0.75000004429245), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999755859406, 0.250000074094772), 0.24230769276619, new UnitPoint(0.249999755859406, 0.00769238132858201), new UnitPoint(0.492307448625596, 0.250000074094772), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999755859406, 0.557692333644867), 0.25, new UnitPoint(-2.44140593963493E-07, 0.557692333644867), new UnitPoint(0.218991010866993, 0.309622872134597), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999755859406, 0.557692333644867), 0.25, new UnitPoint(0.249999755859406, 0.307692333644867), new UnitPoint(0.492307450508768, 0.496153881326726), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999755859406, 0.250000074094772), new UnitPoint(0.499999755859406, 0.75000004429245))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.44140593963493E-07, 0.75000004429245), new UnitPoint(-2.44140593963493E-07, 0.557692333644867))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.492305511474605, 0.496153875774384), new UnitPoint(0.492305511474605, 0.250000074094772))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999755859406, 0.0076923701527119), new UnitPoint(0.249999755859406, 3.31165790970478E-08))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'h':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.6679690512974E-07, 1.00000015620422), new UnitPoint(0.00769377758789602, 1.00000015620422))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769377758789602, 1.00000015620422), new UnitPoint(0.00769377758789602, 0.503846384326935))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.6679690512974E-07, 1.00000015620422), new UnitPoint(-4.6679690512974E-07, 2.15808867998213E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999533203095, 2.15808867998213E-07), new UnitPoint(0.499999533203095, 0.442307926456451))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999533203095, 0.442307926456451), 0.25, new UnitPoint(0.499999533203095, 0.442307926456451), new UnitPoint(0.00769183855373257, 0.503846378774592), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'i':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.60488280964455E-05, 4.65000152993778E-07), new UnitPoint(2.72460901840077E-07, 0.70362358101654))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00773647851559645, 9.71639633029486E-07), new UnitPoint(0.00769070214840184, 0.7036240578537))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769070214840184, 0.70362393864441), new UnitPoint(2.72460901840077E-07, 0.70362358101654))));
                    break;
                case 'j':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.117309826171905, 1.0000000096283), new UnitPoint(0.117309826171905, 0.315591940971375))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.117309826171905, 0.307692328783035), new UnitPoint(0.117309826171905, 0.124999994727135))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000255859405, 1.0000000096283), new UnitPoint(0.117309826171905, 1.0000000096283))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.55859404774128E-07, -3.41022013752856E-09), new UnitPoint(2.55859404774128E-07, 0.00769233362591271))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.125000255859405, 0.124999994727135), new UnitPoint(0.125000255859405, 1.0000000096283))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(2.55859404774128E-07, 0.124999994727135), 0.11730769276619, new UnitPoint(2.55859404774128E-07, 0.00769230196094502), new UnitPoint(0.117307948625594, 0.124999994727135), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(2.55859404774128E-07, 0.124999994727135), 0.125, new UnitPoint(2.55859404774128E-07, -5.27286497797874E-09), new UnitPoint(0.125000255859405, 0.124999994727135), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'k':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.39258000078735E-08, 0.99999968045807), new UnitPoint(0.00769422045900114, 0.99999968045807))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.010021185791004, 0.508551218448639), new UnitPoint(0.507694220459001, 0.692307391105652))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.010021185791004, 0.508551218448639), new UnitPoint(0.513133978759804, 0.00543899172401402))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769422045900114, 0.515891888080597), new UnitPoint(0.505027747070301, 0.699523487030029))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769422045900114, 0.515891888080597), new UnitPoint(0.00769422045900114, 0.99999968045807))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.39258000078735E-08, 0.99999968045807), new UnitPoint(-2.39258000078735E-08, -2.89739608971828E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769422045900114, -2.89739608971828E-07), new UnitPoint(0.00769422045900114, 0.499999680458069))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769422045900114, 0.499999680458069), new UnitPoint(0.507694220459001, -2.89739608971828E-07))));
                    break;
                case 'l':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.44139641836227E-09, 1.00000015620422), new UnitPoint(-2.44139641836227E-09, 2.15808867998213E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769042724610358, 2.15808867998213E-07), new UnitPoint(0.00769042724610358, 1.00000015620422))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769042724610358, 1.00000015620422), new UnitPoint(-2.44139641836227E-09, 1.00000015620422))));
                    break;
                case 'm':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2423062202148, 0.565384437152863), new UnitPoint(0.2423062202148, -1.59433364954609E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.2423062202148, -1.59433364954609E-07), new UnitPoint(0.250000464599601, -1.59433364954609E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.4923062202148, -1.59433364954609E-07), new UnitPoint(0.4923062202148, 0.565384437152863))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.64599601457394E-07, 0.565384437152863), new UnitPoint(4.64599601457394E-07, -1.59433364954609E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000464599601, 0.565384437152863), new UnitPoint(0.250000464599601, -1.59433364954609E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.3673062202148, 0.565384437152863), 0.125, new UnitPoint(0.4923062202148, 0.565384437152863), new UnitPoint(0.2423062202148, 0.565384437152863), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.125000464599601, 0.565384437152863), 0.125, new UnitPoint(0.250000464599601, 0.565384437152863), new UnitPoint(4.64599601457394E-07, 0.565384437152863), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'n':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-4.58740196052077E-07, -2.95974731001625E-07), new UnitPoint(-4.58740196052077E-07, 0.565384330413818))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999541259804, 0.565384330413818), new UnitPoint(0.249999541259804, -2.95974731001625E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.124999541259804, 0.565384330413818), 0.125, new UnitPoint(0.249999541259804, 0.565384330413818), new UnitPoint(-4.58740196052077E-07, 0.565384330413818), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'o':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000300292996, 0.442307926456451), 0.25, new UnitPoint(0.500000300292996, 0.442307926456451), new UnitPoint(3.0029299580292E-07, 0.442307926456451), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000300292996, 0.250000215808868), 0.25, new UnitPoint(3.0029299580292E-07, 0.250000215808868), new UnitPoint(0.250000300292996, 2.15808867998213E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000300292996, 0.250000215808868), 0.25, new UnitPoint(0.250000300292996, 2.15808867998213E-07), new UnitPoint(0.500000300292996, 0.250000215808868), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.500000300292996, 0.442307926456451), new UnitPoint(0.500000300292996, 0.250000215808868))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(3.0029299580292E-07, 0.250000215808868), new UnitPoint(3.0029299580292E-07, 0.442307926456451))));
                    break;
                case 'p':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.67675802692702E-07, -1.04441404302769E-07), new UnitPoint(0.00769006201169731, -1.04441404302769E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769006201169731, -1.04441404302769E-07), new UnitPoint(0.00769006201169731, 0.4961537382164))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-3.67675802692702E-07, -1.04441404302769E-07), new UnitPoint(-3.67675802692702E-07, 0.749999906734467))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999632324197, 0.749999906734467), new UnitPoint(0.499999632324197, 0.557692196086884))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999632324197, 0.557692196086884), 0.25, new UnitPoint(0.007691937674835, 0.496153743768743), new UnitPoint(0.232999024621982, 0.308270907224535), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999632324197, 0.557692196086884), 0.25, new UnitPoint(0.249999632324197, 0.307692196086884), new UnitPoint(0.499999632324197, 0.557692196086884), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999632324197, 0.749999906734467), 0.25, new UnitPoint(0.499999632324197, 0.749999906734467), new UnitPoint(-3.67675802692702E-07, 0.749999906734467), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'q':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999998291003, -4.89463786834676E-07), new UnitPoint(0.492305753906301, -4.89463786834676E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.492305753906301, -4.89463786834676E-07), new UnitPoint(0.492305753906301, 0.496153384447098))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999998291003, -4.89463786834676E-07), new UnitPoint(0.499999998291003, 0.749999523162842))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.70899738805019E-09, 0.749999523162842), new UnitPoint(-1.70899738805019E-09, 0.557691872119904))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999998291003, 0.557691872119904), 0.25, new UnitPoint(-1.70899738805019E-09, 0.557691872119904), new UnitPoint(0.232083640639445, 0.308334690293309), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999998291003, 0.557691872119904), 0.25, new UnitPoint(0.249999998291003, 0.307691872119904), new UnitPoint(0.492307692940365, 0.496153419801763), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999998291003, 0.749999523162842), 0.25, new UnitPoint(0.499999998291003, 0.749999523162842), new UnitPoint(-1.70899738805019E-09, 0.749999523162842), CommonEnums.eArc3PDirection.kCCW)));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, -0.3));
                    });
                    break;
                case 'r':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.250000416259802, 0.692307523162842), new UnitPoint(0.250000416259802, 0.684615245731354))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769084594730174, 0.442307523162842), new UnitPoint(0.00769084594730174, -1.278800960125E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(4.16259801738761E-07, 0.442307523162842), new UnitPoint(4.16259801738761E-07, -1.278800960125E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000416259802, 0.442307523162842), 0.24230769276619, new UnitPoint(0.250000416259802, 0.684615215929032), new UnitPoint(0.00769272349361216, 0.442307523162842), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.250000416259802, 0.442307523162842), 0.25, new UnitPoint(0.250000416259802, 0.692307523162842), new UnitPoint(4.16259801738761E-07, 0.442307523162842), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 's':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.180769268587106, 0.519230928424835), 0.173076927661896, new UnitPoint(0.353846196249002, 0.519230928424835), new UnitPoint(0.180769268587106, 0.346154000762939), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.180769268587106, 0.173077073101044), 0.173076927661896, new UnitPoint(0.00769234092521032, 0.173077073101044), new UnitPoint(0.180769268587106, 0.34615400076294), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.180769268587106, 0.173077073101044), 0.180769234895706, new UnitPoint(3.36913998921773E-08, 0.173077073101044), new UnitPoint(0.128597481705889, 1.51073871745844E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.180769268587106, 0.519230928424835), 0.165384620428085, new UnitPoint(0.346153889015191, 0.519230928424835), new UnitPoint(0.180769268587106, 0.35384630799675), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.180769268587106, 0.173077073101044), 0.180769234895706, new UnitPoint(0.232941055468324, 1.51073871745844E-07), new UnitPoint(0.180769268587106, 0.35384630799675), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.20926090577223E-06, 0.173077073101044), new UnitPoint(0.00769263894840577, 0.173077073101044))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.346155468538306, 0.519230928424835), new UnitPoint(0.353845898225806, 0.519230928424835))));
                    break;
                case 't':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999895263699, 0.692308199901581), new UnitPoint(0.249999895263699, 0.70000047733307))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132690324951199, 1.00000042964935), new UnitPoint(0.124999895263699, 1.00000042964935))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132690324951199, 0.70000047733307), new UnitPoint(0.249999895263699, 0.70000047733307))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.124999895263699, 0.70000047733307), new UnitPoint(-1.04736301409503E-07, 0.70000047733307))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132690324951199, 0.692308199901581), new UnitPoint(0.132690324951199, 0.125000489253998))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132690324951199, 0.70000047733307), new UnitPoint(0.132690324951199, 1.00000042964935))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.124999895263699, 0.70000047733307), new UnitPoint(0.124999895263699, 1.00000042964935))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.124999895263699, 0.692308199901581), new UnitPoint(0.124999895263699, 0.125000489253998))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.132690324951199, 0.692308199901581), new UnitPoint(0.249999895263699, 0.692308199901581))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.124999895263699, 0.692308199901581), new UnitPoint(-1.04736301409503E-07, 0.692308199901581))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.04736301409503E-07, 0.692308199901581), new UnitPoint(-1.04736301409503E-07, 0.70000047733307))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999895263699, 0.125000489253998), 0.11730769276619, new UnitPoint(0.132692202497509, 0.125000489253998), new UnitPoint(0.249999895263699, 0.00769279648780802), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.249999895263699, 0.125000489253998), 0.125, new UnitPoint(0.124999895263699, 0.125000489253998), new UnitPoint(0.249999895263699, 4.89253998037231E-07), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'u':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515386261579515, 0.69230753904724), new UnitPoint(0.507692017194714, 0.69230753904724))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769201719471369, 0.69230753904724), new UnitPoint(1.58750721368506E-06, 0.69230753904724))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515386261579515, 0.249999828399658), new UnitPoint(0.515386261579515, 0.69230753904724))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.58750721368506E-06, 0.69230753904724), new UnitPoint(1.58750721368506E-06, 0.249999828399658))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00769201719471369, 0.249999828399658), new UnitPoint(0.00769201719471369, 0.69230753904724))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507692017194714, 0.249999828399658), new UnitPoint(0.507692017194714, 0.69230753904724))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692017194714, 0.249999828399658), 0.25769230723381, new UnitPoint(0.320184574450913, -1.82590472075361E-07), new UnitPoint(0.515384324428524, 0.249999828399658), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692017194714, 0.249999828399658), 0.25769230723381, new UnitPoint(-2.90039096739747E-07, 0.249999828399658), new UnitPoint(0.195199393359488, -1.65947688535173E-07), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.257692017194714, 0.249999828399658), 0.25, new UnitPoint(0.00769201719471369, 0.249999828399658), new UnitPoint(0.507692017194714, 0.249999828399658), CommonEnums.eArc3PDirection.kCCW)));
                    break;
                case 'v':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00723277758789465, 0.6949198346405), new UnitPoint(0.257232777587895, 0.00261221339988699))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507232777587895, 0.6949198346405), new UnitPoint(0.257232777587895, 0.00261221339988699))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.11572298067131E-07, 0.69230724385071), new UnitPoint(0.250000111572298, -4.36994552988068E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.264469258300799, -4.36994552988068E-07), new UnitPoint(0.514469258300799, 0.69230724385071))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(1.11572298067131E-07, 0.69230724385071), new UnitPoint(0.00723277758789465, 0.6949198346405))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507232777587895, 0.6949198346405), new UnitPoint(0.514469258300799, 0.69230724385071))));
                    break;
                case 'w':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507571904785202, 0.69367485608673), new UnitPoint(0.382571904785202, 0.00136717524147001))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.382571904785202, 0.00136717524147001), new UnitPoint(0.257571904785202, 0.69367485608673))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257571904785202, 0.69367485608673), new UnitPoint(0.132571904785202, 0.00136717524147001))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00757190478520187, 0.69367485608673), new UnitPoint(0.132571904785202, 0.00136717524147001))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.69287099285975E-07, 0.69230800237274), new UnitPoint(0.124999730712901, 3.81132126026085E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.390140264160202, 3.81132126026085E-07), new UnitPoint(0.515140264160202, 0.69230800237274))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-2.69287099285975E-07, 0.69230800237274), new UnitPoint(0.00757190478520187, 0.69367485608673))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.507571904785202, 0.69367485608673), new UnitPoint(0.515140264160202, 0.69230800237274))));
                    break;
                case 'x':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623726513669709, 0.696811173126221), new UnitPoint(0.506237265136697, 0.00450349228096003))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.512474295166001, 0.692307386562347), new UnitPoint(0.0124742951660011, -2.94282912982613E-07))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623726513669709, 0.00450349228096003), new UnitPoint(0.251491781738302, 0.344088230297089))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(2.35107400214929E-07, 0.692307386562347), new UnitPoint(0.251491781738302, 0.344088230297089))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.512474295166001, 0.00900727884483299), new UnitPoint(0.270469900634801, 0.344088230297089))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.518707510497997, 0.687803599998474), new UnitPoint(0.270469900634801, 0.344088230297089))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623726513669709, 0.696811173126221), new UnitPoint(2.35107400214929E-07, 0.692307386562347))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.512474295166001, 0.692307386562347), new UnitPoint(0.518707510497997, 0.687803599998474))));
                    break;
                case 'y':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-7.32419636051418E-09, 0.69230770388031), new UnitPoint(0.249999992675804, 0.346153848556519))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.249999992675804, 2.30350489793807E-08), new UnitPoint(0.249999992675804, 0.346153848556519))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-7.32419636051418E-09, 0.69230770388031), new UnitPoint(0.00623702270510051, 0.69681143083954))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.493766777343801, 0.69681143083954), new UnitPoint(0.249999992675804, 0.359292083171844))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623702270510051, 0.69681143083954), new UnitPoint(0.249999992675804, 0.359292083171844))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999992675804, 0.69230770388031), new UnitPoint(0.257694237060498, 0.356804721740723))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.257694237060498, 2.30350489793807E-08), new UnitPoint(0.257694237060498, 0.356804721740723))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999992675804, 0.69230770388031), new UnitPoint(0.493766777343801, 0.69681143083954))));
                    break;
                case 'z':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3232419604492E-07, 0.69681190496826), new UnitPoint(-1.3232419604492E-07, 0.7045041227951))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.00623308300779968, 4.07756804987613E-07), new UnitPoint(0.515041218994099, 0.7045041227951))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.515041218994099, 0.7045041227951), new UnitPoint(-1.3232419604492E-07, 0.7045041227951))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999867675804, 0.004504194320679), new UnitPoint(-1.3232419604492E-07, 0.004504194320679))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(-1.3232419604492E-07, 0.004504194320679), new UnitPoint(0.499999867675804, 0.69681190496826))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.499999867675804, 0.69681190496826), new UnitPoint(-1.3232419604492E-07, 0.69681190496826))));
                    break;
                case '{':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.418574, 0.504432), 0.193198, new UnitPoint(0.420167, 0.697623), new UnitPoint(0.225522, 0.496908), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.000424, 0.598391), 0.249577, new UnitPoint(0.0, 0.348814), new UnitPoint(0.223048, 0.485577), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.202462, 0.496009), 0.023077, new UnitPoint(0.223047, 0.485578), new UnitPoint(0.225522, 0.496907), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.418574, 0.193198), 0.193198, new UnitPoint(0.225522, 0.200722), new UnitPoint(0.420167, 7E-06), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.000424, 0.099238), 0.249577, new UnitPoint(0.223048, 0.212051), new UnitPoint(0.0, 0.348814), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.202462, 0.201621), 0.023077, new UnitPoint(0.225522, 0.200722), new UnitPoint(0.223047, 0.212052), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.418574, 0.504432), 0.185506, new UnitPoint(0.420104, 0.689931), new UnitPoint(0.233209, 0.497207), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.418574, 0.193198), 0.185506, new UnitPoint(0.233209, 0.200422), new UnitPoint(0.420104, 0.007699), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.202462, 0.496009), 0.030769, new UnitPoint(0.229909, 0.4821), new UnitPoint(0.233208, 0.497207), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.202462, 0.201621), 0.030769, new UnitPoint(0.233208, 0.200423), new UnitPoint(0.229909, 0.215529), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.000424, 0.099238), 0.257269, new UnitPoint(0.22991, 0.215528), new UnitPoint(0.062865, 0.348814), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.000424, 0.598391), 0.257269, new UnitPoint(0.062865, 0.348814), new UnitPoint(0.22991, 0.4821), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.420167, 0.697623), new UnitPoint(0.420103, 0.689931))));
                    break;
                case '|':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.848814), new UnitPoint(0.0, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.007692, 0.848814), new UnitPoint(0.007692, 0.0))));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 0.848814), new UnitPoint(0.007692, 0.848814))));
                    break;
                case '}':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.001593, 0.193198), 0.193198, new UnitPoint(0.0, 7E-06), new UnitPoint(0.194645, 0.200722), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.419742, 0.099239), 0.249577, new UnitPoint(0.420165, 0.348815), new UnitPoint(0.197117, 0.212052), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217703, 0.201621), 0.023077, new UnitPoint(0.197119, 0.212052), new UnitPoint(0.194644, 0.200722), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.001593, 0.504432), 0.193198, new UnitPoint(0.194645, 0.496908), new UnitPoint(0.0, 0.697623), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.419742, 0.598392), 0.249577, new UnitPoint(0.197117, 0.485579), new UnitPoint(0.420165, 0.348816), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217703, 0.496009), 0.023077, new UnitPoint(0.194644, 0.496907), new UnitPoint(0.197119, 0.485578), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.001593, 0.193198), 0.185506, new UnitPoint(6.3E-05, 0.007699), new UnitPoint(0.186958, 0.200422), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.001593, 0.504432), 0.185506, new UnitPoint(0.186958, 0.497207), new UnitPoint(6.3E-05, 0.689931), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217703, 0.201621), 0.030769, new UnitPoint(0.190257, 0.215529), new UnitPoint(0.186957, 0.200423), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.217703, 0.496009), 0.030769, new UnitPoint(0.186957, 0.497207), new UnitPoint(0.190257, 0.4821), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.419742, 0.598392), 0.257269, new UnitPoint(0.190256, 0.482102), new UnitPoint(0.3573, 0.348816), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.419742, 0.099239), 0.257269, new UnitPoint(0.3573, 0.348815), new UnitPoint(0.190256, 0.215529), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.0, 7E-06), new UnitPoint(6.4E-05, 0.007698))));
                    break;
                case '~':
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.0), 0.246155, new UnitPoint(0.442411, 0.158226), new UnitPoint(0.00769, 0.0), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.636856, 0.321423), 0.253845, new UnitPoint(0.4424, 0.158254), new UnitPoint(0.890701, 0.321423), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.253845, 0.0), 0.253845, new UnitPoint(0.448301, 0.163169), new UnitPoint(0.0, 0.0), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(0.636856, 0.321423), 0.246155, new UnitPoint(0.448291, 0.163198), new UnitPoint(0.883011, 0.321423), CommonEnums.eArc3PDirection.kCCW)));
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(0.883011, 0.321423), new UnitPoint(0.890701, 0.321423))));
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(new UnitPoint(0.0, 0.25));
                    });
                    break;
            }
            return list;
        }

        private static UnitPoint smethod_4(UnitPoint unitPoint_2, double double_0)
        {
            return new UnitPoint(unitPoint_2.XWhole * double_0, unitPoint_2.YWhole * double_0);
        }

        private void method_0(UnitPoint unitPoint_2)
        {
            if (CommandParam != null)
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, GetVectorTextDrawObjs(unitPoint_2, CommandParam));
                CurrentCanvas.DoInvalidate();
            }
        }

        private void method_1(UnitPoint unitPoint_2)
        {
            VectorTextParam selectedObject = new();
            FrmInputDialog frmInputDialog = new();
            frmInputDialog.SelectedObject = selectedObject;
            FrmInputDialog frmInputDialog2 = frmInputDialog;
            frmInputDialog2.ShowModal();
            if (frmInputDialog2.IsOkClicked)
            {
                CommandParam = frmInputDialog2.SelectedObject as VectorTextParam;
                if (CommandParam != null && !string.IsNullOrEmpty(CommandParam.Text))
                {
                    CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, GetVectorTextDrawObjs(unitPoint_2, CommandParam));
                    CurrentCanvas.DoInvalidate();
                }
                else
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                }
            }
            else
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("TEXTTOOLS");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TEXT_VARIABLE");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

    }
}
