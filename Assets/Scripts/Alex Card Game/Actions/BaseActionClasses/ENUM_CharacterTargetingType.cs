using UnityEngine;

public enum CharacterTargetingType
{
    SELF,

    SINGLE_ENEMY,
    ALL_ENEMY,
    RANDOM_ENEMY,

    SINGLE_FRIENDLY,
    ALL_FRIENDLY_EXCEPT_SELF,
    ALL_FRIENDLY,
    RANDOM_FRIENDLY,

    EVERYONE,
    RANDOM,
};
