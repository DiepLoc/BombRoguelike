using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private bool isUseSfxPool;


    [SerializeField] private AudioData[] sfxData;
    [SerializeField] private AudioData menuMusic;
    [SerializeField] private AudioData gameplayMusic;
    [SerializeField] private AudioData gameOverMusic;

    private Dictionary<AudioTypes, AudioData> sfxMapping;

    private Action attackHandler;
    private Action<Movement> dashHandler;
    private Action<Health> hurtHandler;
    private Action<Bomb> explodeHandler;
    private Action<Player, PowerUp> powerUpHandler;
    private Action gameOverHandler;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);


        LoadMapping();
        InitEventHandlers();
    }

    private void LoadMapping()
    {
        sfxMapping = new();
        foreach (var audio in sfxData)
        {
            sfxMapping.Add(audio.type, audio);
        }
    }

    private void InitEventHandlers()
    {
        attackHandler = () => PlaySFXByType(AudioTypes.Attack);
        dashHandler = _ => PlaySFXByType(AudioTypes.Dash);
        hurtHandler = _ => PlaySFXByType(AudioTypes.Hurt);
        explodeHandler = _ => PlaySFXByType(AudioTypes.Explosion);
        powerUpHandler = (_, _) => PlaySFXByType(AudioTypes.PowerUp);
        gameOverHandler = () => PlayMusic(gameOverMusic);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;

        EventManager.OnPlayerAttack += attackHandler;
        EventManager.OnDash += dashHandler;
        EventManager.OnCharTakeDmg += hurtHandler;
        EventManager.OnBombExploded += explodeHandler;
        EventManager.OnPickPowerUp += powerUpHandler;

        EventManager.OnLastPlayerDying += gameOverHandler;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        EventManager.OnPlayerAttack -= attackHandler;
        EventManager.OnDash -= dashHandler;
        EventManager.OnCharTakeDmg -= hurtHandler;
        EventManager.OnBombExploded -= explodeHandler;
        EventManager.OnPickPowerUp -= powerUpHandler;

        EventManager.OnLastPlayerDying -= gameOverHandler;
    }


    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu")
        {
            PlayMusic(menuMusic);
        }
        if (scene.name == "Gameplay")
        {
            PlayMusic(gameplayMusic);
        }
    }


    public void PlaySFX(AudioData audio)
    {
        if (audio == null || audio.clips.Length == 0)
            return;

        var clip = Utils.GetRandomOfList(audio.clips);
        var volume = UnityEngine.Random.Range(audio.volume.min, audio.volume.max);
        var pitch = UnityEngine.Random.Range(audio.pitch.min, audio.pitch.max);

        if (isUseSfxPool)
        {
            var sourceObj = PoolManager.Instance.Get(PoolManager.PoolTypes.AudioSource, transform.position);
            var source = sourceObj.GetComponent<AudioSource>();
            source.Stop();
            source.clip = clip;
            source.loop = audio.isLoop;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();

            StartCoroutine(WaitForAudioFinished(source));

            return;
        }

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(
            clip,
            volume
        );
    }

    private IEnumerator WaitForAudioFinished(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);

        PoolManager.Instance.Release(PoolManager.PoolTypes.AudioSource, source.gameObject);
    }

    public void PlaySFXByType(AudioTypes type)
    {
        if (!sfxMapping.ContainsKey(type))
        {
            Debug.LogError($"{type} not found");
            return;
        }

        PlaySFX(sfxMapping[type]);
    }

    public void PlayMusic(AudioData audio)
    {
        if (audio == null || audio.clips.Length == 0)
            return;

        if (musicSource.isPlaying
            && audio.clips.Contains(musicSource.clip))
            return;

        var clip = Utils.GetRandomOfList(audio.clips);
        var volume = UnityEngine.Random.Range(audio.volume.min, audio.volume.max);
        var pitch = UnityEngine.Random.Range(audio.pitch.min, audio.pitch.max);

        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.pitch = pitch;
        musicSource.loop = audio.isLoop;

        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}

public enum AudioTypes
{
    Explosion,
    Attack,
    Dash,
    PowerUp,
    Hurt,
    Music,
}
