using UnityEngine;

public class AudioSettingsManager : MonoBehaviour
{
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Default Volume")]
    [SerializeField, Range(0f, 1f)]
    private float defaultMusicVolume = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float defaultSfxVolume = 1f;

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    public void Initialize()
    {
        MusicVolume = PlayerPrefs.GetFloat(
            MusicVolumeKey,
            defaultMusicVolume
        );

        SfxVolume = PlayerPrefs.GetFloat(
            SfxVolumeKey,
            defaultSfxVolume
        );

        ApplyVolume();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
        {
            musicSource.volume = MusicVolume;
        }

        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);

        if (sfxSource != null)
        {
            sfxSource.volume = SfxVolume;
        }

        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
        PlayerPrefs.Save();
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource == null || clip == null)
        {
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = MusicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PlaySfx(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    private void ApplyVolume()
    {
        if (musicSource != null)
        {
            musicSource.volume = MusicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = SfxVolume;
        }
    }
}