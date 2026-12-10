using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class GlobalAudio : MonoBehaviour
{
    [SerializeField] private AudioSource gameAudioSource;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [SerializeField] private AudioClip deathSoundClip;
    [SerializeField] private AudioClip upgradeSoundClip;
    [SerializeField] private AudioClip damageSoundClip;

    public enum AudioState
    {
        MainMenu,
        Game,
        DeathScreen
    }

    private AudioState currentState = AudioState.MainMenu;

    public static AudioState State { get; set; } = AudioState.MainMenu;

    private static GlobalAudio instance;

    private AudioSource deathSoundSource = null;

    private void Start()
    {
        instance = this;

        State = AudioState.MainMenu;
        audioMixer.SetFloat("MainMenuVolume", 0f);
        audioMixer.SetFloat("GameVolume", -80f);

        SettingsProvider settingsProvider = new PlayerPrefsSettingsProvider();
        settingsProvider.Load();
        AudioListener.volume = settingsProvider.Get("Volume", AudioListener.volume);
    }

    private void Update()
    {
        if (State != currentState)
        {
            currentState = State;
            UpdateAudioState();
        }
    }

    private void UpdateAudioState()
    {
        StopAllCoroutines();

        switch (currentState)
        {
            case AudioState.MainMenu:
                if(deathSoundSource != null && deathSoundSource.isPlaying)
                {
                    deathSoundSource.Stop();
                    deathSoundSource = null;
                }
                else
                {
                    deathSoundSource = null;
                }

                StartCoroutine(TransitionAudio(0.6f, 0f, -80f));
                gameAudioSource.Stop();
                break;

            case AudioState.Game:
                gameAudioSource.time = 0f;
                gameAudioSource.Play();

                if (deathSoundSource != null && deathSoundSource.isPlaying)
                {
                    deathSoundSource.Stop();
                    deathSoundSource = null;
                }
                else
                {
                    deathSoundSource = null;
                }

                StartCoroutine(TransitionAudio(0.6f, -80f, 0f));
                break;
            case AudioState.DeathScreen:
                if (deathSoundSource != null && deathSoundSource.isPlaying)
                {
                    deathSoundSource.Stop();
                    deathSoundSource = null;
                }
                else
                {
                    deathSoundSource = null;
                }

                StartCoroutine(TransitionAudio(0.3f, -80f, -80f));
                deathSoundSource = PlaySFX(deathSoundClip, 0.4f, false);
                break;
        }
    }

    private IEnumerator TransitionAudio(float duration, float mainMenuVolume, float gameAudioVolume)
    {
        audioMixer.GetFloat("MainMenuVolume", out float startMainMenuVolume);
        audioMixer.GetFloat("GameVolume", out float startGameAudioVolume);

        float startMainLinear = DbToLinear(startMainMenuVolume);
        float startGameLinear = DbToLinear(startGameAudioVolume);

        float targetMainLinear = DbToLinear(mainMenuVolume);
        float targetGameLinear = DbToLinear(gameAudioVolume);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / duration);

            float mainLinear = Mathf.Lerp(startMainLinear, targetMainLinear, t);
            float gameLinear = Mathf.Lerp(startGameLinear, targetGameLinear, t);

            audioMixer.SetFloat("MainMenuVolume", LinearToDb(mainLinear));
            audioMixer.SetFloat("GameVolume", LinearToDb(gameLinear));

            yield return null;
        }

        audioMixer.SetFloat("MainMenuVolume", mainMenuVolume);
        audioMixer.SetFloat("GameVolume", gameAudioVolume);
    }

    private float DbToLinear(float db)
    {
        return Mathf.Pow(10f, db / 20f);
    }

    private float LinearToDb(float linear)
    {
        return linear > 0.0001f
            ? 20f * Mathf.Log10(linear)
            : -80f;
    }

    public AudioSource PlaySFX(AudioClip clip, float volume = 1f, bool spatial = true)
    {
        if (clip != null)
        {
            return PlaySFXAtPoint(clip, Camera.main.transform.position, volume, spatial);
        }

        return null;
    }

    public AudioSource PlaySFXAtPoint(AudioClip clip, Vector3 position, float volume = 1f, bool spatial = true)
    {
        return PlaySFXAtPointRaw(clip, position, clip.length, volume, spatial);
    }

    public AudioSource PlaySFXAtPointRaw(AudioResource resource, Vector3 position, float length, float volume, bool spatial)
    {
        GameObject obj = new GameObject("SFX " + resource.name);
        obj.transform.position = position;
        AudioSource obj2 = (AudioSource)obj.AddComponent(typeof(AudioSource));
        obj2.resource = resource;
        obj2.spatialBlend = spatial ? 1f : 0f;
        obj2.outputAudioMixerGroup = sfxMixerGroup;
        obj2.volume = volume;
        obj2.Play();
        Object.Destroy(obj, length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));
        return obj2;
    }

    public static void PlayUpgradeSFX()
    {
        if (instance != null)
        {
            instance.PlayUpgradeSFX_member();
        }
    }

    public void PlayUpgradeSFX_member()
    {
        PlaySFX(upgradeSoundClip);
    }

    public static void PlayDamageSFX()
    {
        if (instance != null)
        {
            instance.PlayDamageSFX_member();
        }
    }

    public void PlayDamageSFX_member()
    {
        PlaySFX(damageSoundClip);
    }

    public static void PlaySFX(AudioResource audio)
    {
        if (instance != null)
        {
            instance.PlaySFX_member(audio);
        }
    }

    public void PlaySFX_member(AudioResource audio)
    {
        PlaySFXAtPointRaw(audio, Camera.main.transform.position, 1.0f, 1.0f, true);
    }
}
