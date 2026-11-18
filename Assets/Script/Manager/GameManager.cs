using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public void GameStart()
    {
        PlayerManager.Instance.GameStart();
    }

    public void DieMonster()
    {
        var m = MonsterManager.Instance.monsters;
        if(m.Count != 0)
            m[m.Count-1].TakeDamage(9999);        
    }
}
