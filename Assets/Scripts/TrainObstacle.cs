using UnityEngine;

public class TrainObstacle : MonoBehaviour
{
    public float triggerDistance = 50f;
    public float speed = 20f;
    public float destroyBehind = 30f;

    [Header("Son")]
    public AudioClip trainSound;
    [Range(0f, 1f)] public float trainVolume = 0.8f;
    public float maxSoundDistance = 80f;

    Transform player;
    AudioSource source;
    bool started;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = trainSound;
        source.volume = trainVolume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 5f;
        source.maxDistance = maxSoundDistance;
    }

    void Update()
    {
        if (player == null) return;

        if (!started)
        {
            if (transform.position.z - player.position.z <= triggerDistance)
            {
                started = true;
                if (trainSound != null) source.Play();
            }
            else return;
        }

        transform.position += Vector3.back * speed * Time.deltaTime;

        if (transform.position.z < player.position.z - destroyBehind)
            Destroy(gameObject);
    }
}