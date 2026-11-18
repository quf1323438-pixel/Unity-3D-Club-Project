using UnityEngine;
using UnityEngine.SceneManagement;

public class JobManager : Singleton<JobManager>
{
    [SerializeField] Type playerJob = Type.Warrior;
    public void Warrior_Choice()
    {
        playerJob = Type.Warrior;
    }

    public void Mage_Choice()
    {
        playerJob = Type.Mage;
    }

    public void Archer_Choice()
    {
        playerJob = Type.Archer;
    }
}
