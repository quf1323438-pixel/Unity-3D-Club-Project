using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MonsterManager : Singleton<MonsterManager>
{
    public List<Monster> monsters;

    [SerializeField] private GameObject mismatchedHandPrefab;
    [SerializeField] private GameObject matchHandPrefab;
    [SerializeField] private GameObject clownEatingApplausePrefab;
    [SerializeField] private GameObject SignHolderPrefab;



    public void Test1()
    {
        Instantiate(mismatchedHandPrefab);
    }

    public void Test2()
    {
        Instantiate(clownEatingApplausePrefab);
    }

    public void Test3()
    {
        Instantiate(SignHolderPrefab);
    }

    public void TurnStart()
    {
        foreach(var monster in monsters)
        {
            monster.TurnStart();
        }
        Debug.Log("플레이어 HP : " + PlayerManager.Instance.player.hp);
        foreach(var monster in monsters)
        {
            monster.TurnEnd();
        }
    }

    public void matchHand(Monster_MismatchedHand MH1, Monster_MismatchedHand MH2)
    {
        Instantiate(matchHandPrefab).GetComponent<MatchHand>().Init(MH1,MH2);
    }
}
