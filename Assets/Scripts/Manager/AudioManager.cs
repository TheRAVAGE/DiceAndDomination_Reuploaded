using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Sounds")]
    [Header("Music")]
    public AudioClip lobbyMusic;
    public AudioClip gameMusic;
    [Header("Buttons")]
    public AudioClip buttonClickSound;
    public AudioClip buttonHoverSound;
    [Header("Game")]
    public AudioClip moveSound;
    public AudioClip tilePurchaseSound;
    public AudioClip shootSound;
    public AudioClip cashSound;
    public AudioClip startBattleSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        if(scene.name == "Lobby" && musicSource.clip != lobbyMusic)
        {
            musicSource.clip = lobbyMusic;
            musicSource.Play();
        }

        if (scene.name == "Game" && musicSource.clip != gameMusic)
        {
            musicSource.clip = gameMusic;
            musicSource.Play();
        }
    }

    public void PlayButtonClickSound()
    {
        sfxSource.PlayOneShot(buttonClickSound);
    }

    public void PlayButtonHoverSound()
    {
        sfxSource.PlayOneShot(buttonHoverSound);
    }

    public void PlayMoveSound()
    {
        sfxSource.PlayOneShot(moveSound);
    }

    public void PlayTilePurchaseSound()
    {
        sfxSource.PlayOneShot(tilePurchaseSound);
    }

    public void PlayShootSound()
    {
        sfxSource.PlayOneShot(shootSound);
    }

    public void PlayCashSound()
    {
        sfxSource.PlayOneShot(cashSound);
    }
    public void PlayStartBattleSound()
    {
        sfxSource.PlayOneShot(startBattleSound);
    }

}
