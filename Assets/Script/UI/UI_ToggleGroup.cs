using UnityEngine;
using UnityEngine.UI;

public class UI_ToggleGroup : MonoBehaviour
{
    public Toggle Archer;
    public Toggle Mage;
    public Toggle Warrior;

    void Start()
    {
        Archer.onValueChanged.AddListener(_ => JobManager.Instance.Archer_Choice());
        Mage.onValueChanged.AddListener(_ => JobManager.Instance.Mage_Choice());
        Warrior.onValueChanged.AddListener(_ => JobManager.Instance.Warrior_Choice());
    }
}
