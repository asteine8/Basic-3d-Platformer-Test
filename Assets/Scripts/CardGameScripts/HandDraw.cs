using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using static UnityEditor.PlayerSettings;
using System.Runtime.CompilerServices;
//using UnityEngine.U2D;
using DG.Tweening;


public class HandDraw : MonoBehaviour
{
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private GameObject Hand;
    //[SerializeField] private GameObject spline;
    [SerializeField] private List<GameObject> Cards = new();
    [SerializeField] private float cardsToDraw = 5;
    private float maxHand = 10f;
    private float slideDuration = 0.25f;
    private float cardsInHand = 1;

    public IEnumerator DrawCard(GameObject card)
    {
        card.GetComponent<SpriteRenderer>().enabled = true;
        card.transform.SetParent(splineContainer.transform, true);
        yield return UpdateCardPosition();
    }

    private IEnumerator UpdateCardPosition()
    {
        if (Cards.Count == 0) yield break;
        float cardDivider = maxHand / cardsInHand;
        float cardSpacing = cardDivider / maxHand;
        float firstCardPosition = 0.5f - (Cards.Count - 1) * cardSpacing / 2f;
        Spline spline = splineContainer.Spline;
        for (int i = 0; i < Cards.Count; i++)
        {
            cardsInHand = 1 + i;
            float pos = firstCardPosition + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(pos);
            Vector3 forward = spline.EvaluateTangent(pos);
            Vector3 up = spline.EvaluateUpVector(pos);
            Quaternion rotation = Quaternion.LookRotation(-up, Vector3.Cross(-up, forward).normalized);
            Cards[i].transform.DOMove(splinePosition + Hand.transform.position + 0.01f * i * Vector3.back, slideDuration);
            //Cards[i].transform.DORotate(rotation.eulerAngles, slideDuration);
        }
        yield return new WaitForSeconds(slideDuration);
    }
    private void Start()
    {
        for (int i = 0; i < cardsToDraw; i++)
        {
            StartCoroutine(DrawCard(Cards[i]));
        }
    }
    private void Update()
    {
        
        
    }
}
