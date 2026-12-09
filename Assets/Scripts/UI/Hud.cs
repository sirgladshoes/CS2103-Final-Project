using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI HeightText;
    [SerializeField] private TextMeshProUGUI BestText;
    [SerializeField] private TextMeshProUGUI PopupText;

    private float bestHeight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bestHeight = PlayerPrefs.GetFloat("BestHeight", 0);
        BestText.text = "Best: " + bestHeight + "m";
        PopupText.text = "";
    }

    public void UpdateScore(float height)
    {
        float roundedHeight = Mathf.Max(0f, (float) Math.Round(height, 1));
        HeightText.text = "Height: " + roundedHeight + "m"; 
        if (roundedHeight > bestHeight)
        {
            bestHeight = roundedHeight;
            PlayerPrefs.SetFloat("BestHeight", bestHeight);
            PlayerPrefs.Save();
            BestText.text = "Best: " + bestHeight + "m";
        }
    }

    public void ShowPopup(string text)
    {
        PopupText.text = text;
        StopAllCoroutines();
        StartCoroutine(HidePopup());
    }

    private IEnumerator HidePopup()
    {
        yield return new WaitForSeconds(1.0f);
        PopupText.text = "";
    }
}
