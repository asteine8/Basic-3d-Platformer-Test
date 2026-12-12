using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;


public class HandAnimationManager : MonoBehaviour
{
    public Spline CardTravelSpline;
    public Spline CardOrientationSpline;

    public List<GameObject> Cards;
    private List<float> CardIdealPositions; // Where the cards need to go on the spline
    private List<float> CardCurrentPositions; // Where the cards are on the spline rn



    public void AddCard(GameObject card)
    {
        Cards.Add(card);

        CardIdealPositions.Add(0f);
        CardCurrentPositions.Add(0f);

        UpdateIdealCardPositions();
    }

    private void Start()
    {
        Cards = new List<GameObject>();
        CardIdealPositions = new List<float>();
        CardCurrentPositions = new List<float>();
    }

    private void OnDestroy()
    {
        Cards.Clear();
        CardIdealPositions.Clear();
        CardCurrentPositions.Clear();
    }

    private void Update()
    {
        if (Cards.Count > 0)
        {
            UpdateCardPositions();
        }
        
    }

    public void UpdateIdealCardPositions()
    {
        float ratioSpacing = 1 / (Cards.Count + 1); // What percentage of the spline is between each card

        for (int i = 1; i <= Cards.Count; i++)
        {
            CardIdealPositions[i-1] = ratioSpacing * (float)i;

            // TODO:
            // Add logic for card width / height here shifting over all other cards
        }
    }

    private void UpdateCardPositions()
    {
        for (int i = 0; i <= Cards.Count; i++)
        {
            float deltaPosition = CardIdealPositions[i] - CardCurrentPositions[i];
            deltaPosition /= 2; // Basic smoothing TODO: Use an actual smoothing math thing


            CardCurrentPositions[i] += deltaPosition; // Update current position

            Quaternion rotation = Quaternion.LookRotation(GetForward(CardCurrentPositions[i]),
                                                GetUp(CardCurrentPositions[i]));

            Cards[i].transform.position = GetPosition(CardCurrentPositions[i]); // Update the worldspace position
            Cards[i].transform.rotation = rotation;                             // Update the worldspace rotation
        }
    }

    private Vector3 GetForward(float x)
    {
        Vector3 tangentVector = CardOrientationSpline.EvaluateTangent(x);
        Vector3 upVector = CardOrientationSpline.EvaluateUpVector(x);
        Vector3 forwardVector = Vector3.Cross(tangentVector, upVector);
        forwardVector.Normalize();
        return forwardVector;
    }

    private Vector3 GetUp(float x)
    {
        return CardOrientationSpline.EvaluateUpVector(x);
    }

    private Vector3 GetPosition(float x)
    {
        return CardTravelSpline.EvaluatePosition(x);
    }
}
