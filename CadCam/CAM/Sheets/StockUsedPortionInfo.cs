using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class StockUsedPortionInfo : ICloneable
    {

        private List<IDrawObject>? otherDrawObjects;

        private List<IDrawObject> SheetDrawObjs
        {
            get
            {
                otherDrawObjects ??= [];
                return otherDrawObjects;
            }

            set => otherDrawObjects = value;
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
                otherDrawObjects = [.. UsedSheetDrawObjs.Select(drawObject => drawObject.Clone())],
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
                UnitPoint secondUnitPoint = list.Last();
                if (!unitPoint.EqualsInPrecision4(secondUnitPoint))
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
                otherDrawObjects = [.. drawObjects]
            };
            stockUsedPortionInfo.UsedSheetPoints.AddRange(unitPoints);
            return stockUsedPortionInfo;
        }

    }
}
