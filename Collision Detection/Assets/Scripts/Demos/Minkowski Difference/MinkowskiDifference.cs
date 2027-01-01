using UnityEngine;

namespace Demos.MinkowskiDifference
{
    [AddComponentMenu("Collision Detection/Minkowski Difference Demo/Demo Manager (Minkowski Difference)")]
    internal sealed class MinkowskiDifference : MonoBehaviour
    {
        [SerializeField] private MeshFilter shapeA;
        [SerializeField] private MeshFilter shapeB;
        [SerializeField, Range(0.05f, 1f)] private float pointRadius = .1f;
        [SerializeField, Range(0.05f, 1f)] private float originRadius = .5f;

        private void OnDrawGizmos()
        {
            if (shapeA == null || shapeB == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, originRadius);

            Gizmos.color = Color.green;
            Gizmos.DrawWireMesh(shapeA.sharedMesh, shapeA.transform.position, shapeA.transform.rotation, shapeA.transform.localScale);
            Gizmos.DrawWireMesh(shapeB.sharedMesh, shapeB.transform.position, shapeB.transform.rotation, shapeB.transform.localScale);
            
            Gizmos.color = Color.white;

            foreach (var vertexA in shapeA.sharedMesh.vertices)
            {
                foreach (var vertexB in shapeB.sharedMesh.vertices)
                {
                    var vertexAWorld = shapeA.transform.localToWorldMatrix.MultiplyPoint(vertexA);
                    var vertexBWorld = shapeB.transform.localToWorldMatrix.MultiplyPoint(vertexB);
                    Gizmos.DrawWireSphere(vertexAWorld - vertexBWorld, pointRadius);
                }
            }
        }
    }
}