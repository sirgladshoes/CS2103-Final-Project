using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.InputSystem.InputAction;

[RequireComponent(typeof(PanelRenderer))]
public class MainMenuUI : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    [SerializeField] private GameObject settingsPanel;

    private Button playButton;
    private InputAction primaryButtonAction;

    private void OnEnable()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReloaded);
        PlayerController.EnableInput++;

        if(playButton != null)
        {
            playButton.Focus();
        }

        primaryButtonAction = InputSystem.actions.FindAction("PrimaryButton");

        primaryButtonAction.performed += PerformPrimaryAction;
    }

    private void OnDisable()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReloaded);
        PlayerController.EnableInput--;
        primaryButtonAction.performed -= PerformPrimaryAction;
    }

    private void PerformPrimaryAction(CallbackContext ctx)
    {
        GlobalAudio.State = GlobalAudio.AudioState.Game;
        this.gameObject.SetActive(false);
    }

    private void OnUIReloaded(
        PanelRenderer renderer,
        VisualElement root,
        int version)
    {
        playButton = root.Q<Button>("playBtn");

        if (playButton != null)
        {
            playButton.clicked += () =>
            {
                GlobalAudio.State = GlobalAudio.AudioState.Game;
                this.gameObject.SetActive(false);
            };
        }

        Button settingsButton = root.Q<Button>("settingsBtn");

        if (settingsButton != null)
        {
            settingsButton.clicked += () => settingsPanel.SetActive(true);
        }

        playButton.Focus();
    }
}