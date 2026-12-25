using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.Data;
using SteelsFab.CadCam.CAM.Sheets;

namespace SteelsFab.CadCam.CAM.Nesting.Algorithms
{
    /// <summary>What the sheet and pipe quick fit nesting have in common.</summary>
    internal abstract class QuickFitNestingAlgorithm
    {
        private protected int int_0;

        private int int_1;

        private protected NestingTaskContext? nestingTaskContext_0;

        private protected readonly bool bool_0 = true;

        private protected CamCanvas? wpfcamCanvas_0;

        private protected RectangleF rectangleF_0;

        private protected UnitPoint unitPoint_0;

        private protected double double_0;

        private protected double double_1;

        private protected double double_2;

        private protected double double_3;

        private protected double double_4;

        private protected double double_5;

        private protected double double_6 = 1.0;

        private protected double double_8 = 10.0;

        private protected double double_9 = 10.0;

        private protected int int_3 = 1;

        private protected readonly List<NestingShapeGroup> list_0 = [];

        private protected readonly List<NestingShapeGroup> list_1 = [];

        private protected readonly List<List<CAMShapeTool>> list_2 = [];

        private protected readonly List<List<CAMShapeTool>> list_3 = [];

        private protected readonly List<CAMShapeTool> list_4 = [];

        private protected readonly List<List<CAMShapeTool>> list_5 = [];

        private protected readonly List<List<CAMShapeTool>> list_6 = [];

        private protected readonly List<CAMShapeTool> list_9 = [];

        // Whether a shape whose left side has passed the sheet counts as not fitting.
        private protected virtual bool StopsAtSheetEdge => false;

        // The next set of shapes that nest well together.
        private protected abstract NestingShapeGroup BuildGroup(List<CAMShapeTool> candidates, IEnumerable<CAMShapeTool> available);

        private protected NestingTaskContext TaskContext => nestingTaskContext_0 ?? throw new UnreachableException("Nesting has not started.");

        private protected CamCanvas NestingCanvas => wpfcamCanvas_0 ?? throw new UnreachableException("Nesting has not started.");

        private protected void Method0(int int_4, string? string_0 = null, string? string_1 = null)
        {
            if (bool_0)
            {
                int_1 += int_4;
                TaskContext.ReportProgress(int_1 / (double)int_0 * 100.0, string_0, string_1);
            }
        }

        private protected void Method3()
        {
            Method4(NestingCanvas);
        }

        private protected void Method4(CamCanvas wpfcamCanvas_1)
        {
            if (bool_0 && TaskContext.CancellationToken.IsCancellationRequested)
            {
                wpfcamCanvas_1.IsCancelNesting = true;
                TaskContext.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private protected void Method5(CamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0)
        {
            camshapeTool_0.IsSelected = false;
            wpfcamCanvas_1.DataModel.AddObject(camshapeTool_0);
            Method0(wpfcamCanvas_1.CurrentSheetReplicateCount);
        }

        private protected void Method6(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10)
        {
            list_10.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.IsSelected = false;
            });
            list_10.ForEach(wpfcamCanvas_1.DataModel.AddObject);
            Method0(list_10.Count * wpfcamCanvas_1.CurrentSheetReplicateCount);
        }

        private protected List<CAMShapeTool> Method8(List<CAMShapeTool> list_10, int int_4, RectangleF rectangleF_2, CamCanvas wpfcamCanvas_1, out SizeF sizeF_0)
        {
            List<CAMShapeTool> list = Method9(list_10, int_4, rectangleF_2, wpfcamCanvas_1, out sizeF_0);
            if (list.Count > 0)
            {
                return list;
            }
            if (list_10.Count == 1)
            {
                return list;
            }
            list_10.RemoveAt(1);
            return Method9(list_10, int_4, rectangleF_2, wpfcamCanvas_1, out sizeF_0);
        }

