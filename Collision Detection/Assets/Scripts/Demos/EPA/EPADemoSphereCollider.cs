using UnityEngine;

namespace Demos.EPA
{
    [AddComponentMenu("Collision Detection/EPA Demo/Sphere Collider (EPA Demo)")]
    internal sealed class EPADemoSphereCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private float radius;
        
        IConvexColliderPart[] ICollider.ConvexParts => new IConvexColliderPart[] { new SphereConvexColliderPart(radius, transform) };

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}