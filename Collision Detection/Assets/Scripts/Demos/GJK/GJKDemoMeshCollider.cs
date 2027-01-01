using UnityEngine;

namespace Demos.GJK
{
    [RequireComponent(typeof(MeshFilter)), AddComponentMenu("Collision Detection/GJK Demo/Mesh Collider (GJK Demo)")]
    internal class GJKDemoMeshCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private MeshFilter meshFilter;

        IConvexColliderPart[] ICollider.ConvexParts => new IConvexColliderPart[]
            { new MeshConvexColliderPart(meshFilter.sharedMesh.vertices, transform) };

        private void OnDrawGizmosSelected()
        {
            if (meshFilter == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireMesh(meshFilter.sharedMesh, transform.position, transform.rotation, transform.localScale);
        }
    }
}