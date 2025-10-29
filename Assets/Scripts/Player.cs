using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField]
    private Bullet bulletPrefab;
    public float thrustSpeed = 1f;
    public bool thrusting { get; private set; }
    public float rotationSpeed = 0.1f;
    private float turnDirection;
    public float respawnDelay = 3f;
    public float respawnInvulnerability = 3f;

    [SerializeField] private ParticleSystem explosionEffect;

    [Header("Screen Wrapping")]
    public bool screenWrapping = true;

    // Boundary positions
    private const float RIGHT_BOUNDARY = 9.41f;
    private const float LEFT_BOUNDARY = -9.41f;
    private const float TOP_BOUNDARY = 5.5f;
    private const float BOTTOM_BOUNDARY = -5.5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject[] boundaries = GameObject.FindGameObjectsWithTag("Boundary");
        for (int i = 0; i < boundaries.Length; i++)
        {
            boundaries[i].SetActive(!screenWrapping);
        }

        Debug.Log($"Screen wrapping enabled. Bounds: X[{LEFT_BOUNDARY} to {RIGHT_BOUNDARY}], Y[{BOTTOM_BOUNDARY} to {TOP_BOUNDARY}]");
    }

    private void OnEnable()
    {
        TurnOffCollisions();
        Invoke(nameof(TurnOnCollisions), respawnInvulnerability);
    }

    private void Update()
    {
        thrusting = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            turnDirection = 1f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            turnDirection = -1f;
        }
        else
        {
            turnDirection = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        if (thrusting)
        {
            rb.AddForce(transform.up * thrustSpeed);
            explosionEffect.transform.position = this.transform.position;
            explosionEffect.Play();
        }

        if (turnDirection != 0f)
        {
            rb.AddTorque(rotationSpeed * turnDirection);
        }

        if (screenWrapping)
        {
            CheckScreenWrap();
        }
    }

    private void CheckScreenWrap()
    {
        Vector2 pos = rb.position;
        bool needsWrap = false;

        if (pos.x > RIGHT_BOUNDARY)
        {
            pos.x = LEFT_BOUNDARY;
            needsWrap = true;
        }
        else if (pos.x < LEFT_BOUNDARY)
        {
            pos.x = RIGHT_BOUNDARY;
            needsWrap = true;
        }

        if (pos.y > TOP_BOUNDARY)
        {
            pos.y = BOTTOM_BOUNDARY;
            needsWrap = true;
        }
        else if (pos.y < BOTTOM_BOUNDARY)
        {
            pos.y = TOP_BOUNDARY;
            needsWrap = true;
        }

        if (needsWrap)
        {
            rb.position = pos;
        }
    }

    private void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.Shoot(transform.up);
    }

    private void TurnOffCollisions()
    {
        gameObject.layer = LayerMask.NameToLayer("Ignore Collisions");
    }

    private void TurnOnCollisions()
    {
        gameObject.layer = LayerMask.NameToLayer("Player");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = 0f;
            GameManager.Instance.OnPlayerDeath(this);
        }
    }
}