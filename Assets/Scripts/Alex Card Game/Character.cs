using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "Card Game Objects/Character")]
public class Character : ScriptableObject
{
    public int HP;
    public int MaxHP;
    public int Barrier;
    public List<Status> statuses;

    //int modifyDamageSent(int dam);
    //int modifyDamageRecieved(int dam);
    //int modifyBarrierGained(int bar);

    //void GetStatus(Status status);


    public void Heal(int h)
    {

    }

    public void TakeDamage(int damage, bool bypassBarrier)
    {


    }
}

public class Status
{
    string statusName;
}