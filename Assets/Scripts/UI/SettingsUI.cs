using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class SettingsUI : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    private SettingsProvider settingsProvider;

    private Button backButton;

    private void OnEnable()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReloaded);

        settingsProvider = new PlayerPrefsSettingsProvider();
        settingsProvider.Load();
        PlayerController.EnableInput++;

        if(backButton != null)
        {
            backButton.Focus();
        }
    }

    private void OnDisable()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReloaded);
        settingsProvider.Save();
        PlayerController.EnableInput--;
    }

    private void OnUIReloaded(
        PanelRenderer renderer,
        VisualElement root,
        int version)
    {
        backButton = root.Q<Button>("backBtn");

        if (backButton != null)
        {
            backButton.clicked += () =>
            {
                this.gameObject.SetActive(false);
                settingsProvider.Save();
            };
        }

        Slider volumeSlider = root.Q<Slider>("volumeSlider");

        if (volumeSlider != null)
        {
            volumeSlider.value = settingsProvider.Get("Volume", AudioListener.volume);

            volumeSlider.RegisterValueChangedCallback(evt =>
            {
                float newVolume = evt.newValue;
                AudioListener.volume = newVolume;
                settingsProvider.Set("Volume", newVolume);
            });
        }

        backButton.Focus();
    }
}
