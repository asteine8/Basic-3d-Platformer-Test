using NUnit.Framework;
using System.Collections;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class Hand : MonoBehaviour
{
    /*[SerializeField] private SplineContainer splineContainer;
    // private readonly List<CardData> cards = new();
    private float maxHand = 10f;

    public IEnumerator AddCard(CardData card)
    {
        card.Add(card);
        yield return UpdateCardPositions();
    }*/
    /*private IEnumerator UpdateCardPositions()
    {
        if (CardData.count == 0) yield break;
        float cardSpacing = 1f/ maxHand;
        float firstCardPosition = 0.5f - (CardData.count - 1) * cardSpacing / 2f;
        Spline spline = splineContainer.Spline;
        for (int i = 0; i < CardData.count; i++)
        {
            float pos = firstCardPosition + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(pos);
            Vector3 forward = spline.EvaluateTangent(pos);
            Vector3 up = spline.EvaluateUpVector(pos);
            Quaternion rotation = Quaternion.LookRotation(-up, Vector3.Cross(-up, forward).normalized);
            // splineposition + transform.position + 0.01f * i * vector3.back, slide druation?
            // rotation.eulerAngles, slide duration?
        }
    }*/
}
