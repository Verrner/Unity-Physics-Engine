using System.Collections.Generic;
using UnityEngine;

namespace PE.Demos.EPA
{
    internal struct EPAStep
    {
        internal readonly string Message;
        internal readonly EPAPolytope? Polytope;
        internal readonly List<(int a, int b)> Horizon;
        internal readonly Vector3? NewPoint;
        internal readonly EPAPolytopeFace? ClosestFace;

        internal EPAStep(string message, EPAPolytope? polytope, List<(int a, int b)> horizon, Vector3? newPoint, EPAPolytopeFace? closestFace)
        {
            Message = message;
            Polytope = polytope;
            Horizon = horizon;
            NewPoint = newPoint;
            ClosestFace = closestFace;
        }
    }
}