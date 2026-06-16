using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public CardsManager cardsManager;

    [SerializeField] private TextMeshProUGUI matchedText;
    [SerializeField] private TextMeshProUGUI turnText;

    [Header("Input Fields")]
    [SerializeField] private TMP_InputField inputField1;
    [SerializeField] private TMP_InputField inputField2;

    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameMenu;
    [SerializeField] private GameObject gameOverMenu;

    private void OnEnable()
    {
        cardsManager.OnCardsMatched += OnCardMatched;
        cardsManager.OnCardsClicked += OnCardSelected;

        cardsManager.OnGameOver += GameOver;
    }

    private void OnDisable()
    {
        cardsManager.OnCardsMatched -= OnCardMatched;
        cardsManager.OnCardsClicked -= OnCardSelected;

        cardsManager.OnGameOver -= GameOver;
    }

    public void OnCardMatched()
    {
        matchedText.text = "Matched: " + cardsManager.MatchedCardsCount.ToString();
    }

    public void OnCardSelected()
    {
        turnText.text = "Turn: " + cardsManager.TurnsCount.ToString();
    }

    public void OnSubmitButtonClicked()
    {
        cardsManager.SpawnCards(int.Parse(inputField1.text), int.Parse(inputField2.text));

        mainMenu.SetActive(false);
        gameMenu.SetActive(true);

    }

    public void OnNextButtonClick()
    {
        mainMenu.SetActive(true);
        gameMenu.SetActive(false);
        gameOverMenu.SetActive(false);
    }

    public void GameOver()
    {
        gameMenu.SetActive(false);
        gameOverMenu.SetActive(true);
    }
}
