
# Interfaces Multimodales: cámara y micrófono en Unity

Práctica de Interfaces Inteligentes sobre el uso de componentes de entrada en Unity: el **micrófono** (`Microphone`) y la **cámara** (`WebCamTexture`), además de la reproducción de sonido con `AudioSource`.

- **Vídeo:**



https://github.com/user-attachments/assets/a672dc0b-5ed4-4573-87ab-1e921036a4b9



## Escenas

| Escena | Puntos del enunciado |
|---|---|
| `Guerreros` | 1. Sonido al alcanzar un objetivo |
| `Pantalla` | 2. Micrófono por altavoces · 3. Webcam en pantalla · 4. Nombre de la cámara · 5. Captura de fotogramas |

---

## 1. Sonido al alcanzar un objetivo (escena `Guerreros`)

Varios guerreros recorren una lista de objetivos repartidos por el suelo. Cada vez que uno alcanza un objetivo, suena un clip de audio y pasa al siguiente.

**Script:** [`Warrior.cs`](Scripts/Warrior.cs)

- El guerrero avanza hacia el objetivo actual con `Vector3.MoveTowards` y se orienta hacia él.
- Cuando la distancia al objetivo es menor que `reachDistance`, reproduce un sonido con su `AudioSource` y pasa al siguiente objetivo. Al terminar la lista vuelve a empezar (`loop`).
- Se usa `PlayOneShot` en lugar de `Play`: así varios sonidos pueden solaparse sin cortarse, por ejemplo cuando dos guerreros llegan a la vez.
- Cada guerrero tiene su propio clip, para distinguir por el sonido cuál ha llegado.

| Componente | Función |
|---|---|
| `AudioSource` | Reproduce el `AudioClip`. *Play On Awake* desactivado |
| `Warrior` | Movimiento entre objetivos y disparo del sonido |

---

## 2–5. Pantalla y altavoces (escena `Pantalla`)

Espacio abierto (un plano grande) con una **pantalla central** (Quad 16:9 con material *URP Unlit*) y **dos altavoces** a los lados.

### Controles

| Tecla | Acción |
|---|---|
| **R** | Reproducir por los altavoces el sonido del micrófono |
| **T** | Detener el micrófono |
| **S** | Iniciar la cámara en la pantalla |
| **Espacio** | Pausar la cámara |
| **P** | Detener la cámara |
| **X** | Guardar el fotograma actual como PNG |

Se usa `Input.GetKeyDown` en lugar del `Input.GetKey` de la plantilla. `GetKey` devuelve *true* en cada frame mientras la tecla está pulsada: con **X** se guardarían decenas de imágenes de una sola pulsación. `GetKeyDown` solo es *true* en el frame en que se pulsa.

### Punto 2: micrófono por los altavoces

**Script:** [`Recorder.cs`](Scripts/Recorder.cs), en uno de los altavoces.

- **Selección del dispositivo.** Al empezar se recorre `Microphone.devices`:
  - si no hay ningún micrófono, se avisa en la consola y el script se desactiva;
  - si hay varios, se puede elegir uno escribiendo parte de su nombre en `preferredDevice`.
- **Captura.** `Microphone.Start(device, true, 10, 44100)` graba en un `AudioClip` de 10 s **en bucle**: al llegar al final vuelve al principio, como un búfer circular. Ese clip se asigna al `AudioSource` de los altavoces.
- **Reproducción (R).** Si se reprodujera desde el principio del clip, se oiría audio grabado hace varios segundos. Por eso la reproducción empieza justo detrás de la posición por la que va grabando el micrófono (`Microphone.GetPosition`), con unos 0,1 s de margen, y el sonido se oye prácticamente en directo.
- **Parada (T).** `Microphone.End(device)` termina la captación y se detienen los altavoces.
- **Varios altavoces.** El segundo altavoz se indica en `otherSpeakers` y reproduce el mismo clip a la vez.
- Los `AudioSource` usan **audio 3D** (*Spatial Blend* = 1): el sonido sale de la posición de cada altavoz y se atenúa con la distancia.

### Puntos 3, 4 y 5: cámara en la pantalla

**Script:** [`TV.cs`](Scripts/TV.cs), en la pantalla.

- **Selección del dispositivo (punto 4).** Al empezar se recorre `WebCamTexture.devices` y se muestran en la consola el nombre de cada cámara y la que se va a usar. Si no hay ninguna, se avisa y el script se desactiva, en vez de producir errores.
- **Reproducción (punto 3):**
  - **S**: se asigna la `WebCamTexture` a `material.mainTexture` del `Renderer` de la pantalla y se llama a `Play()`;
  - **Espacio** llama a `Pause()` y **P** a `Stop()`.
  - La pantalla usa un material **Unlit**, para que la imagen de la cámara no se vea afectada por la iluminación de la escena.
- **Captura de fotogramas (punto 5).** Con **X**:
  1. se crea una `Texture2D` del tamaño de la imagen;
  2. se copian los píxeles con `SetPixels(webcamTexture.GetPixels())` y se aplica con `Apply()`;
  3. se guarda con `File.WriteAllBytes(..., EncodeToPNG())` como `captura_N.png`;
  4. se libera la textura con `Destroy`, porque la imagen ya está en disco.

  En el editor, las capturas se guardan en la carpeta `Capturas/` junto al proyecto; en un build, en `Application.persistentDataPath`. La ruta exacta se muestra en la consola.

> **Nota:** el equipo en el que se desarrolló la práctica no tiene webcam, así que en el vídeo se ve cómo el script detecta que no hay ninguna cámara y lo indica en la consola. Con una webcam conectada, o con una cámara virtual como OBS Virtual Camera o DroidCam, el mismo código muestra la imagen en la pantalla y guarda las capturas.

---

## Configuración

- **Active Input Handling** = *Both*: las plantillas del enunciado usan la clase `Input` clásica.
- **Para probar el micrófono hay que usar cascos.** Con los altavoces del ordenador, el micrófono capta su propio sonido y se acopla.
