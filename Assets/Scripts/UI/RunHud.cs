using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RunHud : MonoBehaviour
{
    private Text scoreText;
    private Text heightText;
    private Text popupText;
    private RectTransform scoreTransform;
    private Coroutine popupAnimation;
    private int score;
    private int bestScore;
    private bool showedRecord;

    public void Initialize()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);

        GameObject canvasObject = new GameObject("Run HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panelObject = new GameObject("Score Panel");
        panelObject.transform.SetParent(canvasObject.transform, false);
        RectTransform panelTransform = panelObject.AddComponent<RectTransform>();
        panelTransform.anchorMin = new Vector2(0.5f, 1f);
        panelTransform.anchorMax = new Vector2(0.5f, 1f);
        panelTransform.pivot = new Vector2(0.5f, 1f);
        panelTransform.anchoredPosition = new Vector2(0f, -24f);
        panelTransform.sizeDelta = new Vector2(360f, 112f);
        Image panel = panelObject.AddComponent<Image>();
        panel.color = new Color(0.035f, 0.055f, 0.13f, 0.88f);

        scoreText = CreateText(panelObject.transform, "Score", 34, new Vector2(0f, -18f), new Vector2(340f, 48f));
        scoreText.color = new Color(0.35f, 1f, 0.9f);
        scoreTransform = scoreText.rectTransform;
        heightText = CreateText(panelObject.transform, "Best 0   |   Height 0m", 19, new Vector2(0f, -67f), new Vector2(340f, 32f));
        heightText.color = new Color(0.9f, 0.94f, 1f);

        popupText = CreateText(canvasObject.transform, string.Empty, 42, Vector2.zero, new Vector2(900f, 140f));
        popupText.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        popupText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        popupText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        popupText.color = new Color(1f, 0.88f, 0.25f);
        popupText.gameObject.SetActive(false);
    }

    public void UpdateScore(float height)
    {
        int nextScore = Mathf.Max(0, Mathf.FloorToInt(Mathf.Max(0f, height) * 100f));
        if (nextScore > score)
        {
            score = nextScore;
            scoreTransform.localScale = Vector3.one * 1.25f;
        }

        scoreText.text = $"SCORE  {score:N0}";
        heightText.text = $"BEST  {Mathf.Max(bestScore, score):N0}   |   HEIGHT  {Mathf.Max(0f, height):0.0}m";

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            if (!showedRecord)
            {
                showedRecord = true;
                ShowPopup("NEW HIGH SCORE!");
            }
        }
    }

    public void ShowPopup(string message)
    {
        if (popupAnimation != null)
            StopCoroutine(popupAnimation);

        popupText.text = message;
        popupText.color = new Color(1f, 0.88f, 0.25f);
        popupText.rectTransform.localScale = Vector3.one * 0.65f;
        popupText.gameObject.SetActive(true);
        popupAnimation = StartCoroutine(AnimatePopup());
    }

    private Text CreateText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
    {
        GameObject textObject = new GameObject(value);
        textObject.transform.SetParent(parent, false);
        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.text = value;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform rectTransform = text.rectTransform;
        rectTransform.anchorMin = new Vector2(0.5f, 1f);
        rectTransform.anchorMax = new Vector2(0.5f, 1f);
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = dimensions;
        textObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.75f);
        return text;
    }

    private IEnumerator AnimatePopup()
    {
        float duration = 1.8f;
        float elapsed = 0f;
        RectTransform rectTransform = popupText.rectTransform;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float entrance = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, progress * 5f));
            rectTransform.localScale = Vector3.one * Mathf.Lerp(0.65f, 1f, entrance);
            Color color = popupText.color;
            color.a = progress > 0.72f ? Mathf.Lerp(1f, 0f, (progress - 0.72f) / 0.28f) : 1f;
            popupText.color = color;
            yield return null;
        }

        popupText.gameObject.SetActive(false);
        popupText.color = new Color(1f, 0.88f, 0.25f);
        popupAnimation = null;
    }

    private void Update()
    {
        scoreTransform.localScale = Vector3.Lerp(scoreTransform.localScale, Vector3.one, Time.deltaTime * 8f);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
