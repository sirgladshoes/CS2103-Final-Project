using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;
using static UnityEngine.InputSystem.InputAction;

[RequireComponent(typeof(PanelRenderer))]
public class DeathScreenUI : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    [SerializeField] private GameObject mainMenuPanel;

    private InputAction primaryButtonAction;
    private InputAction secondaryButtonAction;

    private Button playButton;


    /// <summary>
    /// pauses the game and sets up the panelrenderer
    /// </summary>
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
        secondaryButtonAction = InputSystem.actions.FindAction("SecondaryButton");

        primaryButtonAction.performed += PerformPrimaryAction;
        secondaryButtonAction.performed += PerformSecondaryAction;
    }

    private void PerformPrimaryAction(CallbackContext ctx)
    {
        GlobalAudio.State = GlobalAudio.AudioState.Game;
        this.gameObject.SetActive(false);
    }

    private void PerformSecondaryAction(CallbackContext ctx)
    {
        mainMenuPanel.SetActive(true);
        StartCoroutine(InvokeNextFrame(() => this.gameObject.SetActive(false)));
        GlobalAudio.State = GlobalAudio.AudioState.MainMenu;
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnDisable()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReloaded);
        PlayerController.EnableInput--;
        primaryButtonAction.performed -= PerformPrimaryAction;
        secondaryButtonAction.performed -= PerformSecondaryAction;
    }

    IEnumerator InvokeNextFrame(System.Action callback)
    {
        yield return null;
        callback();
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

        Button mainMenuButton = root.Q<Button>("mainMenuBtn");

        if (mainMenuButton != null)
        {
            mainMenuButton.clicked += () =>
            {
                mainMenuPanel.SetActive(true);
                StartCoroutine(InvokeNextFrame(() => this.gameObject.SetActive(false)));
                GlobalAudio.State = GlobalAudio.AudioState.MainMenu;
            };
        }

        playButton.Focus();
    }
}
