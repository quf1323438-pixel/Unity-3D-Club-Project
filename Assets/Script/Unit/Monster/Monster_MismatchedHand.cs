using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

public class Monster_MismatchedHand : Monster
{
    public MatchHand matchHand;
    public override void Init()
    {
        base.Init();
        unit_name = "짝손이";
        maxHp = 12;
        hp = maxHp;
        defense = 0;
        maxActionStateCount = 3;
    }

    protected override void StartAction1()
    {
        Debug.Log("손끝 톡톡 사용!!");
        PlayerManager.Instance.player.TakeDamage(1);
        PlayerManager.Instance.player.TakeDamage(1);
    }

    protected override void StartAction2()
    {
        if(matchHand) return;

        Debug.Log("짝맞추기 사용!!");
        foreach(var monster in MonsterManager.Instance.monsters)
        {
            if(monster.unit_name == "짝손이" && monster != this && monster.actionState == MonsterActionState.Action2)
            {
                Debug.Log("매치됌!!");
                MonsterManager.Instance.matchHand(this,(Monster_MismatchedHand)monster);
                break;
            }
        }
    }

    protected override void StartAction3()
    {
        if(matchHand)
        {
            if(matchHand.IsUse)
            {
                Debug.Log("짝 사용!!");
                PlayerManager.Instance.player.TakeDamage(11);
                matchHand.IsUse = false;
            }
            else
                Destroy(matchHand.gameObject);
            
        }
        else
        {
            Debug.Log("짝(허공) 사용!!");
            PlayerManager.Instance.player.TakeDamage(3);
        }
    }

    protected override void Die()
    {
        if(matchHand)
        {
            if(matchHand.IsUse)
                matchHand.IsUse = false;
            else
                Destroy(matchHand.gameObject);
            
        }
        base.Die();
    }
}
