using UnityEngine;

public class Test : Monster
{
    [SerializeField] private GameManager gameManager;

    void Start()
    {
        Debug.Log("sda");
    }

    protected override void StartAction1()
    {
        // if (gameManager != null && gameManager.Player != null)
        //     gameManager.Player.TakeDamage(10);
    }

    protected override void StartAction2()
    {
        AddDefense(10);
    }
}
