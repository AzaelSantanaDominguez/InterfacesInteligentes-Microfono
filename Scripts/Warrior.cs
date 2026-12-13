using UnityEngine;

/// <summary>
/// Guerrero que recorre una lista de objetivos. Al alcanzar cada objetivo
/// reproduce un sonido con su AudioSource y pasa al siguiente.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Warrior : MonoBehaviour
{
    [SerializeField] private Transform[] targets;
    [SerializeField] private float speed = 2f;
    [SerializeField, Tooltip("Distancia (m) a la que se considera alcanzado el objetivo")]
    private float reachDistance = 0.5f;
    [SerializeField, Tooltip("Si está activo, al terminar la lista vuelve al primer objetivo")]
    private bool loop = true;

    [Header("Sonido")]
    [SerializeField, Tooltip("Clips posibles; al llegar se elige uno al azar")]
    private AudioClip[] reachSounds;

    private AudioSource audioSource;
    private int current;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (targets == null || current >= targets.Length) return;

        Transform target = targets[current];

        // Moverse hacia el objetivo por el plano (sin cambiar de altura)
        Vector3 goal = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);

        Vector3 dir = goal - transform.position;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);

        if (Vector3.Distance(transform.position, goal) <= reachDistance)
            ReachTarget(target);
    }

    private void ReachTarget(Transform target)
    {
        // PlayOneShot permite que varios sonidos se solapen sin cortarse entre sí
        if (reachSounds != null && reachSounds.Length > 0)
            audioSource.PlayOneShot(reachSounds[Random.Range(0, reachSounds.Length)]);

        Debug.Log($"{name} ha alcanzado {target.name}");

        current++;
        if (loop && current >= targets.Length) current = 0;
    }
}