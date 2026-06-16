
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardsManager : MonoBehaviour
{

    public static CardsManager instance;

    private CardItem firstCard;
    private CardItem secondCard;

    private bool canClick = true;

    public CardItem cardprefab;
    public Transform cardsParent;
    public GridLayoutGroup GridLayout;

    public Action OnCardsMatched;
    public Action OnCardsClicked;
    public Action OnGameOver;


    public int MatchedCardsCount;
    public int TurnsCount;
    public int totalPairs;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }


    private void Start()
    {
        OnCardsClicked?.Invoke();
        OnCardsMatched?.Invoke();
    }


    private List<int> cardIds = new List<int>();

    private List<CardItem> cards = new List<CardItem>();
    public void SpawnCards(int x, int y)
    {
        cardIds.Clear();

        foreach (CardItem card in cards)
        {
            Destroy(card.gameObject);
        }
        cards.Clear();

        if (GridLayout)
        {
            GridLayout.enabled = true;
            GridLayout.constraintCount = x;
        }
        totalPairs = (x * y)/ 2;
        for (int i = 0; i < (x * y) / 2; i++)
        {
            cardIds.Add(i);
            cardIds.Add(i);
        }

        if ((x * y) % 2 != 0)
        {
            cardIds.Add(-1);
        }

        Shuffle(cardIds);

        for (int i = 0; i < x * y; i++)
        {
            CardItem card = Instantiate(cardprefab, cardsParent);
            card.Setup(cardIds[i]);

            cards.Add(card);
        }


        Invoke("HideAllCards", 1f);
    }

    public void HideAllCards()
    {
        if (GridLayout) GridLayout.enabled = false;

        foreach (CardItem card in cards)
        {
            card.Hide();
        }
    }

    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, list.Count);

            int temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
    public void OnCardSelected(CardItem selectedCard)
    {
        if (!canClick)
            return;

        if (selectedCard.isRevealed || selectedCard.isMatched)
            return;

        selectedCard.Reveal();

        if (firstCard == null)
        {
            firstCard = selectedCard;
        }
        else if (secondCard == null)
        {
            secondCard = selectedCard;
            StartCoroutine(CheckCards());

            TurnsCount++;
            OnCardsClicked?.Invoke();
        }
    }

    IEnumerator CheckCards()
    {
        canClick = false;

        yield return new WaitForSeconds(1.5f);

        if (firstCard.id == secondCard.id)
        {
            firstCard.isMatched = true;
            secondCard.isMatched = true;

            firstCard.gameObject.SetActive(false);
            secondCard.gameObject.SetActive(false);

            MatchedCardsCount++;
            OnCardsMatched?.Invoke();

            CheckGameOver();
        }
        else
        {
            firstCard.Hide();
            secondCard.Hide();
        }

        firstCard = null;
        secondCard = null;

        canClick = true;
    }

    private void CheckGameOver()
    {
        if (MatchedCardsCount >= totalPairs)
        {
            MatchedCardsCount = 0;
            TurnsCount = 0;

            OnGameOver?.Invoke();
        }
    }
}
