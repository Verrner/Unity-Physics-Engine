using UnityEngine;

namespace PE.Demos.GJK
{
    internal sealed class PESphereCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private float radius;
        
        IConvexColliderPart[] ICollider.ConvexParts => new IConvexColliderPart[]{new SphereConvexColliderPart(radius, transform)};
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}