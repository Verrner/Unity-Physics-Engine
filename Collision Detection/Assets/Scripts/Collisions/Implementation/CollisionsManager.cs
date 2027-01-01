using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.UIElements;
using UnityEditor;
#endif

namespace Collisions
{
    [AddComponentMenu("Collision Detection/Collisions/Collisions Manager")]
    internal sealed class CollisionsManager : MonoBehaviour
    {
        #if UNITY_EDITOR
        
        internal (ICollider, GameObject)[] CollidersCasted { get; private set; }

        internal string CollisionsInfo { get; private set; } = null;

        private void Awake()
        {
            RefreshColliders();
        }

        internal void RefreshColliders()
        {
            CollidersCasted = FindObjectsByType<GameObject>()
                .Where(c => c.TryGetComponent<ICollider>(out _))
                .SelectMany(c => c.GetComponents<ICollider>())
                .Select(c => (c, ((Component)c).gameObject))
                .ToArray();
        }
        
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || CollidersCasted == null || Selection.activeGameObject == null)
                return;

            CollisionsInfo = "";
            var collisionIndex = 1;
            
            foreach (var (collider, obj) in CollidersCasted)
            {
                if (obj != Selection.activeGameObject)
                    continue;
                
                foreach (var (collider1, obj1) in CollidersCasted)
                {
                    if (obj1 == obj)
                        continue;

                    var collisionContext = collider.IsColliding(collider1);
                    if (collisionContext.Type == CollisionContextType.Collided)
                    {
                        foreach (var (point, depth) in collisionContext.Hits)
                        {
                            Gizmos.color = Color.red;
                            Gizmos.DrawWireSphere(point, .05f);
                            Gizmos.color = Color.blue;
                            Gizmos.DrawLine(point, point + collisionContext.Normal);
                            Gizmos.color = Color.yellow;
                            Gizmos.DrawLine(point, point - collisionContext.Normal * depth);
                        }

                        CollisionsInfo += $"{collisionIndex}. <b>{obj.name}</b> -> <b>{obj1.name}</b>.\n";
                        collisionIndex++;
                    }
                    else if (collisionContext.Type == CollisionContextType.Exception)
                        Debug.LogError($"Collision exception with {obj.name}: {collisionContext.ExceptionMessage}");
                }

                break;
            }

            if (collisionIndex == 1)
                CollisionsInfo = null;
            else
                CollisionsInfo.Remove(CollisionsInfo.Last());
        }
        
        #endif
    }
    
    #if UNITY_EDITOR

    [CustomEditor(typeof(CollisionsManager))]
    public sealed class CollisionsManagerEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var castedTarget = (CollisionsManager)target;
            var element = new VisualElement();
            RedrawElement(element, castedTarget);
            return element;
        }

        private void RedrawElement(VisualElement element, CollisionsManager castedTarget)
        {
            element.Clear();
            
            if (!Application.isPlaying)
            {
                element.Add(new HelpBox("Collisions Manager works only in PlayMode.", HelpBoxMessageType.Info));
                return;
            }

            var infoBox =
                new HelpBox(
                    "Gizmos of collisions will be updated every frame, but inspector <b>needs to be refreshed</b>. If you want to refresh the inspector, please press the button below. Use the <b>Refresh Colliders</b> button if you added or removed a collider from the scene.",
                    HelpBoxMessageType.Warning);
            element.Add(infoBox);
            
            var colorsBox =
                new HelpBox(
                    "Gizmos colors: <color=red>Collision points</color> | <color=blue>Normals</color> | <color=yellow>Depth</color> | <color=green>Collider</color>",
                    HelpBoxMessageType.Info);
            element.Add(colorsBox);

            var refreshButton = new Button(() => RedrawElement(element, castedTarget))
            {
                text = "Refresh Inspector"
            };
            element.Add(refreshButton);
            
            var collidersBox =
                new HelpBox(
                    $"Registered colliders <color=yellow>{castedTarget.CollidersCasted.Length}</color>:\n" +
                    $"{string.Join("\n", castedTarget.CollidersCasted.Select(c => $"<color=yellow>{c.Item2.name}</color>: {c.Item1.GetType().Name}"))}",
                    HelpBoxMessageType.Info)
                {
                    style =
                    {
                        marginTop = 20
                    }
                };
            element.Add(collidersBox);

            var refreshCollidersButton = new Button(() =>
            {
                castedTarget.RefreshColliders();
                RedrawElement(element, castedTarget);
            })
            {
                text = "Refresh Colliders"
            };
            element.Add(refreshCollidersButton);
            
            var collisionsBox =
                new HelpBox(
                    $"Collisions:\n{castedTarget.CollisionsInfo ?? "There are no detected collisions."}",
                    HelpBoxMessageType.Info)
                {
                    style =
                    {
                        marginTop = 20
                    }
                };
            element.Add(collisionsBox);
        }
    }
    
    #endif
}