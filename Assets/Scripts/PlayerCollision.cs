using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    [Header("Vitesse par paliers de pas")]
    public float startSpeed = 8f;          // vitesse au départ
    public float speedIncrease = 1f;       // vitesse ajoutée à chaque palier
    public int stepsPerLevel = 200;        // un palier tous les X pas
    public float maxSpeed = 18f;           // vitesse maximale

    [Header("Score de pas")]
    public TMPro.TextMeshProUGUI stepsText;

    [Header("Collisions de barrière")]
    public int maxHits = 4;
    public float recoverTime = 30f;
    public float slowFactor = 0.5f;
    public float hitGapLoss = 2f;
    public float safeTime = 1.5f;

    [Header("Dernier choc")]
    public float finalSlowFactor = 0.1f;
    public float maxHiddenTime = 0.3f;

    [Header("Roulade")]
    public bool trainKillsWhileRolling = false;

    [Header("Mort")]
    public float deathAnimSpeed = 1.6f;
    public float gameOverDelay = 1.2f;
    public GameObject gameOverPanel;
    public TMPro.TextMeshProUGUI finalScoreText;

    public float NormalSpeed { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsSlowed { get { return slowTimer > 0f || doomed; } }
    public float RestoreRate { get { return (hitGapLoss * Mathf.Max(hits, 1)) / recoverTime; } }
    public int Steps { get { return Mathf.FloorToInt(distance); } }

    PlayerMovement movement;
    Animator animator;
    float recoverTimer, slowTimer, safeTimer, hiddenTimer;
    float distance, startZ;
    int hits;
    bool doomed;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        NormalSpeed = startSpeed;
        movement.forwardSpeed = startSpeed;
        startZ = transform.position.z;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateStepsUI();
    }

    void Update()
    {
        if (IsDead) return;
        if (safeTimer > 0) safeTimer -= Time.deltaTime;

        // Score de pas = distance parcourue
        distance = Mathf.Max(0f, transform.position.z - startZ);
        UpdateStepsUI();

        // Vitesse par paliers
        int level = Steps / Mathf.Max(1, stepsPerLevel);
        NormalSpeed = Mathf.Min(startSpeed + level * speedIncrease, maxSpeed);

        if (hits > 0 && !doomed)
        {
            recoverTimer -= Time.deltaTime;
            if (recoverTimer <= 0) hits = 0;
        }

        if (doomed)
            movement.forwardSpeed = NormalSpeed * finalSlowFactor;
        else if (slowTimer > 0)
        {
            slowTimer -= Time.deltaTime;
            movement.forwardSpeed = NormalSpeed * slowFactor;
        }
        else
            movement.forwardSpeed = NormalSpeed;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 p = cam.WorldToViewportPoint(transform.position + Vector3.up * 0.7f);
            bool visible = p.z > 0f && p.x > 0f && p.x < 1f && p.y > 0f && p.y < 1f;
            if (!visible)
            {
                hiddenTimer += Time.deltaTime;
                if (hiddenTimer >= maxHiddenTime) Die();
            }
            else hiddenTimer = 0f;
        }
    }

    void UpdateStepsUI()
    {
        if (stepsText != null) stepsText.text = "Pas : " + Steps;
    }

    void OnTriggerEnter(Collider other)
    {
        if (IsDead || safeTimer > 0) return;

        bool isRollWall = other.CompareTag("ObstacleRoll");
        if (!other.CompareTag("Obstacle") && !isRollWall) return;

        bool isTrain = other.GetComponentInParent<TrainObstacle>() != null;

        if (movement.IsRolling)
        {
            if (!isTrain || !trainKillsWhileRolling) return;
        }

        if (isTrain)
        {
            Die();
            return;
        }

        other.enabled = false;
        RegisterHit();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (IsDead || safeTimer > 0) return;
        if (!hit.collider.CompareTag("ObstacleRoll")) return;
        if (movement.IsRolling) return;
        RegisterHit();
    }

    void RegisterHit()
    {
        safeTimer = safeTime;
        hits++;
        recoverTimer = recoverTime;

        if (hits >= maxHits)
            doomed = true;
        else
            slowTimer = hitGapLoss / (NormalSpeed * (1f - slowFactor));
    }

    void Die()
    {
        if (IsDead) return;
        IsDead = true;
        movement.enabled = false;

        var steps = GetComponent<FootstepSound>();
        if (steps != null) steps.enabled = false;

        animator.speed = deathAnimSpeed;
        animator.SetBool("Running", false);
        animator.SetTrigger("Die");

        StartCoroutine(ShowGameOver());
    }

    IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(gameOverDelay);
        var pc = GetComponent<PlayerCoins>();
        if (finalScoreText != null)
            finalScoreText.text = "Pas : " + Steps + (pc != null ? "\nPièces : " + pc.coins : "");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}