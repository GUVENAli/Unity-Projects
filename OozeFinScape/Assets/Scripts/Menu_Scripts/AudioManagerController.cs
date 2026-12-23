using System;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManagerController : MonoBehaviour
{
    public static AudioManagerController Instance { get; private set; }
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private const string MUSIC_KEY = "MusicVol";
    private const string SFX_KEY = "SFXVol";

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(Instance);
            return;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat(MUSIC_KEY, 0.75f);
        float savedSFX = PlayerPrefs.GetFloat(SFX_KEY, 0.75f);

        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
    }

    public void SetMusicVolume(float sliderValue)
    {
        //float dB = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
        //mainMixer.SetFloat(MUSIC_KEY, dB);
        musicSource.volume = sliderValue;
        PlayerPrefs.SetFloat(MUSIC_KEY, sliderValue);
    }

    public void SetSFXVolume(float sliderValue)
    {
        //float dB = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
        //mainMixer.SetFloat(SFX_KEY, dB);
        sfxSource.volume = sliderValue;
        PlayerPrefs.SetFloat(SFX_KEY, sliderValue);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
