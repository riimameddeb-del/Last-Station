using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootstepSound : MonoBehaviour
{
    public AudioClip footstepClip;
    [Range(0f, 1f)] public float volume = 0.6f;
    public float stepInterval = 0.3f;
    public float resumeDelay = 0.25f;

    CharacterController controller;
    AudioSource source;
    float timer;
    float resumeTimer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    void Update()
    {
        bool grounded = controller.isGrounded;
        bool rolling = controller.height < 1f;

        if (rolling) resumeTimer = resumeDelay;
        else if (resumeTimer > 0f) resumeTimer -= Time.deltaTime;

        if (grounded && !rolling && resumeTimer <= 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                if (footstepClip != null)
                {
                    source.pitch = Random.Range(0.95f, 1.05f);
                    source.PlayOneShot(footstepClip, volume);
                }
                timer = stepInterval;
            }
        }
        else timer = 0f;
    }
}