using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AttackAction : CharacterAction
{

    public int damageAmount;

    public override void invoke(List<Character> targets)
    {
        Debug.Log($"Attacking for {damageAmount}");
    }
}
