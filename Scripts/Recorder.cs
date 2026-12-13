using UnityEngine;

/// <summary>
/// Va en un altavoz (con AudioSource). Capta el micrófono con Microphone.Start
/// y, al pulsar R, lo reproduce por los altavoces casi en directo.
/// T detiene el micrófono.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Recorder : MonoBehaviour
{
    [SerializeField] private KeyCode playKey = KeyCode.R;
    [SerializeField] private KeyCode stopKey = KeyCode.T;

    [Header("Micrófono")]
    [SerializeField, Tooltip("Parte del nombre del micrófono a usar (p. ej. el de los cascos). Vacío = el primero")]
    private string preferredDevice = "";
    [SerializeField, Tooltip("Duración (s) del AudioClip circular donde se graba")]
    private int clipSeconds = 10;
    [SerializeField] private int frequency = 44100;
    [SerializeField, Tooltip("Retraso (s) entre lo que se graba y lo que se reproduce")]
    private float latency = 0.1f;

    [Header("Altavoces")]
    [SerializeField, Tooltip("Otros altavoces que reproducen el mismo sonido")]
    private AudioSource[] otherSpeakers;

    private AudioSource audioSource;
    private string device;

    private void Start()
    {
        // Recuperar el AudioSource del altavoz
        audioSource = GetComponent<AudioSource>();

        // Buena práctica: comprobar qué micrófonos hay antes de usar uno
        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("No se ha encontrado ningún micrófono.");
            enabled = false;
            return;
        }
        foreach (string d in Microphone.devices) Debug.Log($"Micrófono disponible: {d}");
        device = ChooseDevice();
        Debug.Log($"Micrófono usado: {device}");

        // Iniciar la recogida de audio por el micrófono
        StartMicrophone();
    }

    private void Update()
    {
        // R: reproducir por los altavoces lo que capta el micrófono
        if (Input.GetKeyDown(playKey))
        {
            if (!Microphone.IsRecording(device)) StartMicrophone();
            PlayLive();
        }

        // T: finalizar la captación de audio
        if (Input.GetKeyDown(stopKey))
        {
            Microphone.End(device);
            ForEachSpeaker(s => s.Stop());
            Debug.Log("Micrófono detenido.");
        }
    }

    /// <summary>
    /// Devuelve el primer micrófono cuyo nombre contenga preferredDevice
    /// (sin distinguir mayúsculas). Si no hay coincidencia, el primero de la lista.
    /// </summary>
    private string ChooseDevice()
    {
        if (!string.IsNullOrWhiteSpace(preferredDevice))
        {
            foreach (string d in Microphone.devices)
                if (d.IndexOf(preferredDevice, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return d;
            Debug.LogWarning($"No hay ningún micrófono que contenga \"{preferredDevice}\"; se usa el primero.");
        }
        return Microphone.devices[0];
    }

    private void StartMicrophone()
    {
        // bucle = true: al llegar al final del clip vuelve al principio (búfer circular)
        AudioClip clip = Microphone.Start(device, true, clipSeconds, frequency);
        ForEachSpeaker(s => { s.clip = clip; s.loop = true; });
    }

    /// <summary>
    /// El micrófono escribe en un búfer circular. Si reprodujéramos desde el principio
    /// del clip oiríamos audio de hace varios segundos; por eso la reproducción empieza
    /// justo detrás de la posición por la que va grabando el micrófono.
    /// </summary>
    private void PlayLive()
    {
        AudioClip clip = audioSource.clip;
        int delay = Mathf.RoundToInt(latency * frequency);
        int start = (Microphone.GetPosition(device) - delay + clip.samples) % clip.samples;

        ForEachSpeaker(s =>
        {
            s.timeSamples = start;
            s.Play();
        });
    }

    private void ForEachSpeaker(System.Action<AudioSource> action)
    {
        action(audioSource);
        if (otherSpeakers == null) return;
        foreach (AudioSource s in otherSpeakers)
            if (s != null) action(s);
    }
}