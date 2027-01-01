using UnityEngine;

namespace Demos.GJK
{
    [AddComponentMenu("Collision Detection/GJK Demo/Sphere Collider (GJK Demo)")]
    internal sealed class GJKDemoSphereCollider : MonoBehaviour, ICollider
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