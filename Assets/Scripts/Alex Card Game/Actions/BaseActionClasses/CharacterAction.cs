using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public abstract class CharacterAction
{
    public CharacterTargetingType targetingType;

    public virtual void invoke(List<Character> targets)
    {
        throw new System.NotImplementedException("Action behavior not implemented");
    }
}
