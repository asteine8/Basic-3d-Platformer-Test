using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BlockAction : CharacterAction
{

    public int blockAmount;

    public override void invoke(List<Character> targets)
    {
        Debug.Log($"Blocking for {blockAmount}");
    }
}
