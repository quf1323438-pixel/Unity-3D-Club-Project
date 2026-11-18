using Unity.VisualScripting;
using UnityEngine;

public class Monster_SignHolder : Monster
{
    public override void Init()
    {
        unit_name = "팻말잡이";
        maxHp = 18;
        maxActionStateCount = 3;
        base.Init();
    }

    protected override void StartAction1()
    {
        Debug.Log("모서리 밀치기 사용!!");
        PlayerManager.Instance.player.TakeDamage(4);
    }
    protected override void StartAction2()
    {
        Debug.Log("팻말 뒤에 쏙 사용!!");
        AddDefense(4);
    }
    protected override void StartAction3()
    {
        Debug.Log("박수 주세요 사용!!");
        bool check = true;
        foreach(var monster in MonsterManager.Instance.monsters)
            if(monster.unit_name == "짝손이")
            {
                PlayerManager.Instance.player.TakeDamage(8);
                check = false;
                break;
            }
        if(check)
        {
            MonsterManager.Instance.Test1();
        }
        
    }
}
