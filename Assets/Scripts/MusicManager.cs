using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Música de fondo")]
    public AudioSource musicSource;
    public AudioClip musicaFondo;

    [Header("Sonidos de UI")]
    public AudioSource sfxSource;
    public AudioClip sonidoBoton;

    [Range(0f, 1f)] public float volumenMusica = 0.5f;
    [Range(0f, 1f)] public float volumenSFX = 0.8f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // opcional, por si cambias de escena después
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (musicSource != null)
        {
            musicSource.volume = volumenMusica;
            musicSource.loop = true;
        }

        if (sfxSource != null)
            sfxSource.volume = volumenSFX;
    }

    void Start()
    {
        if (musicaFondo != null && musicSource != null)
        {
            musicSource.clip = musicaFondo;
            musicSource.Play();
        }
    }

    public void PlayBoton()
    {
        if (sonidoBoton != null && sfxSource != null)
            sfxSource.PlayOneShot(sonidoBoton);
    }


    public void SetVolumenMusica(float volumen)
    {
        volumenMusica = volumen;
        if (musicSource != null)
            musicSource.volume = volumenMusica;
    }

    public void SetVolumenSFX(float volumen)
    {
        volumenSFX = volumen;
        if (sfxSource != null)
            sfxSource.volume = volumenSFX;
    }
}