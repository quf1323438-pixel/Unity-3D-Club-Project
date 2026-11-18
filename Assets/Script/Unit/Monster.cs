using UnityEngine;
using UnityEngine.UI;

public class Monster : Unit
{
    [SerializeField] private Text actionStateText;
    [SerializeField] private Vector2 actionStateTextOffset = new Vector2(16f, 0f);

    private bool isPointerOver;

    public MonsterActionState actionState;
    public int maxActionStateCount;



    public override void Init()
    {
        MonsterManager.Instance.monsters.Add(this);
        actionState = MonsterActionState.Action1;
        hp = maxHp;
        defense = 0;
        base.Init();
    }

    public void ActionStart()
    {
        switch (actionState)
        {
            case MonsterActionState.Action1:
                StartAction1();
                break;
            case MonsterActionState.Action2:
                StartAction2();
                break;
            case MonsterActionState.Action3:
                StartAction3();
                break;
            case MonsterActionState.Action4:
                StartAction4();
                break;
            case MonsterActionState.Action5:
                StartAction5();
                break;
        }
    }

    private void OnMouseEnter()
    {
        isPointerOver = true;
        UpdateActionStateText();
    }

    private void OnMouseExit()
    {
        isPointerOver = false;
        if (actionStateText != null)
            actionStateText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isPointerOver)
            UpdateActionStateText();
    }

    protected virtual void UpdateActionStateText()
    {
        if (actionStateText == null)
            return;

        actionStateText.text = actionState switch
        {
            MonsterActionState.Action1 => "행동 1",
            MonsterActionState.Action2 => "행동 2",
            MonsterActionState.Action3 => "행동 3",
            MonsterActionState.Action4 => "행동 4",
            MonsterActionState.Action5 => "행동 5",
            _ => string.Empty
        };
        actionStateText.rectTransform.position = (Vector2)Input.mousePosition + actionStateTextOffset;
        actionStateText.gameObject.SetActive(true);
    }

    protected virtual void StartAction1() { }
    protected virtual void StartAction2() { }
    protected virtual void StartAction3() { }
    protected virtual void StartAction4() { }
    protected virtual void StartAction5() { }

    public override void TurnStart()
    {
        base.TurnStart();
        ActionStart();
    }

    public override void TurnEnd()
    {
        base.TurnEnd();
        actionState = (MonsterActionState)(((int)actionState + 1) % maxActionStateCount);
    }

    protected override void Die()
    {
        MonsterManager.Instance.monsters.Remove(this);
        base.Die();
    }
}
