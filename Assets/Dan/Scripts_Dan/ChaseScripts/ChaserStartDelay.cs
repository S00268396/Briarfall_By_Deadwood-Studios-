using UnityEngine;

public class ChaserStartDelay : MonoBehaviour
{
    [Header("Spawn Freeze Settings")]
    [Tooltip("How many seconds the chaser stands completely still after spawning.")]
    public float freezeDuration = 4.0f;

    [Tooltip("If checked, he lunges early if the player moves after a brief 0.4s stare.")]
    public bool lungeIfPlayerMoves = true;

    private EnemyFollow followScript;
    private Animator childAnimator;
    private Rigidbody rb;
    private Transform player;

    private Vector3 playerStartPos;
    private float timer = 0f;
    private bool hasStartedChasing = false;

    void Start()
    {
        // Grab the movement script, Rigidbody, and the child model's Animator
        followScript = GetComponent<EnemyFollow>();
        childAnimator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();

        // Find the player automatically in the scene when spawned
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerStartPos = player.position;
        }

        // Freeze movement, physics sliding, and animation on spawn
        if (followScript != null) followScript.enabled = false;
        if (childAnimator != null) childAnimator.speed = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    void Update()
    {
        if (hasStartedChasing)
            return;

        timer += Time.deltaTime;

        // Check if the player moved at least a small step after a 0.4s pause
        bool playerMoved = false;
        if (lungeIfPlayerMoves && player != null && timer >= 0.8f)
        {
            if (Vector3.Distance(player.position, playerStartPos) > 0.20f)
                playerMoved = true;
        }

        // Unfreeze once the timer finishes OR the player moves
        if (timer >= freezeDuration || playerMoved)
        {
            StartChase();
        }
    }

    void StartChase()
    {
        hasStartedChasing = true;

        if (rb != null) rb.isKinematic = false;
        if (followScript != null) followScript.enabled = true;
        if (childAnimator != null) childAnimator.speed = 1f;
    }
}