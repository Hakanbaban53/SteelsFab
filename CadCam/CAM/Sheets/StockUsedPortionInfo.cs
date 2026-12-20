using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace SteelsCAM.CadCam
{
    public class StockUsedPortionInfo : ICloneable
    {
        [CompilerGenerated]
        private sealed class Class1855
        {
            private sealed class Class1856
            {

                public UsedPortionTool usedPortionTool_0;

                public CloseShapeTool closeShapeTool_0;

                public void method_0(IDrawObject idrawObject_0)
                {
                    if (closeShapeTool_0.IsPointInside(idrawObject_0.GetPolylinePoints(isAllPoints: false).First()))
                    {
                        usedPortionTool_0.UsedIDrawObjs.Add(idrawObject_0);
                    }
                }
            }

            public List<UsedPortionTool> list_0;

            public StockUsedPortionInfo stockUsedPortionInfo_0;

            public void method_0(List<UnitPoint> list_1)
            {
                UsedPortionTool usedPortionTool_0 = new();
                List<UnitPoint> list = [.. list_1];
                UnitPoint unitPoint = list.First();
                UnitPoint unitPoint_ = list.Last();
                if (!unitPoint.EqualsInPrecision4(unitPoint_))
                {
                    list.Add(unitPoint);
                }
                PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter([.. list]));
                CloseShapeTool closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLine);
                usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
                stockUsedPortionInfo_0.SheetDrawObjs.ForEach(idrawObject_0 =>
                {
                    if (closeShapeTool_0.IsPointInside(idrawObject_0.GetPolylinePoints(isAllPoints: false).First()))
                    {
                        usedPortionTool_0.UsedIDrawObjs.Add(idrawObject_0);
                    }
                });
                usedPortionTool_0.UpdateShapeLocation();
                list_0.Add(usedPortionTool_0);
            }
        }

        [XmlIgnore]
        private List<IDrawObject> list_0;

        [XmlIgnore]
        private List<IDrawObject> SheetDrawObjs
        {
            get
            {
                list_0 ??= [];
                return list_0;
            }

            set => list_0 = value;
        }

        [field: CompilerGenerated]
        public List<List<UnitPoint>> UsedSheetPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [XmlIgnore]
        public ReadOnlyCollection<IDrawObject> UsedSheetDrawObjs => SheetDrawObjs.AsReadOnly();

        public StockUsedPortionInfo()
        {
            UsedSheetPoints = [];
        }

        public object Clone()
        {
            StockUsedPortionInfo stockUsedPortionInfo = new()
            {
                list_0 = [.. UsedSheetDrawObjs.Select(idrawObject_0 => idrawObject_0.Clone())],
                UsedSheetPoints = []
            };
            foreach (List<UnitPoint> usedSheetPoint in UsedSheetPoints)
            {
                List<UnitPoint> item = [.. usedSheetPoint.Select(unitPoint_0 => new UnitPoint(unitPoint_0))];
                stockUsedPortionInfo.UsedSheetPoints.Add(item);
            }
            return stockUsedPortionInfo;
        }

        public List<UsedPortionTool> GetUsedPortionTools()
        {
            List<UsedPortionTool> list_0 = [];
            UsedSheetPoints.ForEach(collection =>
            {
                UsedPortionTool usedPortionTool_0 = new();
                List<UnitPoint> list = [.. collection];
                UnitPoint unitPoint = list.First();
                UnitPoint unitPoint_ = list.Last();
                if (!unitPoint.EqualsInPrecision4(unitPoint_))
                {
                    list.Add(unitPoint);
                }
                PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter([.. list]));
                CloseShapeTool closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLine);
                usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
                SheetDrawObjs.ForEach(idrawObject_0 =>
                {
                    if (closeShapeTool_0.IsPointInside(idrawObject_0.GetPolylinePoints(isAllPoints: false).First()))
                    {
                        usedPortionTool_0.UsedIDrawObjs.Add(idrawObject_0);
                    }
                });
                usedPortionTool_0.UpdateShapeLocation();
                list_0.Add(usedPortionTool_0);
            });
            return list_0;
        }

        public List<IDrawObject> GetUsedSheetDrawObjs()
        {
            return [.. SheetDrawObjs];
        }

        public static bool Save()
        {
            return true;
        }

        public static bool Remove()
        {
            return true;
        }

        public static StockUsedPortionInfo CreateNew(List<IDrawObject> list2, List<List<UnitPoint>> list3)
        {
            StockUsedPortionInfo stockUsedPortionInfo = new()
            {
                list_0 = [.. list2]
            };
            stockUsedPortionInfo.UsedSheetPoints.AddRange(list3);
            return stockUsedPortionInfo;
        }

    }
}
