using UnityEngine;

namespace PE.Demos.GJK
{
    internal struct GJKStep
    {
        internal readonly string Message;
        internal readonly Simplex? Simplex;
        internal readonly Vector3 Direction;
        internal readonly Vector3 DirectionDisplayPoint;

        internal GJKStep(string message, Simplex? simplex, Vector3 direction, Vector3 directionDisplayPoint)
        {
            Message = message;
            Simplex = simplex;
            Direction = direction;
            DirectionDisplayPoint = directionDisplayPoint;
        }
    }
}