        private List<CAMShapeTool> Method9(List<CAMShapeTool> list_10, int int_4, RectangleF rectangleF_2, CamCanvas wpfcamCanvas_1, out SizeF sizeF_0)
        {
            if (int_4 < list_10.Count)
            {
                list_10 = [.. list_10.Take(int_4)];
            }
            List<CAMShapeTool> list_11 = [];
            sizeF_0 = default;
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
            int num = 0;
            if (boundingRectangleLight.Height < rectangleF_2.Height && boundingRectangleLight.Width < rectangleF_2.Width)
            {
                list_10.ForEach(camshapeTool_0 =>
                {
                    list_11.Add((CAMShapeTool)camshapeTool_0.Clone());
                });
                sizeF_0 = Method10(list_11);
                int num2 = (int)(rectangleF_2.Height / sizeF_0.Height);
                int num3 = (int)(rectangleF_2.Width / sizeF_0.Width);
                num = num2 * num3;
            }
            int int_5 = Smethod4();
            int num4 = Smethod6();
            int int_6;
            for (int_6 = 1; int_6 < int_5; int_6++)
            {
                List<CAMShapeTool> list_12 = [];
                list_10.ForEach(camshapeTool_0 =>
                {
                    list_12.Add((CAMShapeTool)camshapeTool_0.Clone());
                });
                Smethod3(list_12, int_6 * num4, wpfcamCanvas_1);
                list_12.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.Rotation += int_6;
                    if (camshapeTool_0.Rotation > int_5)
                    {
                        camshapeTool_0.Rotation %= int_5;
                    }
                });
                boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_12);
                if (boundingRectangleLight.Height > rectangleF_2.Height || boundingRectangleLight.Width > rectangleF_2.Width)
                {
                    continue;
                }
                NestingHelper.MoveShapesToZeroLocation(list_12);
                SizeF sizeF = Method10(list_12);
                if (sizeF_0.IsZero)
                {
                    list_11 = list_12;
                    sizeF_0 = sizeF;
                    continue;
                }
                int num2 = (int)Math.Floor(rectangleF_2.Height / sizeF.Height);
                if (num2 == 0)
                {
                    continue;
                }
                int num5 = (int)Math.Floor(rectangleF_2.Width / sizeF.Width);
                int num6 = num2 * num5;
                if (num6 == num)
                {
                    int num7 = (int)Math.Floor(rectangleF_2.Height / sizeF_0.Height);
                    int num8 = (int)Math.Floor(rectangleF_2.Width / sizeF_0.Width);
                    RectangleF rectangleF = new(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num5, sizeF.Height * num2);
                    RectangleF rectangleF2 = new(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * num8, sizeF_0.Height * num7);
                    if (rectangleF.Width < rectangleF2.Width)
                    {
                        list_11 = list_12;
                        sizeF_0 = sizeF;
                    }
                }
                else if (num6 > num)
                {
                    num = num6;
                    list_11 = list_12;
                    sizeF_0 = sizeF;
                }
            }
            sizeF_0 = new SizeF(sizeF_0.Width.RoundToThreePrecision(), sizeF_0.Height.RoundToThreePrecision());
            return [.. from camshapeTool_0 in list_11
                    orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                    select camshapeTool_0];
        }

        private protected static SizeF Smethod0(IEnumerable<CAMShapeTool> ienumerable_0, ICanvas icanvas_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double horizontalScanDistance = configuration.HorizontalScanDistance;
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas_0;
            if (wPFCamCanvas == null)
            {
                return default;
            }
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, 0.0 - verticalScanDistance);
            UnitPoint unitPoint_1 = default;
            ref UnitPoint reference2 = ref unitPoint_1;
            reference2 = new UnitPoint(0.0 - horizontalScanDistance, 0.0);
            UnitPoint unitPoint_2 = default;
            ref UnitPoint reference3 = ref unitPoint_2;
            reference3 = new UnitPoint(horizontalScanDistance, 0.0);
            List<CloseShapeTool> list = [];
            List<CloseShapeTool> list2 = [];
            List<CloseShapeTool> list3 = [];
            List<CloseShapeTool> list4 = [];
            List<CloseShapeTool> list5 = [];
            double num = (wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0) + 0.0001;
            foreach (CAMShapeTool item3 in ienumerable_0)
            {
                item3.UpdateMeasurementsAndLocation();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                closeShapeTool.UpdateMeasurementsAndLocation();
                item3.OffsettedPart = closeShapeTool;
                list5.Add(closeShapeTool);
                CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
                CloseShapeTool item2 = (CloseShapeTool)closeShapeTool.Clone();
                list.Add(item2);
                list2.Add(item);
                list3.Add((CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
                list4.Add((CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
            }
            RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list5);
            UnitPoint unitPoint_3 = default;
            ref UnitPoint reference4 = ref unitPoint_3;
            reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height);
            UnitPoint unitPoint_4 = default;
            ref UnitPoint reference5 = ref unitPoint_4;
            reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
            list.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_3);
            });
            list2.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_4);
            });
            list3.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_3);
            });
            list4.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_4);
            });
            double num2 = boundingRectangleLightCached.Height;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list))
            {
                num2 -= verticalScanDistance;
                list.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_0);
                });
                list3.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_0);
                });
            }
            num2 += verticalScanDistance;
            double num3 = num2;
            double num4 = num3;
            double num5 = boundingRectangleLightCached.Width;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
            {
                num5 -= horizontalScanDistance;
                list2.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_1);
                });
                list4.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_1);
                });
            }
            num5 += horizontalScanDistance;
            double num6 = num5;
            double num7 = num6;
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, list4))
            {
                num5 += horizontalScanDistance;
                list2.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_2);
                });
                list4.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_2);
                });
            }
            UnitPoint unitPoint_5 = default;
            ref UnitPoint reference6 = ref unitPoint_5;
            reference6 = new UnitPoint(0.0, num2);
            list2.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_5);
            });
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
            {
                num5 += horizontalScanDistance;
                list2.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_2);
                });
            }
            ref UnitPoint reference7 = ref unitPoint_5;
            reference7 = new UnitPoint(0.0, num2 * 2.0);
            list2.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_5);
            });
            list5.AddRange(list);
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
            {
                num5 += horizontalScanDistance;
                list2.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint_2);
                });
            }
            num7 = num5;
            return new SizeF((float)num7, (float)num4);
        }

        private SizeF Method10(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            Method3();
            return CopyAsArrayHelper.GetSizeForCopyAsArray(ienumerable_0, Method3);
        }

        private protected void Method14(int int_4, NestingShapeGroup nestingShapeGroup_0, ref List<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> list = [.. ienumerable_0];
            int num = nestingShapeGroup_0.PossibleQuantity - int_4;
            IEnumerable<CAMShapeTool> enumerable = nestingShapeGroup_0.Shapes.Distinct(new CAMShapeIDComparer());
            using (IEnumerator<CAMShapeTool> enumerator = enumerable.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Predicate<CAMShapeTool>? predicate = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                    List<CAMShapeTool> list2 = [.. list.Where(func)];
                    predicate = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                    _ = list.RemoveAll(predicate);
                    if (list2.Count > num)
                    {
                        list2.RemoveRange(0, num);
                    }
                    else
                    {
                        list2.RemoveRange(0, list2.Count);
                    }
                    if (list2.Count > 0)
                    {
                        list.AddRange(list2);
                    }
                }
            }
            ienumerable_0 = list;
            _ = list_0.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
            Method16(ienumerable_0);
            _ = list_0.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
        }

        private protected void Method15(int int_4, NestingShapeGroup nestingShapeGroup_0, ref List<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> list = [.. ienumerable_0];
            int num = nestingShapeGroup_0.PossibleQuantity - int_4;
            using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Predicate<CAMShapeTool>? predicate = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                    List<CAMShapeTool> list2 = [.. list.Where(func)];
                    predicate = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                    _ = list.RemoveAll(predicate);
                    if (list2.Count > num)
                    {
                        list2.RemoveRange(0, num);
                    }
                    else
                    {
                        list2.RemoveRange(0, list2.Count);
                    }
                    if (list2.Count > 0)
                    {
                        list.AddRange(list2);
                    }
                }
            }
            ienumerable_0 = list;
            _ = list_0.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
            Method16(ienumerable_0);
            _ = list_0.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
        }

        private void Method16(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            foreach (NestingShapeGroup item in list_0)
            {
                Smethod1(ienumerable_0, item);
            }
        }

        private protected static void Smethod1(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
        {
            IReadOnlyCollection<CAMShapeTool> parts = ienumerable_0 as IReadOnlyCollection<CAMShapeTool> ?? [.. ienumerable_0];
            int num = -1;
            using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.ToList().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                    int num2 = parts.Count(func);
                    if (num == -1 || num > num2)
                    {
                        num = num2;
                    }
                }
            }
            nestingShapeGroup_0.PossibleQuantity = (num != -1) ? num : 0;
        }

        private protected static void Smethod2(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
        {
            IReadOnlyCollection<CAMShapeTool> parts = ienumerable_0 as IReadOnlyCollection<CAMShapeTool> ?? [.. ienumerable_0];
            int num = -1;
            using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.Distinct(new CAMShapeIDComparer()).ToList().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Func<CAMShapeTool, bool>? func2 = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    List<CAMShapeTool> shapes = nestingShapeGroup_0.Shapes;
                    func = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camshapeTool_0.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int num2 = Enumerable.Count(shapes, func);
                    func2 = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camshapeTool_0.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int num3 = parts.Count(func2);
                    int num4 = num3 / num2;
                    if (num == -1 || num > num4)
                    {
                        num = Convert.ToInt32(num4);
                    }
                }
            }
            nestingShapeGroup_0.PossibleQuantity = (num != -1) ? num : 0;
        }

        private protected int Method17(CamCanvas wpfcamCanvas_1, ref List<CAMShapeTool> ienumerable_0)
        {
            try
            {
                List<CAMShapeTool> list = [.. from cAMShapeTool in wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().Distinct(new CAMShapeIDComparer())
                                           orderby cAMShapeTool.Area() descending
                                           select cAMShapeTool];
                List<CAMShapeTool> remaining = [.. ienumerable_0];
                int num = 0;
                using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func = null;
                        Func<CAMShapeTool, bool>? func2 = null;
                        CAMShapeTool camshapeTool_0 = enumerator.Current;
                        IEnumerable<CAMShapeTool> source = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        func = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                        int num2 = source.Count(func);
                        num2 *= wpfcamCanvas_1.CurrentSheetReplicateCount;
                        List<CAMShapeTool> source2 = remaining;
                        func2 = cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id;
                        int num3 = source2.Count(func2);
                        if (num3 != 0)
                        {
                            int num4 = Convert.ToInt32(Math.Floor(num3 / (double)num2));
                            if (num4 != 0)
                            {
                                if (num == 0 || num > num4)
                                {
                                    num = num4;
                                }
                                continue;
                            }
                            return wpfcamCanvas_1.CurrentSheetReplicateCount;
                        }
                        num = wpfcamCanvas_1.CurrentSheetReplicateCount;
                        return num;
                    }
                }
                if (num == 0)
                {
                    return wpfcamCanvas_1.CurrentSheetReplicateCount;
                }
                num *= wpfcamCanvas_1.CurrentSheetReplicateCount;
                List<CAMShapeTool> list2 = [.. remaining];
                using (List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func3 = null;
                        Func<CAMShapeTool, bool>? func4 = null;
                        Predicate<CAMShapeTool>? predicate = null;
                        CAMShapeTool camshapeTool_1 = enumerator2.Current;
                        IEnumerable<CAMShapeTool> source3 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        func3 = cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id;
                        int num5 = source3.Count(func3);
                        func4 = cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id;
                        List<CAMShapeTool> list3 = [.. list2.Where(func4)];
                        predicate = cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id;
                        _ = list2.RemoveAll(predicate);
                        list3.RemoveRange(0, num * num5);
                        list2.AddRange(list3);
                    }
                }
                ienumerable_0 = list2;
                num += wpfcamCanvas_1.CurrentSheetReplicateCount;
                Method16(ienumerable_0);
                return num;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private protected static void Smethod3(List<CAMShapeTool> list_10, double double_10, CamCanvas wpfcamCanvas_1)
        {
            if (list_10.Count == 0)
            {
                return;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in list_10)
            {
                item.UpdateMeasurementsAndLocation();
                list.Add(item);
                if (item.OffsettedPart != null)
                {
                    item.OffsettedPart.UpdateMeasurementsAndLocation();
                    list.Add(item.OffsettedPart);
                }
            }
            if (list.Count <= 0)
            {
                return;
            }
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
            UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            wpfcamCanvas_1.MCommandHelper.HandleRotate(double_10, unitPoint_, list);
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject is CAMShapeTool)
                {
                    ((CAMShapeTool)drawObject).UpdateMeasurementsAndLocation();
                }
                else if (drawObject is CloseShapeTool)
                {
                    ((CloseShapeTool)drawObject).UpdateMeasurementsAndLocation();
                }
            }
        }

        private protected static int Smethod4()
        {
            return NestingHelper.GetNumberOfRotationsAllowed();
        }

        private protected static int Smethod5()
        {
            return NestingHelper.GetRotationAngleDiffInsideBoundingRect();
        }

        private protected static int Smethod6()
        {
            return NestingHelper.GetRotationAngleDiff();
        }

        private protected UnitPoint Method19(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0)
        {
            CAMShapeTool camshapeTool_1 = (CAMShapeTool)camshapeTool_0.Clone();
            double num = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            double num2 = double_6 * 2.0;
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
            boundingRectangleCached.Inflate(num2 * 2.0, num2 * 2.0);
            double num3 = Math.Min(boundingRectangleCached.Right, rectangleF_0.Right);
            RectangleF rectangleF = new(0.0 - num2, 0.0 - num2, num3 - (0.0 - num2), rectangleF_0.Bottom);
            UnitPoint unitPoint = UnitPoint.Empty;
            bool flag = ilist_0.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
            for (double num4 = 10.0 * CommonConstants.MMScan; num4 > num; num4 /= 2.0)
            {
                while (!flag)
                {
                    unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left - num4, camshapeTool_1.BoundingBox.Top);
                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
                    camshapeTool_1.UpdateMeasurementsAndLocation();
                    if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_1))
                    {
                        break;
                    }
                    flag = ilist_0.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left + num4, camshapeTool_1.BoundingBox.Top);
                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
                camshapeTool_1.UpdateMeasurementsAndLocation();
                flag = ilist_0.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
            }
            UnitPoint result = new(camshapeTool_1.BoundingBox.Left, camshapeTool_1.BoundingBox.Top);
            return result;
        }

        private protected string Method21(CamCanvas wpfcamCanvas_1)
        {
            string path = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}_{1}{2}", DateTime.Now.Ticks, int_3, ".CCM");
            string text = Path.Combine(ApplicationPaths.MultiSheetDirectory, path);
            _ = SheetHelper.SaveSheet(wpfcamCanvas_1, text);
            return text;
        }

        private protected static List<CAMShapeTool> Method23(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> list = Method24(ienumerable_0);
            list.ForEach(camshapeTool_0 =>
            {
                NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
            });
            return list;
        }

        private protected static List<CAMShapeTool> Method24(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            return NestingShapesOrderManager.GetUniqueOrderedParts(ienumerable_0);
        }

        private protected void Method25(CAMShapeTool camshapeTool_0)
        {
            list_4.Add(camshapeTool_0);
        }

        private protected void Method26(List<CAMShapeTool> list_10, int int_4)
        {
            if (list_10.Count != 0)
            {
                if (list_10.Count < int_4)
                {
                    list_6.Add(list_10);
                }
                else
                {
                    list_5.Add(list_10);
                }
            }
        }

        private protected bool Method27(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10)
        {
            List<CAMShapeTool> list = Method24(list_10);
            foreach (CAMShapeTool item in list)
            {
                if (Method28(item))
                {
                    continue;
                }
                if (wpfcamCanvas_1.IsAddPart)
                {
                    string currentSheetName = wpfcamCanvas_1.CurrentSheetName;
                    List<CAMShapeTool> list2 = [];
                    int num;
                    _ = SheetHelper.LoadSheet(currentSheetName, out SheetInfo? sheetInfo_);
                    list2.AddRange((sheetInfo_ ?? throw new UnreachableException("sheetInfo_ has no value.")).GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    num = sheetInfo_.ReplicationCount;
                    wpfcamCanvas_1.CurrentSheetName = currentSheetName;
                    wpfcamCanvas_1.CurrentSheetReplicateCount = num;
                    wpfcamCanvas_1.DataModel.DeleteAllObject();
                    foreach (CAMShapeTool item2 in list2)
                    {
                        item2.IsSelected = false;
                        if (item2 is UsedPortionTool)
                        {
                            wpfcamCanvas_1.DataModel.InformerLayer.AddObject(item2);
                        }
                        else
                        {
                            wpfcamCanvas_1.DataModel.AddObject(item2);
                        }
                    }
                    wpfcamCanvas_1.DoInvalidate();
                }
                return false;
            }
            return true;
        }

        private protected bool Method28(CAMShapeTool camshapeTool_0)
        {
            return (camshapeTool_0.BoundingBox.Width <= rectangleF_0.Height || camshapeTool_0.BoundingBox.Height <= rectangleF_0.Height) && (camshapeTool_0.BoundingBox.Width <= rectangleF_0.Width || camshapeTool_0.BoundingBox.Height <= rectangleF_0.Width) && (camshapeTool_0.BoundingBox.Width <= rectangleF_0.Height || camshapeTool_0.BoundingBox.Width <= rectangleF_0.Width) && (camshapeTool_0.BoundingBox.Height <= rectangleF_0.Height || !(camshapeTool_0.BoundingBox.Height > rectangleF_0.Width));
        }

        private protected static bool Method29(RectangleF rectangleF_2, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_10)
        {
            RectangleF boundingBox = camshapeTool_0.BoundingBox;
            if (rectangleF_2.ContainsIn4Precision(boundingBox))
            {
                return true;
            }
            if (!rectangleF_2.IntersectsWith(boundingBox))
            {
                return false;
            }
            _ = new RectangleF(boundingBox.Left, boundingBox.Top, rectangleF_2.Right - boundingBox.Left, boundingBox.Height);
            _ = new RectangleF(rectangleF_2.Right, rectangleF_2.Top, boundingBox.Right - rectangleF_2.Right, boundingBox.Top - rectangleF_2.Top);
            double num = list_10.Sum(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Area());
            double num2 = num / rectangleF_2.Area() * 100.0;
            RectangleF rectangleF = RectangleF.Union(rectangleF_2, boundingBox);
            double num3 = num + camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Area();
            double num4 = num3 / rectangleF.Area() * 100.0;
            return num4 > num2;
        }

        private protected bool Method18(List<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4)
        {
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
            double num = double_6 * 2.0;
            RectangleF rectangleF = rectangleF_0;
            rectangleF.Inflate(num * 2.0, num * 2.0);
            boundingRectangleCached.Inflate(num * 2.0, num * 2.0);
            double num2 = Math.Min(boundingRectangleCached.Right, rectangleF_0.Right) + (0.1 * CommonConstants.MMScan);
            double num3 = camshapeTool_0.BoundingBox.Height;
            double num4 = camshapeTool_0.BoundingBox.Width;
            if (boundingRectangleCached.Right + num4 > rectangleF_0.Right)
            {
                num3 = num4;
            }
            if (boundingRectangleCached.Right + num3 > rectangleF_0.Right)
            {
                num4 = num3;
            }
            double num5 = Math.Min(num4, num3);
            if (num2 + num5 > rectangleF_0.Right + num)
            {
                num2 = rectangleF_0.Right;
            }
            double num6 = rectangleF_0.Height + (num * 2.0);
            RectangleF rectangleF_ = new(0.0 - num, 0.0 - num, num2 - (0.0 - num), num6);
            if (rectangleF_.Right < camshapeTool_0.BoundingBox.Right)
            {
                return false;
            }
            if (int_4 == -1)
            {
                int_4 = 0;
            }
            UnitPoint unitPoint = FullScanBottomLeftQuickly(ilist_0, camshapeTool_0, int_4, rectangleF_);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, unitPoint.XWhole, unitPoint.YWhole);
            double num7 = double_8;
            camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            int num8 = int_4;
            while (true)
            {
                if (num8 < ilist_0.Count)
                {
                    CAMShapeTool cAMShapeTool = ilist_0[num8];
                    if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                            while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                Method3();
                                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                                {
                                    shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - (double_6 * 2.0);
                                }
                                NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
                                if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
                                {
                                    double num9 = camshapeTool_0.CurrentLocation.Left + num7;
                                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num9, rectangleF_.Location.Y);
                                }
                                if (camshapeTool_0.CurrentLocation.Right <= rectangleF.Right)
                                {
                                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                                    shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            num8 = -1;
                        }
                        else
                        {
                            if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
                            {
                                double num10 = camshapeTool_0.CurrentLocation.Left + num7;
                                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num10, rectangleF_.Location.Y);
                                num8 = -1;
                            }
                            if (!(camshapeTool_0.CurrentLocation.Right <= rectangleF.Right))
                            {
                                break;
                            }
                        }
                    }
                    num8++;
                    continue;
                }
                return NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0) && Method29(rectangleF_, camshapeTool_0, [.. ilist_0]);
            }
            return false;
        }

        public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> ilist0, CAMShapeTool camshapeTool0, int int4, RectangleF rectangleF2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
            if (int4 == -1)
            {
                int4 = 0;
            }
            double num = cAMShapeTool.BoundingBox.Left;
            double num2 = Method34(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
            _ = Configuration.GetConfiguration().MeasurementUnit;
            double num3 = 2.0 * ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394);
            while (num2 > num3)
            {
                ArgumentNullException.ThrowIfNull(ilist0);
                for (int i = int4; i < ilist0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool2 = ilist0[i];
                    if (!cAMShapeTool2.CurrentLocation.IntersectsWith(cAMShapeTool.CurrentLocation))
                    {
                        continue;
                    }
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                    if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                    {
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                            {
                                shapeIntersectionResult.VerticalDistance = cAMShapeTool.CurrentLocation.Height - (double_6 * 2.0);
                            }
                            NestingHelper.MoveShapeToResolveIntersection(cAMShapeTool, shapeIntersectionResult.VerticalDistance, double_9);
                            if (rectangleF2.Bottom < cAMShapeTool.CurrentLocation.Bottom)
                            {
                                double num4 = cAMShapeTool.CurrentLocation.Left + num2;
                                NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, num4, rectangleF2.Location.Y);
                            }
                            if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() <= rectangleF_0.Right.RoundToThreePrecision())
                            {
                                cAMShapeTool.UpdateMeasurementsAndLocation();
                                shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                                continue;
                            }
                            return UnitPoint.Empty;
                        }
                        i = -1;
                    }
                    else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > rectangleF2.Right.RoundToThreePrecision() && !Method29(rectangleF2, cAMShapeTool, [.. ilist0]))
                    {
                        return UnitPoint.Empty;
                    }
                }
                if (num2 * 0.2 <= num3)
                {
                    break;
                }
                UnitPoint unitPoint = new(cAMShapeTool.BoundingBox.Left - num2, rectangleF2.Top);
                NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, unitPoint.XWhole, unitPoint.YWhole);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                num2 *= 0.2;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            UnitPoint unitPoint2 = Method19(ilist0, cAMShapeTool);
            if (num < unitPoint2.XWhole)
            {
                num = unitPoint2.XWhole;
            }
            return new UnitPoint(num, unitPoint2.YWhole);
        }

        private protected void Method32(ref Dictionary<int, RectangleF> dictionary_0, int int_4, RectangleF rectangleF_2)
        {
            double num = double_6 * 4.0;
            rectangleF_2.Inflate(num, num);
            dictionary_0[int_4] = rectangleF_2;
        }

        private protected static double Method34(CloseShapeTool closeShapeTool_0)
        {
            double num = closeShapeTool_0.BoundingBox.Width * 0.2;
            if (num < 25.0)
            {
                num = closeShapeTool_0.BoundingBox.Width;
            }
            else
            {
                if (num > closeShapeTool_0.BoundingBox.Width)
                {
                    num = closeShapeTool_0.BoundingBox.Width;
                }
                if (num > 100.0)
                {
                    num = 100.0;
                }
            }
            return num;
        }

        private protected void Method36(List<CAMShapeTool> list_10)
        {
            list_10.ForEach(camshapeTool_2 =>
            {
                camshapeTool_2.RotateShape(0.0 - camshapeTool_2.RotationAngle, camshapeTool_2.BoundingBoxCenter);
                camshapeTool_2.Rotation = 1;
                NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
            });
            double double_0 = double_6 * 2.0;
            list_3.Clear();
            list_2.Clear();
            foreach (CAMShapeTool item in list_10)
            {
                CAMShapeTool camshapeTool_ = ShapeOffsetHelper.OffsetCamShape((CAMShapeTool)item.Clone(), double_0, out bool _, bool1: true);
                List<CAMShapeTool> list = NestingHelper.CreateRotations(camshapeTool_);
                list.ForEach(camshapeTool_2 =>
                {
                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, 0.0 - double_0, 0.0 - double_0);
                });
                list_2.Add(list);
                List<CAMShapeTool> list2 = NestingHelper.CreateRotations((CAMShapeTool)item.Clone());
                list2.ForEach(camshapeTool_2 =>
                {
                    NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
                });
                list_3.Add(list2);
            }
        }

        private protected void Method37(CamCanvas wpfcamCanvas_1)
        {
            double_3 = wpfcamCanvas_1.ConfigurationSettings.SheetTopMargin;
            double_2 = wpfcamCanvas_1.ConfigurationSettings.SheetLeftMargin;
            double_4 = wpfcamCanvas_1.ConfigurationSettings.SheetBottomMargin;
            double_5 = wpfcamCanvas_1.ConfigurationSettings.SheetRightMargin;
            unitPoint_0 = new UnitPoint(double_2, double_4);
        }

        private protected void Method38(ICanvas icanvas_0)
        {
            if (icanvas_0 is CamCanvas wPFCamCanvas)
            {
                Method37(wPFCamCanvas);
                double_0 = wPFCamCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
                double_1 = wPFCamCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
                double_6 = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
                double_8 = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
                double_9 = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
                rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
                wPFCamCanvas.DataModel.DeleteAllObject();
            }
        }

        private protected bool Method52(List<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4, RectangleF rectangleF_2, RectangleF rectangleF_3)
        {
            double mMScan = CommonConstants.MMScan;
            double mMScan2 = CommonConstants.MMScan;
            double right = rectangleF_2.Right;
            double bottom = rectangleF_2.Bottom;
            if (int_4 == -1)
            {
                int_4 = 0;
            }
            int num = int_4;
            while (true)
            {
                if (num < ilist_0.Count)
                {
                    CAMShapeTool cAMShapeTool = ilist_0[num];
                    if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                                {
                                    shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - (double_6 * 2.0);
                                }
                                NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, mMScan2);
                                if (!(camshapeTool_0.CurrentLocation.Top < rectangleF_2.Bottom) || !(camshapeTool_0.CurrentLocation.Bottom < rectangleF_3.Bottom))
                                {
                                    double num2 = camshapeTool_0.CurrentLocation.Left + mMScan;
                                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num2, rectangleF_2.Location.Y);
                                }
                                if (!(camshapeTool_0.CurrentLocation.Left > rectangleF_2.Right) && camshapeTool_0.CurrentLocation.Right <= rectangleF_3.Right)
                                {
                                    shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            num = -1;
                        }
                        else if (!(camshapeTool_0.CurrentLocation.Left <= right))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                if (camshapeTool_0.CurrentLocation.Top > bottom)
                {
                    return false;
                }
                if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_3, camshapeTool_0))
                {
                    return false;
                }
                UnitPoint unitPoint = Method19(ilist_0, camshapeTool_0);
                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, unitPoint.XWhole, unitPoint.YWhole);
                camshapeTool_0.UpdateMeasurementsAndLocation();
                return true;
            }
            return false;
        }

        private protected List<CAMShapeTool> Method55(CamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0, RectangleF rectangleF_2, int int_4)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double offsetBy = (configuration.DistanceBetweenShapes / 2.0) + 0.0001;
            CAMShapeTool? cAMShapeTool = camshapeTool_0.Offset(offsetBy, isInsideOffset: false, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), canResolveLoops: false) as CAMShapeTool;
            double height = (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).BoundingBox.Height;
            double width = cAMShapeTool.BoundingBox.Width;
            double num = Math.Floor(rectangleF_2.Height / height);
            double num2 = Math.Floor(rectangleF_2.Width / width);
            double num3 = num * num2;
            RectangleF rectangleF = new(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
            if (num3 > int_4)
            {
                num3 = int_4;
                num2 = Math.Ceiling(num3 / num);
                if (Convert.ToInt32(num2) == 1)
                {
                    num = int_4;
                }
                rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
            }
            CircleTool? circleTool = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[0] as CircleTool;
            UnitPoint centerPoint = (circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint;
            double num4 = ConversionHelper.DegressToRadians(60.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(centerPoint, num4, circleTool.CircleParam.Radius * 2.0, bool0: false);
            double num5 = unitPoint.YWhole - centerPoint.YWhole;
            double num6 = unitPoint.XWhole - centerPoint.XWhole;
            CAMShapeTool item = (CAMShapeTool)camshapeTool_0.Clone();
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool_0.Clone();
            cAMShapeTool2.Move(new UnitPoint(num6, num5));
            List<CAMShapeTool> list = [item, cAMShapeTool2];
            List<CAMShapeTool> list2 = list;
            NestingHelper.MoveShapesToZeroLocation(list2);
            _ = Method8(list2, int_4, rectangleF_0, wpfcamCanvas_1, out SizeF sizeF_);
            double num7 = Math.Floor(rectangleF_2.Width / sizeF_.Width);
            double num8 = Math.Floor(rectangleF_2.Height / sizeF_.Height);
            double num9 = num7 * num8 * 2.0;
            RectangleF rectangleF2 = new(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
            if (num9 > int_4)
            {
                num9 = int_4;
                num7 = Math.Ceiling(num9 / (num8 * 2.0));
                if (Convert.ToInt32(num7) == 1)
                {
                    num8 = Math.Floor(int_4 / 2.0);
                }
                rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
            }
            if ((num3 == int_4 && rectangleF.Area() < rectangleF2.Area()) || num9 < num3)
            {
                list2.Clear();
                list2.Add(camshapeTool_0);
            }
            return list2;
        }

        // Places the parts of one group on the current sheet.
        private protected void PlaceGroup(int i, List<NestingShapeGroup> list_10, ref CamCanvas camCanvas, ref List<CAMShapeTool> ienumerable_0,
            ref List<CAMShapeTool> list_11, ref SizeF sizeF_, double num, ref Dictionary<int, RectangleF> dictionary_)
        {
            Method4(camCanvas);
            list_5.Clear();
            list_6.Clear();
            list_8.Clear();
            bool flag2 = true;
            NestingShapeGroup nestingShapeGroup_ = list_10[i];
            list_1.Add(nestingShapeGroup_);
            Smethod1(ienumerable_0, nestingShapeGroup_);
            if (nestingShapeGroup_.PossibleQuantity == 0)
            {
                return;
            }
            List<CAMShapeTool> shapes = [];
            nestingShapeGroup_.Shapes.ForEach(camshapeTool_0 =>
            {
                shapes.Add((CAMShapeTool)camshapeTool_0.Clone());
            });
            if (camCanvas.ActiveWithInformerDrawingObjectsCount == 0)
            {
                int int_ = nestingShapeGroup_.PossibleQuantity;
                shapes = [.. nestingShapeGroup_.Shapes];
                sizeF_ = nestingShapeGroup_.ArrayOffset;
                if (shapes.Count == 0)
                {
                    list_11 = UnplacedShapes(ienumerable_0);
                    return;
                }
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = Method55(camCanvas, shapes[0], rectangleF_0, int_);
                }
                shapes = Method8(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, camCanvas, out sizeF_);
                Method11(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_);
                flag2 = false;
                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                camCanvas.DoInvalidate();
                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
                if (nestingShapeGroup_.PossibleQuantity <= 0)
                {
                    list_11 = UnplacedShapes(ienumerable_0);
                }
                dictionary_[i] = RectangleF.Null;
            }
            if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
            {
                int int_ = nestingShapeGroup_.PossibleQuantity;
                PlaceRepeatedGroup(ref nestingShapeGroup_, camCanvas, ref int_);
                camCanvas.DoInvalidate();
                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
            }
            if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
            {
                RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
                Method32(ref dictionary_, i, boundingRectangleCached);
                double num2 = boundingRectangleCached.Right + num;
                RectangleF rectangleF_ = new(num2, rectangleF_0.Top, rectangleF_0.Right - num2, rectangleF_0.Height);
                int int_ = nestingShapeGroup_.PossibleQuantity;
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = Method55(camCanvas, shapes[0], rectangleF_, int_);
                }
                shapes = Method8(shapes, int_, rectangleF_, camCanvas, out sizeF_);
                _ = camCanvas.DataModel.ActiveDrawingObjects.Count;
                if (!Method13(ref camCanvas, ref shapes, ref int_, rectangleF_, sizeF_))
                {
                    list_11 = UnplacedShapes(ienumerable_0);
                }
                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
                camCanvas.DoInvalidate();
            }
            FillLastPartGaps(camCanvas, ref ienumerable_0);
            camCanvas.DoInvalidate();
            list_11 = UnplacedShapes(ienumerable_0);
            List<CAMShapeTool> list = [.. ienumerable_0];
            FillStripGaps(camCanvas, list, sizeF_.Height, sizeF_.Width);
            ienumerable_0 = list;
            list_11 = UnplacedShapes(ienumerable_0);
            if (list_8.Count > 0)
            {
                list_7.AddRange(list_8);
            }
        }

        private List<CAMShapeTool> UnplacedShapes(IEnumerable<CAMShapeTool> available)
        {
            List<CAMShapeTool> unplaced = Method23(available);
            _ = unplaced.RemoveAll(shape => list_1.Any(placed => placed.Shapes[0].Id == shape.Id));
            return unplaced;
        }

        private protected abstract void Method11(double double_10, double double_11, IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_1, ref int int_4);

        private protected class NestingStrip
        {
            [CompilerGenerated]
            private RectangleF rectangleF_0;

            public RectangleF RectangleF_0
            {
                [CompilerGenerated]
                get => rectangleF_0; [CompilerGenerated]
                set => rectangleF_0 = value;
            }

            public List<NestingCell> List_0 { get; set; } = [];

            public void Method0(List<NestingCell> list_1)
            {
                list_1.ForEach(Add);
            }

            public void Add(NestingCell class384_0)
            {
                List_0.Add(class384_0);
                RectangleF_0 = (List_0.Count == 1) ? class384_0.RectangleF_0 : RectangleF.Union(RectangleF_0, class384_0.RectangleF_0);
            }
        }

        private protected class NestingCell
        {
            [CompilerGenerated]
            private RectangleF rectangleF_0;

            public RectangleF RectangleF_0
            {
                [CompilerGenerated]
                get => rectangleF_0; [CompilerGenerated]
                set => rectangleF_0 = value;
            }

            public List<CAMShapeTool> List_0 { get; set; } = [];

            public void Method0(List<CAMShapeTool> list_0)
            {
                list_0.ForEach(Add);
            }

            public void Add(CAMShapeTool camshapeTool_0)
            {
                List_0.Add(camshapeTool_0);
                RectangleF_0 = (List_0.Count == 1) ? camshapeTool_0.BoundingBox : RectangleF.Union(RectangleF_0, camshapeTool_0.BoundingBox);
            }
        }

        private protected readonly List<NestingStrip> list_7 = [];

        private protected readonly List<NestingStrip> list_8 = [];

        private protected bool Method13(ref CamCanvas wpfcamCanvas_1, ref List<CAMShapeTool> list_10, ref int int_4, RectangleF rectangleF_2, SizeF sizeF_0)
        {
            if (list_10.Count == 0)
            {
                return false;
            }
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
            UnitPoint offSet = new(rectangleF_2.Left - boundingRectangleLight.Left, rectangleF_2.Top - boundingRectangleLight.Top);
            foreach (CAMShapeTool item in list_10)
            {
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
            }
            RectangleF rectangleF = default;
            List<CAMShapeTool> list = [.. from camshapeTool_0 in list_10
                                       orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
                                       select camshapeTool_0];
            double width = sizeF_0.Width;
            double height = sizeF_0.Height;
            _ = Math.Floor(rectangleF_2.Width / width);
            int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
            if (int_4 < currentSheetReplicateCount)
            {
                return false;
            }
            int num = 0;
            int num2 = -1;
            bool flag;
            do
            {
                num2++;
                int num3 = 0;
                RectangleF rectangleF2 = default;
                NestingStrip @class = new();
                if (num2 == 0)
                {
                    num = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count;
                }
                flag = false;
                while (true)
                {
                    Method4(wpfcamCanvas_1);
                    UnitPoint offSet2 = new(width * num2, height * num3);
                    int count = list_4.Count;
                    List<CAMShapeTool> list2 = [];
                    NestingCell class2 = new();
                    for (int num4 = 0; num4 < list.Count; num4++)
                    {
                        CAMShapeTool cAMShapeTool = list[num4];
                        if (cAMShapeTool.Clone() is not CAMShapeTool shape)
                        {
                            continue;
                        }
                        shape.Move(offSet2);
                        shape.UpdateMeasurementsAndLocation();
                        if (num4 == 0 && int_4 == 1 && @class.List_0.Count > 0 && list.Count > 1)
                        {
                            RectangleF rectangleF3 = @class.List_0.Last().RectangleF_0;
                            RectangleF boundingBox = shape.BoundingBox;
                            NestingHelper.MoveShapeToAbosoluteLocation(shape, rectangleF3.Left, rectangleF3.Bottom + (double_6 * 2.0));
                            List<CAMShapeTool> source = list_4;
                            if (source.Any(camshapeTool_0 => ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), shape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect))
                            {
                                NestingHelper.MoveShapeToAbosoluteLocation(shape, boundingBox.Left, boundingBox.Top);
                            }
                        }
                        if (rectangleF_2.Bottom < shape.CurrentLocation.Bottom)
                        {
                            continue;
                        }
                        if (rectangleF_2.Right < shape.CurrentLocation.Right)
                        {
                            flag = true;
                            continue;
                        }
                        Method5(wpfcamCanvas_1, shape);
                        Method25(shape);
                        if (int_4 >= currentSheetReplicateCount)
                        {
                            int_4 -= currentSheetReplicateCount;
                        }
                        else
                        {
                            int_4 = 0;
                        }
                        rectangleF2 = (!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, shape.CurrentLocation) : shape.CurrentLocation;
                        list2.Add(shape);
                        class2.Add(shape);
                        if (int_4 >= currentSheetReplicateCount)
                        {
                            continue;
                        }
                        if (num2 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num)
                        {
                            List<CAMShapeTool> list_11 = [.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>()];
                            List<CAMShapeTool> list3 = [.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>()];
                            list3.AddRange(wpfcamCanvas_1.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList());
                            _ = Method33(list_11, list3, double_6 * 2.0);
                        }
                        Method26(list2, list.Count);
                        @class.Add(class2);
                        list_8.Add(@class);
                        return true;
                    }
                    Method26(list2, list.Count);
                    if (class2.List_0.Count > 0)
                    {
                        @class.Add(class2);
                    }
                    if (count == list_4.Count)
                    {
                        break;
                    }
                    num3++;
                }
                if (num2 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num)
                {
                    List<CAMShapeTool> list_12 = [.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>()];
                    List<CAMShapeTool> list4 = [.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>()];
                    list4.AddRange(wpfcamCanvas_1.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList());
                    UnitPoint unitPoint_0 = Method33(list_12, list4, double_6 * 2.0);
                    if (!unitPoint_0.IsEmpty)
                    {
                        list.ForEach(camshapeTool_0 =>
                        {
                            camshapeTool_0.Move(unitPoint_0);
                            camshapeTool_0.UpdateMeasurementsAndLocation();
                        });
                    }
                }
                if (@class.List_0.Count > 0)
                {
                    list_8.Add(@class);
                }
            }
            while (!flag);
            return true;
        }

        private UnitPoint Method33(List<CAMShapeTool> list_10, List<CAMShapeTool> list_11, double double_10)
        {
            if (list_10.Count == 0)
            {
                return UnitPoint.Empty;
            }
            List<CloseShapeTool> list = [];
            for (int i = 0; i < list_10.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_10[i];
                CAMShapeTool cAMShapeTool2 = Method45(cAMShapeTool);
                CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
                UnitPoint offSet = cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox);
                closedShapeOuterLayer.Move(offSet);
                closedShapeOuterLayer.UpdateMeasurementsAndLocation();
                list.Add(closedShapeOuterLayer);
            }
            double num = Method34(list[0]);
            double num2 = 0.0;
            RectangleF rectangleF = rectangleF_0;
            rectangleF.Inflate(double_10 * 2.0, double_10 * 2.0);
            while (num > 0.001)
            {
                bool flag = true;
                for (int j = 0; j < list.Count; j++)
                {
                    CloseShapeTool closeShapeTool = list[j];
                    closeShapeTool.Move(new UnitPoint(0.0 - num, 0.0));
                    closeShapeTool.UpdateMeasurementsAndLocation();
                    if (rectangleF.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        for (int k = 0; k < list_11.Count; k++)
                        {
                            Method3();
                            CAMShapeTool cAMShapeTool3 = list_11[k];
                            ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool);
                            if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                flag = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        flag = false;
                    }
                    if (!flag)
                    {
                        for (int l = 0; l < j + 1; l++)
                        {
                            Method3();
                            CloseShapeTool closeShapeTool2 = list[l];
                            closeShapeTool2.Move(new UnitPoint(num, 0.0));
                            closeShapeTool2.UpdateMeasurementsAndLocation();
                        }
                        num /= 2.0;
                        break;
                    }
                }
                if (flag)
                {
                    num2 += num;
                }
            }
            UnitPoint unitPoint = new(0.0 - num2, 0.0);
            if (num2 > 0.001)
            {
                for (int m = 0; m < list_10.Count; m++)
                {
                    CAMShapeTool cAMShapeTool4 = list_10[m];
                    cAMShapeTool4.Move(unitPoint);
                    cAMShapeTool4.UpdateMeasurementsAndLocation();
                }
            }
            return unitPoint;
        }

        private protected CAMShapeTool Method45(CAMShapeTool camshapeTool_0)
        {
            return (CAMShapeTool)(list_2.Find(list_0 => list_0.First().Id == camshapeTool_0.Id) ?? throw new UnreachableException("The shape has no rotations.")).First(cAMShapeTool => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone();
        }

        private protected void PlaceRepeatedGroup(ref NestingShapeGroup nestingShapeGroup_0, CamCanvas wpfcamCanvas_1, ref int int_4)
        {
            double double_0 = double_6 * 2.0;
            int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > int_4)
            {
                return;
            }
            List<CAMShapeTool> list = [];
            nestingShapeGroup_0.Shapes.ForEach(list.Add);
            List<CAMShapeTool> list2 = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                CAMShapeTool cAMShapeTool2 = Method45(cAMShapeTool);
                cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
                cAMShapeTool2.UpdateMeasurements();
                list2.Add(cAMShapeTool2);
            }
            CAMShapeTool camshapeTool_ = (CAMShapeTool)list2.First().Clone();
            List<CAMShapeTool> list3 = [];
            List<CAMShapeTool> source = CloneNestingRotations(camshapeTool_);
            NestingHelper.FilterRotations(ref source, this.rectangleF_0);
            List<CAMShapeTool> list4 = [.. source];
            int_4 = nestingShapeGroup_0.PossibleQuantity;
            list3 = [];
            bool flag = true;
            _ = new CAMShapeTool();
            list4.ForEach(camshapeTool_4 =>
            {
                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, 0.0 - double_0, 0.0 - double_0);
            });
            RectangleF rectangleF_0 = default;
            while (flag)
            {
                List<CAMShapeTool> list5 = [];
                for (int num = 0; num < list4.Count; num++)
                {
                    Method4(wpfcamCanvas_1);
                    CAMShapeTool camshapeTool_2 = list4[num];
                    if (!Method18(list_4, camshapeTool_2, 0))
                    {
                        list4.RemoveAt(num);
                        num--;
                    }
                    else
                    {
                        NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, camshapeTool_2.DistanceOffset);
                        list5.Add(camshapeTool_2);
                    }
                }
                if (!(flag = list5.Count > 0))
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool3 = (CAMShapeTool)list5.OrderBy(part => part.CenterOfGravityPoint.XWhole)
                    .ThenBy(part => part.CenterOfGravityPoint.YWhole).First().Clone();
                List<CAMShapeTool> list_0 = [];
                list2.ForEach(cAMShapeTool12 =>
                {
                    list_0.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> list_1 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    list_1.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int num2 = cAMShapeTool3.Rotation - list_0[0].Rotation;
                int num3 = Smethod4();
                if (num2 < 0)
                {
                    num2 = num3 + num2;
                }
                if (num2 != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    int num4 = Smethod6();
                    for (int num5 = 0; num5 < list_0.Count; num5++)
                    {
                        CAMShapeTool cAMShapeTool4 = list_0[num5];
                        cAMShapeTool4.RotateShape(num2 * num4, referencePoint);
                        cAMShapeTool4.Rotation += num2;
                        if (cAMShapeTool4.Rotation > num3)
                        {
                            cAMShapeTool4.Rotation -= num3;
                        }
                        CAMShapeTool cAMShapeTool5 = list_1[num5];
                        cAMShapeTool5.RotateShape(num2 * num4, referencePoint);
                        cAMShapeTool5.Rotation += num2;
                        if (cAMShapeTool5.Rotation > num3)
                        {
                            cAMShapeTool5.Rotation -= num3;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = list_0.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int num6 = 0; num6 < list_0.Count; num6++)
                {
                    CAMShapeTool cAMShapeTool7 = list_0[num6];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = list_1[num6];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> list_2 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
                double num7 = (boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left;
                double num8 = Math.Min(boundingRectangleLightCached2.Right, this.rectangleF_0.Right);
                num8 = RectangleHelper.GetBoundingRectangle(list_0).Width;
                ref RectangleF reference = ref rectangleF_0;
                reference = new RectangleF(num7, boundingRectangleLightCached2.Bottom + double_0, num8 + double_6, this.rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom - double_4 - double_3);
                for (int num9 = 0; num9 < list_0.Count; num9++)
                {
                    CAMShapeTool cAMShapeTool9 = list_0[num9];
                    CAMShapeTool camshapeTool_3 = list_1[num9];
                    if (!rectangleF_0.Contains(camshapeTool_3.CurrentLocation))
                    {
                        continue;
                    }
                    bool flag2 = false;
                    for (int num10 = 0; num10 < list_4.Count; num10++)
                    {
                        CAMShapeTool cAMShapeTool10 = list_4[num10];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag2 = true;
                            break;
                        }
                    }
                    if (!flag2)
                    {
                        list3.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
                        list_2.Add(camshapeTool_3);
                    }
                }
                if (list_2.Count == 0)
                {
                    CAMShapeTool cAMShapeTool11 = CloneRotation(cAMShapeTool3);
                    cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
                    cAMShapeTool11.UpdateMeasurements();
                    Method5(wpfcamCanvas_1, cAMShapeTool11);
                    Method25(cAMShapeTool11);
                    list_9.Add(cAMShapeTool11);
                    int_4 -= currentSheetReplicateCount;
                    if (int_4 >= currentSheetReplicateCount)
                    {
                        list3.Add(cAMShapeTool3);
                        continue;
                    }
                    break;
                }
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
                bool bool_0 = rectangleF_0.Height > boundingRectangle.Height * 2.0 && rectangleF_0.Width > boundingRectangle.Width;
                if (bool_0)
                {
                    _ = Parallel.ForEach(list_4, (cAMShapeTool12, parallelLoopState_0) =>
                    {
                        if (rectangleF_0.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            bool_0 = false;
                            parallelLoopState_0.Stop();
                        }
                    });
                    if (bool_0)
                    {
                        list_2 = Method8(list_2, int_4, rectangleF_0, wpfcamCanvas_1, out SizeF sizeF_);
                        int num11 = int_4;
                        if (Method13(ref wpfcamCanvas_1, ref list_2, ref int_4, rectangleF_0, sizeF_))
                        {
                            if (int_4 <= 0 || num11 == int_4)
                            {
                                break;
                            }
                            continue;
                        }
                        bool_0 = false;
                    }
                }
                if (bool_0)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list_2)
                {
                    Method5(wpfcamCanvas_1, item);
                    Method25(item);
                    list_9.Add(item);
                    if (int_4 >= currentSheetReplicateCount)
                    {
                        int_4 -= currentSheetReplicateCount;
                    }
                    else
                    {
                        int_4 = 0;
                    }
                    if (int_4 < currentSheetReplicateCount)
                    {
                        break;
                    }
                }
                if (int_4 >= currentSheetReplicateCount)
                {
                    continue;
                }
                break;
            }
        }

        private protected void PlaceRepeatedGroupInArea(ref NestingShapeGroup nestingShapeGroup_0, CamCanvas wpfcamCanvas_1, ref int int_4, RectangleF rectangleF_2)
        {
            double num = double_6 * 2.0;
            int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > int_4)
            {
                return;
            }
            List<CAMShapeTool> list = [];
            nestingShapeGroup_0.Shapes.ForEach(list.Add);
            List<CAMShapeTool> list2 = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                CAMShapeTool cAMShapeTool2 = Method45(cAMShapeTool);
                cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
                cAMShapeTool2.UpdateMeasurements();
                list2.Add(cAMShapeTool2);
            }
            CAMShapeTool camshapeTool_ = (CAMShapeTool)list2.First().Clone();
            List<CAMShapeTool> list3 = [];
            List<CAMShapeTool> source = CloneNestingRotations(camshapeTool_);
            NestingHelper.FilterRotations(ref source, rectangleF_0);
            List<CAMShapeTool> list4 = [.. source];
            int_4 = nestingShapeGroup_0.PossibleQuantity;
            list3 = [];
            bool flag = true;
            CAMShapeTool camshapeTool_2 = new();
            CAMShapeTool[] array = new CAMShapeTool[list4.Count];
            RectangleF rectangleF_3 = default;
            while (flag)
            {
                List<CAMShapeTool> list5 = [];
                for (int j = 0; j < list4.Count; j++)
                {
                    Method4(wpfcamCanvas_1);
                    CAMShapeTool camshapeTool_3 = (CAMShapeTool)list4[j].Clone();
                    if (list3.Count == 0)
                    {
                        if (rectangleF_2 == RectangleF.Null)
                        {
                            NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_3, 0.0 - num, 0.0 - num);
                        }
                        else
                        {
                            NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_3, rectangleF_2.Right, rectangleF_2.Top);
                        }
                    }
                    else if (array[j] != null)
                    {
                        NestingHelper.MoveShapeTo(ref camshapeTool_3, ref array[j]);
                    }
                    else
                    {
                        NestingHelper.MoveShapeTo(ref camshapeTool_3, ref camshapeTool_2);
                    }
                    NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
                    if (!Method18(list_4, camshapeTool_3, 0))
                    {
                        array[j] = camshapeTool_3;
                        continue;
                    }
                    NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
                    list5.Add(camshapeTool_3);
                    array[j] = camshapeTool_3;
                }
                if (!(flag = list5.Count > 0))
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool3 = (from cAMShapeTool12 in list5
                                              orderby cAMShapeTool12.CenterOfGravityPoint.XWhole, cAMShapeTool12.CenterOfGravityPoint.YWhole
                                              select cAMShapeTool12).First();
                camshapeTool_2 = cAMShapeTool3;
                List<CAMShapeTool> list_0 = [];
                list2.ForEach(cAMShapeTool12 =>
                {
                    list_0.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> list_1 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    list_1.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int num2 = Smethod4();
                int num3 = cAMShapeTool3.Rotation - list_0[0].Rotation;
                if (num3 < 0)
                {
                    num3 = num2 + num3;
                }
                if (num3 != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    for (int num4 = 0; num4 < list_0.Count; num4++)
                    {
                        int num5 = Smethod6();
                        CAMShapeTool cAMShapeTool4 = list_0[num4];
                        cAMShapeTool4.RotateShape(num3 * num5, referencePoint);
                        cAMShapeTool4.Rotation += num3;
                        if (cAMShapeTool4.Rotation > num2)
                        {
                            cAMShapeTool4.Rotation -= num2;
                        }
                        CAMShapeTool cAMShapeTool5 = list_1[num4];
                        cAMShapeTool5.RotateShape(num3 * num5, referencePoint);
                        cAMShapeTool5.Rotation += num3;
                        if (cAMShapeTool5.Rotation > num2)
                        {
                            cAMShapeTool5.Rotation -= num2;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = list_0.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int num6 = 0; num6 < list_0.Count; num6++)
                {
                    CAMShapeTool cAMShapeTool7 = list_0[num6];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = list_1[num6];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> list_2 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
                double num7 = (boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left;
                double num8 = Math.Min(boundingRectangleLightCached2.Right, rectangleF_0.Right);
                ref RectangleF reference = ref rectangleF_3;
                reference = new RectangleF(num7, boundingRectangleLightCached2.Bottom + num, num8 + double_6, rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom);
                for (int num9 = 0; num9 < list_0.Count; num9++)
                {
                    CAMShapeTool cAMShapeTool9 = list_0[num9];
                    CAMShapeTool camshapeTool_4 = list_1[num9];
                    if (!rectangleF_3.Contains(camshapeTool_4.CurrentLocation))
                    {
                        continue;
                    }
                    bool flag2 = false;
                    for (int num10 = 0; num10 < list_4.Count; num10++)
                    {
                        CAMShapeTool cAMShapeTool10 = list_4[num10];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag2 = true;
                            break;
                        }
                    }
                    if (!flag2)
                    {
                        list3.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
                        list_2.Add(camshapeTool_4);
                    }
                }
                if (list_2.Count == 0)
                {
                    CAMShapeTool cAMShapeTool11 = CloneRotation(cAMShapeTool3);
                    cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
                    cAMShapeTool11.UpdateMeasurements();
                    Method5(wpfcamCanvas_1, cAMShapeTool11);
                    Method25(cAMShapeTool11);
                    list_9.Add(cAMShapeTool11);
                    int_4 -= currentSheetReplicateCount;
                    if (int_4 >= currentSheetReplicateCount)
                    {
                        list3.Add(cAMShapeTool3);
                        continue;
                    }
                    break;
                }
                bool bool_0 = rectangleF_3.Height > cAMShapeTool3.CurrentLocation.Height && rectangleF_3.Width > cAMShapeTool3.CurrentLocation.Width;
                if (bool_0)
                {
                    _ = Parallel.ForEach(list_4, (cAMShapeTool12, parallelLoopState_0) =>
                    {
                        if (rectangleF_3.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            bool_0 = false;
                            parallelLoopState_0.Stop();
                        }
                    });
                    if (bool_0)
                    {
                        list_2 = Method8(list_2, int_4, rectangleF_3, wpfcamCanvas_1, out SizeF sizeF_);
                        int num11 = int_4;
                        if (Method13(ref wpfcamCanvas_1, ref list_2, ref int_4, rectangleF_3, sizeF_))
                        {
                            if (int_4 <= 0 || num11 == int_4)
                            {
                                break;
                            }
                            continue;
                        }
                        bool_0 = false;
                    }
                }
                if (bool_0)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list_2)
                {
                    Method5(wpfcamCanvas_1, item);
                    Method25(item);
                    list_9.Add(item);
                    if (int_4 >= currentSheetReplicateCount)
                    {
                        int_4 -= currentSheetReplicateCount;
                    }
                    else
                    {
                        int_4 = 0;
                    }
                    if (int_4 < currentSheetReplicateCount)
                    {
                        break;
                    }
                }
                if (int_4 >= currentSheetReplicateCount)
                {
                    continue;
                }
                break;
            }
        }

        private CAMShapeTool CloneRotation(CAMShapeTool camshapeTool_0)
        {
            return (CAMShapeTool)(list_3.Find(list_0 => list_0.First().Id == camshapeTool_0.Id) ?? throw new UnreachableException("The shape has no rotations.")).First(cAMShapeTool => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone();
        }

        private protected List<CAMShapeTool> CloneNestingRotations(CAMShapeTool camshapeTool_0)
        {
            return [.. from cAMShapeTool in list_2.Find(list_0 => list_0.First().Id == camshapeTool_0.Id) ?? throw new UnreachableException("The shape has no rotations.")
                    select (CAMShapeTool)cAMShapeTool.Clone()];
        }

        private protected List<CAMShapeTool> CloneAllRotations(CAMShapeTool camshapeTool_0)
        {
            return [.. from cAMShapeTool in list_3.Find(list_0 => list_0.First().Id == camshapeTool_0.Id) ?? throw new UnreachableException("The shape has no rotations.")
                    select (CAMShapeTool)cAMShapeTool.Clone()];
        }

        private protected void FillRemainingPartGaps(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_11)
        {
            if (list_10.Count == 0)
            {
                return;
            }
            camshapeTool_0 = (CAMShapeTool)camshapeTool_0.Clone();
            camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
            camshapeTool_0.UpdateMeasurements();
            camshapeTool_0.Rotation = 0;
            NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
            int num = 0;
            List<CAMShapeTool> list = [.. list_10.Where(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id)];
            List<CAMShapeTool> list2 = Method23(list_11);
            _ = list2.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id);
            while (num < list.Count)
            {
                list2.Insert(0, camshapeTool_0);
                NestingShapeGroup nestingShapeGroup = BuildGroup([.. list2], list_11);
                if (nestingShapeGroup.Shapes.Count < 2)
                {
                    break;
                }
                List<CAMShapeTool> list_12 = [];
                nestingShapeGroup.Shapes.Skip(1).ToList().ForEach(cAMShapeTool2 =>
                {
                    list_12.Add((CAMShapeTool)cAMShapeTool2.Clone());
                });
                NestingShapeGroup nestingShapeGroup2 = new(list_12);
                Smethod2(list_11, nestingShapeGroup2);
                int num2 = nestingShapeGroup2.PossibleQuantity;
                if (num2 == 0)
                {
                    break;
                }
                for (int num3 = num; num3 < list.Count; num3++)
                {
                    CAMShapeTool cAMShapeTool = list[num3];
                    List<CAMShapeTool> list_13 = [];
                    nestingShapeGroup.Shapes.ForEach(cAMShapeTool2 =>
                    {
                        list_13.Add((CAMShapeTool)cAMShapeTool2.Clone());
                    });
                    Smethod3(list_13, cAMShapeTool.RotationAngle, wpfcamCanvas_1);
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, cAMShapeTool.BoundingBoxCenter);
                    list_13.RemoveAt(0);
                    using (List<CAMShapeTool>.Enumerator enumerator = list_13.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            CAMShapeTool camshapeTool_1 = enumerator.Current;
                            func = cAMShapeTool2 => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
                            if (!list_10.Any(func))
                            {
                                list_10.Add(camshapeTool_1);
                                _ = list_11.Remove(list_11.First(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_1.Id));
                            }
                        }
                    }
                    num2--;
                    num++;
                    if (num3 == list.Count - 1 || num2 == 0)
                    {
                        break;
                    }
                }
                list2 = Method23(list_11);
                _ = list2.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id);
            }
        }

        private protected void FillLastPartGaps(CamCanvas wpfcamCanvas_1, ref List<CAMShapeTool> ienumerable_0)
        {
            if (wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return;
            }
            if (list_4.Last().Clone() is not CAMShapeTool camshapeTool_0 || camshapeTool_0.Id != list_1.Last().Shapes[0].Id)
            {
                return;
            }
            camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
            camshapeTool_0.UpdateMeasurements();
            camshapeTool_0.Rotation = 0;
            NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
            int num = 0;
            List<CAMShapeTool> list = [.. list_4.Where(cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id)];
            List<CAMShapeTool> list2 = Method23(ienumerable_0);
            _ = list2.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id);
            while (num < list.Count)
            {
                list2.Insert(0, camshapeTool_0);
                NestingShapeGroup nestingShapeGroup = BuildGroup([.. list2], ienumerable_0);
                if (nestingShapeGroup.Shapes.Count < 2)
                {
                    break;
                }
                List<CAMShapeTool> list_0 = [];
                nestingShapeGroup.Shapes.Skip(1).ToList().ForEach(cAMShapeTool =>
                {
                    list_0.Add((CAMShapeTool)cAMShapeTool.Clone());
                });
                NestingShapeGroup nestingShapeGroup2 = new(list_0);
                Smethod2(ienumerable_0, nestingShapeGroup2);
                int num2 = nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / wpfcamCanvas_1.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe();
                if (num2 == 0)
                {
                    break;
                }
                int num4 = num2;
                for (int num5 = num; num5 < list.Count; num5++)
                {
                    Method3();
                    CAMShapeTool shape = list[num5];
                    List<CAMShapeTool> list_1 = [];
                    nestingShapeGroup.Shapes.ForEach(cAMShapeTool =>
                    {
                        list_1.Add((CAMShapeTool)cAMShapeTool.Clone());
                    });
                    double double_11 = shape.RotationAngle - list_1[0].RotationAngle;
                    double double_12 = shape.RotationAngleAdjusted - list_1[0].RotationAngleAdjusted;
                    Smethod3(list_1, double_11, wpfcamCanvas_1);
                    Smethod3(list_1, double_12, wpfcamCanvas_1);
                    IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Where(idrawObject_0 => !string.Equals(idrawObject_0.Id, shape.Id, StringComparison.Ordinal)).Cast<CAMShapeTool>();
                    bool flag = false;
                    foreach (CAMShapeTool item in enumerable)
                    {
                        if (shape.BoundingArea < item.BoundingArea)
                        {
                            continue;
                        }
                        foreach (CloseShapeTool closedShapeInnerObject in shape.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (!(closedShapeInnerObject.BoundingArea < item.BoundingArea) && closedShapeInnerObject.BoundingBox.Contains(item.BoundingBox))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (flag)
                    {
                        num++;
                        continue;
                    }
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref list_1, shape.BoundingBoxCenter);
                    list_1.RemoveAt(0);
                    Method6(wpfcamCanvas_1, list_1);
                    num2--;
                    num++;
                    if (num5 == list.Count - 1 || num2 == 0)
                    {
                        break;
                    }
                }
                wpfcamCanvas_1.DoInvalidate();
                int num6 = (num4 - num2) * wpfcamCanvas_1.CurrentSheetReplicateCount;
                num2 = nestingShapeGroup2.PossibleQuantity - num6;
                Method15(num2, nestingShapeGroup2, ref ienumerable_0);
                list2 = Method23(ienumerable_0);
                _ = list2.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id);
            }
        }

        private List<CAMShapeTool> FillBesideRepeats(List<CAMShapeTool> list_10, double double_10, double double_11, int int_4, List<CAMShapeTool> list_11, bool bool_1, bool bool_2, out List<CAMShapeTool> list_12)
        {
            double num = Smethod5();
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(double_6 * 4.0, double_6 * 4.0);
            List<List<CAMShapeTool>> list = [];
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
            UnitPoint unitPoint = new(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
            List<CAMShapeTool> list2 = [];
            int num2 = bool_1 ? 1 : 2;
            int num3 = bool_2 ? 1 : 2;
            for (int i = 0; i < num2; i++)
            {
                for (int j = 0; j < num3; j++)
                {
                    UnitPoint unitPoint2 = new((i * double_10) + unitPoint.XWhole, (j * double_11) + unitPoint.YWhole);
                    List<CAMShapeTool> list_13 = [];
                    list_10.ForEach(cAMShapeTool2 =>
                    {
                        list_13.Add((CAMShapeTool)cAMShapeTool2.Clone());
                    });
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, unitPoint2);
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_13);
                    if (!(boundingRectangle.Bottom > rectangleF_0.Height) && !(boundingRectangle.Right > rectangleF_0.Width))
                    {
                        list.Add(list_13);
                        list2.AddRange(list_13);
                    }
                }
            }
            CAMShapeTool camshapeTool_0 = list.First().First();
            RectangleF rectangleF_2 = RectangleHelper.GetBoundingRectangle(list.First());
            rectangleF_2.Inflate(double_6 * 4.0, double_6 * 4.0);
            List<CAMShapeTool> list3 = Method24(list_11);
            _ = list3.RemoveAll(cAMShapeTool2 => cAMShapeTool2.BoundingArea > rectangleF_2.Area());
            _ = list3.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id);
            double double_12 = RectangleHelper.GetBoundingRectangle(list2).Area() - camshapeTool_0.Area();
            _ = list3.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Area() > double_12);
            List<CAMShapeTool> list_14 = [];
            list.ForEach(list_14.AddRange);
            int count = list_14.Count;
            list_12 = [];
            foreach (CAMShapeTool camshapeTool_1 in list3)
            {
                CAMShapeTool camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
                List<CAMShapeTool> list_15 = CloneAllRotations(camshapeTool_2);
                List<CAMShapeTool> list4 = CloneNestingRotations(camshapeTool_2);
                list_15 = NestingHelper.CreateRotations(list_15[0], num);
                list4 = NestingHelper.CreateRotations(list4[0], num);
                list_15 = NestingHelper.FilterRotations(list_15);
                list4 = [.. list4.Where(cAMShapeTool2 => list_15.FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.Rotation == cAMShapeTool2.Rotation) != null)];
                list4.ForEach(camshapeTool_4 =>
                {
                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, rectangleF_2.Left, rectangleF_2.Top);
                });
                bool flag = true;
                int num4 = Enumerable.Count(list_11, cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_1.Id);
                num4 /= int_4;
                while (flag)
                {
                    Method3();
                    List<CAMShapeTool> list5 = [];
                    for (int num5 = 0; num5 < list4.Count; num5++)
                    {
                        CAMShapeTool cAMShapeTool = list4[num5];
                        if (TryMoveClear(list_14, cAMShapeTool, 0, rectangleF_2, rectangleF_) && (!bool_1 || !(cAMShapeTool.BoundingBox.Right > rectangleF_2.Right)))
                        {
                            if (list5.Count <= num5)
                            {
                                list5.Add(cAMShapeTool);
                            }
                            else
                            {
                                list5[num5] = cAMShapeTool;
                            }
                        }
                    }
                    if (flag = list5.Count > 0)
                    {
                        CAMShapeTool camshapeTool_3 = (from cAMShapeTool2 in list5
                                                       orderby cAMShapeTool2.CenterOfGravityPoint.XWhole, cAMShapeTool2.CenterOfGravityPoint.YWhole
                                                       select cAMShapeTool2).First();
                        camshapeTool_2 = (CAMShapeTool)list_15.First(cAMShapeTool2 => cAMShapeTool2.Rotation == camshapeTool_3.Rotation).Clone();
                        UnitPoint unitPoint3 = camshapeTool_3.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint;
                        NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint3);
                        list_12.Add((CAMShapeTool)camshapeTool_3.Clone());
                        list_14.Add(camshapeTool_2);
                        num4 -= int_4;
                        if (num4 < int_4)
                        {
                            break;
                        }
                    }
                }
            }
            return [.. list_14.Skip(count)];
        }

        private bool TryMoveClear(List<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4, RectangleF rectangleF_2, RectangleF rectangleF_3)
        {
            double num = Method34(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
            double num2 = 1.0 * CommonConstants.MMScan;
            _ = rectangleF_2.Right;
            _ = rectangleF_2.Bottom - (double_6 * 2.0);
            double num3 = RectangleHelper.GetBoundingRectangle(ilist_0.ToList()).Height;
            if (int_4 == -1)
            {
                int_4 = 0;
            }
            for (int i = int_4; i < ilist_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = ilist_0[i];
                if (!cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
                {
                    continue;
                }
                ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.NotIntersect)
                {
                    continue;
                }
                while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                {
                    Method3();
                    if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                    {
                        shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - (double_6 * 2.0);
                    }
                    NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, num2);
                    if (!(camshapeTool_0.CurrentLocation.Top < rectangleF_2.Bottom) || !(camshapeTool_0.CurrentLocation.Bottom < rectangleF_3.Bottom))
                    {
                        double num4 = camshapeTool_0.CurrentLocation.Left + num;
                        NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num4, rectangleF_2.Location.Y);
                    }
                    if (!(StopsAtSheetEdge && camshapeTool_0.CurrentLocation.Left > rectangleF_2.Right) && camshapeTool_0.CurrentLocation.Right <= rectangleF_3.Right)
                    {
                        shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        continue;
                    }
                    return false;
                }
                i = -1;
            }
            return camshapeTool_0.CurrentLocation.Top < num3 && NestingHelper.IsShapeInsideSheet(ref rectangleF_3, camshapeTool_0) && Method52(ilist_0, camshapeTool_0, int_4, rectangleF_2, rectangleF_3);
        }

        private protected void FillStripGaps(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, double double_10, double double_11)
        {
            int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
            List<CAMShapeTool>? list = null;
            List<CAMShapeTool>? list_11 = null;
            string text = string.Empty;
            bool flag = false;
            _ = wpfcamCanvas_1.ConfigurationSettings.DistanceBetweenShapes;
            for (int i = 0; i < list_8.Count; i++)
            {
                List<NestingCell> list2 = list_8[i].List_0;
                int num = 0;
                while (num < list2.Count)
                {
                    NestingCell @class = list2[num];
                    int count = @class.List_0.Count;
                    List<CAMShapeTool> list3 = [];
                    string string_0 = @class.List_0[0].Id;
                    list3.AddRange(@class.List_0);
                    if (string.IsNullOrEmpty(text) || !string.Equals(text, string_0, StringComparison.Ordinal))
                    {
                        text = string_0;
                        flag = true;
                    }
                    if (flag || list == null || list.Count == 0)
                    {
                        if (i == 0 && num == 0)
                        {
                            SizeF sizeF = Smethod0(@class.List_0, wpfcamCanvas_1);
                            double_10 = sizeF.Height;
                            double_11 = sizeF.Width;
                        }
                        bool bool_ = list_8.Count == 1;
                        bool bool_2 = list2.Count == 1;
                        if (flag || list == null || list.Count == 0)
                        {
                            list = FillBesideRepeats(list3, double_11, double_10, currentSheetReplicateCount, list_10, bool_, bool_2, out list_11);
                        }
                        if (list.Count == 0)
                        {
                            return;
                        }
                        flag = false;
                    }
                    List<CAMShapeTool> collection = [.. @class.List_0.Where(cAMShapeTool2 => !string.Equals(cAMShapeTool2.Id, string_0, StringComparison.Ordinal))];
                    List<CAMShapeTool> list4 = [.. list];
                    List<CAMShapeTool> list5 = [.. list_11 ?? throw new UnreachableException("list_11 has no value.")];
                    int num2 = -1;
                    List<CAMShapeTool> list6 = [.. list4.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator enumerator = list6.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            Func<CAMShapeTool, bool>? func2 = null;
                            CAMShapeTool camshapeTool_0 = enumerator.Current;
                            func = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id;
                            int num3 = Enumerable.Count(list_10, func);
                            int num4 = num3;
                            func2 = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_0.Id;
                            num3 = num4 / Enumerable.Count(list4, func2);
                            if (num2 == -1 || num2 > num3)
                            {
                                num2 = num3;
                            }
                        }
                    }
                    if (num2 > list2.Count - num)
                    {
                        num2 = list2.Count - num;
                    }
                    _ = RectangleHelper.GetBoundingRectangle(list4);
                    UnitPoint unitPoint = new(0.0, 0.0);
                    while (true)
                    {
                        NestingCell class2 = list2[num];
                        RectangleF rectangleF = class2.RectangleF_0;
                        UnitPoint unitPoint2 = new(rectangleF.Left - unitPoint.X, rectangleF.Top - unitPoint.Y);
                        if (list2[num].List_0.Count != count)
                        {
                            break;
                        }
                        List<CAMShapeTool> list7 = [.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
                        list7.ForEach(cAMShapeTool2 =>
                        {
                            cAMShapeTool2.UpdateMeasurementsAndLocation();
                        });
                        for (int num5 = 0; num5 < list4.Count; num5++)
                        {
                            CAMShapeTool cAMShapeTool = list4[num5];
                            CAMShapeTool camshapeTool_1 = (CAMShapeTool)cAMShapeTool.Clone();
                            CAMShapeTool camshapeTool_2 = (CAMShapeTool)list5[num5].Clone();
                            int num6 = list_10.FindIndex(cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_1.Id);
                            if (num6 != -1)
                            {
                                NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
                                NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint2);
                                if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list7, [camshapeTool_2]) && rectangleF.Bottom > camshapeTool_1.BoundingBox.Top && rectangleF.Right > camshapeTool_1.BoundingBox.Left && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
                                {
                                    list7.Add(camshapeTool_1);
                                    Method5(wpfcamCanvas_1, camshapeTool_1);
                                    list_10.RemoveRange(num6, currentSheetReplicateCount);
                                    list2[num].Add(camshapeTool_1);
                                    list_4.Add(camshapeTool_1);
                                    Method3();
                                    wpfcamCanvas_1.DoInvalidate();
                                }
                                continue;
                            }
                            list = null;
                            num2 = 0;
                            num++;
                            break;
                        }
                        if (num2 == 0)
                        {
                            break;
                        }
                        num++;
                        if (num >= list2.Count)
                        {
                            break;
                        }
                        if (list_10.Count == 0)
                        {
                            return;
                        }
                    }
                    if (list_10.Count == 0)
                    {
                        return;
                    }
                    if (num2 == 0)
                    {
                        flag = true;
                        continue;
                    }
                    list4.InsertRange(0, collection);
                    list6 = [.. list4.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator enumerator2 = list6.GetEnumerator())
                    {
                        while (enumerator2.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func3 = null;
                            Func<CAMShapeTool, bool>? func4 = null;
                            CAMShapeTool camshapeTool_3 = enumerator2.Current;
                            func3 = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_3.Id;
                            int num7 = Enumerable.Count(list_10, func3);
                            int num8 = num7;
                            func4 = cAMShapeTool2 => cAMShapeTool2.Id == camshapeTool_3.Id;
                            num7 = num8 / Enumerable.Count(list4, func4);
                            if (num2 == -1 || num2 > num7)
                            {
                                num2 = num7;
                            }
                        }
                    }
                    if (num2 == 0)
                    {
                        flag = true;
                        list = null;
                    }
                }
            }
        }
    }
}
