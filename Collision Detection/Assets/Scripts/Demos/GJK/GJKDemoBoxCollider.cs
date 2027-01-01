using UnityEngine;

namespace Demos.GJK
{
    [AddComponentMenu("Collision Detection/GJK Demo/Box Collider (GJK Demo)")]
    internal class GJKDemoBoxCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private Bounds bounds;
        
        IConvexColliderPart[] ICollider.ConvexParts => new IConvexColliderPart[]
            { new BoxConvexColliderPart(bounds, transform) };

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            var mesh = Resources.Load<GameObject>("BoxMesh").GetComponent<MeshFilter>().sharedMesh;
            Gizmos.DrawWireMesh(mesh, transform.TransformPoint(bounds.center), transform.rotation, new Vector3(bounds.extents.x * transform.localScale.x, bounds.extents.y * transform.localScale.y, bounds.extents.z * transform.localScale.z));
        }
    }
}