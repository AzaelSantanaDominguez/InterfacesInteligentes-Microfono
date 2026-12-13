using System.IO;
using UnityEngine;

/// <summary>
/// Va en la pantalla. Muestra la imagen de la cámara con WebCamTexture.
///   S: empezar   ·   Espacio: pausar   ·   P: parar   ·   X: guardar fotograma en PNG
/// </summary>
public class TV : MonoBehaviour
{
    [SerializeField] private KeyCode startKey = KeyCode.S;
    [SerializeField] private KeyCode pauseKey = KeyCode.Space;
    [SerializeField] private KeyCode stopKey = KeyCode.P;
    [SerializeField] private KeyCode snapshotKey = KeyCode.X;
    [SerializeField, Tooltip("Carpeta donde se guardan las capturas")]
    private string folderName = "Capturas";

    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath;
    private int captureCounter = 1;

    private void Start()
    {
        // Material de la pantalla: aquí se pintará cada fotograma de la cámara
        tvMaterial = GetComponent<Renderer>().material;

        // Buena práctica: comprobar qué cámaras hay antes de usar una
        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length == 0)
        {
            Debug.LogWarning("No se ha encontrado ninguna cámara.");
            enabled = false;
            return;
        }

        // Punto 4: nombre de la cámara en la consola
        foreach (WebCamDevice d in devices)
            Debug.Log($"Cámara disponible: {d.name} (frontal: {d.isFrontFacing})");
        Debug.Log($"Cámara usada: {devices[0].name}");

        webcamTexture = new WebCamTexture(devices[0].name);

        // En el editor, las capturas se guardan junto al proyecto para encontrarlas fácil;
        // en un build, en la carpeta de datos de la aplicación.
        string root = Application.isEditor
            ? Path.GetFullPath(Path.Combine(Application.dataPath, ".."))
            : Application.persistentDataPath;
        savePath = Path.Combine(root, folderName);
        Directory.CreateDirectory(savePath);
    }

    private void Update()
    {
        if (Input.GetKeyDown(startKey))
        {
            // Asignar a la textura principal del material lo que capta la cámara
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
        }

        if (Input.GetKeyDown(pauseKey) && webcamTexture.isPlaying)
            webcamTexture.Pause();

        if (Input.GetKeyDown(stopKey))
            webcamTexture.Stop();

        // GetKeyDown y no GetKey: con GetKey se guardaría una imagen en cada frame
        // mientras la tecla siga pulsada.
        if (Input.GetKeyDown(snapshotKey))
            TakeSnapshot();
    }

    /// <summary>Punto 5: copia el fotograma actual a una Texture2D y la guarda como PNG.</summary>
    private void TakeSnapshot()
    {
        if (!webcamTexture.isPlaying)
        {
            Debug.LogWarning("La cámara no está activa: pulsa S antes de capturar.");
            return;
        }

        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        string file = Path.Combine(savePath, $"captura_{captureCounter}.png");
        File.WriteAllBytes(file, snapshot.EncodeToPNG());
        Destroy(snapshot); // la imagen ya está en disco; liberar la memoria de la textura

        Debug.Log($"Fotograma guardado en {file}");
        captureCounter++;
    }

    private void OnDestroy()
    {
        if (webcamTexture != null) webcamTexture.Stop();
    }
}