using UnityEngine;

public class MatchHand : MonoBehaviour
{
    Monster_MismatchedHand MH1;
    Monster_MismatchedHand MH2;
    public bool IsUse;

    public void Init(Monster_MismatchedHand mh1,Monster_MismatchedHand mh2)
    {
        MH1 = mh1;
        MH2 = mh2;
        MH1.matchHand = this;
        MH2.matchHand = this;
        IsUse = true;
    }
}
