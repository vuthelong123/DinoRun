using UnityEngine;

/// <summary>
/// Quản lý nhạc nền (BGM) và hiệu ứng âm thanh (SFX) cho DinoRun:
/// mới vào game, nhảy, va vào chướng ngại vật / Game Over và bấm nút.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip startGameClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip hurtGameOverClip;
    [SerializeField] private AudioClip uiTapClip;

    [Header("Âm lượng")]
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float startVolume = 0.85f;
    [SerializeField, Range(0f, 1f)] private float jumpVolume = 0.80f;
    [SerializeField, Range(0f, 1f)] private float hurtVolume = 0.90f;
    [SerializeField, Range(0f, 1f)] private float tapVolume = 0.70f;

    public bool IsMusicPlaying => musicSource != null && musicSource.isPlaying;
    public AudioSource MusicSource => musicSource;
    public AudioSource SfxSource => sfxSource;

    private void Awake()
    {
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
            musicSource.volume = musicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    public void PlayStartGame()
    {
        PlaySfx(startGameClip, startVolume);
        PlayMusic(restartFromBeginning: true);
    }

    public void PlayMusic(bool restartFromBeginning = true)
    {
        if (musicSource == null || backgroundMusic == null)
        {
            return;
        }

        musicSource.volume = musicVolume;
        if (musicSource.clip != backgroundMusic)
        {
            musicSource.clip = backgroundMusic;
        }

        if (restartFromBeginning)
        {
            musicSource.Stop();
            musicSource.Play();
        }
        else if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlayJump()
    {
        PlaySfx(jumpClip, jumpVolume);
    }

    public void PlayHurtGameOver()
    {
        StopMusic();
        PlaySfx(hurtGameOverClip, hurtVolume);
    }

    public void PlayTap()
    {
        PlaySfx(uiTapClip, tapVolume);
    }

    private void PlaySfx(AudioClip clip, float volume)
    {
        if (sfxSource == null || clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, volume);
    }
}
