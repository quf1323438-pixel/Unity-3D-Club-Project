using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : Singleton<PlayerManager>
{
    [SerializeField] private GameObject playerPrefab;
    public Player player;
    [SerializeField] private Type characterClass = Type.None;
    [SerializeField] private List<Card> handCards;
    [SerializeField] private List<Card> deckCards;
    [SerializeField] private List<Card> disCards;
    [SerializeField] private List<Card> drawCards;

    public void CardUse(int idx, Monster monster)
    {
        handCards[idx].Use(monster);
    }

    public void ShuffleDeck()
    {
        drawCards.AddRange(disCards);
        disCards.Clear();

        for (int i = drawCards.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            (drawCards[i], drawCards[randomIndex]) = (drawCards[randomIndex], drawCards[i]);
        }
    }

    public void DrawDeck()
    {
    }

    public void GameStart()
    {
        player = Instantiate(playerPrefab).GetComponent<Player>();
    }
}
