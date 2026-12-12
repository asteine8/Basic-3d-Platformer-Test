using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using static UnityEditor.PlayerSettings;
using System.Runtime.CompilerServices;
//using UnityEngine.U2D;


public class HandDraw : MonoBehaviour
{
    [SerializeField] private SplineContainer splineContainer;
    //[SerializeField] private GameObject spline;
    [SerializeField] private List<GameObject> Cards = new();
    private float maxHand = 10f;

    public IEnumerator DrawCard(GameObject card)
    {
        card.GetComponent<SpriteRenderer>().enabled = true;
        card.transform.SetParent(splineContainer.transform, true);
        yield return UpdateCardPosition();
    }

    private IEnumerator UpdateCardPosition()
    {
        if (Cards.Count == 0) yield break;
        float cardSpacing = 1f / maxHand;
        float firstCardPosition = 0.5f - (Cards.Count - 1) * cardSpacing / 2f;
        Spline spline = splineContainer.Spline;
        for (int i = 0; i < Cards.Count; i++)
        {
            float pos = firstCardPosition + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(pos);
            Vector3 forward = spline.EvaluateTangent(pos);
            Vector3 up = spline.EvaluateUpVector(pos);
        }
    }
    private void Start()
    {
        StartCoroutine(DrawCard(Cards[0]));
    }
    private void Update()
    {
        
        
    }
}
