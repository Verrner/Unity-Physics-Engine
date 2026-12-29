using UnityEngine;

namespace PE.Collisions.Implementation
{
    public class PEBoxCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private Bounds bounds;
        
        private IConvexColliderPart[] _convexParts;
        IConvexColliderPart[] ICollider.ConvexParts => _convexParts;

        private void Awake() => _convexParts = new IConvexColliderPart[]
            { new BoxConvexColliderPart(bounds, transform) };

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(bounds.center + transform.position, bounds.size);
        }
    }
}