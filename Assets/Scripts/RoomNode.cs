using UnityEngine;
using UnityEngine.EventSystems;

public class RoomNode : MonoBehaviour, IPointerClickHandler
{
    public RoomType type;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (type == RoomType.Battle)
        {
            Debug.Log("전투 시작");
        }
        else if (type == RoomType.Shop)
        {
            Shop shop = FindAnyObjectByType<Shop>();

            if (shop == null)
            {
                Debug.Log("Shop 스크립트 없음");
                return;
            }

            shop.Onclick(); //상점 열기
        }
        else if (type == RoomType.Encounter)
        {
            Debug.Log("미지와의 조우");
        }
    }
}
