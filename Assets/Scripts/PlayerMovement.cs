using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Déplacement")]
    public float forwardSpeed = 5f;        // piloté par PlayerCollision
    public float laneDistance = 3f;        // écart entre le centre des 2 voies (rails)
    public float centerX = 0f;             // X du milieu, entre les 2 voies
    public int startLane = 1;              // 0 = voie de gauche, 1 = voie de droite
    public float laneChangeSpeed = 12f;

    [Header("Saut")]
    public float jumpForce = 8f;
    public float gravity = -20f;
    public float jumpAnimSpeed = 1f;       // fixe
    public float fallMultiplier = 2f;      // gravité plus forte en redescente (1 = normal, 2 = redescend 2 fois plus fort)
    public float fastDropSpeed = 20f;      // flèche bas en l'air : Amy redescend tout de suite à cette vitesse

    [Header("Roulade")]
    public float rollDuration = 0.8f;
    public float rollGrace = 0.5f;
    public float rollAnimSpeed = 1f;       // fixe
    public float rollMoveSpeedMultiplier = 1f;

    [Header("Animation de course")]
    public float runAnimSpeed = 1f;        // vitesse des pieds au départ
    public float minRunSpeed = 8f;         // vitesse de déplacement correspondant au départ
    public float maxRunSpeed = 18f;        // vitesse de déplacement correspondant au maximum
    public float maxRunAnimSpeed = 1.3f;   // vitesse maximale des pieds (plafond)
    public float animSmooth = 3f;          // douceur du changement

    CharacterController controller;
    Animator animator;
    Vector3 velocity;
    int lane;
    bool rolling;
    float graceTimer;
    float currentRunAnim;

    public bool IsRolling { get { return rolling || graceTimer > 0f; } }

    // Position X exacte du centre d'une voie
    float LaneX(int l)
    {
        return centerX + (l == 0 ? -0.5f : 0.5f) * laneDistance;
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        animator.SetBool("Running", true);
        currentRunAnim = runAnimSpeed;

        // Amy démarre exactement sur sa voie
        lane = Mathf.Clamp(startLane, 0, 1);
        controller.enabled = false;
        Vector3 p = transform.position;
        transform.position = new Vector3(LaneX(lane), p.y, p.z);
        controller.enabled = true;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (graceTimer > 0f && !rolling) graceTimer -= Time.deltaTime;

        // 2 voies : 0 = gauche, 1 = droite
        if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
            lane = 1;
        if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
            lane = 0;

        bool jumpPressed = kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
        bool rollPressed = kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame;

        // Vitesse des pieds : monte doucement avec la vitesse, avec un plafond
        float t = Mathf.InverseLerp(minRunSpeed, maxRunSpeed, forwardSpeed);
        float wantedRun = Mathf.Lerp(runAnimSpeed, maxRunAnimSpeed, t);
        currentRunAnim = Mathf.Lerp(currentRunAnim, wantedRun, animSmooth * Time.deltaTime);

        if (rolling) animator.speed = rollAnimSpeed;
        else if (!controller.isGrounded) animator.speed = jumpAnimSpeed;
        else animator.speed = currentRunAnim;

        if (controller.isGrounded)
        {
            velocity.y = -1f;
            if (jumpPressed && !rolling)
            {
                velocity.y = jumpForce;
                animator.SetTrigger("Jump");
            }
            if (rollPressed && !rolling)
                StartCoroutine(Roll());
        }
        else
        {
            // Flèche bas en l'air : redescente immédiate (comme dans Subway Surfers)
            if (rollPressed && velocity.y > -fastDropSpeed)
                velocity.y = -fastDropSpeed;

            // En montée : gravité normale. En redescente : gravité plus forte.
            float g = velocity.y < 0f ? gravity * fallMultiplier : gravity;
            velocity.y += g * Time.deltaTime;
        }

        // Déplacement vers le centre exact de la voie choisie
        float targetX = LaneX(lane);
        float moveX = (targetX - transform.position.x) * laneChangeSpeed;

        float speedZ = rolling ? forwardSpeed * rollMoveSpeedMultiplier : forwardSpeed;
        controller.Move(new Vector3(moveX, velocity.y, speedZ) * Time.deltaTime);
    }

    System.Collections.IEnumerator Roll()
    {
        rolling = true;
        graceTimer = rollGrace;
        animator.SetTrigger("Roll");
        controller.height = 0.7f;
        controller.center = new Vector3(0, 0.35f, 0);
        yield return new WaitForSeconds(rollDuration);
        controller.height = 1.4f;
        controller.center = new Vector3(0, 0.7f, 0);
        rolling = false;
        graceTimer = rollGrace;
    }
}