using UnityEngine;

public class Monster_ClownEatingApplause : Monster
{
    public override void Init()
    {
        unit_name = "박수 먹는 광대";
        maxHp = 36;
        maxActionStateCount = 3;
        base.Init();
    }

    protected override void StartAction1()
    {
        Debug.Log("첫 박 사용");
        PlayerManager.Instance.player.TakeDamage(5);
    }

    protected override void StartAction2()
    {
        Debug.Log("둘째 박 사용");
        AddDefense(7);
    }
    protected override void StartAction3()
    {
        Debug.Log("셋째 박, 갈채! 사용");
        PlayerManager.Instance.player.TakeDamage(15);
    }
}
