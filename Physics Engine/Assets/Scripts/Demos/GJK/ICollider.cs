using UnityEngine;

namespace PE.Demos.GJK
{
    internal interface ICollider
    {
        protected IConvexColliderPart[] ConvexParts { get; }

        internal GJKStep[] GetSteps(ICollider collider)
        {
            foreach (var part in ConvexParts)
            {
                foreach (var colliderPart in collider.ConvexParts)
                {
                    var steps = part.GetSteps(colliderPart);
                        return steps;
                }
            }

            return new GJKStep[] {new GJKStep("Colliders are not colliding.", null, Vector3.zero, Vector3.zero)};
        }
    }
}