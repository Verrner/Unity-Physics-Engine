using System.Collections.Generic;
using UnityEngine;

namespace PE.Demos.GJK
{
    internal interface IConvexColliderPart
    {
        private const float GJKPrecision = 0.0001f;
        private const int MaxGJKIterations = 100;
        
        protected Vector3 GetSupportPoint(Vector3 direction);
        
        internal GJKStep[] GetSteps(IConvexColliderPart collider)
        {
            var res = new List<GJKStep>();
            
            var direction = Vector3.right;
            
            res.Add(new GJKStep("Initial direction", null, direction, Vector3.zero));
            
            var simplexPoint = GetSimplexPoint(collider, direction);
            var directionDisplay = simplexPoint.DifferencePoint;
            var simplex = Simplex.FromSinglePoint(simplexPoint);

            if (PointInvalid(simplexPoint.DifferencePoint, direction))
            {
                res.Add(new GJKStep("Point is invalid", simplex, direction, directionDisplay));
                return res.ToArray();
            }

            for (var i = 0; i < MaxGJKIterations; i++)
            {
                (simplex, direction, directionDisplay) = simplex.UpdateSimplex();

                if (simplex.GetSimplexType() == SimplexType.Tetrahedron)
                {
                    res.Add(new GJKStep("Collision found", simplex, Vector3.zero, Vector3.zero));
                    return res.ToArray();
                }

                simplexPoint = GetSimplexPoint(collider, direction);

                if (PointInvalid(simplexPoint.DifferencePoint, direction))
                {
                    res.Add(new GJKStep("Point is invalid", simplex, direction, directionDisplay));
                    return res.ToArray();
                }
                
                res.Add(new GJKStep($"Point {simplexPoint.DifferencePoint} added", simplex, direction, directionDisplay));
                simplex = simplex.AddPoint(simplexPoint);
            }

            return res.ToArray();
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < -GJKPrecision;
        
        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var point1 = GetSupportPoint(direction);
            var point2 = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(point1, point2);
        }
    }
}