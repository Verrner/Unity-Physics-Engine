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
            var mesh = Resources.Load<GameObject>("BoxMesh").GetComponent<MeshFilter>().sharedMesh;
            Gizmos.DrawWireMesh(mesh, transform.TransformPoint(bounds.center), transform.rotation, new Vector3(bounds.extents.x * transform.localScale.x, bounds.extents.y * transform.localScale.y, bounds.extents.z * transform.localScale.z));
        }
    }
}