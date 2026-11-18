using UnityEngine;

public class Player : Unit
{
    public override void Init()
    {
        base.Init();
        maxHp = 100;
        hp = maxHp;
    }
}
