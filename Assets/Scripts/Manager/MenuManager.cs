using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [SerializeField] private GameObject menu;

    [SerializeField] private GameObject setting;


    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SFXVolume";

    private void Awake()
    {
        menu.SetActive(true);
        setting.SetActive(false);
    }

    private void Start()
    {
        LoadSavedVolume(MasterVolumeKey, masterSlider);
        LoadSavedVolume(MusicVolumeKey, musicSlider);
        LoadSavedVolume(SfxVolumeKey, sfxSlider);
    }

    private void LoadSavedVolume(string key, Slider slider)
    {
        float savedVolume = PlayerPrefs.GetFloat(key, 1f);
        slider.value = savedVolume;
        SetVolume(savedVolume, key);
    }

    public void OnPlay()
    {
        TransitionManager.Instance.LoadSceneWithTransition("Gameplay");
    }

    public void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }

    private void SetVolume(float volume, string key)
    {
        float volumeDB = volume > 0.0001f
            ? Mathf.Log10(volume * 2) * 20f
            : -80f;

        audioMixer.SetFloat(key, volumeDB);
        PlayerPrefs.SetFloat(key, volume);
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume(volume, MasterVolumeKey);
    }
    public void SetSfxVolume(float volume)
    {
        SetVolume(volume, SfxVolumeKey);
    }
    public void SetMusicVolume(float volume)
    {
        SetVolume(volume, MusicVolumeKey);
    }
}
