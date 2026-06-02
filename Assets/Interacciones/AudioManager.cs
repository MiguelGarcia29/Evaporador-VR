using UnityEngine;
using UnityEngine.Audio; // Necesario para controlar el Mixer desde el código si lo deseas en el futuro

public class AudioManager : MonoBehaviour
{
    // Esto hace que el AudioManager sea accesible desde cualquier otro script
    public static AudioManager instancia;

    [Header("Reproductores (Altavoces)")]
    public AudioSource sfxSource;
    public AudioSource musicaSource;

    void Awake()
    {
        // Configuramos el Singleton para que no se destruya al cambiar de escena
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Esta es la función que llamarás desde otros scripts para reproducir un efecto
    // EN TU SCRIPT AUDIOMANAGER:
    public void ReproducirSonido(AudioClip clipDeSonido, float volumenPersonalizado = 1f)
    {
    if (clipDeSonido != null)
        // PlayOneShot acepta un segundo parámetro para el volumen (de 0 a 1)
        sfxSource.PlayOneShot(clipDeSonido, volumenPersonalizado);
    
    }

    // Esta función es para la música de fondo
    public void ReproducirMusica(AudioClip clipDeMusica)
    {
        if (clipDeMusica != null)
        {
            musicaSource.clip = clipDeMusica;
            musicaSource.Play();
        }
    }
}