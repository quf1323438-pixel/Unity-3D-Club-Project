using UnityEngine;
using System.Collections;

public class TurnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    bool isMonsterTurn;
    public void StartTurn()
    {        
        //카드 id 받아와서 공격
        //PlayerTurnEnd(); //턴 종료
    }

    public void PlayerTurnEnd()
    {
        if (isMonsterTurn) return;
        StartCoroutine(MonsterTurn());
    }
   IEnumerator MonsterTurn()
    {
        isMonsterTurn = true;
        Debug.Log("공격");
        yield return new WaitForSeconds(1);
        Debug.Log("끝");
        isMonsterTurn = false;
        StartTurn();
    }
}
