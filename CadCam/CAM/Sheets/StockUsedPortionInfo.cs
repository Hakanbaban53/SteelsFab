using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class StockUsedPortionInfo : ICloneable
    {

        private List<IDrawObject>? list_0;

        private List<IDrawObject> SheetDrawObjs
        {
            get
            {
                list_0 ??= [];
                return list_0;
            }

            set => list_0 = value;
        }

        public List<List<UnitPoint>> UsedSheetPoints { get; set; }

        public ReadOnlyCollection<IDrawObject> UsedSheetDrawObjs => SheetDrawObjs.AsReadOnly();

        public StockUsedPortionInfo()
        {
            UsedSheetPoints = [];
        }

        public object Clone()
        {
            StockUsedPortionInfo stockUsedPortionInfo = new()
            {
                list_0 = [.. UsedSheetDrawObjs.Select(drawObject => drawObject.Clone())],
                UsedSheetPoints = []
            };
            foreach (List<UnitPoint> usedSheetPoint in UsedSheetPoints)
            {
                List<UnitPoint> item = [.. usedSheetPoint.Select(unitPoint => new UnitPoint(unitPoint))];
                stockUsedPortionInfo.UsedSheetPoints.Add(item);
            }
            return stockUsedPortionInfo;
        }

        public List<UsedPortionTool> GetUsedPortionTools()
        {
            List<UsedPortionTool> usedPortions = [];
            UsedSheetPoints.ForEach(collection =>
            {
                UsedPortionTool usedPortion = new();
                List<UnitPoint> list = [.. collection];
                UnitPoint unitPoint = list.First();
                UnitPoint unitPoint_ = list.Last();
                if (!unitPoint.EqualsInPrecision4(unitPoint_))
                {
                    list.Add(unitPoint);
                }
                PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter([.. list]));
                CloseShapeTool closedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLine);
                usedPortion.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
                SheetDrawObjs.ForEach(drawObject =>
                {
                    if (closedShapeOuterLayer.IsPointInside(drawObject.GetPolylinePoints(isAllPoints: false).First()))
                    {
                        usedPortion.UsedIDrawObjs.Add(drawObject);
                    }
                });
                usedPortion.UpdateShapeLocation();
                usedPortions.Add(usedPortion);
            });
            return usedPortions;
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

        public static StockUsedPortionInfo CreateNew(IReadOnlyList<IDrawObject> drawObjects, IReadOnlyList<List<UnitPoint>> unitPoints)
        {
            StockUsedPortionInfo stockUsedPortionInfo = new()
            {
                list_0 = [.. drawObjects]
            };
            stockUsedPortionInfo.UsedSheetPoints.AddRange(unitPoints);
            return stockUsedPortionInfo;
        }

    }
}
