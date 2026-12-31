using UnityEngine;

namespace PE.Demos.EPA
{
    [RequireComponent(typeof(MeshFilter))]
    internal class PEMeshCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private MeshFilter meshFilter;

        IConvexColliderPart[] ICollider.ConvexParts => new IConvexColliderPart[]
                { new MeshConvexColliderPart(meshFilter.sharedMesh.vertices, meshFilter.sharedMesh.triangles, transform) };

        private void OnDrawGizmosSelected()
        {
            if (meshFilter == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireMesh(meshFilter.sharedMesh, transform.position, transform.rotation, transform.localScale);
        }
    }
}