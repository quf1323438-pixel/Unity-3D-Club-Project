using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Unit : MonoBehaviour
{    
    [Header("Stats")]    
    public string unit_name;
    public int maxHp;
    public int hp;
    public int defense;
    public bool isDie;

    void Start()
    {
        Init();
    }

    public virtual void Init() {}

    public virtual void TurnStart()
    {
        defense = 0;
    }

    public virtual void TurnEnd()
    {
    }

    public void AddDefense(int amount)
    {
        if (amount > 0)
            defense += amount;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || hp <= 0)
            return;

        hp = Mathf.Max(0, hp - Mathf.Max(0, damage - defense));
        if(hp == 0) 
        {
            isDie = true;
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || hp <= 0)
            return;

        hp = Mathf.Min(maxHp, hp + amount);
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
