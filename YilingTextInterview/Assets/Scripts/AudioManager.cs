using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM Clips")]
    public AudioClip introBGM;
    public AudioClip endGameBGM;
    public AudioClip inGameBGM;

    [Header("SFX Clips")]
    public AudioClip clickSFX;
    public AudioClip dashSFX;
    public AudioClip collectSFX;
    public AudioClip runSFX;
    public AudioClip shootSFX;
    public AudioClip damageSFX;
    public AudioClip poisonSFX;
    public AudioClip healSFX;

    [Range(0f, 1f)] public float bgmVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    public enum BGM
    {
        Intro,
        EndGame,
        InGame
    }

    public enum SFX
    {
        Click,
        Dash,
        Collect,
        Run,
        Shoot,
        Damage,
        Poison,
        Heal,
    }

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

    public void PlayBGM(BGM type, bool loop = true)
    {
        AudioClip clip = GetBGMClip(type);

        if (clip == null)
        {
            Debug.LogWarning($"BGM [{type}] not assigned!");
            return;
        }

        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlaySFX(SFX type)
    {
        AudioClip clip = GetSFXClip(type);

        if (clip == null)
        {
            Debug.LogWarning($"SFX [{type}] not assigned!");
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        bgmSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
    }

    private AudioClip GetBGMClip(BGM type)
    {
        switch (type)
        {
            case BGM.Intro: return introBGM;
            case BGM.EndGame: return endGameBGM;
            case BGM.InGame: return inGameBGM;
            default: return null;
        }
    }

    private AudioClip GetSFXClip(SFX type)
    {
        switch (type)
        {
            case SFX.Click: return clickSFX;
            case SFX.Dash: return dashSFX;
            case SFX.Collect: return collectSFX;
            case SFX.Run: return runSFX;
            case SFX.Shoot: return shootSFX;
            case SFX.Damage: return damageSFX;
            case SFX.Poison: return poisonSFX;
            case SFX.Heal: return healSFX;
            default: return null;
        }
    }
}