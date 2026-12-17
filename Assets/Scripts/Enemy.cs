using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float chaseDistance = 6f;
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float hitCooldown = 1f;
    [SerializeField] private int maxHealth = 50;

    private int health;
    private Player player;
    private Rigidbody2D body;
    private float nextHitTime;

    public int Health
    {
        get { return health; }
        private set { health = Mathf.Clamp(value, 0, maxHealth); }
    }

    public bool IsDead
    {
        get { return health <= 0; }
    }

    private void Start()
    {
        Health = maxHealth;
        player = FindFirstObjectByType<Player>();
        body = GetComponent<Rigidbody2D>();
        nextHitTime = 0f;
    }

    private void FixedUpdate()
    {
        if (player == null || !player.IsAlive)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = player.transform.position - transform.position;
        if (toPlayer.magnitude < chaseDistance)
        {
            body.linearVelocity = toPlayer.normalized * moveSpeed;
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Player touchedPlayer = collision.gameObject.GetComponent<Player>();
        if (touchedPlayer != null && Time.time >= nextHitTime)
        {
            touchedPlayer.TakeDamage(contactDamage);
            nextHitTime = Time.time + hitCooldown;
        }
    }

    public void TakeDamage(int amount)
    {
        Health = Health - amount;
        if (IsDead)
        {
            Debug.Log(name + " died");
            Destroy(gameObject);
        }
    }
}
