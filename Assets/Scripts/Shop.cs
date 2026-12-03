using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Shop : MonoBehaviour
{
    int Gold;
    int selected = -1;

    public ShopCards[] cards;
    bool[] num = {true, true, true, true};

    int[] Restock = new int[4];

    public GameObject ShopPanel; 

    public TextMeshProUGUI GoldText;
    public TextMeshProUGUI[] PriceText;
    public TextMeshProUGUI[] NameText;

    public GameObject SellPanel;
    public TextMeshProUGUI SellGoldText;
    public TextMeshProUGUI[] SellPriceText;
    public TextMeshProUGUI[] SellNameText;
    public GameObject[] SellCardObject;
    public float sellRate = 0.5f;

    List<int> owned = new List<int>();      
    int sellSelected = -1;                       

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Gold = 50;

        for (int i = 0; i < 2 && i < cards.Length; i++)
        {
            owned.Add(i);
        }

        GUpdate();
        PUpdate();
        SUpdate();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Onclick()
    {
        bool isOpen = ShopPanel.activeSelf || (SellPanel != null && SellPanel.activeSelf);

        if (isOpen)
        {
            ShopPanel.SetActive(false);
            if (SellPanel != null) SellPanel.SetActive(false);
            Debug.Log("상점 닫힘");
        }

        else
        {
            ShopPanel.SetActive(true);
            Debug.Log("상점 열림");
        }
    }
    public void ShowBuy()
    {
        ShopPanel.SetActive(true);
        if (SellPanel != null) SellPanel.SetActive(false);
        selected = -1;
    }
    public void ShowSell()
    {
        if (SellPanel == null)
        {
            Debug.Log("Sell Panel이 연결되지 않았어요");
            return;
        }

        SellPanel.SetActive(true);
        ShopPanel.SetActive(false);
        sellSelected = -1;
        SUpdate();
    }

    public void GUpdate()
    {
        GoldText.text = $"{Gold}";
        if (SellGoldText != null) SellGoldText.text = $"{Gold}";
    }

    public void PUpdate()
    {
        List<int> Cards = new List<int>();

        for (int j=0;j<cards.Length;j++)
        {
            Cards.Add(j);
        }
        for (int i = 0; i < Restock.Length; i++)
        {
            int r = Random.Range(0, Cards.Count);
            Restock[i] = Cards[r];
            Cards.RemoveAt(r);
            num[i] = true;
            PriceText[i].text = $"{cards[Restock[i]].price}";
            if (NameText != null && i < NameText.Length && NameText[i] != null)
            {
                NameText[i].text = cards[Restock[i]].cardname;
            }
        }
    }
    public void Select(int index)
    {
        selected = index;
        Debug.Log($"{selected}번 카드");
    }
    public void AddGold()
    {
        Gold += 60;
        GUpdate();
    }

   public void Purchase()
    {
        if (selected == -1)
        {
            Debug.Log("카드 안골라짐");
            return;
        }
        if (!num[selected])
        {
            Debug.Log("재고 부족");
            return;
        }
        else if (Gold < cards[Restock[selected]].price)
        {
            Debug.Log("골드 부족");
            return;
        }
        Gold -= cards[Restock[selected]].price;
        num[selected] = false;
        owned.Add(Restock[selected]); 
        GUpdate();
        SUpdate();                 
        Debug.Log($"{selected}카드 구매 성공");
    }

    int SellPrice(int cardNum)
    {
        return Mathf.RoundToInt(cards[cardNum].price * sellRate);
    }

    public void SUpdate()
    {
        if (SellCardObject == null) return;

        for (int i = 0; i < SellCardObject.Length; i++)
        {
            bool hasCard = i < owned.Count;

            if (SellCardObject[i] != null) SellCardObject[i].SetActive(hasCard);
            if (SellPriceText != null && i < SellPriceText.Length && SellPriceText[i] != null)
                SellPriceText[i].transform.parent.gameObject.SetActive(hasCard); 
            if (!hasCard) continue;

            int cardNum = owned[i];

            if (SellNameText != null && i < SellNameText.Length && SellNameText[i] != null)
                SellNameText[i].text = cards[cardNum].cardname;

            if (SellPriceText != null && i < SellPriceText.Length && SellPriceText[i] != null)
                SellPriceText[i].text = $"{SellPrice(cardNum)}";
        }
    }

    public void SelectSell(int index)
    {
        sellSelected = index;
        Debug.Log($"판매: {sellSelected}번 칸 선택");
    }

    public void Sell()
    {
        if (sellSelected == -1)
        {
            Debug.Log("팔 카드 안골라짐");
            return;
        }
        if (sellSelected >= owned.Count)
        {
            Debug.Log("이 칸에는 카드 없음");
            return;
        }

        int cardNum = owned[sellSelected];
        int price = SellPrice(cardNum);

        Gold += price;
        owned.RemoveAt(sellSelected);
        sellSelected = -1;

        GUpdate();
        SUpdate();
        Debug.Log($"{cards[cardNum].cardname} 판매 성공 (+{price})");
    }
}
