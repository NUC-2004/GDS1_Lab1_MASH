using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class HelicopterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Pickup SFX")]
    [SerializeField] private AudioSource pickupAudio;

    private Rigidbody2D rb;
    private Vector2 input;
    private GameManager gm;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        gm = FindFirstObjectByType<GameManager>();

        if (pickupAudio == null)
            pickupAudio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (gm != null && !gm.IsGameActive())
        {
            input = Vector2.zero;
            return;
        }
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        input = new Vector2(x, y);

        if (input.sqrMagnitude > 1f)
            input = input.normalized;
    }

    private void FixedUpdate()
    {
        Vector2 newPos = rb.position + input * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("TRIGGER ENTER with: " + other.name + " tag=" + other.tag);
        if (gm == null) return;

        if (other.CompareTag("Soldier"))
        {
            if (!gm.CanPickUpSoldier())
                return;

            gm.PickUpSoldier();

            // Play pickup sound
            if (pickupAudio != null)
                pickupAudio.Play();

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Hospital"))
        {
            gm.DeliverToHospital();
        }
        else if (other.CompareTag("Tree"))
        {
            Debug.Log("HIT TREE -> GAME OVER");
            gm.GameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gm == null) return;

        // Hit a tree => game over
        if (collision.collider.CompareTag("Tree"))
        {
            gm.GameOver();
        }
    }
}