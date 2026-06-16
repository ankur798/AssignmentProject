using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardItem : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI text;
    [SerializeField] private Image cardImage;

    public int id = 0;

    public bool isRevealed = false;
    public bool isMatched = false;
    public void Setup(int text)
    {
        this.id = text;
        this.text.text = text.ToString();

        isRevealed = true;
    }

    public void Hide()
    {
        if (id == -1)
        {
            gameObject.SetActive(false);
            return;
        }
        StartCoroutine(FlipAnimation());
    }

    public void Reveal()
    {
        StartCoroutine(FlipNormalAnimation());
    }

    IEnumerator FlipAnimation()
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(-1f, 1f, 1f);

        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }
        text.gameObject.SetActive(false);
        cardImage.color = Color.black;

        transform.localScale = targetScale;
        canClick = true;
        isRevealed = false;
    }

    IEnumerator FlipNormalAnimation()
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(1f, 1f, 1f);
        isRevealed = true;

        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }
        text.gameObject.SetActive(true);
        cardImage.color = Color.white;

        transform.localScale = targetScale;

    }

    bool canClick = true;
    public void OnClickCard()
    {
        if (CardsManager.instance != null && canClick)
        {
            canClick = false;
            CardsManager.instance.OnCardSelected(this);

        }
    }
}
