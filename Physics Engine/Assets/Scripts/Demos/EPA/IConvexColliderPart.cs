using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PE.Demos.EPA
{
    internal interface IConvexColliderPart
    {
        private const float GJKPrecision = 0.0001f;
        private const int MaxGJKIterations = 100;
        
        private const float EPAPrecision = 0.0001f;
        private const int MaxEPAIterations = 1000;
        
        protected Vector3 GetSupportPoint(Vector3 direction);
        protected (Vector3[] points, Vector3 normal) GetFace(Vector3 direction);
        
        internal EPAStep[] GetSteps(IConvexColliderPart collider)
        {
            var origin = Vector3.right;
            var direction = -origin.normalized;
            var simplexPoint = GetSimplexPoint(collider, direction);
            if (PointInvalid(simplexPoint.DifferencePoint, direction))
                return new EPAStep[] { new EPAStep("No collision", null, null, null, null) };
            
            var simplex = Simplex.FromSinglePoint(simplexPoint);
            
            for (var i = 0; i < MaxGJKIterations; i++)
            {
                (simplex, direction) = simplex.UpdateSimplex();
                
                if (simplex.GetSimplexType() == SimplexType.Tetrahedron)
                    return GetCollidedSteps(simplex, collider);
                
                simplexPoint = GetSimplexPoint(collider, direction);

                if (PointInvalid(simplexPoint.DifferencePoint, direction) || simplex.ContainsPoint(simplexPoint))
                    return new EPAStep[] { new EPAStep("GJK exception", null, null, null, null) };

                simplex = simplex.AddPoint(simplexPoint);
            }

            return new EPAStep[] { new EPAStep("GJK stagnation", null, null, null, null) };
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < -GJKPrecision;

        private EPAStep[] GetCollidedSteps(Simplex simplex, IConvexColliderPart collider)
        {
            var steps = new List<EPAStep>();
            
            var polytope = EPAPolytope.CreateFromSimplex(simplex, out var valid);
            steps.Add(new EPAStep("Initial polytope from GJK simplex", polytope, null, null, null));

            if (!valid)
            {
                steps.Add(new EPAStep("Initial polytope is invalid", null, null, null, null));
                return steps.ToArray();
            }
            for (var i = 0; i < MaxEPAIterations; i++)
            {
                var closestFace = polytope.GetClosestFace();
                
                var newSimplexPoint = GetSimplexPoint(collider, closestFace.Normal);
                var supportPointProjection = Vector3.Dot(newSimplexPoint.DifferencePoint, closestFace.Normal);
                var difference = supportPointProjection - closestFace.DistanceFromOrigin;

                steps.Add(new EPAStep($"New point found. Difference: {difference}", polytope, null, newSimplexPoint.DifferencePoint, closestFace));
                
                if (difference < -EPAPrecision)
                {
                    steps.Add(new EPAStep("EPA point is invalid", null, null, null, null));
                    return steps.ToArray();
                }

                var horizon = polytope.AddNewPoint(newSimplexPoint, closestFace);

                if (horizon != null)
                    steps.Add(new EPAStep("New point added", polytope, horizon, newSimplexPoint.DifferencePoint, closestFace));
                
                if (difference <= EPAPrecision || horizon == null)
                {
                    var minU = 0f;
                    var minV = 0f;
                    var minW = 0f;
                    var minPoint1 = polytope.GetPoint(closestFace.Point1Index);
                    var minPoint2 = polytope.GetPoint(closestFace.Point2Index);
                    var minPoint3 = polytope.GetPoint(closestFace.Point3Index);
                    var minUVW = float.MaxValue;
                    var minClosestFace = closestFace;
                    
                    foreach (var face in polytope.GetClosestFaces(closestFace.DistanceFromOrigin))
                    {
                        var point1 = polytope.GetPoint(face.Point1Index);
                        var point2 = polytope.GetPoint(face.Point2Index);
                        var point3 = polytope.GetPoint(face.Point3Index);
                        var (u, v, w) = polytope.GetBarycentricCoordinates(closestFace);

                        var curMinUVW = Mathf.Min(u, v, w);
                        if (curMinUVW >= minUVW) continue;
                        minU  = u;
                        minV = v;
                        minW = w;
                        minUVW = curMinUVW;
                        minPoint1 = point1;
                        minPoint2 = point2;
                        minPoint3 = point3;
                        minClosestFace = face;
                    }

                    minU = Mathf.Max(0, minU);
                    minV = Mathf.Max(0, minV);
                    minW = Mathf.Max(0, minW);
                    
                    var multiplier = 1f / (minU + minV + minW);
                    minU *= multiplier;
                    minV *= multiplier;
                    minW *= multiplier;
                    
                    var collisionPoint = minPoint1.PointA * minU + minPoint2.PointA * minV + minPoint3.PointA * minW;
                    var normal = minClosestFace.Normal;
                    var depth = minClosestFace.DistanceFromOrigin;
                    
                    steps.Add(new EPAStep($"Collision found:\nApproximate point: {collisionPoint}, Normal: {normal}, Depth: {depth}", polytope, null, null, minClosestFace));
                    return steps.ToArray();
                }
            }
            
            steps.Add(new EPAStep("EPA stagnation", null, null, null, null));
            return steps.ToArray();
        }
        
        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var point1 = GetSupportPoint(direction);
            var point2 = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(point1, point2);
        }
    }
}