using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 0.5f;

    private int health;

    private Weapon weapon;
    private Rigidbody2D body;
    private Vector2 moveInput;
    private float nextAttackTime;

    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    private void Start()
    {
        Health = maxHealth;
        weapon = new Weapon("Rusty Sword", 25);
        body = GetComponent<Rigidbody2D>();
        nextAttackTime = 0f;
    }

    private void Update()
    {
        if (!IsAlive)
        {
            moveInput = Vector2.zero;
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(x, y).normalized;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = moveInput * moveSpeed;
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }
        Health = Health - amount;
        Debug.Log("Player took " + amount + " damage. Health: " + Health);

        if (!IsAlive)
        {
            Debug.Log("GAME OVER");
        }
    }

    public void Heal(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }
        Health = Health + amount;
        Debug.Log("Player healed " + amount + ". Health: " + Health);
    }

    public void EquipWeapon(Weapon newWeapon)
    {
        if (newWeapon == null)
        {
            return;
        }
        weapon = newWeapon;
        Debug.Log("Equipped " + weapon.Name + " (" + weapon.Damage + " dmg)");
    }

    private void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(weapon.Damage);
                Debug.Log("Hit " + enemy.name + " with " + weapon.Name);
            }
        }
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 22;
        GUI.Label(new Rect(10, 10, 400, 30), "Health: " + Health + " / " + maxHealth);
        if (weapon != null)
        {
            GUI.Label(new Rect(10, 40, 400, 30), "Weapon: " + weapon.Name + " (" + weapon.Damage + " dmg)");
        }
        GUI.Label(new Rect(10, 70, 600, 30), "Move: WASD   Attack: Space");
        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 110, 400, 30), "GAME OVER");
        }
    }
}
