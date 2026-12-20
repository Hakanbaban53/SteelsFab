using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class AutoCommonCutLeadPoint : CommonCutLeadPoint
    {
        public AutoCommonCutLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public AutoCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0)
            : base(newLeadPointInput_0.GetLeadSettings())
        {
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            IDrawObject targetShape = newLeadPointInput_0.TargetShape;
            Configuration configuration = newLeadPointInput_0.Configuration;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = targetCamShape.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
            closeShapeTool.Id = targetCamShape.CAMShapeParam.ClosedShapeOuterLayer.Id;
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(targetCamShape.CAMShapeParam.CommonCutObjects);
            closeShapeTool2.Id = targetShape.Id;
            DrawObjects = new List<IDrawObject> { targetShape.Clone() };
            OriginalDrawObject = targetShape;
            if (!((configuration.CommonCutStrategy != CommonEnums.CommonCutType.Type2) ? smethod_24(this, closeShapeTool) : smethod_26(this, closeShapeTool)))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            if (newLeadPointInput_0.IsAllowedToValidate)
            {
                LeadPoint leadPoint_ = this;
                newLeadPointInput_0.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_, bool_0: false);
            }
        }

        private static bool smethod_24(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            List<UnitPoint> list = null;
            if (drawObject.ShapeParam is PolyLineParameter)
            {
                list = ((PolyLineParameter)drawObject.ShapeParam).PolylinePoints;
            }
            else if (drawObject.ShapeParam is LineParameter)
            {
                list = ((LineParameter)drawObject.ShapeParam).Points.ToList();
            }
            LineParameter lineParameter = null;
            for (int i = 0; i < list.Count - 1; i++)
            {
                lineParameter = new LineParameter(list[i], list[i + 1]);
            }
            int num = -1;
            int num2 = -1;
            UnitPoint startPoint = lineParameter.StartPoint;
            for (int j = 0; j < list_.Count; j++)
            {
                IDrawObject drawObject2 = list_[j];
                bool flag = false;
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject2.ShapeParam as CurveParameter;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter2 = drawObject2.ShapeParam as LineParameter;
                            flag = startPoint.EqualsInPrecision(lineParameter2.StartPoint, 0.001);
                            break;
                        }
                }
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < list_.Count; k++)
            {
                IDrawObject drawObject3 = list_[k];
                bool flag2 = false;
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter2 = drawObject3.ShapeParam as CurveParameter;
                            flag2 = endPoint.EqualsInPrecision(curveParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter3 = drawObject3.ShapeParam as LineParameter;
                            flag2 = endPoint.EqualsInPrecision(lineParameter3.StartPoint, 0.001);
                            break;
                        }
                }
                if (flag2)
                {
                    num3 = k;
                    break;
                }
            }
            if ((num2 == -1 && num3 > -1) || (num2 > -1 && num3 == -1))
            {
                num2 = (num2 != -1 || num3 <= -1) ? num2 : num3;
                num3 = (num3 != -1 || num2 <= -1) ? num3 : num2;
                num = num2;
            }
            if (num == -1)
            {
                return false;
            }
            if (num3 == -1)
            {
                num3 = list_.Count / 2 + num2;
                if (num3 > list_.Count - 1)
                {
                    num3 = num3 - list_.Count - 1;
                }
            }
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            if (num2 > num3)
            {
                list2.AddRange(list_.Skip(num2).ToList());
                list2.AddRange(list_.Take(num3).ToList());
                list3.AddRange(list_.Skip(num3).Take(num2 - num3).ToList());
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < list_.Count; l++)
                {
                    list2.Add(list_[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    list2.Add(list_[m]);
                }
            }
            else
            {
                list2.AddRange(list_.Skip(num2).Take(num3 - num2).ToList());
                list3.AddRange(list_.Skip(num3).ToList());
                list3.AddRange(list_.Take(num2).ToList());
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(list2) == CommonEnums.eArc3PDirection.kCW)
                {
                    list2.Reverse();
                }
                UnitPoint unitPoint_ = list2[0].ShapeParam.Points.First();
                IDrawObject drawObject4 = (!unitPoint_.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Insert(0, drawObject4);
                bool flag3 = smethod_25(drawObject4.ShapeParam.Points[0], list2);
                bool flag4 = smethod_25(drawObject4.ShapeParam.Points.Last(), list2);
                if (flag3 && !flag4)
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points.Last();
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points[0];
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points.Last();
                }
            }
            else
            {
                if (ShapeHelper.GetDirection(list3) == CommonEnums.eArc3PDirection.kCW)
                {
                    list3.Reverse();
                }
                IDrawObject drawObject5 = (!list2[0].ShapeParam.Points.First().IsEqual(lineParameter.EndPoint)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Add(drawObject5);
                list2.AddRange(list3);
                leadPoint_0.LiPointOnShape = drawObject5.ShapeParam.Points.Last();
                leadPoint_0.LoPointOnShape = drawObject5.ShapeParam.Points[0];
            }
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list2);
            return true;
        }

        private static bool smethod_25(UnitPoint unitPoint_0, List<IDrawObject> list_0)
        {
            bool result = false;
            foreach (IDrawObject item in list_0)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = item.ShapeParam as CurveParameter;
                            result = unitPoint_0.EqualsInPrecision(curveParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = item.ShapeParam as LineParameter;
                            result = unitPoint_0.EqualsInPrecision(lineParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                }
            }
            return result;
        }

        private static bool smethod_26(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            List<UnitPoint> list = null;
            if (drawObject.ShapeParam is PolyLineParameter)
            {
                list = ((PolyLineParameter)drawObject.ShapeParam).PolylinePoints;
            }
            else if (drawObject.ShapeParam is LineParameter)
            {
                list = ((LineParameter)drawObject.ShapeParam).Points.ToList();
            }
            LineParameter lineParameter = null;
            for (int i = 0; i < list.Count - 1; i++)
            {
                lineParameter = new LineParameter(list[i], list[i + 1]);
            }
            int num = -1;
            int num2 = -1;
            UnitPoint startPoint = lineParameter.StartPoint;
            for (int j = 0; j < list_.Count; j++)
            {
                IDrawObject drawObject2 = list_[j];
                bool flag = false;
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject2.ShapeParam as CurveParameter;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter2 = drawObject2.ShapeParam as LineParameter;
                            flag = startPoint.EqualsInPrecision(lineParameter2.StartPoint, 0.001);
                            break;
                        }
                }
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < list_.Count; k++)
            {
                IDrawObject drawObject3 = list_[k];
                bool flag2 = false;
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter2 = drawObject3.ShapeParam as CurveParameter;
                            flag2 = endPoint.EqualsInPrecision(curveParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter3 = drawObject3.ShapeParam as LineParameter;
                            flag2 = endPoint.EqualsInPrecision(lineParameter3.StartPoint, 0.001);
                            break;
                        }
                }
                if (flag2)
                {
                    num3 = k;
                    break;
                }
            }
            if ((num2 == -1 && num3 > -1) || (num2 > -1 && num3 == -1))
            {
                num2 = (num2 != -1 || num3 <= -1) ? num2 : num3;
                num3 = (num3 != -1 || num2 <= -1) ? num3 : num2;
                num = num2;
            }
            if (num == -1)
            {
                return false;
            }
            List<IDrawObject> list2 = new();
            List<IDrawObject> source = list_.ToList();
            num3++;
            if (num3 <= list_.Count)
            {
                list2.AddRange(source.Skip(num3 - 1).ToList());
                list2.AddRange(source.Take(num3 - 1));
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < list_.Count; l++)
                {
                    list2.Add(list_[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    list2.Add(list_[m]);
                }
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(list2) == CommonEnums.eArc3PDirection.kCW)
                {
                    list2.Reverse();
                }
                UnitPoint unitPoint_ = list2[0].ShapeParam.Points.First();
                IDrawObject drawObject4 = (!unitPoint_.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Insert(0, drawObject4);
                bool flag3 = smethod_25(drawObject4.ShapeParam.Points[0], list2);
                bool flag4 = smethod_25(drawObject4.ShapeParam.Points.Last(), list2);
                if (flag3 && !flag4)
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points.Last();
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points[0];
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points.Last();
                }
            }
            else
            {
                list2[0].ShapeParam.Points.First();
                IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
                list2.Insert(0, drawObject5);
                leadPoint_0.LiPointOnShape = drawObject5.ShapeParam.Points.Last();
                leadPoint_0.LoPointOnShape = drawObject5.ShapeParam.Points[0];
            }
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list2);
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new AutoCommonCutLeadPoint(this);
        }
    }
}
