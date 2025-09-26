using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SoundMixerManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;   // Drag only BACKGROUND music AudioSource here
    public AudioClip clickSound;

    [SerializeField] private AudioMixer audioMixer;

    // Singleton
    private static SoundMixerManager instance;

    [Header("Mute Scenes")]
    [Tooltip("Jin scenes me music band karna ho unke naam yahan add karo")]
    public List<string> muteScenes = new List<string>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // survive across scenes
        }
        else
        {
            Destroy(gameObject); // kill duplicate
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (audioSource == null) return; // prevent MissingReferenceException

        // 🎵 Agar current scene muteScenes list me hai → music pause
        if (muteScenes.Contains(scene.name))
        {
            if (audioSource.isPlaying) audioSource.Pause();
        }
        else
        {
            audioSource.UnPause(); // resume from same position
        }

        // 🔊 Button sounds har scene me register karo
        RegisterButtonSounds();
    }

    private void RegisterButtonSounds()
    {
        Button[] allButtons = FindObjectsOfType<Button>(true);

        foreach (Button btn in allButtons)
        {
            btn.onClick.RemoveListener(PlayClickSound);
            btn.onClick.AddListener(PlayClickSound);
        }
    }

    public void SetMasterVolume(float level)
    {
        audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20f);
    }

    public void SetSFXVolume(float level)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(level) * 20f);
    }

    public void SetMusicVolume(float level)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(level) * 20f);
    }

    void Start()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.loop = true;
            audioSource.Play();
        }

        RegisterButtonSounds();
    }

    void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
