#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.UIElements;
#endif
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Demos.EPA
{
    [AddComponentMenu("Collision Detection/EPA Demo/Demo Manager (EPA)")]
    internal sealed class EPADemo : MonoBehaviour
    {
        public GameObject colliderA;
        public GameObject colliderB;
        public int step;

        public EPAStep[] Steps;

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

            if (currentStep.NewPoint.HasValue)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(currentStep.NewPoint.Value, .1f);
            }

            if (currentStep.Polytope.HasValue)
            {
                var polytope = currentStep.Polytope.Value;
                foreach (var face in polytope.GetFaces())
                {
                    DrawEdge(face.Point1Index, face.Point2Index, polytope, currentStep.Horizon, currentStep.ClosestFace);
                    DrawEdge(face.Point1Index, face.Point3Index, polytope, currentStep.Horizon, currentStep.ClosestFace);
                    DrawEdge(face.Point2Index, face.Point3Index, polytope, currentStep.Horizon, currentStep.ClosestFace);

                    bool f(int index) => currentStep.ClosestFace.Value.ContainsPoint(index);
                    Vector3 g(int index) => polytope.GetPoint(index).DifferencePoint;

                    if (currentStep.ClosestFace.HasValue && f(face.Point1Index) && f(face.Point2Index) &&
                        f(face.Point3Index))
                    {
                        Gizmos.color = Color.blue;
                        var faceCenter = (g(face.Point1Index) + g(face.Point2Index) + g(face.Point3Index)) / 3f;
                        Gizmos.DrawLine(faceCenter, faceCenter + face.Normal);
                    }
                }
            }
        }

        private void DrawEdge(int a, int b, EPAPolytope polytope, List<(int a, int b)> horizon, EPAPolytopeFace? closestFace)
        {
            Gizmos.color = Color.yellow;

            if (closestFace.HasValue && closestFace.Value.ContainsPoint(a) && closestFace.Value.ContainsPoint(b))
                Gizmos.color = Color.blue;
            
            if (horizon != null && horizon.Exists(p => p.a == a && p.b == b || p.a == b && p.b == a))
                Gizmos.color = Color.blueViolet;
            
            Gizmos.DrawLine(polytope.GetPoint(a).DifferencePoint, polytope.GetPoint(b).DifferencePoint);
        }
    }
    
    #if UNITY_EDITOR

    [CustomEditor(typeof(EPADemo))]
    public sealed class EPADemoCustomEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var element = new VisualElement();
            var castedTarget = (EPADemo)target;
            Refresh(element, castedTarget);
            return element;
        }

        private void Refresh(VisualElement element, EPADemo castedTarget)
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
                
                var guideBox = new HelpBox("<color=yellow>Polytope</color> | <color=green>New point</color> | <color=red>Origin</color> | <color=blue>Closest face (Normal and edges)</color> | <color=#8A2BE2>Horizon</color>", HelpBoxMessageType.Info)
                    {
                        style =
                        {
                            marginTop = 20
                        }
                    };
                element.Add(guideBox);
            }
        }

        private void AddColliderField(string fieldName, GameObject value, VisualElement element, EPADemo demo, Action<GameObject> callback)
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