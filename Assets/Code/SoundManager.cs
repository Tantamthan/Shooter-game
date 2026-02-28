using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;   
    [SerializeField] private AudioSource musicSource; 

    [Header("Background Music")]
    public AudioClip backgroundMusic; // Kéo bài nhạc vào đây

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {

        PlayMusic(backgroundMusic);
    }


    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;

        musicSource.clip = clip;
        musicSource.loop = true; 
        musicSource.volume = 0.5f; 
        musicSource.Play();
    }


    public void PlayRandomPitch(AudioClip clip, float volume = 1f, float pitchVar = 0.1f)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.pitch = Random.Range(1f - pitchVar, 1f + pitchVar);
        sfxSource.PlayOneShot(clip, volume);
        sfxSource.pitch = 1f;
    }
}