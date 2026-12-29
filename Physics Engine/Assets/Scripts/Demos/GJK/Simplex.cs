using System;
using System.Collections.Generic;
using UnityEngine;

namespace PE.Demos.GJK
{
    internal enum SimplexType
    {
        Point,
        Line,
        Triangle,
        Tetrahedron,
    }
    
    internal struct Simplex
    {
        private const float Precision = 0.0001f;
        
        internal readonly SimplexPoint Point1;
        internal readonly SimplexPoint Point2;
        internal readonly SimplexPoint Point3;
        internal readonly SimplexPoint Point4;

        private Simplex(SimplexPoint point1, SimplexPoint point2, SimplexPoint point3, SimplexPoint point4)
        {
            Point1 = point1;
            Point2 = point2;
            Point3 = point3;
            Point4 = point4;
        }

        internal static Simplex FromSinglePoint(SimplexPoint point) => 
            new Simplex(point, SimplexPoint.CreateNull(), SimplexPoint.CreateNull(), SimplexPoint.CreateNull());

        internal SimplexType GetSimplexType()
        {
            if (Point1.HasValue && !Point2.HasValue)
                return SimplexType.Point;
            if (Point2.HasValue && !Point3.HasValue)
                return SimplexType.Line;
            if (Point3.HasValue && !Point4.HasValue)
                return SimplexType.Triangle;
            if (Point4.HasValue)
                return SimplexType.Tetrahedron;
            
            throw new Exception();
        }

        internal (Simplex simplex, Vector3 direction, Vector3 directionDisplay) UpdateSimplex()
        {
            switch (GetSimplexType())
            {
                case SimplexType.Point:
                    return (this, -Point1.DifferencePoint.normalized, Point1.DifferencePoint);
                case SimplexType.Line:
                    return GetDirectionForLine();
                case SimplexType.Triangle:
                    return GetDirectionForTriangle();
                case SimplexType.Tetrahedron:
                    return GetDirectionForTetrahedron();
            }
            
            throw new Exception();
        }

        private (Simplex simplex, Vector3 direction, Vector3 directionDisplay) GetDirectionForLine()
        {
            var lineVector = Point2.DifferencePoint - Point1.DifferencePoint;
            var originVector = -Point1.DifferencePoint;

            if (Vector3.Dot(lineVector, originVector) > Precision)
            {
                var direction = Vector3.Cross(Vector3.Cross(lineVector, originVector), lineVector);
                if (direction.sqrMagnitude < Precision * Precision)
                {
                    var axis = Mathf.Abs(lineVector.x) < Mathf.Abs(lineVector.y) ? Vector3.right : Vector3.up;
                    direction = Vector3.Cross(lineVector, axis);
                }
                return (this, direction.normalized, Vector3.Lerp(Point1.DifferencePoint, Point2.DifferencePoint, .5f));
            }

            return (FromSinglePoint(Point1), originVector.normalized, Point1.DifferencePoint);
        }

        private (Simplex simplex, Vector3 direction, Vector3 directionDisplay) GetDirectionForTriangle()
        {
            var originVector = -Point1.DifferencePoint;
            var side1 = Point2.DifferencePoint - Point1.DifferencePoint;
            var side2 = Point3.DifferencePoint - Point1.DifferencePoint;

            var normal = Vector3.Cross(side2, side1);
            
            var direction1 = Vector3.Cross(normal, side1);
            if (Vector3.Dot(direction1, originVector) > Precision)
                return (new Simplex(Point1, Point2, SimplexPoint.CreateNull(), SimplexPoint.CreateNull()), direction1.normalized, Vector3.Lerp(Point1.DifferencePoint, Point2.DifferencePoint, .5f));

            var direction2 = Vector3.Cross(Vector3.Cross(side1, side2), side2);
            if (Vector3.Dot(direction2, originVector) > Precision)
                return (new Simplex(Point1, Point3, SimplexPoint.CreateNull(), SimplexPoint.CreateNull()), direction2.normalized, Vector3.Lerp(Point1.DifferencePoint, Point3.DifferencePoint, .5f));
            
            if (Vector3.Dot(normal, originVector) < -Precision)
                normal = -normal;

            return (this, normal.normalized, (Point1.DifferencePoint + Point2.DifferencePoint + Point3.DifferencePoint) / 3f);
        }

        private (Simplex simplex, Vector3 direction, Vector3 directionDisplay) GetDirectionForTetrahedron()
        {
            var originVector = -Point1.DifferencePoint;
            
            var normal1 = GetFaceNormal(Point1.DifferencePoint, Point2.DifferencePoint, Point3.DifferencePoint, Point4.DifferencePoint);
            var normal2 = GetFaceNormal(Point1.DifferencePoint, Point3.DifferencePoint, Point4.DifferencePoint, Point2.DifferencePoint);
            var normal3 = GetFaceNormal(Point1.DifferencePoint, Point4.DifferencePoint, Point2.DifferencePoint, Point3.DifferencePoint);

            if (Vector3.Dot(normal1, originVector) > Precision)
                return (new Simplex(Point1, Point2, Point3, SimplexPoint.CreateNull()), normal1.normalized, (Point1.DifferencePoint + Point2.DifferencePoint + Point3.DifferencePoint) / 3f);
            
            if (Vector3.Dot(normal2, originVector) > Precision)
                return (new Simplex(Point1, Point3, Point4, SimplexPoint.CreateNull()), normal2.normalized, (Point1.DifferencePoint + Point4.DifferencePoint + Point3.DifferencePoint) / 3f);
            
            if (Vector3.Dot(normal3, originVector) > Precision)
                return (new Simplex(Point1, Point4, Point2, SimplexPoint.CreateNull()), normal3.normalized, (Point1.DifferencePoint + Point2.DifferencePoint + Point4.DifferencePoint) / 3f);

            return (this, Vector3.zero, Vector3.zero);
        }

        internal Simplex AddPoint(SimplexPoint point) => new Simplex(point, Point1, Point2, Point3);

        private Vector3 GetFaceNormal(Vector3 point1, Vector3 point2, Vector3 point3, Vector3 oppositePoint)
        {
            var normal = Vector3.Cross(point2 - point1, point3 - point1);
            
            if (Vector3.Dot(normal, oppositePoint - point1) > 0f)
                normal = -normal;

            return normal.normalized;
        }
    }
}