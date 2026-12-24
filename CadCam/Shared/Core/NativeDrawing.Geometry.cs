using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal abstract partial class IDrawObject
    {
        internal IEnumerable<EntityObject> GetSheetGeometry()
        {
            return GetSheetGeometry(new HashSet<IDrawObject>(ReferenceEqualityComparer.Instance), new UnitPoint(0, 0), null);
        }

        private IEnumerable<EntityObject> GetSheetGeometry(HashSet<IDrawObject> path, UnitPoint offset, short? color)
        {
            if (path.Count >= 128 || !path.Add(this))
            {
                throw new InvalidDataException("The NEST sheet contains an invalid contour hierarchy.");
            }

            try
            {
                switch (this)
                {
                    case CAMShapeTool when mShapeParam is CAMShapeParameter part:
                        foreach (EntityObject entity in Expand(part.ClosedShapeOuterLayer == null ? [] : [part.ClosedShapeOuterLayer], offset, color)
                            .Concat(Expand(part.ClosedShapeInnerObjects, offset, color))
                            .Concat(Expand(part.MarkingShapes, offset, 100))
                            .Concat(Expand(part.OpenShapes, offset, 40))
                            .Concat(Expand(part.CommonCutObjects, offset, color)))
                        {
                            yield return entity;
                        }

                        break;
                    case CloseShapeTool contour when mShapeParam is CloseShapeParameter closed:
                        foreach (EntityObject entity in Expand(closed.DrawingObjects, offset + contour.GeometryOffset, color))
                        {
                            yield return entity;
                        }

                        break;
                    case JoinTool join when mShapeParam is JointToolParameter joined:
                        foreach (EntityObject entity in Expand(joined.DrawingObjects, offset + join.GeometryOffset, color))
                        {
                            yield return entity;
                        }

                        break;
                    default:
                        EntityObject geometry = ToDxf();
                        if (offset.XWhole != 0 || offset.YWhole != 0)
                        {
                            geometry.TransformBy(Matrix3.Identity, new Vector3(offset.XWhole, offset.YWhole, 0));
                        }

                        if (color.HasValue)
                        {
                            geometry.Color = new AciColor(color.Value);
                        }

                        yield return geometry;
                        break;
                }
            }
            finally
            {
                _ = path.Remove(this);
            }

            IEnumerable<EntityObject> Expand(IEnumerable<IDrawObject> shapes, UnitPoint translation, short? operationColor)
            {
                return shapes.SelectMany(shape => (shape ?? throw new InvalidDataException("The NEST sheet contains an empty contour."))
                    .GetSheetGeometry(path, translation, operationColor));
            }
        }

        internal EntityObject ToDxf()
        {
            EntityObject entity = this switch
            {
                LineTool when mShapeParam is LineParameter line => line.ToDxf(),
                CircleTool when mShapeParam is CircleParameter circle => circle.ToDxf(),
                ArcTool when mShapeParam is ArcParameter arc => arc.ToDxf(),
                Arc3Tool when mShapeParam is Arc3Parameter arc => arc.ToDxf(),
                RectangleTool when mShapeParam is RectangleParameter rectangle => rectangle.ToDxf(),
                PolyLineTool when mShapeParam is PolyLineParameter polyline => polyline.ToDxf(),
                EllipseTool when mShapeParam is EllipseParameter ellipse => ellipse.ToDxf(),
                _ => throw new InvalidDataException("The CCA drawing contains an unsupported shape or missing parameters.")
            };
            entity.Color = new AciColor(mOperationMode?.ToColorCode() ?? 93);
            entity.SetDxfComment(string.IsNullOrEmpty(markingGroupId) ? null : "MarkGroupId|" + markingGroupId);
            return entity;
        }

        internal static IDrawObject FromDxf(EntityObject entity)
        {
            if (entity.Normal != Vector3.UnitZ)
            {
                throw new InvalidDataException("The CCA drawing supports planar geometry in the XY plane.");
            }

            IDrawObject shape = entity switch
            {
                Line line when line.StartPoint.Z == 0 && line.EndPoint.Z == 0 =>
                    LineTool.GetLine(LineParameter.FromDxf(line)),
                Circle circle when circle.Center.Z == 0 =>
                    CircleTool.GetCircle(CircleParameter.FromDxf(circle)),
                Arc arc when arc.Center.Z == 0 =>
                    ArcTool.GetArc(ArcParameter.FromDxf(arc)),
                Polyline2D polyline when polyline.Elevation == 0 && polyline.Vertexes.All(vertex => vertex.Bulge == 0) =>
                    PolyLineTool.GetPolyLine(PolyLineParameter.FromDxf(polyline)),
                Ellipse ellipse when ellipse.Center.Z == 0 =>
                    EllipseTool.GetEllipse(EllipseParameter.FromDxf(ellipse)),
                _ => throw new InvalidDataException($"The shape {entity.Type} cannot be written to CCA.")
            };
            shape.mId = Guid.NewGuid().ToString("N");
            shape.mFamilyId = Guid.NewGuid().ToString("N");
            shape.IsParent = true;
            shape.mShowNodePoint = true;
            OperationInfo operation = new(CommonEnums.eOperationMode.Cutting)
            {
                Mode = OperationInfo.ToOperationMode(entity.Color.Index)
            };
            shape.mOperationMode = operation;
            const string markingPrefix = "MarkGroupId|";
            string? comment = DxfExportCompatibility.GetDxfComment(entity);
            if (comment != null && comment.StartsWith(markingPrefix, StringComparison.OrdinalIgnoreCase))
            {
                shape.markingGroupId = comment[markingPrefix.Length..];
            }

            return shape;
        }

        internal static UnitPoint Point(Vector3 value)
        {
            return new(value.X, value.Y);
        }
    }

    internal partial class LineParameter
    {
        internal Line ToDxf()
        {
            return DxfGeometry.CreateLine(mStartPoint, mEndPoint);
        }

        internal static LineParameter FromDxf(Line line)
        {
            return new(IDrawObject.Point(line.StartPoint), IDrawObject.Point(line.EndPoint));
        }
    }

    internal partial class CircleParameter
    {
        internal Circle ToDxf()
        {
            return DxfGeometry.CreateCircle(mCenterPoint, mRadius);
        }

        internal static CircleParameter FromDxf(Circle circle)
        {
            return new(IDrawObject.Point(circle.Center), circle.Radius);
        }
    }

    internal partial class ArcParameter
    {
        internal Arc ToDxf()
        {
            return DxfGeometry.CreateArc(mCenterPoint, mRadius, mStartAngle, mEndAngle);
        }

        internal static ArcParameter FromDxf(Arc arc)
        {
            return new(IDrawObject.Point(arc.Center), arc.Radius, arc.StartAngle, arc.EndAngle);
        }
    }

    internal partial class Arc3Parameter
    {
        internal Arc ToDxf()
        {
            return m_direction == CommonEnums.eArc3PDirection.kCW
            ? DxfGeometry.CreateArc(mCenterPoint, mRadius, mEndAngle, mStartAngle)
            : DxfGeometry.CreateArc(mCenterPoint, mRadius, mStartAngle, mEndAngle);
        }
    }

    internal partial class RectangleParameter
    {
        internal Polyline2D ToDxf()
        {
            return new(new[] { mStartPoint, mFirstPoint, mEndPoint, mSecondPoint }.Select(DxfGeometry.ToVector), true);
        }
    }

    internal partial class PolyLineParameter
    {
        internal Polyline2D ToDxf()
        {
            if (mlstPolyLinePoints == null || mlstPolyLinePoints.Count < 2)
            {
                throw new InvalidDataException("Not enough polyline points in the drawing.");
            }

            bool closed = mlstPolyLinePoints.Count > 2 && mlstPolyLinePoints[0].IsEqual(mlstPolyLinePoints[^1]);
            int count = mlstPolyLinePoints.Count - (closed ? 1 : 0);
            return new Polyline2D(mlstPolyLinePoints.Take(count).Select(DxfGeometry.ToVector), closed);
        }

        internal static PolyLineParameter FromDxf(Polyline2D polyline)
        {
            List<UnitPoint> points = [.. polyline.Vertexes.Select(vertex => new UnitPoint(vertex.Position.X, vertex.Position.Y))];
            if (polyline.IsClosed && points.Count > 0)
            {
                points.Add(points[0]);
            }

            return new PolyLineParameter(points);
        }
    }

    internal partial class EllipseParameter
    {
        internal Ellipse ToDxf()
        {
            bool swapped = mXRadius < mYRadius;
            double rotation = swapped ? 90 : 0;
            Ellipse ellipse = new(DxfGeometry.ToVector(mCenterPoint), 2 * Math.Max(mXRadius, mYRadius),
                2 * Math.Min(mXRadius, mYRadius))
            { Rotation = mAngle + rotation };
            if (!mStartAngleR.EqualsInPrecision4(mEndAngleR % (Math.PI * 2)))
            {
                ellipse.StartAngle = MathHelper.NormalizeAngle(ConversionHelper.RadiansToDegrees(mStartAngleR) - rotation);
                ellipse.EndAngle = MathHelper.NormalizeAngle(ConversionHelper.RadiansToDegrees(mEndAngleR) - rotation);
            }
            return ellipse;
        }

        internal static EllipseParameter FromDxf(Ellipse ellipse)
        {
            return new(IDrawObject.Point(ellipse.Center), ellipse.MajorAxis / 2, ellipse.MinorAxis / 2, ellipse.Rotation,
                ConversionHelper.DegressToRadians(ellipse.StartAngle),
                ellipse.IsFullEllipse ? Math.PI * 2 : ConversionHelper.DegressToRadians(ellipse.EndAngle));
        }
    }
}
