#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.UIElements;
#endif
using UnityEngine;
using UnityEngine.UIElements;

namespace Demos.GJK
{
    [AddComponentMenu("Collision Detection/GJK Demo/Demo Manager (GJK)")]
    internal sealed class GJKDemo : MonoBehaviour
    {
        public GameObject colliderA;
        public GameObject colliderB;
        public int step;

        public GJKStep[] Steps;

        public void RecalculateCollision()
        {
            if (colliderA == null || colliderB == null)
            {
                Steps = null;
                step = 0;
                return;
            }

            Steps = colliderA.GetComponent<ICollider>().GetSteps(colliderB.GetComponent<ICollider>());
            step = Mathf.Clamp(step, 0, Steps.Length - 1);
        }

        private void OnDrawGizmos()
        {
            if (Steps == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, .1f);
            
            var currentStep = Steps[step];

            Gizmos.color = Color.green;
            Gizmos.DrawLine(currentStep.DirectionDisplayPoint, currentStep.DirectionDisplayPoint + currentStep.Direction);
            
            if (currentStep.Simplex == null)
                return;
            
            Gizmos.color = Color.yellow;

            var simplex = currentStep.Simplex.Value;

            switch (simplex.GetSimplexType())
            {
                case SimplexType.Point:
                    Gizmos.DrawWireSphere(simplex.Point1.DifferencePoint, .05f);
                    break;
                case SimplexType.Line:
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point2.DifferencePoint);
                    break;
                case SimplexType.Triangle:
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point2.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point3.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point2.DifferencePoint, simplex.Point3.DifferencePoint);
                    break;
                case SimplexType.Tetrahedron:
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point2.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point3.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point2.DifferencePoint, simplex.Point3.DifferencePoint);
                    
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point2.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point2.DifferencePoint);
                    
                    Gizmos.DrawLine(simplex.Point2.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point3.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point3.DifferencePoint, simplex.Point2.DifferencePoint);
                    
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point3.DifferencePoint, simplex.Point4.DifferencePoint);
                    Gizmos.DrawLine(simplex.Point1.DifferencePoint, simplex.Point3.DifferencePoint);
                    break;
            }
        }
    }
    
    #if UNITY_EDITOR

    [CustomEditor(typeof(GJKDemo))]
    public sealed class GJKDemoCustomEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var element = new VisualElement();
            var castedTarget = (GJKDemo)target;
            Refresh(element, castedTarget);
            return element;
        }

        private void Refresh(VisualElement element, GJKDemo castedTarget)
        {
            element.Clear();
            
            AddColliderField("Collider A",  castedTarget.colliderA, element, castedTarget, c => castedTarget.colliderA = c);
            AddColliderField("Collider B",  castedTarget.colliderB, element, castedTarget, c => castedTarget.colliderB = c);
            element.Add(new Button(() =>
            {
                castedTarget.RecalculateCollision();
                Refresh(element, castedTarget);
            })
            {
                text = "Recalculate Collision"
            });

            if (castedTarget.Steps != null)
            {
                var previousStepButton = new Button(() =>
                {
                    castedTarget.step = Mathf.Max(0, castedTarget.step - 1);
                    Refresh(element, castedTarget);
                })
                {
                    text = "Previous Step",
                    style =
                    {
                        marginTop = 20
                    }
                };
                previousStepButton.SetEnabled(castedTarget.step > 0);
                element.Add(previousStepButton);
                
                var nextStepButton = new Button(() =>
                {
                    castedTarget.step = Mathf.Min(castedTarget.Steps.Length - 1, castedTarget.step + 1);
                    Refresh(element, castedTarget);
                })
                {
                    text = "Next Step"
                };
                nextStepButton.SetEnabled(castedTarget.step < castedTarget.Steps.Length - 1);
                element.Add(nextStepButton);

                var messageBox = new HelpBox($"Message of step <color=yellow><b>{castedTarget.step}</b></color>:\n" + castedTarget.Steps[castedTarget.step].Message, HelpBoxMessageType.Info);
                element.Add(messageBox);
                
                var guideBox = new HelpBox("<color=yellow>Simplex</color> | <color=green>Direction</color> | <color=red>Origin</color>", HelpBoxMessageType.Info)
                    {
                        style =
                        {
                            marginTop = 20
                        }
                    };
                element.Add(guideBox);
            }
        }

        private void AddColliderField(string fieldName, GameObject value, VisualElement element, GJKDemo demo, Action<GameObject> callback)
        {
            var field = new ObjectField(fieldName)
            {
                value = value,
                objectType = typeof(ICollider)
            };
            field.RegisterValueChangedCallback(c =>
            {
                callback?.Invoke((c.newValue as Component)?.gameObject);
                Refresh(element, demo);
            });
            element.Add(field);
        }
    }
    
    #endif
}