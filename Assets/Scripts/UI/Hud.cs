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
    [SerializeField] private Slider Healthbar;
    [SerializeField] private DamageComponent playerDamageComp;

    private float bestHeight;

    /// <summary>
    /// Initializes best height and sets up hud components on startup
    /// </summary>
    void Start()
    {
        bestHeight = PlayerPrefs.GetFloat("BestHeight", 0);
        BestText.text = "Best: " + bestHeight + "m";
        PopupText.text = "";
    }

    /// <summary>
    /// updates the score elements and healthbar
    /// </summary>
    /// <param name="height">the current height of the player</param>
    public void UpdateHud(float height)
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

        updateHealthbar();
    }

    /// <summary>
    /// shows the middle screen popup and starts a timer to hide it
    /// </summary>
    /// <param name="text">the text for the popup</param>
    public void ShowPopup(string text)
    {
        PopupText.text = text;
        StopAllCoroutines();
        StartCoroutine(HidePopup());
    }

    /// <summary>
    /// hides the popup after 1 second
    /// </summary>
    private IEnumerator HidePopup()
    {
        yield return new WaitForSeconds(1.0f);
        PopupText.text = "";
    }

    /// <summary>
    /// sets the healthbar fill to the players health percent
    /// </summary>
    private void updateHealthbar()
    {
        Healthbar.value = playerDamageComp.getHealthAsPercent();
    }
}
