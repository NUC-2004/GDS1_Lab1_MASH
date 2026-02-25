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
    private SpriteRenderer sr;
    private Coroutine deliverCoroutine;
    [SerializeField] private GameObject fullPopupPrefab;
    [SerializeField] private Vector3 fullPopupOffset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private AudioSource deliverAudio;
    [SerializeField] private AudioSource flightAudio;

    private void Start()
    {
        if (flightAudio != null)
            flightAudio.Play();
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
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

            if (flightAudio != null && flightAudio.isPlaying)
                flightAudio.Stop();

            return;
        }
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        input = new Vector2(x, y);

        if (sr != null)
        {
            if (x < 0f) sr.flipX = true;      // face left
            else if (x > 0f) sr.flipX = false; // face right
        }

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
        if (gm == null) return;

        if (other.CompareTag("Soldier"))
        {
            if (!gm.CanPickUpSoldier())
            {
                if (fullPopupPrefab != null)
                    Instantiate(fullPopupPrefab, transform.position + fullPopupOffset, Quaternion.identity);

                return;
            }

            gm.PickUpSoldier();

            if (pickupAudio != null)
                pickupAudio.Play();

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Hospital"))
        {
            if (gm.GetOnboardCount() > 0)
            {
                if (deliverAudio != null)
                {
                    if (deliverCoroutine != null)
                        StopCoroutine(deliverCoroutine);

                    deliverCoroutine = StartCoroutine(PlayDeliverForSeconds(2f));
                }

                gm.DeliverToHospital();
            }
        }
        else if (other.CompareTag("Tree"))
        {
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
    private System.Collections.IEnumerator PlayDeliverForSeconds(float seconds)
    {
        deliverAudio.Play();
        yield return new WaitForSeconds(seconds);
        deliverAudio.Stop();
    }
}