using UnityEngine;
using System.Collections.Generic;
using NaughtyAttributes;
using System;

[CreateAssetMenu(fileName = "Card", menuName = "Card Game Objects/Card")]
public class Card : ScriptableObject
{

    public string cardName;

    public CardType type;
    public CardRarity rarity;

    public List<CharacterAction> characterActions;


    private void Awake()
    {
        characterActions = new List<CharacterAction>();

        // Create dummy actions
        BlockAction testBlockAction = new BlockAction();
        testBlockAction.blockAmount = 17;
        AttackAction testAttackAction = new AttackAction();
        testAttackAction.damageAmount = 17;


        characterActions.Add(testBlockAction);
        characterActions.Add(testAttackAction);
    }

    [Button("Play Card")]
    public void Play()
    {
        foreach (CharacterAction c_action in characterActions)
        {
            c_action.invoke(new List<Character>());
        }
    }
}
